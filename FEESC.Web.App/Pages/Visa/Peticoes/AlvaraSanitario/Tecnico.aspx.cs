using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.Data;
using FEESC.Framework.DynamicFactory.Mensagens;
using System.Text.RegularExpressions;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Globalization;
using DevExpress.Web;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class Tecnico : System.Web.UI.Page
    {
        private const string HiddenCacheTecnicosId = "cacheTecnicos";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            var count = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.ContaTecnicosPorAlvara(Master.AlvaraSanitario.Id);
            if (count == 0 && Master.AlvaraSanitario.AlvaraSanitarioAnterior != null)
            {
                var tecnicosAlvara = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RetornaTecnicosPorAlvara(Master.AlvaraSanitario.AlvaraSanitarioAnterior.Id);
                if (tecnicosAlvara != null)
                {
                    foreach (var tecnico in tecnicosAlvara)
                    {
                        var novoTecnico = new AlvaraSanitarioTecnicoCDL();
                        novoTecnico.ResponsavelTecnico = tecnico.ResponsavelTecnico;
                        novoTecnico.Alvara = Master.AlvaraSanitario;
                        Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(novoTecnico);
                    }
                }
            }

            if (Master.AlvaraSanitario.AlvaraSanitarioAnterior != null)
            {
                var tecnicosIncluir = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosAnaliseParaAdicionarPeticao(Master.AlvaraSanitario.AlvaraSanitarioAnterior.Id, Master.AlvaraSanitario.Id);
                foreach (var tecnico in tecnicosIncluir)
                {
                    var novoTecnico = new AlvaraSanitarioTecnicoCDL();
                    novoTecnico.ResponsavelTecnico = tecnico.ResponsavelTecnico;
                    novoTecnico.Alvara = Master.AlvaraSanitario;
                    Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(novoTecnico);
                }

                var tecnicosExcluir = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosAnaliseParaRemoverPeticao(Master.AlvaraSanitario.AlvaraSanitarioAnterior.Id, Master.AlvaraSanitario.Id);
                foreach (var tecnico in tecnicosExcluir)
                {
                    Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RemoverTecnicoAlvara(Master.AlvaraSanitario.Id, tecnico.ResponsavelTecnico.Id);
                }
            }

            hiddenIdAlvara.Value = Master.AlvaraSanitario.Id.ToString();
        }

        protected void btAddTecResp_Click(object sender, EventArgs e)
        {
            var cpf = textboxCpf.Text;

            if (string.IsNullOrEmpty(cpf))
            {
                DevExpressMessage.ShowMessage("Informe um CPF!", 400, 60);
                return;
            }

            cpf = Regex.Replace(cpf, "(\\.|-)", "");

            ResponsavelTecnicoCDL tecnico = Singleton<ResponsavelTecnicoBLL>.Instance.GetTecnicoByCPF(cpf);
            ViPessoaTodasCDL pessoa = null;
            if (tecnico == null)
            {
                pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(cpf);
                if (pessoa != null && (pessoa.Tipo == "PF" || pessoa.Tipo == "PFC"))
                {
                    tecnico = new ResponsavelTecnicoCDL();
                    tecnico.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id);
                }
            }
            if (tecnico != null)
            {
                if (Singleton<AlvaraSanitarioBLL>.Instance.IsResponsavelTecnicoEmAlvara(Master.AlvaraSanitario.Id, tecnico.Pessoa.Id))
                {
                    DevExpressMessage.ShowMessage("O técnico responsável já foi adicionado na lista!", 400, 80);
                    return;
                }

                Singleton<ResponsavelTecnicoBLL>.Instance.Insert(tecnico);

                AlvaraSanitarioTecnicoCDL alvaraTecnico = new AlvaraSanitarioTecnicoCDL();
                alvaraTecnico.ResponsavelTecnico = tecnico;
                alvaraTecnico.Alvara = Master.AlvaraSanitario;

                Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alvaraTecnico);

                List<int> cacheTecnicos = null;
                if (!hiddenCacheTecnicos.Contains(HiddenCacheTecnicosId))
                    cacheTecnicos = new List<int>();
                else
                    cacheTecnicos = hiddenCacheTecnicos.Get(HiddenCacheTecnicosId) as List<int>;

                cacheTecnicos.Add(alvaraTecnico.Id);
                hiddenCacheTecnicos.Set(HiddenCacheTecnicosId, cacheTecnicos);

                gvTecnicos.DataBind();

                if (pessoa != null)
                    gvTecnicos.StartEdit(gvTecnicos.VisibleRowCount - 1);

                textboxCpf.Text = "";
            }
            else
            {
                popupControlAvisoCpf.ShowOnPageLoad = true;
                return;
            }
        }

        protected void gvTecnicos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.Name == "colNome")
            {
                var resp = gvTecnicos.GetRow(e.ListSourceRowIndex) as AlvaraSanitarioTecnicoCDL;

                e.Value = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(resp.ResponsavelTecnico.Pessoa.Nome.ToLower());
            }
        }

        protected void gvTecnicos_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            var id = e.Keys[0];
            int conselhoId;

            var alvaraSanitarioTecnico = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.SelectByKey(id);
            var responsavelTec = alvaraSanitarioTecnico.ResponsavelTecnico;

            var nroConselho = e.NewValues["ResponsavelTecnico.NroConselho"];
            var conselho = e.NewValues["ResponsavelTecnico.ConselhoTecnico.Sigla"];

            if (nroConselho != null)
                responsavelTec.NroConselho = nroConselho.ToString();

            if (conselho != null && int.TryParse(conselho.ToString(), out conselhoId))
                responsavelTec.ConselhoTecnico = Singleton<ConselhoTecnicoBLL>.Instance.SelectByKey(conselhoId);

            Singleton<ResponsavelTecnicoBLL>.Instance.Update(responsavelTec);

            e.Cancel = true;
            gvTecnicos.CancelEdit();

            gvTecnicos.DataBind();
        }

        protected void gvTecnicos_CommandButtonInitialize(object sender, ASPxGridViewCommandButtonEventArgs e)
        {
            if (gvTecnicos.IsEditing || e.ButtonType != ColumnCommandButtonType.Delete)
                return;

            var alvaraTecnico = gvTecnicos.GetRow(e.VisibleIndex) as AlvaraSanitarioTecnicoCDL;
            if (alvaraTecnico == null)
                return;

            bool tecNovo = false;
            //if (Master.AlvaraSanitario.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_revalidacao)
            //{
            //    var listTecsAntigos = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RetornaTecnicosPorAlvara(Master.AlvaraSanitario.AlvaraSanitarioAnterior.Id);
            //    tecNovo = listTecsAntigos == null || (listTecsAntigos != null && !listTecsAntigos.Contains(alvaraTecnico));
            //}

            //e.Visible = Master.AlvaraSanitario.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial || tecNovo;
        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            if (gvTecnicos.IsEditing)
            {
                DevExpressMessage.ShowMessage("Salve as informações antes de prosseguir!", 400, 70);
                return;
            }
            gvTecnicos.DataBind();
            if (gvTecnicos.VisibleRowCount == 0)
            {
                DevExpressMessage.ShowMessage("Para prosseguir você deve adicionar ao menos um Responsável Técnico.", 400, 70);
                return;
            }

            var tipoProcesso = GetTipoProcesso();
            var tpProcEncrypt = "";

            if (tipoProcesso != null)
                tpProcEncrypt = Singleton<ClassUCrypt>.Instance.Encrypt(tipoProcesso.Id.ToString());

            Response.Redirect("AlvaraFinalizacao.aspx?id=" + Master.GetIdCriptografado() + "&tpproc=" + tpProcEncrypt, false);
        }

        protected void btAnterior_Click(object sender, EventArgs e)
        {
            var tipoProcesso = GetTipoProcesso();
            var tpProcEncrypt = "";

            if (tipoProcesso != null)
                tpProcEncrypt = Singleton<ClassUCrypt>.Instance.Encrypt(tipoProcesso.Id.ToString());

            Response.Redirect("Atos.aspx?id=" + Master.GetIdCriptografado() + "&tpproc=" + tpProcEncrypt, false);
        }

        protected void gvTecnicos_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            var id = e.Keys[0];

            var alvaraSanitarioTecnico = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.SelectByKey(id);

            var trans = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Delete(alvaraSanitarioTecnico);

                trans.Commit();

            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um erro ao remover técnico. " + ex.Message, 400, 70);
            }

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


    }
}
