using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Framework;
using System.Drawing;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.ERP;
using FEESC.Model.BLL;
using Microsoft.Reporting.WebForms;
using CodigoDeBarras;
using System.Text;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;


namespace FEESC.Web.App.Pages.Procon
{
    public partial class ImpressaoTaxasProcon : System.Web.UI.Page
    {

        public string HTMLBoletoSession
        {
            get { return (string)Session["boleto"]; }
            set { Session["boleto"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() != null)
                {
                    //hfIdPessoa.Value = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id.ToString();                        
                    IList<LancamentoCDL> lancamentos = Singleton<LancamentoBLL>.Instance.RetornaLancamentosProcon(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                    GridViewLancamento.DataSource = lancamentos;
                    GridViewLancamento.DataBind();
                }
                else Response.Redirect("~/Default.aspx");
            }          
        }

        protected void GridViewLancamento_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {

        }

        protected void btnEmiteDocArrecadaaco_Click(object sender, EventArgs e)
        {
            if (GridViewLancamento.SelectedRow != null)
            {
                try
                {
                    LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(int.Parse(GridViewLancamento.SelectedValue.ToString()));
                    CriaDocArrecadacao(lancamento);
                }
                catch (Exception ex)
                {
                  //  messa.ShowMessageException(ex);
                }
            }
            else
                CooliteMsg.ShowMessageAviso("Selecione um lançamento.");
        }

        public void CriaDocArrecadacao(LancamentoCDL lancamento)
        {

            DocArrecadacaoCDL docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
                lancamento,
                int.Parse(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id.ToString()),
                "TAXA PROCON", Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

            if (docArrecadacao != null)
            {
                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
                BoletoCDL boleto = Singleton<BoletoBLL>.Instance.AddBoleto(lancamento, docArrecadacao, paransBanco);
                StringBuilder boletoHTML = new StringBuilder();
                HTMLBoleto geraBoleto = new HTMLBoleto();
                geraBoleto.ImagesFolder = "../../../Images/CodigoDeBarras";
                geraBoleto.MontaInicioArquivo(boletoHTML);
                geraBoleto.AddBoleto(boleto, boletoHTML);
                HTMLBoletoSession = boletoHTML.ToString();

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../Pages/Visa/Publico/ImpressaoBoleto.aspx');", true);
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 0;
        }

    }
}
