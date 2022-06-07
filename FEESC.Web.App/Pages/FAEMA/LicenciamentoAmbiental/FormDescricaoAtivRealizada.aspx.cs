using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.DynamicFactory.Mensagens;


namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental
{
    public partial class FormDescricaoAtivRealizada : System.Web.UI.Page
    {

        private bool RenovarLicenca;

        public bool RenovarLicenca1
        {
            get { return RenovarLicenca; }
            set { RenovarLicenca = value; }
        }

        private string ssDescAtividadeRealizada
        {
            get { return Session["ssDescAtividadeRealizada"] == null ? null : (string)Session["ssDescAtividadeRealizada"]; }
            set { Session["ssDescAtividadeRealizada"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Remove("ssDescAtividadeRealizada");
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("Descrição da atividade", this));
                }
                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();
            }
            else
            {
                Master.AtualizarEtapas();
            }
        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            if (memoDescAtiviadade.Text.Trim().Length == 0)
            {
                DevExpressMessage.ShowMessage("Descreva a atividade a ser realizada.");
            }
            else
            {
                if (memoDescAtiviadade.Text.Trim().Length <= 10)
                    DevExpressMessage.ShowMessage("Descreva a atividade a ser realizada contendo 10 caracteres ou mais.");
                else
                {
                    ssDescAtividadeRealizada = memoDescAtiviadade.Text.Trim();
                    Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/TipoLicenciamento.aspx");
                }
            }
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }
    }
}
