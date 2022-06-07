using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using DevExpress.Web;

namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental
{
    public partial class TipoSolicitacao : System.Web.UI.Page
    {
        /// <summary>
        /// Armazena o tipo de solicitação
        /// 1 = Nova
        /// 2 = Regularização
        /// 3 = Renovação
        /// </summary>
        private FmTipoSolicitacaoProcessoCDL ssTipoSolicitacaoLicenca
        {
            get { return Session["ssTipoSolicitacaoLicenca"] == null ? null : (FmTipoSolicitacaoProcessoCDL)Session["ssTipoSolicitacaoLicenca"]; }
            set { Session["ssTipoSolicitacaoLicenca"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["ssTipoSolicitacaoLicenca"] = null;
                Session["ssIdRequerentenLicenca"] = null;
                Session["ssConsultaLicenca"] = null;
                Session["ssEncaminhoconsultaAnexo"] = null;
                Session["ssIdRequerenteProjeto"] = null;
                Session["ssIdImovelProjeto"] = null;
            }
            UcTipoSolicitacaoProcesso.ssTipoSolicitacao = null;
        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            if (UcTipoSolicitacaoProcesso.ssTipoSolicitacao != null)
            {
                Session["TipoSolicit"] = 0;
                ssTipoSolicitacaoLicenca = UcTipoSolicitacaoProcesso.ssTipoSolicitacao;
                if (UcTipoSolicitacaoProcesso.ssTipoSolicitacao.Id.Equals(1)) //NOVO
                    Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/Consulta.aspx");
                else if (UcTipoSolicitacaoProcesso.ssTipoSolicitacao.Id.Equals(2))//REGULARIZAÇÃO
                    Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/Consulta.aspx");
                else if (UcTipoSolicitacaoProcesso.ssTipoSolicitacao.Id.Equals(3))//RENOVAÇÃO
                {
                    Session["TipoSolicit"] = 3;
                    Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/Licenca.aspx");
                }
            }
            else
                DevExpressMessage.ShowMessage("Nenhum tipo de solicitação selecionado.");
        }
    }
}