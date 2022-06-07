using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.CDL.Fluxo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.FAEMA.RecursosNaturais
{
    public partial class SelecaoTipoProcesso : System.Web.UI.Page
    {
         private const string SOLICITAR_DOCUMENTO_LP = "ObterLicenciamentoAmbiental_SOLICITAR_DOCUMENTO_LP";
        private const string SOLICITAR_DOCUMENTO_LI = "ObterLicenciamentoAmbiental_SOLICITAR_DOCUMENTO_LI";
        private const string MARCAR_LP = "ObterLicenciamentoAmbiental_MARCAR_LP";
        private const string MARCAR_LI = "ObterLicenciamentoAmbiental_MARCAR_LI";
        protected void Page_Load(object sender, EventArgs e)
        {
            //retirada do ar abertura de processo faema
            //Response.Redirect("~/Pages/FAEMA/Aviso.aspx");

            if (!IsPostBack)
            {
                Master.CancelarAbertura();
                Master.ResetarEtapas();
                Master.InserirEtapa(Master.NovaEtapa("Seleção do processo", this));
                Master.AtualizarEtapas();
            }
            else
            {
                Master.AtualizarEtapas();
            }
        }

        protected void btnProximo_Click(object sender, EventArgs e)
        {
            
            rblstTipoProcesso.DataBind();
            if (rblstTipoProcesso.SelectedItem == null)
            {
                Master.MostrarAviso("Selecione o processo que deseja abrir!");
                return;
            }
            try
            {
                
                Master.AberturaProcesso.TipoProcesso =
                    Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(rblstTipoProcesso.SelectedItem.Value);
                Session[SOLICITAR_DOCUMENTO_LI] = false;
                Session[SOLICITAR_DOCUMENTO_LP] = false;
                Session[MARCAR_LI] = false;
                Session[MARCAR_LP] = false;

                Response.Redirect("SelecaoImovelRequerente.aspx");
            }
            catch (ThreadAbortException)
            {
                //Este catch foi criado pq o Response.Redirect lança a excessão ao parar de executar 
            }
            catch (Exception ex)
            {
                LogToken lt = Global.Log(ex);
                Master.MostrarAviso("Ocorreu um erro ao tentar prosseguir com a abertura do processo. <br />Código do erro: " + lt.Token);
            }
        }

        protected void rblstTipoProcesso_DataBound(object sender, EventArgs e)
        {
            if (Master.AberturaProcesso.TipoProcesso != null)
            {
                rblstTipoProcesso.SelectedItem = rblstTipoProcesso.Items.FindByValue(Master.AberturaProcesso.TipoProcesso.Id);
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("GenerateDocumentos.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("DocReservaLegal.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("ArvoresRisco.aspx");
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("ArvoresIsoladas.aspx");
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            Response.Redirect("RecAreaDegradada.aspx");
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            Response.Redirect("supressaovegatacao.aspx");
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            Response.Redirect("Exploracaodopalmito.aspx");
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            Response.Redirect("FinalidadeAvAreaVerde.aspx");
        }

        protected void Button8_Click1(object sender, EventArgs e)
        {
            Response.Redirect("CorteVegetacao.aspx");
        }

        protected void Button9_Click(object sender, EventArgs e)
        {
            Response.Redirect("AtualizacaoRecursosHidricos.aspx");
        }

        protected void Button10_Click(object sender, EventArgs e)
        {
            Response.Redirect("RegularizacaoAPP.aspx");
        }

        protected void Button11_Click(object sender, EventArgs e)
        {
            Response.Redirect("ReposicaoFlorestal.aspx");
        }

        protected void Button12_Click(object sender, EventArgs e)
        {
            Response.Redirect("DocTerraPlanagem.aspx");
        }

        protected void Button13_Click(object sender, EventArgs e)
        {
            Response.Redirect("DocCertidoes.aspx");
        }
    }
}