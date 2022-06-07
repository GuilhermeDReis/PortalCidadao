using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;

namespace FEESC.View.Faema.Selecao.LicenciamentoAmbiental
{
    public partial class UcTipoSolicitacaoProcesso : System.Web.UI.UserControl
    {
        public FmTipoSolicitacaoProcessoCDL ssTipoSolicitacao
        {
            get { return Session["ssTipoSolicitacao"] == null ? null : (FmTipoSolicitacaoProcessoCDL)Session["ssTipoSolicitacao"]; }
            set { Session["ssTipoSolicitacao"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            gvTipoSolicitacao.DataSource = Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.RetornaTipoAtivo();
            gvTipoSolicitacao.DataBind();
        }

        protected void gvTipoSolicitacao_SelectionChanged(object sender, EventArgs e)
        {
            List<object> l = gvTipoSolicitacao.GetSelectedFieldValues("Id");
            if (l != null)
            {
                int id = (int)l[0];
                ssTipoSolicitacao  = Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.SelectByKey(id);
            }
        }
    }
}