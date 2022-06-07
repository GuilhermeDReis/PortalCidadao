using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using DevExpress.Web;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Cartografia;

namespace FEESC.Web.App.UserControl.Faema.Selecao.LicenciamentoAmbiental
{
    public partial class ucNumeroConsulta : System.Web.UI.UserControl
    {
        public CaConsultaCDL SessionConsulta
        {
            set { Session["SessionConsulta"] = value; }
            get { return (CaConsultaCDL)Session["SessionConsulta"]; }
        }

        public int idPessoaLogada;

        public bool ConsultaEmAnexo
        {
            set { Session["ConsultaEmAnexo"] = value; }
            get { return (bool)Session["ConsultaEmAnexo"]; }
        }

        public delegate void MostrarAvisoPopupCallbackHandler(string msg, ASPxWebControl control);
        public event MostrarAvisoPopupCallbackHandler OnMostrarPopupAvisoCallback = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            ConsultaEmAnexo = cbEmAnexo.Checked;
            //PossuiLicenca = chkRenovarLicenca.Checked;
            if (!IsPostBack)
            {
                HtmlGenericControl divValidade = (HtmlGenericControl)cbpNumeroConsulta.FindControl("Validade");
                divValidade.Style.Add("display", "none");
                btLimpar.ClientVisible = false;
            }
        }

        protected void cbpNumeroConsulta_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            bool mostrarDivValidade = false;
            if (!string.IsNullOrEmpty(e.Parameter))
            {
                if (e.Parameter.Trim().Equals("pesquisar"))
                {
                    try
                    {
                        if (txtNumeroConsulta.Text != String.Empty)
                        {
                            Session.Remove("ssConsultaSemAtividade");
                            SessionConsulta = Singleton<CaConsultaBLL>.Instance.GetConsultaByNumero(txtNumeroConsulta.Text.Trim().ToUpper());
                            if (SessionConsulta != null)
                            {
                                //if (idPessoaLogada == SessionConsulta.Sefaz.IdRequerente ||
                                //    idPessoaLogada == SessionConsulta.Sefaz.IdSolicitante)
                                //{

                                labelValidade.Visible = true;
                                PessoaCDL pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(SessionConsulta.Sefaz.IdRequerente);
                                labelValidade.Text = string.Concat("Requerente da Consulta: ", pessoa.Nome, " - Validade: ", SessionConsulta.DataValidade.ToString("dd/MM/yyyy"));
                                btLimpar.ClientVisible = true;
                                cbEmAnexo.Checked = false;
                                cbEmAnexo.ClientEnabled = false;
                                labelValidadeAtividadeFAEMA.Visible = true;
                                mostrarDivValidade = true;

                                IList<CaConsultaAtivFaemaCDL> listaConsultaAtividadeFaema = SessionConsulta.AtividadesFaema;

                                if (SessionConsulta.Situacao.Id != (int)CartografiaConstantes.SituacaoConsulta.Adequada)
                                {
                                    if (SessionConsulta.Finalizada)
                                    {
                                        labelValidadeAtividadeFAEMA.Text = "A consulta está finalizada, porém não está Adequada.";
                                    }
                                    else
                                    {
                                        labelValidadeAtividadeFAEMA.Text = "A consulta não está finalizada e não está Adequada. ";
                                    }
                                    labelValidadeAtividadeFAEMA.Text += "Situação atual da consulta: " + SessionConsulta.Situacao.Descricao + ". Para continuar com a abertura do processo é necessário a consulta estar Finalizada e Adequada!";

                                    OnMostrarPopupAvisoCallback("Não será possível continuar com a abertura do processo. <br />" + labelValidadeAtividadeFAEMA.Text, (ASPxWebControl)sender);
                                }
                                //data da consulta é menor que a data atual (vencida)
                                else if (SessionConsulta.DataValidade.CompareTo(DateTime.Now) < 0)
                                {
                                    labelValidadeAtividadeFAEMA.Text = "Esta consulta está vencida e não será possível continuar com a abertura do processo!";
                                    OnMostrarPopupAvisoCallback("ATENÇÃO: Esta consulta está vencida e não será possível continuar com a abertura do processo!", (ASPxWebControl)sender);
                                }
                                else if (DateTime.Parse("31/12/2015").CompareTo(SessionConsulta.DataConsulta.Date) > 0)
                                {
                                    labelValidadeAtividadeFAEMA.Text = "Esta consulta foi aberta antes de 31/12/2015. Portanto, não será possível seguir com a abertura do processo. Data da consulta: " + 
                                        SessionConsulta.DataConsulta.ToShortDateString();

                                    OnMostrarPopupAvisoCallback("Não será possível continuar com a abertura do processo. <br />" + labelValidadeAtividadeFAEMA.Text, (ASPxWebControl)sender);
                                }
                                else if (listaConsultaAtividadeFaema == null || listaConsultaAtividadeFaema.Count == 0)
                                {
                                    labelValidadeAtividadeFAEMA.Text = "A Consulta de Viabilidade não possui atividades FAEMA, caso queira emitir uma DILA clique no botão Próximo.";
                                }
                                else if (listaConsultaAtividadeFaema.Count(x => x.Porte.Id == (int)TipoPorteFAEMA.NaoLicenciavel) == listaConsultaAtividadeFaema.Count)
                                {
                                    labelValidadeAtividadeFAEMA.Text = "A Consulta de Viabilidade possui atividades FAEMA, porém não são licenciáveis, caso queira emitir uma DILA clique no botão Próximo.";
                                }
                                else if (listaConsultaAtividadeFaema.Count(x => x.Consema == null) == listaConsultaAtividadeFaema.Count)
                                {
                                    labelValidadeAtividadeFAEMA.Text = "A Consulta de Viabilidade não possui atividades FAEMA, caso queira emitir uma DILA clique no botão Próximo.";
                                }

                                //}
                                //else
                                //{
                                //    btLimpar.Visible = true;
                                //    cbEmAnexo.Checked = false;
                                //    cbEmAnexo.Enabled = false;
                                //    /* RETIRADO VALIDAÇAO MOMENTANEAMENTE EM 10/10/14
                                //    DevExpressMessage.ShowMessage("Essa consulta somente pode ser acessada pelo requerente ou solicitante.");
                                //    */
                                //}
                            }
                            else
                            {
                                labelValidade.Visible = true;
                                labelValidade.Text = "Não foi localizada Consulta com esse número";
                                btLimpar.ClientVisible = false;
                                cbEmAnexo.ClientEnabled = true;
                                mostrarDivValidade = true;
                            }
                            lnkAbrirConsultaViabilidade.ClientVisible = false;
                        }
                        else
                        {
                            if (OnMostrarPopupAvisoCallback != null)
                            {
                                OnMostrarPopupAvisoCallback("Digite o número da consulta.", (ASPxWebControl)sender);
                                btLimpar.ClientVisible = false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if (OnMostrarPopupAvisoCallback != null)
                        {
                            OnMostrarPopupAvisoCallback(string.Concat("Erro ao procurar consulta. Digite a mesma corretamente. Erro:", ex.Message), (ASPxWebControl)sender);
                        }
                    }
                }
                else if (e.Parameter.Equals("limpar"))
                {
                    Session.Remove("ssConsultaSemAtividade");
                    Session.Remove("SessionConsulta");
                    labelValidade.Text = String.Empty;
                    labelValidade.ClientVisible = false;
                    btLimpar.ClientVisible = false;
                    lnkAbrirConsultaViabilidade.ClientVisible = true;
                    cbEmAnexo.ClientEnabled = true;
                }
            }
            HtmlGenericControl divValidade = (HtmlGenericControl)cbpNumeroConsulta.FindControl("Validade");
            divValidade.Style.Clear();
            if (mostrarDivValidade)
            {
                divValidade.Style.Add("display", "block");
            }
            else
            {
                divValidade.Style.Add("display", "none");
            }
        }

        protected void cbpNumeroConsulta_CustomJSProperties(object sender, CustomJSPropertiesEventArgs e)
        {
            e.Properties["cpAchouConsulta"] = SessionConsulta != null;
            e.Properties["cpConsultaVencida"] = false;
            e.Properties["cpConsultaInadequada"] = false;
            if (SessionConsulta != null)
            {
                e.Properties["cpConsultaVencida"] = SessionConsulta.DataValidade.CompareTo(DateTime.Now) < 0;
                e.Properties["cpConsultaInadequada"] =
                    SessionConsulta.Situacao.Id != (int)CartografiaConstantes.SituacaoConsulta.Adequada;
                e.Properties["cpConsultaAntiga"] = DateTime.Parse("31/12/2015").CompareTo(SessionConsulta.DataConsulta.Date) > 0;
            }
        }

    }
}