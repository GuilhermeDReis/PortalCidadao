using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using NHibernate;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;

namespace FEESC.Web.App.WebUserControls
{
    public partial class SolicitacaoIsencao : System.Web.UI.UserControl
    {

        public bool requerenteAceitouTermo
        {
            get
            {
                return chkAceite.Checked;
            }
        }

        public bool requerenteSolicitouIsencao
        {
            get
            {
                return chkSolicitarIsencao.Checked;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void solicitarIsencaoProcesso(GnProcessoCDL processo, ITransaction trans)
        {
            bool transacaoLocal;

            if (trans == null)
            {
                transacaoLocal = true;
                trans = Singleton<GnProcessoIsencaoBLL>.Instance.CurrentSession.BeginTransaction();
            }
            else
                transacaoLocal = false;

            try
            {
                GnProcessoIsencaoCDL isencao = new GnProcessoIsencaoCDL();

                isencao.GnProcesso = processo;
                isencao.Situacao = 0;

                Singleton<GnProcessoIsencaoBLL>.Instance.Insert(isencao);

                if (transacaoLocal)
                    trans.Commit();
            }
            catch (Exception ex)
            {
                if (trans.IsActive)
                    trans.Rollback();
                throw;
            }
        }

        protected void chkSolicitarIsencao_CheckedChanged(object sender, EventArgs e)
        {
            pnlTermo.Visible = chkSolicitarIsencao.Checked;
        }
    }
}