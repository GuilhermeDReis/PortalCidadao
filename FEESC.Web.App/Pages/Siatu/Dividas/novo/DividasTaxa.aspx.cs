using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using CodigoDeBarras;
using System.IO;
using DevExpress.Web;
using FEESC.Report.Siatu.Alvara;
using FEESC.Model.BLL;

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasTaxa : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                dataVencimento.Date = DateTime.Today;
            }

            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
                Response.Redirect("~/Default.aspx");

            //recuperar a lista de dívidas referente a iptu
            IList<ViDividasTributariasCDL> listaDividas =
                Singleton<ViDividasTributariasBLL>.Instance.GetDividasTributariasPorPessoaTributo(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, 21);//(197334, ID_TRIBUTO_IPTU);

            //recupera os ids dos lançamentos
            IList<int> listaIdsLancamentos = listaDividas.Select(x => x.Id).Distinct().ToList<int>();

            IList<ViLancamentoCarneCDL> listaIPTU = new List<ViLancamentoCarneCDL>();
            foreach (var item in listaIdsLancamentos)
            {
                ViLancamentoCarneCDL lanc = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(item);
                if (lanc != null)
                    listaIPTU.Add(lanc);
            }

            gridLancamentos.DataSource = listaIPTU;
            gridLancamentos.DataBind();

            //limita a data de vencimento
            dataVencimento.MinDate = DateTime.Today;
            dataVencimento.MaxDate = DateTime.Today.AddDays(30);
        }

        private bool EmitirSim()
        {
            return GerarGuia();
        }

        private bool GerarGuia()
        {
            var idsLancamentoIPTUSelecionado = gridLancamentos.GetSelectedFieldValues("Id");
            int idLancamentoIPTUSelecionado = Convert.ToInt32(idsLancamentoIPTUSelecionado[0]);
            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamentoIPTUSelecionado);
            int idDocArrecadacaoGerado = 0;
            var transaction = Singleton<DaParcelamentoBLL>.Instance.CurrentSession.BeginTransaction();
            var ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
            try
            {
                DateTime dVencimento = dataVencimento.Date;
                int idGuia = Singleton<DocArrecadacaoBLL>.Instance.InseriGuia(dVencimento.Date.Date,
                               DateTime.Now.Date,
                               "EMISSÃO DE " + lancamento.Tributo.Sigla,
                               0,
                               transaction);

                var lancamentosCampos = gridLancamentos.GetSelectedFieldValues("Id", "Exercicio", "TotalAberto");
                foreach (object[] linhaLancamento in lancamentosCampos)
                {
                    var lanc = new DaParcelamentoCDL.Lancamento();
                    lanc.IdLancamento = Convert.ToInt32(linhaLancamento[0]);
                    lanc.Exercicio = Convert.ToInt32(linhaLancamento[1]);
                    lanc.PrincAtualizado = Convert.ToDecimal(linhaLancamento[2]);
                    lanc.Juros = 0;
                    lanc.Multa = 0;
                    lanc.Desconto = 0;
                    lanc.Data = DateTime.Now.Date;
                    lanc.Total = lanc.PrincAtualizado + lanc.Juros + lanc.Multa - lanc.Desconto;

                    ListaLancamentos.Add(lanc);

                    Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaLancamento(idGuia, 0.0, Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(linhaLancamento[2]), DateTime.Now.Year),
                                                                               0.0, 0.0, 0.0, 0.0, Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(lanc.Total), DateTime.Now.Year),
                                                                               0.0, Convert.ToInt32(linhaLancamento[0]), transaction);
                }

                Singleton<DocArrecadacaoBLL>.Instance.AtualizaPercentualGuia(idGuia, transaction);

                transaction.Commit();

                transaction = Singleton<DaParcelamentoBLL>.Instance.CurrentSession.BeginTransaction();

                idDocArrecadacaoGerado = Convert.ToInt32(
                        Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(
                                               "",
                                               dVencimento,
                                               idGuia,
                                               lancamento.Tributo.Id,
                                               Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                                               null,
                                               1,//modalidade
                                               "N",
                                               true,
                                               Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(),
                                               DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO,
                                               0,
                                               transaction));
                transaction.Commit();

            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                transaction.Rollback();
                return false;
                Master.MostrarAvisoCallback("Ocorreu um erro ao gerar o boleto!<br />Código do erro: " + token.Token, callbackEmitir);
            }

            DocArrecadacaoCDL docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado);

                if (docArrecadacao != null)
            {
                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
                string lg = paransBanco.Banco.Sigla + ".JPG";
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
                Session["tipoDocumento"] = "guia_recolhimentoDA";
                Session["TituloGuia"] = "GUIA RECOLHIMENTO";


                ASPxWebControl.RedirectOnCallback("../../../../Pages/Siatu/Dividas/DividasBoleto.aspx");

            }
            return true;
        }

        protected void callbackEmitir_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            e.Result = EmitirSim().ToString();
        }

        protected void callbackLancamentosIndexChange_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            e.Result = "1";
        }
    }
}
