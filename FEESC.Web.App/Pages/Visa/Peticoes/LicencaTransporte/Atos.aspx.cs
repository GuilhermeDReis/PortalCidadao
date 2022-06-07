using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.View.Generico.Display;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte
{
    public partial class Atos : System.Web.UI.Page
    {
        private const string AtoInativoMsg = "O ato \"{0}\" encontra-se inativo. Favor escolher um outro ato para este alvará.";


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.LicencaTrans == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            CarregarAtos();
            UcSelecaoAtos1.MultiSelecao = true;
            UcSelecaoAtos1.Processamento();

            UcSelecaoAtosAnteriores.MultiSelecao = true;
            UcSelecaoAtosAnteriores.Processamento();
        }


        private void CarregarAtos()
        {
            var datasource = new List<AtoCDL>();
            ViPessoaTodasCDL pessoa = Master.LicencaTrans.Pessoa;
            IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoTransporte();
            datasource.AddRange(Singleton<AtoBLL>.Instance.SelectAtoTransporte().Where(item => item.Ativo));

            var atosLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtosAtivos(Master.LicencaTrans.Id);
            if ((atosLicenca == null || atosLicenca.Count == 0) && Master.LicencaTrans.LicencaAnterior != null)
            {
                atosLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtosAtivos(Master.LicencaTrans.LicencaAnterior.Id);
            }
            if (atosLicenca != null && atosLicenca.Count > 0)
            {
                UcSelecaoAtosAnteriores.ListaEntrada = atosLicenca.Where(item => item.Ativo).Distinct().OrderBy(item => item.Codigo).ToList();
                datasource = datasource.Where(item => !atosLicenca.Contains(item)).ToList();

                if (atosLicenca.Any(item => !item.Ativo))
                {
                    var alertas = new List<ItemAlerta>();
                    foreach (var atoInativo in atosLicenca.Where(item => !item.Ativo))
                    {
                        alertas.Add(new ItemAlerta(string.Format(AtoInativoMsg, atoInativo.Descricao)));
                    }
                    UcAlerta1.ListaEntrada = alertas;
                }
            }
            else
            {
                ASPxPanelAtosAnt.Visible = false;
                UcSelecaoAtosAnteriores.Visible = false;
                UcSelecaoAtos1.Titulo = "Atos";
            }

            UcAlerta1.Processamento();
            UcSelecaoAtos1.ListaEntrada = datasource.Distinct().OrderBy(item => item.Codigo).ToList();

            if (atosLicenca != null && !IsPostBack)
                UcSelecaoAtosAnteriores.SelecionarItens(atosLicenca.Select(item => item.Id).ToList());
        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            var selecionados = UcSelecaoAtos1.SelecionadosObject;
            selecionados.AddRange(UcSelecaoAtosAnteriores.SelecionadosObject);
            if (selecionados.Count == 0)
            {
                DevExpressMessage.ShowMessage("Selecione ao menos um ato!", 400, 70);
                return;
            }

            if (selecionados.Count > 1 && selecionados.Any(item => item.Exclusivo))
            {
                gvAtosExclusivos.DataSource = selecionados.Where(item => item.Exclusivo);
                gvAtosExclusivos.DataBind();

                popupAtosExclusivos.ShowOnPageLoad = true;
                return;
            }

            var atosDuplicados = new List<AtoCDL>();

            string pattern = "^{0}[a-zA-Z]+|^{1}$";
            Regex patternRemoveLetters = new Regex("[^0-9]");

            foreach (var selecionado in selecionados)
            {
                string codigo = selecionado.Codigo;
                codigo = patternRemoveLetters.Replace(codigo, "");

                if (selecionados.Any(item => item != selecionado && Regex.IsMatch(item.Codigo, string.Format(pattern, codigo, codigo))))
                {
                    atosDuplicados.Add(selecionado);
                }
            }

            if (atosDuplicados.Any())
            {
                var agrupados = atosDuplicados.GroupBy(item => patternRemoveLetters.Replace(item.Codigo, ""));

                foreach (var grupo in agrupados)
                {
                    ASPxPopupControl1.Controls.Add(new HtmlGenericControl("br"));
                    CreateGrid(grupo);
                }

                ASPxPopupControl1.ShowOnPageLoad = true;
                return;
            }

            if (selecionados.Any(item => item.RequerQtdade))
            {
                var questoes = new List<QuestaoQuantidadeAto>();

                var atosAlvaraSalvos = Singleton<LicencaTransporteAtoBLL>.Instance.SelectLicencaTransporteAtos(Master.LicencaTrans.Id);

                foreach (var item in selecionados.Where(item => item.RequerQtdade))
                {
                    var questao = string.IsNullOrEmpty(item.QuestaoQuantidade) ? "Informe a quantidade (" + item.Descricao + ")" : item.QuestaoQuantidade;
                    var qtd = 1;
                    questoes.Add(new QuestaoQuantidadeAto { Ato = item, Questao = questao, Quantidade = qtd });
                }

                gvQuestoes.DataSource = questoes;
                gvQuestoes.DataBind();
                popupControlQtd.ShowOnPageLoad = true;

                return;
            }

            GravarAtos(null);
        }

        protected void btAnterior_Click(object sender, EventArgs e)
        {
            var page = "Licenca.aspx";
            Response.Redirect(page, false);
        }

        private void CreateGrid(object dataSource)
        {
            ASPxGridView grid = new ASPxGridView();

            grid.Width = Unit.Percentage(100);

            GridViewDataTextColumn columnCodigo = new GridViewDataTextColumn();
            columnCodigo.Caption = "Código";
            columnCodigo.FieldName = "Codigo";
            columnCodigo.VisibleIndex = 0;
            columnCodigo.Width = Unit.Pixel(60);

            GridViewDataTextColumn columnDescricao = new GridViewDataTextColumn();
            columnDescricao.Caption = "Ato";
            columnDescricao.FieldName = "Descricao";
            columnDescricao.VisibleIndex = 1;

            grid.Columns.Add(columnCodigo);
            grid.Columns.Add(columnDescricao);

            grid.KeyFieldName = "Id";

            grid.Images.SpriteCssFilePath = "~/App_Themes/Office2010Blue/{0}/sprite.css";
            grid.Images.LoadingPanelOnStatusBar.Url = "~/App_Themes/Office2010Blue/GridView/Loading.gif";
            grid.Images.LoadingPanel.Url = "~/App_Themes/Office2010Blue/GridView/Loading.gif";

            grid.Styles.CssFilePath = "~/App_Themes/Office2010Blue/{0}/styles.css";
            grid.Styles.CssPostfix = "Office2010Blue";
            grid.Styles.Header.ImageSpacing = Unit.Pixel(5);
            grid.Styles.Header.SortingImageSpacing = Unit.Pixel(5);
            grid.Styles.LoadingPanel.ImageSpacing = Unit.Pixel(5);

            grid.CssFilePath = "~/App_Themes/Office2010Blue/{0}/styles.css";
            grid.CssPostfix = "Office2010Blue";
            grid.AutoGenerateColumns = false;
            grid.SettingsBehavior.AllowSort = false;
            grid.SettingsPager.Mode = GridViewPagerMode.ShowAllRecords;

            grid.DataSource = dataSource;
            grid.DataBind();

            ASPxPopupControl1.Controls.Add(grid);
        }

        protected void btGravar_Click(object sender, EventArgs e)
        {
            popupControlQtd.ShowOnPageLoad = false;

            Dictionary<string, object> valoresQtd = hiddenQuantidade.ToDictionary(item => item.Key, item => item.Value);

            GravarAtos(valoresQtd);
        }

        protected void gvQuestoes_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            if (e.RowType == GridViewRowType.Data)
            {
                var spin = gvQuestoes.FindRowCellTemplateControl(e.VisibleIndex, gvQuestoes.Columns["Quantidade"] as GridViewDataColumn, "ASPxSpinEdit1") as ASPxSpinEdit;
                if (spin != null)
                    spin.ClientSideEvents.NumberChanged = "function(s, e) { valorQuestao.Set('" + e.KeyValue + "', s.GetNumber()); }";
                hiddenQuantidade.Set(e.KeyValue + "", 1);
            }
        }

        private void GravarAtos(Dictionary<string, object> atosQuantidade)
        {
            var selecionados = UcSelecaoAtos1.SelecionadosObject;
            selecionados.AddRange(UcSelecaoAtosAnteriores.SelecionadosObject);

            var trans = Singleton<LicencaTransporteAtoBLL>.Instance.CurrentSession.BeginTransaction();
            Singleton<LicencaTransporteAtoBLL>.Instance.ExcluirTodosAtosPorLicenca(Master.LicencaTrans.Id, trans);
            trans.Commit();

            foreach (var atoSelecionado in selecionados)
            {
                var licencaAtoCDL = new LicencaTransporteAtoCDL();

                licencaAtoCDL.Ato = atoSelecionado;
                licencaAtoCDL.LicencaTransporte = Master.LicencaTrans;
                licencaAtoCDL.Status = 1;

                Singleton<LicencaTransporteAtoBLL>.Instance.CurrentSession.Clear();
                Singleton<LicencaTransporteAtoBLL>.Instance.Insert(licencaAtoCDL);
            }

            Response.Redirect("InformacoesVeiculo.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(Master.LicencaTrans.Id.ToString()));
        }

        private class QuestaoQuantidadeAto
        {
            public int Id { get { return Ato.Id; } }
            public string Questao { get; set; }
            public int Quantidade { get; set; }
            public AtoCDL Ato { get; set; }
        }
    }
}