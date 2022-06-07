using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Faema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental
{
    public partial class Licenca : System.Web.UI.Page
    {
        public GnLicencaImovelCDL sessionLincenca
        {
            set { Session["SessionLincenca"] = value; }
            get { return (GnLicencaImovelCDL)Session["SessionLincenca"]; }
        }

        public string NumeroLicenca
        {
            get
            {
                return (string)Session["Numero_licenca_renovacao"];
            }
            set
            {
                Session["Numero_licenca_renovacao"] = value;
            }
        }

        public string ExercicioLicenca
        {
            get
            {
                return (string)Session["Exercicio_licenca_renovacao"];
            }
            set
            {
                Session["Exercicio_licenca_renovacao"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RemoveSessoes();
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("Licença", this));
                }
                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();
                SetHiddenField(true, false);
                sessionLincenca = null;
            }
            else
            {
                Master.AtualizarEtapas();
            }
            btProximo.ClientEnabled = true;
        }

        private void RemoveSessoes()
        {
            Session.Remove("ssIdsConsemas");
            Session.Remove("ssPotencial");
            Session.Remove("ssRespostas");
            Session.Remove("ssPortePotencial");
            Session.Remove("ssPorte");
            Session.Remove("ssDescAtividadeRealizada");
            Session.Remove("SessionLincenca");
            Session.Remove("Exercicio_licenca_renovacao");
            Session.Remove("Numero_licenca_renovacao");
        }

        protected void cbpLicencaRenovacao_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            pnlAlteracaoAtividade.ClientVisible = bool.Parse(hfVisiblePanels["pnlAlteracao"].ToString());
            pnlNumeroLicenca.ClientVisible = bool.Parse(hfVisiblePanels["pnlNumeroLicenca"].ToString());
            if (!string.IsNullOrEmpty(e.Parameter))
            {
                if (e.Parameter.Equals("voltar"))
                {
                    if (pnlNumeroLicenca.ClientVisible)
                    {
                        SetHiddenField(true, false);
                    }
                    else
                    {
                        ASPxWebControl.RedirectOnCallback(Master.PathEtapaAnterior(this));
                    }
                }
            }
            else
            {
                ConfigurarPanels();
            }
        }

        void SetHiddenField(bool pnlAlteracao, bool pnlLicenca)
        {
            hfVisiblePanels.Set("pnlAlteracao", pnlAlteracao);
            hfVisiblePanels.Set("pnlNumeroLicenca", pnlLicenca);
        }

        void ConfigurarPanels()
        {
            if (pnlAlteracaoAtividade.ClientVisible)
            {
                if (rblAlteracao.Value == null)
                {
                    Master.MostrarAvisoCallback("Responda a questão corretamente!", cbpLicencaRenovacao);
                }
                else if ((bool)rblAlteracao.Value)
                {
                    ASPxWebControl.RedirectOnCallback("~/Pages/FAEMA/LicenciamentoAmbiental/Consulta.aspx");
                }
                else
                {
                    SetHiddenField(false, true);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(txtNumeroLicenca.Text.Trim()) && !string.IsNullOrEmpty(txtExercicioLicenca.Text.Trim()))
                {
                    sessionLincenca = null;
                    if (dtValidade.Date.Subtract(DateTime.Now).Days >= 120)
                    {
                        NumeroLicenca = txtNumeroLicenca.Text.Trim();
                        ExercicioLicenca = txtExercicioLicenca.Text.Trim();
                        ASPxWebControl.RedirectOnCallback("~/Pages/FAEMA/LicenciamentoAmbiental/FormularioRequerimento.aspx");
                    }
                    else
                    {
                        Master.MostrarAvisoCallback("O prazo de validade para a renovação da licença <br />expirou e não será possível continuar com a renovação,<br /> sendo assim, deverá ser aberto um processo de regularização.<br /><br />Conforme a lei abaixo:<br /><br /><b>DECRETO Nº 10.330, DE 25 DE ABRIL DE 2014<br />Art 8: A renovação de licença ambiental ou autorização ambiental deverá ser requerida com antecedência mínima de 120 (cento e vinte) dias da expiração de seu prazo de validade fixado na respectiva licença ou autorização, ficando este, automaticamente prorrogado até a manifestação definitiva da FAEMA.</b>", cbpLicencaRenovacao);
                        btProximo.ClientEnabled = false;
                    }
                }
                else
                {
                    Master.MostrarAvisoCallback("Informe o número e exercício da licença!", cbpLicencaRenovacao);
                    //ASPxWebControl.RedirectOnCallback("~/Pages/FAEMA/LicenciamentoAmbiental/TipoLicenciamento.aspx")
                }
            }
        }

        protected void cbpPesquisarLicenca_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (!string.IsNullOrEmpty(txtNumeroLicenca.Text.Trim()) && !string.IsNullOrEmpty(txtExercicioLicenca.Text.Trim()))
            {
                sessionLincenca = Singleton<GnLicencaImovelBLL>.Instance.SelectByExercicioNumero(int.Parse(txtExercicioLicenca.Text), int.Parse(txtNumeroLicenca.Text));
                if (sessionLincenca != null)
                {
                    labelLicenca.Text = sessionLincenca.Numero.ToString() + "/" + sessionLincenca.Exercicio.ToString() + " - " + sessionLincenca.SwFiscTipoProcesso.DescricaoAssunto;
                }
                else
                {
                    Master.MostrarAvisoCallback("Licença não encontrada.", cbpPesquisarLicenca);
                }
            }
            else
            {
                Master.MostrarAvisoCallback("Informe o número e o exercício da licença.", cbpPesquisarLicenca);
            }
        }
    }
}