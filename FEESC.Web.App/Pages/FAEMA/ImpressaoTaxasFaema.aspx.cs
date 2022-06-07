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
using System.Linq;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Report.Siatu.Boleto;
using System.IO;
using FEESC.Componentes.Log.Token;
using DevExpress.Web;


namespace FEESC.Web.App.Pages.Faema.Taxas
{
    public partial class ImpressaoTaxas : System.Web.UI.Page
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
                ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoaLogada == null)
                {
                    Response.Redirect("~/Default.aspx");
                }
            }
        }

        public void CriaDocArrecadacao(LancamentoCDL lancamento)
        {
            DocArrecadacaoCDL docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
                lancamento,
                int.Parse(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id.ToString()),
                "TAXAS FAEMA", Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

            IList<DaParcelamentoCDL.Lancamento> ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
            DaParcelamentoCDL.Lancamento lanc = new DaParcelamentoCDL.Lancamento();
            lanc.IdLancamento = lancamento.Id;
            lanc.Exercicio = lancamento.Exercicio;
            lanc.PrincAtualizado = (decimal)(docArrecadacao.VlrPrincipal + docArrecadacao.CorrecaoPre);
            lanc.Juros = (decimal)docArrecadacao.JurosPre;
            lanc.Multa = (decimal)docArrecadacao.MultaPre;
            lanc.Desconto = (decimal)docArrecadacao.Desconto;
            lanc.Data = docArrecadacao.DataVencimento;
            lanc.Total = lanc.PrincAtualizado + lanc.Juros + lanc.Multa - lanc.Desconto;
            ListaLancamentos.Add(lanc);


            if (docArrecadacao != null)
            {
                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);

                string lg = paransBanco.Banco.Sigla.Trim() + ".JPG";
                string s = Server.MapPath("~\\Images\\" + lg);

                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                Session["ImagemBoleto"] = logo;
                Session["LancamentoBoleto"] = lancamento;
                Session["LancamentosGuia"] = ListaLancamentos;
                Session["TributoBoleto"] = lancamento.Tributo;
                Session["DocBoleto"] = docArrecadacao;
                Session["ParcelamentoBoleto"] = null;
                Session["ParcelaSelecionada"] = "1";
                Session["tipoDocumento"] = "guia_recolhimento_faema";
            }
        }

        protected void odsLancamentosFAEMA_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (pessoaLogada != null)
            {
                e.InputParameters["idPessoa"] = pessoaLogada.Id;
            }
        }

        protected void gdvLancamentos_CustomButtonCallback(object sender, DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID.Equals("emitirDoc"))
            {
                try
                {
                    CriaDocArrecadacao((LancamentoCDL)gdvLancamentos.GetRow(e.VisibleIndex));
                    gdvLancamentos.JSProperties.Add("cpImprimirBoleto", true);
                }
                catch (Exception ex)
                {
                    LogToken lt = Global.Log(ex);
                    Master.MostrarAvisoCallback("Ocorreu um erro ao emitir a taxa: <br />" + ex.Message + "<br /><br />Código do erro: " + lt.Token, sender as ASPxGridView);
                }
            }
        }

    }
}
