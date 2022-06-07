using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental
{
    public partial class FormularioRequerimento : System.Web.UI.Page
    {
        private int? ssIdRequerenteProjeto
        {
            get { return Session["ssIdRequerenteProjeto"] == null ? 0 : (int)Session["ssIdRequerenteProjeto"]; }
            set { Session["ssIdRequerenteProjeto"] = value; }
        }
        private int? ssIdImovelProjeto
        {
            get { return Session["ssIdImovelProjeto"] == null ? 0 : (int)Session["ssIdImovelProjeto"]; }
            set { Session["ssIdImovelProjeto"] = value; }
        }
        public bool RenovarLicenca
        {
            get { return Session["RenovarLicenca"] == null ? false : (Boolean)Session["RenovarLicenca"]; }
            set { Session["RenovarLicenca"] = value; }
        }

        private EnderecoCDL ssEnderecoRural
        {
            get { return Session["__ENDERECO_RURAL"] == null ? null : (EnderecoCDL)Session["__ENDERECO_RURAL"]; }
            set { Session["__ENDERECO_RURAL"] = value; }
        }

        private string ssINCRAEnderecoRural
        {
            get { return Session["__INCRA_ENDERECO_RURAL"] == null ? null : (string)Session["__INCRA_ENDERECO_RURAL"]; }
            set { Session["__INCRA_ENDERECO_RURAL"] = value; }
        }

       

        private string ssMatriculaEnderecoRural
        {
            get { return Session["__MATRICULA_ENDERECO_RURAL"] == null ? null : (string)Session["__MATRICULA_ENDERECO_RURAL"]; }
            set { Session["__MATRICULA_ENDERECO_RURAL"] = value; }
        }

        private string ssComplementoAdicional
        {
            get { return Session["__COMPLEMENTO_ADICIONAL"] == null ? null : (string)Session["__COMPLEMENTO_ADICIONAL"]; }
            set { Session["__COMPLEMENTO_ADICIONAL"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RemoveSessoes();
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(((LicenciamentoAmbiental)Page.Master).NovaEtapa("Formulário de Requerimento", this));
                }

                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();
                Session["OBJ_IMOVEL"] = null;
                Session["sSessionIdPessoa"] = null;
                ssIdImovelProjeto = null;
                ssIdRequerenteProjeto = null;
            }
            else
            {
                Master.AtualizarEtapas();
            }
            UcPesquisaImovelSIATU2.OnMostrarPopupAvisoCallback += UcPesquisaImovelSIATU2_OnMostrarPopupAvisoCallback;
        }

        void UcPesquisaImovelSIATU2_OnMostrarPopupAvisoCallback(string msg, DevExpress.Web.ASPxWebControl control)
        {
            Master.MostrarAvisoCallback(msg, control);
        }

        private void RemoveSessoes()
        {
            Session.Remove("ssIdsConsemas");
            Session.Remove("ssPotencial");
            Session.Remove("ssRespostas");
            Session.Remove("ssPortePotencial");
            Session.Remove("ssPorte");
            Session.Remove("ssDescAtividadeRealizada");
            Session.Remove("__ENDERECO_RURAL");
            Session.Remove("__INCRA_ENDERECO_RURAL");
            Session.Remove("__MATRICULA_ENDERECO_RURAL");
            Session.Remove("__COMPLEMENTO_ADICIONAL");
        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            if (UcPesquisaPessoaFAEMA1.sSessionIdPessoa.Equals(0))
            {
                Master.MostrarAviso("Selecione o requerente");
                return;
            }
            if (UcPesquisaImovelSIATU2.SessionImovel == null && rbUrbana.Checked)
            {
                Master.MostrarAviso("Selecione o imóvel.");
                return;
            }
            if (rbUrbana.Checked)
            {
                ssIdImovelProjeto = UcPesquisaImovelSIATU2.SessionImovel.Id;
                if (rbAdicionarComplemento.Checked)
                {
                    ssComplementoAdicional = memoComplAdicional.Text.Trim();
                }
            }
            else if (rbRural.Checked)
            {
                ssEnderecoRural = new EnderecoCDL();
                ssEnderecoRural.DescBairro = txtLocalidade.Text.Trim();
                ssEnderecoRural.Complemento = memoImovelRural_Complemento.Text.Trim();
                ssEnderecoRural.DescLogradouro = txtImovelRural_Logradouro.Text.Trim();
                ssEnderecoRural.DescMunicipio = "BLUMENAU";

                ssINCRAEnderecoRural = txtImovelRural_NumeroINCRA.Text.Trim();
                ssMatriculaEnderecoRural = txtNroMatricula.Text.Trim();
            }
            ssIdRequerenteProjeto = UcPesquisaPessoaFAEMA1.sSessionIdPessoa;
            Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/Consema.aspx");
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }
    }
}
