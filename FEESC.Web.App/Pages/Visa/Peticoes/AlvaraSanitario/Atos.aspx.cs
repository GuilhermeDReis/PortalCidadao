using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System.Text.RegularExpressions;
using System.Text;
using DevExpress.Web;
using System.Web.UI.HtmlControls;
using UCrypt.vb.ClassUCrypt;
using FEESC.View.Generico.Display;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class Atos : System.Web.UI.Page
    {
        private const string AtoInativoMsg = "O ato \"{0}\" encontra-se inativo. Favor escolher um outro ato para este alvará.";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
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

            ViPessoaTodasCDL pessoa = Master.AlvaraSanitario.Pessoa;
            if (pessoa.Tipo == "PJC" || pessoa.Tipo == "PJ")
            {
                IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.retornaAtosPessoaJuridica(pessoa.Id);
                if (atos != null)
                    datasource.AddRange(atos.Where(item => item.Ativo));
            }
            else if (datasource.Count == 0)
            {
                datasource.AddRange(Singleton<AtoBLL>.Instance.SelectAtoByPF().Where(item => item.Ativo));
            }
            
            datasource.AddRange(Singleton<AtoBLL>.Instance.GetAtoFixos().Where(item => item.Ativo));

            var atosUltimoAlvara = pessoa.Tipo == "PJC" ?
                Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAtivosAlvaraRevalidacaoParaPessoaJuridica(Master.AlvaraSanitario.Id) :
                Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAtivosAlvara(Master.AlvaraSanitario.Id);

            if ((atosUltimoAlvara == null || atosUltimoAlvara.Count == 0) && Master.AlvaraSanitario.AlvaraSanitarioAnterior != null)
            {
                atosUltimoAlvara = pessoa.Tipo == "PJC" ?
                    Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAtivosAlvaraRevalidacaoParaPessoaJuridica(Master.AlvaraSanitario.AlvaraSanitarioAnterior.Id) :
                    Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAtivosAlvara(Master.AlvaraSanitario.AlvaraSanitarioAnterior.Id);
            }

            if (atosUltimoAlvara == null)
                atosUltimoAlvara = new List<AtoCDL>();

            var listaAtos = new List<AtoCDL>();

            if(Master.AlvaraSanitario != null && Master.AlvaraSanitario.ImovelUnidade != null)
                listaAtos = (List<AtoCDL>)Singleton<AtoBLL>.Instance.RetornaTodosOsAtosDeTodosOsAlvarasSanitariosAtuaisEAtivosPorIdPessoaEIdImovelUnidade(pessoa.Id, Master.AlvaraSanitario.ImovelUnidade.Id);

            foreach (var item in listaAtos)
                atosUltimoAlvara.Add(item);

            atosUltimoAlvara = atosUltimoAlvara.Distinct().ToList();

            if (atosUltimoAlvara != null || atosUltimoAlvara.Count == 0)
            {
                UcSelecaoAtosAnteriores.ListaEntrada = atosUltimoAlvara.Where(item => item.Ativo).Distinct().OrderBy(item => item.Codigo).ToList();
                datasource = datasource.Where(item => !atosUltimoAlvara.Contains(item)).ToList();

                if (atosUltimoAlvara.Any(item => !item.Ativo))
                {
                    var alertas = new List<ItemAlerta>();
                    foreach (var atoInativo in atosUltimoAlvara.Where(item => !item.Ativo))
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

            if (atosUltimoAlvara != null && !IsPostBack)
                UcSelecaoAtosAnteriores.SelecionarItens(atosUltimoAlvara.Select(item => item.Id).ToList());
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

            //string pattern = "^{0}[a-zA-Z]+|^{1}$";
            Regex patternRemoveLetters = new Regex("[^0-9]");

            foreach (var selecionado in selecionados)
            {
                //string codigo = selecionado.Codigo;
                //codigo = patternRemoveLetters.Replace(codigo, "");

                if (selecionados.Any(item => item != selecionado && item.Codigo == selecionado.Codigo)) //&& Regex.IsMatch(item.Codigo, string.Format(pattern, codigo, codigo))))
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

                var atosAlvaraSalvos = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAlvaraDoAlvara(Master.AlvaraSanitario.Id);

                foreach (var item in selecionados.Where(item => item.RequerQtdade))
                {
                    var questao = string.IsNullOrEmpty(item.QuestaoQuantidade) ? "Informe a quantidade (" + item.Descricao + ")" : item.QuestaoQuantidade;
                    var qtd = 1;
                    if (atosAlvaraSalvos != null && atosAlvaraSalvos.Count > 0 && atosAlvaraSalvos.Any(itemAto => itemAto.Ato.Id == item.Id))
                    {
                        qtd = atosAlvaraSalvos.First(itemAto => itemAto.Ato.Id == item.Id).Qtde;
                    }
                    questoes.Add(new QuestaoQuantidadeAto { Ato = item, Questao = questao, Quantidade = qtd });
                }

                gvQuestoes.DataSource = questoes;
                gvQuestoes.DataBind();
                popupControlQtd.ShowOnPageLoad = true;

                return;
            }

            GravarAtos(null);

            var tipoProcesso = GetTipoProcesso();
            var tpProcEncrypt = "";

            if (tipoProcesso != null)
                tpProcEncrypt = Singleton<ClassUCrypt>.Instance.Encrypt(tipoProcesso.Id.ToString());

            var page = "AlvaraFinalizacao";
            if (selecionados.Any(item => item.RequerTecnico))
                page = "Tecnico";

            Response.Redirect(page + ".aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(Master.AlvaraSanitario.Id.ToString())
               + "&tpproc=" + tpProcEncrypt); 
 
        }
        //TODO: colocar este método numa classe separada pois pode ser utilizada em vrios lugares.
        public TipoProcessoCDL GetTipoProcesso()
        {
            int id = 0;
            if (Request.Params["tpproc"] != null)
            {
                if (!int.TryParse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["tpproc"]), out id))
                    return null;
            }

            return Singleton<TipoProcessoBLL>.Instance.SelectByKey(id);
        }

        protected void btAnterior_Click(object sender, EventArgs e)
        {
            var tipoProcesso = GetTipoProcesso();
            var tpProcEncrypt = "";

            if (tipoProcesso != null)
                tpProcEncrypt = Singleton<ClassUCrypt>.Instance.Encrypt(tipoProcesso.Id.ToString());


            var page = "";
            if (Master.AlvaraSanitario.ImovelUnidade != null)
                page = "Imovel.aspx?id=" + Master.GetIdCriptografado();
            else
                page = "AlvaraSanitario.aspx";
            Response.Redirect(page + "&tpproc=" + tpProcEncrypt, false);
        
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

            var selecionados = UcSelecaoAtos1.SelecionadosObject;

            Dictionary<string, object> valoresQtd = hiddenQuantidade.ToDictionary(item => item.Key, item => item.Value);

            GravarAtos(valoresQtd);

            var tipoProcesso = GetTipoProcesso();
            var tpProcEncrypt = "";

            if (tipoProcesso != null)
                tpProcEncrypt = Singleton<ClassUCrypt>.Instance.Encrypt(tipoProcesso.Id.ToString());

            var page = "AlvaraFinalizacao";
            if (selecionados.Any(item => item.RequerTecnico))
                page = "Tecnico";

            Response.Redirect(page + ".aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(Master.AlvaraSanitario.Id.ToString())
               + "&tpproc=" + tpProcEncrypt); 
 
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

            var trans = Singleton<AlvaraSanitarioAtoBLL>.Instance.CurrentSession.BeginTransaction();
            Singleton<AlvaraSanitarioAtoBLL>.Instance.ExcluirTodosAtosPorAlvara(Master.AlvaraSanitario.Id, trans);
            trans.Commit();

            foreach (var atoSelecionado in selecionados)
            {
                var alvaraSanitarioAtoCDL = new AlvaraSanitarioAtoCDL();

                alvaraSanitarioAtoCDL.Ato = atoSelecionado;
                alvaraSanitarioAtoCDL.AlvaraSanitario = Master.AlvaraSanitario;
                alvaraSanitarioAtoCDL.Qtde = 1;
                alvaraSanitarioAtoCDL.Status = 1;

                if (atosQuantidade != null && atosQuantidade.ContainsKey(atoSelecionado.Id.ToString()))
                {
                    int qtd = int.Parse(atosQuantidade[atoSelecionado.Id.ToString()].ToString());
                    alvaraSanitarioAtoCDL.Qtde = qtd;
                }

                Singleton<AlvaraSanitarioAtoBLL>.Instance.CurrentSession.Clear();
                Singleton<AlvaraSanitarioAtoBLL>.Instance.Insert(alvaraSanitarioAtoCDL);
            }

            //var page = "AlvaraFinalizacao";
            //if (selecionados.Any(item => item.RequerTecnico))
            //    page = "Tecnico";

            //Response.Redirect(page + ".aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(Master.AlvaraSanitario.Id.ToString()));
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