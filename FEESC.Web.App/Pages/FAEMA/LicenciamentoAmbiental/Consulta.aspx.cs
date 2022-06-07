using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.CDL.Cartografia.Consultas;
using DevExpress.Web;

namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental
{
    public partial class Consulta : System.Web.UI.Page
    {
        #region Propriedades (Sessions)

        private int ssIdRequerentenLicenca
        {
            get { return Session["ssIdRequerentenLicenca"] == null ? 0 : (int)Session["ssIdRequerentenLicenca"]; }
            set { Session["ssIdRequerentenLicenca"] = value; }
        }

        private CaConsultaCDL ssConsultaLicenca
        {
            get { return Session["ssConsultaLicenca"] == null ? null : (CaConsultaCDL)Session["ssConsultaLicenca"]; }
            set { Session["ssConsultaLicenca"] = value; }
        }

        private bool ssEncaminhoconsultaAnexo
        {
            get { return Session["ssEncaminhoconsultaAnexo"] == null ? false : (bool)Session["ssEncaminhoconsultaAnexo"]; }
            set { Session["ssEncaminhoconsultaAnexo"] = value; }
        }

        private string ssEmailRequerente
        {
            get { return Session["__EMAIL_REQUERENTE"] == null ? null : (string)Session["__EMAIL_REQUERENTE"]; }
            set { Session["__EMAIL_REQUERENTE"] = value; }
        }

        private string ssEmailSolicitante
        {
            get { return Session["__EMAIL_SOLICITANTE"] == null ? null : (string)Session["__EMAIL_SOLICITANTE"]; }
            set { Session["__EMAIL_SOLICITANTE"] = value; }
        }

        private bool ssConsultaSemAtividade
        {
            get { return Session["ssConsultaSemAtividade"] == null ? false : (bool)Session["ssConsultaSemAtividade"]; }
            set { Session["ssConsultaSemAtividade"] = value; }
        }

        private bool ssPossuiLicenca
        {
            get { return Session["PossuiLicenca"] == null ? false : (bool)Session["PossuiLicenca"]; }
            set { Session["PossuiLicenca"] = value; }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            //retirada do ar abertura de processo faema
           // Response.Redirect("~/Pages/FAEMA/Aviso.aspx");

            if (!IsPostBack)
            {
                RemoveSessoes();
                Master.ResetarEtapas();
                Master.InserirEtapa(Master.NovaEtapa("Consulta", this));
                Master.AtualizarEtapas();
                UcConsulta.SessionConsulta = null;
                ssIdRequerentenLicenca = 0;
                ssConsultaLicenca = null;
            }
            else
            {
                Master.AtualizarEtapas();
            }

            //Na primeira etapa o botão cancelar processo não precisa existir
            Master.DisableButtonCancelarProcesso = true;

            //Evento para o user control 'numero consulta' poder disparar mensagem
            UcConsulta.OnMostrarPopupAvisoCallback += UcConsulta_OnDispararPopup;
            UcConsulta.idPessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
        }

        private void RemoveSessoes()
        {
            Session.Remove("ssIdsConsemas");
            Session.Remove("ssPotencial");
            Session.Remove("ssRespostas");
            Session.Remove("ssPortePotencial");
            Session.Remove("ssPorte");
            Session.Remove("ssDescAtividadeRealizada");
            Session.Remove("PossuiLicenca");
            Session.Remove("RenovarLicenca");
            Session.Remove("ssTipoSolicitacaoLicenca");
            Session.Remove("ssConsultaSemAtividade");
            Session.Remove("ssConsultaLicenca");
            Session.Remove("Exercicio_licenca_renovacao");
            Session.Remove("Numero_licenca_renovacao");
            Session.Remove("SessionLincenca");
        }

        void UcConsulta_OnDispararPopup(string msg, ASPxWebControl control)
        {
            Master.MostrarAvisoCallback(msg, control);
        }

        protected void btnProximoConsulta_Click(object sender, EventArgs e)
        {
            ssEmailRequerente = txtEmailRequerente.Text.Trim();
            ssEmailSolicitante = txtEmailSolicitante.Text.Trim();
            if (ssEmailRequerente == ssEmailSolicitante)
            {
                Master.MostrarAviso("O email do requerente e do solicitante devem ser diferentes!");
                return;
            }
            if (!ValidaRetornoconsulta())
            {
               
                ssConsultaSemAtividade = true;
                Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/FormularioRequerimento.aspx");
            }
            else if (UcConsulta.ConsultaEmAnexo)
            {
              
                ssConsultaSemAtividade = false;
                ssEncaminhoconsultaAnexo = true;
                if (string.IsNullOrEmpty(ssEmailSolicitante))
                {
                    Master.MostrarAviso("Favor informar tanto o e-mail do requerente quanto o do solicitante.");
                    return;

                }

                
                Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/FormularioRequerimento.aspx");
            }
            else
            {
                Master.MostrarAviso("Verifique a consula digitada ou selecione a opção que irá encaminhar a consulta com anexo ao processo.");
            }

        }

        private bool ValidaRetornoconsulta()
        {
          

            if (UcConsulta.SessionConsulta != null )
            {
                ssConsultaLicenca = UcConsulta.SessionConsulta;
                rpRequerente.ClientVisible = true;
                rpConsulta.Enabled = false;
                return true;
            }
            else
            {
                if (UcConsulta.ConsultaEmAnexo)
                {
                    ssEncaminhoconsultaAnexo = true;
                    rpRequerente.ClientVisible = true;
                    rpConsulta.Enabled = false;
                    return true;
                }
                else
                {
                    rpRequerente.ClientVisible = false;
                    rpConsulta.Enabled = true;
                    return false;
                }
            }
        }

        protected void CallbackPage_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ssEmailRequerente = txtEmailRequerente.Text.Trim();
            ssEmailSolicitante = txtEmailSolicitante.Text.Trim();
            ssConsultaLicenca = UcConsulta.SessionConsulta;
            if (UcConsulta.SessionConsulta.AtividadesFaema == null || UcConsulta.SessionConsulta.AtividadesFaema.Count == 0)
            {
                if (e.Parameter.Equals("sim"))
                {
                    //requerente mesmo da consulta 
                    ssIdRequerentenLicenca = ssConsultaLicenca.Sefaz.IdRequerente;
                }
                else if (UcPesquisaPessoaFAEMA.sSessionIdPessoa > 0)
                {
                    //requerente projeto diferente da consulta
                    ssIdRequerentenLicenca = UcPesquisaPessoaFAEMA.sSessionIdPessoa;
                }
                else
                {
                    Master.MostrarAviso("Informe o CPF/CNPJ do requerente do projeto.");
                    return;
                }
                ssConsultaSemAtividade = true;
                ASPxWebControl.RedirectOnCallback("~/Pages/FAEMA/LicenciamentoAmbiental/FormDescricaoAtivRealizada.aspx");
            }
            else if (UcConsulta.SessionConsulta.AtividadesFaema.Count(x => x.Porte.Id == (int)TipoPorteFAEMA.NaoLicenciavel) == UcConsulta.SessionConsulta.AtividadesFaema.Count)
            {
                if (e.Parameter.Equals("sim"))
                {
                    //requerente mesmo da consulta 
                    ssIdRequerentenLicenca = ssConsultaLicenca.Sefaz.IdRequerente;
                }
                else if (UcPesquisaPessoaFAEMA.sSessionIdPessoa > 0)
                {
                    //requerente projeto diferente da consulta
                    ssIdRequerentenLicenca = UcPesquisaPessoaFAEMA.sSessionIdPessoa;
                }
                else
                {
                    Master.MostrarAviso("Informe o CPF/CNPJ do requerente do projeto.");
                    return;
                }
                ssConsultaSemAtividade = true;
                ASPxWebControl.RedirectOnCallback("~/Pages/FAEMA/LicenciamentoAmbiental/FormDescricaoAtivRealizada.aspx");
            }
            else if (UcConsulta.SessionConsulta.AtividadesFaema.Count(x => x.Consema == null) == UcConsulta.SessionConsulta.AtividadesFaema.Count)
            {
                if (e.Parameter.Equals("sim"))
                {
                    //requerente mesmo da consulta 
                    ssIdRequerentenLicenca = ssConsultaLicenca.Sefaz.IdRequerente;
                }
                else if (UcPesquisaPessoaFAEMA.sSessionIdPessoa > 0)
                {
                    //requerente projeto diferente da consulta
                    ssIdRequerentenLicenca = UcPesquisaPessoaFAEMA.sSessionIdPessoa;
                }
                else
                {
                    Master.MostrarAviso("Informe o CPF/CNPJ do requerente do projeto.");
                    return;
                }
                ssConsultaSemAtividade = true;
                ASPxWebControl.RedirectOnCallback("~/Pages/FAEMA/LicenciamentoAmbiental/FormDescricaoAtivRealizada.aspx");
            }
            else
            {
                UcConsulta.SessionConsulta = ssConsultaLicenca;
                if (e.Parameter.Equals("sim"))
                {
                    //requerente mesmo da consulta 
                    ssIdRequerentenLicenca = ssConsultaLicenca.Sefaz.IdRequerente;
                }
                else if (e.Parameter.Equals("nao"))
                {
                    if (UcPesquisaPessoaFAEMA.sSessionIdPessoa > 0)
                    {
                        //requerente projeto diferente da consulta
                        ssIdRequerentenLicenca = UcPesquisaPessoaFAEMA.sSessionIdPessoa;
                    }
                    else
                    {
                        Master.MostrarAviso("Informe o CPF/CNPJ do requerente do projeto.");
                        return;
                    }
                }
                UcConsulta.SessionConsulta = null;
                ASPxWebControl.RedirectOnCallback("~/Pages/FAEMA/LicenciamentoAmbiental/TipoLicenciamento.aspx");
            }
        }

        protected void btnContinuarRenovacao_Click(object sender, EventArgs e)
        {
            ssEmailRequerente = txtEmailRequerente.Text.Trim();
            ssEmailSolicitante = txtEmailSolicitante.Text.Trim();
            if (chkPossuiLicencaAmbiental.Checked)
            {
                ssPossuiLicenca = chkPossuiLicencaAmbiental.Checked;
                Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/Licenca.aspx");
            }
            else
            {
                Master.MostrarAviso("Marque a opção \"Já possuo licença e desejo renová-la\", em seguida, clique em Próximo.");
            }
        }

        protected void txtEmailSolicitante_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
