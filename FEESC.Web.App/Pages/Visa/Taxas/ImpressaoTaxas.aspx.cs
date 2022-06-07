using CodigoDeBarras;
using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Visa.GuiaRecolhimento;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Visa.Taxas
{
    public partial class ImpressaoTaxas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("http://www.blumenau.sc.gov.br/cidadao/");
        }

        protected void dsLancamentos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idPessoa"] = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
        }

        private void CriaDocArrecadacao(LancamentoCDL lancamento)
        {
            var docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
            lancamento, Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, "EMISSAO DE ALVARÁ SANITÁRIO",
            null, DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

            var ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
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

        private void GerarBoletoFAEMA()
        {
            var grf = new GuiaRecolhimentoVISA();
            DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            grf.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            grf.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            grf.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            grf.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            grf.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            grf.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
            grf.Titulo = (Session["TituloGuia"] as string);
            grf.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

            grf.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            grf.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.Flush();
        }

        protected void btnImprimirLancamento_Click(object sender, EventArgs e)
        {
            try
            {
                var id = Convert.ToInt32(((sender as ASPxButton).NamingContainer as GridViewDataItemTemplateContainer).KeyValue);
                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(id);

                CriaDocArrecadacao(lancamento);
                GerarBoletoFAEMA();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;
                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }

        protected void btnImprimirLancamento_Init(object sender, EventArgs e)
        {
            try
            {
                var id = Convert.ToInt32(((sender as ASPxButton).NamingContainer as GridViewDataItemTemplateContainer).KeyValue);
                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(id);

                (sender as ASPxButton).Visible = (lancamento.LancamentoSituacao.Id == 1 && lancamento.LancamentoSituacaoMotivo.Id == 1);
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;
                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }
    }
}
