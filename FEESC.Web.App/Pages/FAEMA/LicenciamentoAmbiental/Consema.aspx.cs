using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Faema;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Report.Utils;
using DevExpress.Web;
using FEESC.Model.CDL.Cartografia;

namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental
{
    public partial class Consema : System.Web.UI.Page
    {
        #region Propriedades(Sessions)
        public bool RenovarLicenca
        {
            get { return Session["RenovarLicenca"] == null ? false : (Boolean)Session["RenovarLicenca"]; }
            set { Session["RenovarLicenca"] = value; }
        }

        public bool LicencaSemConsema
        {
            get { return Session["ssLicencaSemConsema"] == null ? false : (bool)Session["ssLicencaSemConsema"]; }
            set { Session["ssLicencaSemConsema"] = value; }
        }

        private Dictionary<string, string> ssPortePotencial
        {
            get { return Session["ssPortePotencial"] == null ? null : (Dictionary<string, string>)Session["ssPortePotencial"]; }
            set { Session["ssPortePotencial"] = value; }
        }

        private Dictionary<string, string> ssRespostas
        {
            get { return Session["ssRespostas"] == null ? null : (Dictionary<string, string>)Session["ssRespostas"]; }
            set { Session["ssRespostas"] = value; }
        }

        private CaPorteCDL ssPorte
        {
            get { return Session["ssPorte"] == null ? null : (CaPorteCDL)Session["ssPorte"]; }
            set { Session["ssPorte"] = value; }
        }

        private FmPotPoluidorConsemaCDL ssPotencial
        {
            get { return Session["ssPotencial"] == null ? null : (FmPotPoluidorConsemaCDL)Session["ssPotencial"]; }
            set { Session["ssPotencial"] = value; }
        }

        private string ssIdsConsemas
        {
            get { return Session["ssIdsConsemas"] == null ? null : (string)Session["ssIdsConsemas"]; }
            set { Session["ssIdsConsemas"] = value; }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RemoveSessoes();
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("CONSEMA", this));
                }
                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();
            }
            else
            {
                Master.AtualizarEtapas();
            }

            if (!string.IsNullOrEmpty(SelecionaConsema2.GetIdsConsemas()))
            {
                montaformulario();
            }
        }

        private void RemoveSessoes()
        {
            Session.Remove("ssIdsConsemas");
            Session.Remove("ssPotencial");
            Session.Remove("ssRespostas");
            Session.Remove("ssPortePotencial");
            Session.Remove("ssPorte");
            Session.Remove("ssDescAtividadeRealizada");
            Session.Remove("ssLicencaSemConsema");
        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            if (ssPortePotencial != null)
            {
                Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/FormDescricaoAtivRealizada.aspx");
            }
            else
                Master.MostrarAviso("Responda as questões do consema.");
        }

        private void montaformulario()
        {
            if (SelecionaConsema2.GetIdsConsemas() != null)
            {
                IList<CaCampoCDL> campos;
                ssIdsConsemas = SelecionaConsema2.GetIdsConsemas();
                campos = Singleton<CaCampoBLL>.Instance.RetornaCamposFaemaLicenciamentoPorConsema(ssIdsConsemas);

                // NAO FAZ SENTIDO EXISTIR ESTE 'if' VAZIO -  CHAMADO-1858

                //if (campos != null)
                //{
                //    //foreach (CaCampoCDL campo in campos)
                //    //{
                //    //    if (campo.IdentificaCampo != null)
                //    //    {
                //    //        if (campo.IdentificaCampo.Id == (int)CartografiaUtils.IdentificaCampo.AreaUtilizada)
                //    //            campo.Detalhamento += "<br /> Informar o valor em m². O sistema irá converter o valor informado para hectare.";
                //    //    }
                //    //}
                //}

                IList<BaseCampo> baseCampos = Singleton<CaCampoBLL>.Instance.RetornaQuestionarioListaCampos(campos);
                UcFormFactory.eCampos = baseCampos;
                UcFormFactory.ConfigCarregaValoresEntrada = true;
                UcFormFactory.Processamento();

                if (UcFormFactory.eCampos.Count > 0)
                    btResponder.Visible = true;
                else
                    btResponder.Visible = false;

            }
        }

        protected void ASPxButton1_Click1(object sender, EventArgs e)
        {

        }

        protected void btResponder_Click(object sender, EventArgs e)
        {

        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }

        //RETIRADO POIS NAO FAZ SENTIDO MÉTODO VAZIO  CHAMADO - 1858
        //protected void cbpResposta_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        //{

        //}

        protected void cbpPorte_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            string msg;
            
            if (UcFormFactory.CamposValidos(out msg))
            {
                ssRespostas = UcFormFactory.sFormulario;
                ssPortePotencial = new Dictionary<string, string>();
                CaPorteCDL cp = Singleton<CaPorteBLL>.Instance.GetMaiorPorteConsemas(ssIdsConsemas, ssRespostas); // Cálculo para porte baseado nas tabelas e ids dos consemas
                if (cp == null)
                {
                    mostrarPopup = true;
                    btProximo.ClientEnabled = true;
                    // retornar pequeno quando existir este aviso
                    CaPorteCDL porte = Singleton<CaPorteBLL>.Instance.SelectByKey(26);

                    lblPorteConsemas.Text = "Porte: " + porte.Descricao;
                    ssPorte = porte;
                    ssPortePotencial.Add("ID_PORTE", porte.Sigla.Trim());
                    CaPorteCDL pPorteAtiv1 = new CaPorteCDL();
                    FmPotPoluidorConsemaCDL portePoluidor =
                        Singleton<FmPotPoluidorConsemaBLL>.Instance.retornaPotencialPoluidorConsulta(porte.Id, ssIdsConsemas, out pPorteAtiv1);

                    if (portePoluidor != null)
                    {
                        CaPorteCDL portePot = portePoluidor.Porte;
                        if (portePot.Id.Equals((int)CartografiaConstantes.EnumPorte.FaemaLocal) ||
                        portePot.Id.Equals((int)CartografiaConstantes.EnumPorte.FaemaMinimo))
                        {
                            portePot = Singleton<CaPorteBLL>.Instance.SelectByKey(26);
                        }

                        lblPotencialPoluidor.Text = "Potencial: " + portePot.Descricao;
                        ssPotencial = portePoluidor;
                        ssPortePotencial.Add("ID_PORTE_POTENCIAL", portePot.Sigla.Trim());
                    }
                    else
                    {
                        lblPotencialPoluidor.Text = "Potencial: " + porte.Descricao;
                        ssPortePotencial.Add("ID_PORTE_POTENCIAL", porte.Sigla.Trim());
                    }
                    return;
                }
                btProximo.ClientEnabled = true;
                lblPorteConsemas.Text = "Porte: " + cp.Descricao;
                ssPorte = cp;

                var portePequeno = Singleton<CaPorteBLL>.Instance.SelectByKey((int)CartografiaConstantes.EnumPorte.FaemaPequeno);

                if (cp.Id == (int)CartografiaConstantes.EnumPorte.FaemaLocal)
                    ssPortePotencial.Add("ID_PORTE", portePequeno.Sigla.Trim());
                else
                    ssPortePotencial.Add("ID_PORTE", cp.Sigla.Trim());

                CaPorteCDL pPorteAtiv = new CaPorteCDL();
                FmPotPoluidorConsemaCDL pp = Singleton<FmPotPoluidorConsemaBLL>.Instance.retornaPotencialPoluidorConsulta(cp.Id, ssIdsConsemas, out pPorteAtiv);
                /*CaPorteCDL portePotencial = pp.PorteAtividade;
                if (portePotencial.Id.Equals((int)CartografiaConstantes.EnumPorte.FaemaLocal) ||
                    portePotencial.Id.Equals((int)CartografiaConstantes.EnumPorte.FaemaMinimo))
                {
                    portePotencial = Singleton<CaPorteBLL>.Instance.SelectByKey(26);
                }*/

                if (cp.Id == (int)CartografiaConstantes.EnumPorte.FaemaLocal)
                {
                    cp = portePequeno;
                    pPorteAtiv = portePequeno;
                }

                lblPotencialPoluidor.Text = "Potencial: " + pPorteAtiv.Descricao;

                ssPotencial = pp;
                ssPortePotencial.Add("ID_PORTE_POTENCIAL", pPorteAtiv.Sigla.Trim());
            }
            else
            {
                Master.MostrarAvisoCallback(msg, (ASPxWebControl)sender);
                esconderRoundPorte = true;
            }
        }

        bool mostrarPopup = false;
        bool esconderRoundPorte = false;
        protected void cbpPorte_CustomJSProperties(object sender, DevExpress.Web.CustomJSPropertiesEventArgs e)
        {
            e.Properties["cpMostraMensagem"] = mostrarPopup;
            e.Properties["cpEscondeRound"] = esconderRoundPorte;
        }

        protected void btnSemConsema_Click(object sender, EventArgs e)
        {
            LicencaSemConsema = true;
            Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/FormDescricaoAtivRealizada.aspx");
        }
    }
}
