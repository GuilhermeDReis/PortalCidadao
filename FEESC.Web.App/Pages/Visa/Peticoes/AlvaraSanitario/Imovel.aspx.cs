using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL.Visa;
using NHibernate;
using FEESC.Model.CDL.Visa;
using DevExpress.Web;
using FEESC.Model.CDL.Siatu;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class Imovel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            if (!Singleton<AlvaraSanitarioBLL>.Instance.IsUnidadeImovelAlvaraOk(Master.AlvaraSanitario.AlvaraSanitarioAnterior))
            {
                Response.Redirect("AlvaraSanitario.aspx");
                return;
            }

            //if (!IsPostBack)
            //{
            //    UcSelecaoImovelAlvara1.DelegateDetailImovel += ImovelUnidadeAlvara;
            //}

            //var lista = Singleton<ViImovelBLL>.Instance.PesquisaImovel(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);

            //if (lista == null || lista.Count == 0)
            //{
            //    Response.Redirect("Atos.aspx?id=" + Master.GetIdCriptografado(), false);
            //    return;
            //}

            //UcSelecaoImovelAlvara1.ListaEntrada = lista;
            //UcSelecaoImovelAlvara1.Processamento();

            var lista = Singleton<ViImovelBLL>.Instance.PesquisaImovel(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            var tipoProcesso =   GetTipoProcesso();
            var tpProcEncrypt = "";
            
            if (tipoProcesso != null)
                tpProcEncrypt = Singleton<ClassUCrypt>.Instance.Encrypt(tipoProcesso.Id.ToString());

            if (lista == null || lista.Count == 0)
            {
                Response.Redirect("Atos.aspx?id=" + Master.GetIdCriptografado() + "&tpproc=" + tpProcEncrypt, false);
                return;
            }
            gvSelecao.DataSource = lista;
            gvSelecao.DataBind();

            if (Master.AlvaraSanitario.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_revalidacao)
            {
                if (Master.AlvaraSanitario.ImovelUnidade != null && Master.AlvaraSanitario.ImovelUnidade.Imovel != null)
                    SelecionaImovel(Master.AlvaraSanitario.ImovelUnidade.Imovel.Id);
                else if (Master.AlvaraSanitario.AlvaraSanitarioAnterior != null && Master.AlvaraSanitario.AlvaraSanitarioAnterior.ImovelUnidade != null && Master.AlvaraSanitario.AlvaraSanitarioAnterior.ImovelUnidade.Imovel != null)
                    SelecionaImovel(Master.AlvaraSanitario.AlvaraSanitarioAnterior.ImovelUnidade.Imovel.Id);
            }
        }

        public void SelecionaImovel(int idImovel)
        {
            for (int i = 0; i < gvSelecao.VisibleRowCount; i++)
            {
                if (idImovel == Convert.ToInt32(gvSelecao.GetRowValues(i, "Id")))
                {
                    gvSelecao.Selection.SetSelection(i, true);
                    gvSelecao.DetailRows.ExpandRow(i);
                    break;
                }
            }
        }

        public int RetornaSelecionado()
        {
            int id = 0;
            for (int i = 0; i < gvSelecao.VisibleRowCount; i++)
            {
                if (gvSelecao.Selection.IsRowSelected(i))
                {
                    id = Convert.ToInt32(gvSelecao.GetRowValues(i, "Id"));
                    break;
                }
            }
            return id;
        }

        public int RetornaIndexSelecionado()
        {
            int index = 0;
            for (int i = 0; i < gvSelecao.VisibleRowCount; i++)
            {
                if (gvSelecao.Selection.IsRowSelected(i))
                {
                    index = i;
                    break;
                }
            }
            return index;
        }

        public int RetornaImovelUnidadeSelecionado()
        {
            int idUnidade = 0;
            var gvUnidade = gvSelecao.FindDetailRowTemplateControl(RetornaIndexSelecionado(), "gvUnidadeMovel") as ASPxGridView;

            if (gvUnidade == null)
                return 0;

            for (int i = 0; i < gvUnidade.VisibleRowCount; i++)
            {
                if (gvUnidade.Selection.IsRowSelected(i))
                {
                    idUnidade = Convert.ToInt32(gvUnidade.GetRowValues(i, "Id"));
                    break;
                }
            }
            return idUnidade;
        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            var unidadesMoveisId = RetornaImovelUnidadeSelecionado();//UcSelecaoImovelAlvara1.UnidadeImovelSelecionado;

            if (unidadesMoveisId == 0 || RetornaSelecionado() == 0)
            {
                DevExpressMessage.ShowMessage("É necessário que seja informado um imóvel e uma unidade do imóvel.", 500, 70);
                return;
            }

            ITransaction trans = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                //foreach (var idUnidadeMovel in unidadesMoveisId)
                //{
                //    Singleton<AlvaraSanitarioBLL>.Instance.insereImovelUnidadeAlvaraSanitario(Master.AlvaraSanitario.Id, idUnidadeMovel);
                //}

                Singleton<AlvaraSanitarioBLL>.Instance.insereImovelUnidadeAlvaraSanitario(Master.AlvaraSanitario.Id, RetornaImovelUnidadeSelecionado());
                trans.Commit();
                var tipoProcesso = GetTipoProcesso();
                var tpProcEncrypt = "";

                if (tipoProcesso != null)
                    tpProcEncrypt = Singleton<ClassUCrypt>.Instance.Encrypt(tipoProcesso.Id.ToString());

                Response.Redirect("Atos.aspx?id=" + Master.GetIdCriptografado() + "&tpproc=" + tpProcEncrypt, false);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um problema ao inserir o imóvel do Alvará Sanitário.", 400, 70);
            }
        }

        protected void btAnterior_Click(object sender, EventArgs e)
        {
            Response.Redirect("AlvaraSanitario.aspx");
        }

        protected int ImovelUnidadeAlvara()
        {
            return Master.AlvaraSanitario.ImovelUnidade != null ? Master.AlvaraSanitario.ImovelUnidade.Id : 0;
        }

        protected void ASPxGridView1_BeforePerformDataSelect(object sender, EventArgs e)
        {
            try
            {
                var id = Convert.ToInt32((sender as ASPxGridView).GetMasterRowKeyValue());
                (sender as ASPxGridView).DataSource = Singleton<ViImovelUnidadeBLL>.Instance.SelectByImovel(id);
            }
            catch { }
        }

        protected void gvUnidadeMovel_DataBound(object sender, EventArgs e)
        {
            (sender as ASPxGridView).Selection.SelectRow(0);
        }

        protected void gvSelecao_SelectionChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < gvSelecao.VisibleRowCount; i++)
            {
                if (gvSelecao.Selection.IsRowSelected(i))
                {
                    gvSelecao.DetailRows.ExpandRow(i);
                    break;
                }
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
