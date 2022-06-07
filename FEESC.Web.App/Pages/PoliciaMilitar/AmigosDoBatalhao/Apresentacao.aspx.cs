using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu;
using FEESC.Web.App.Pages.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PoliciaMilitar.AmigosDoBatalhao
{
    public partial class Apresentacao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void linkContribuir_Load(object sender, EventArgs e)
        {
            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (pessoa != null)
            {
                LancamentoSiatuCDL lancamento = Singleton<LancamentoSiatuBLL>.Instance.retornaLancamentoContribuicaoBatalhaoPessoa(pessoa.Id, DateTime.Now.Year);
                //double valor = Singleton<LancamentoSiatuBLL>.Instance.retornaValorContribuicaoBatalhaoExercicioAtual(pessoa.Id);
                double valor = Singleton<LancamentoSiatuBLL>.Instance.RetornaValorContribuicaoBatalhao(pessoa.Id);
                linkContribuir.Text = String.Format("Clique aqui para contribuir com {0:C}", valor);
            }
            else
                pnlContribuicao.Visible = false;
        }

        protected void linkContribuir_Click(object sender, EventArgs e)
        {
            ITransaction trans = Singleton<LancamentoSiatuBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                //double valor = Singleton<LancamentoSiatuBLL>.Instance.retornaValorContribuicaoBatalhaoExercicioAtual(pessoaLogada.Id);
                double valor = Singleton<LancamentoSiatuBLL>.Instance.RetornaValorContribuicaoBatalhao(pessoaLogada.Id);

                valor = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(valor, DateTime.Now.Year);

                var lancamento = Singleton<LancamentoSiatuBLL>.Instance.InserirLancamentoContribuicaoBatalhao(pessoaLogada.Id, DateTime.Now.Year, valor);

                EmitirContribuicaoBatalhao(lancamento, trans);

                trans.Commit();
                DevExpressMessage.ShowMessage("Obrigado por contribuir com o 10º Batalhão de Polícia Militar de Blumenau!");
            }
            catch (Exception ex)
            {
                trans.Rollback();
                LogToken token = Global.Log(ex);
                DevExpressMessage.ShowMessage("Ocorreu um problema ao gerar o lançamento da contribuição.\nCódigo do erro: " + token.Token + ".");
            }
        }

        public void EmitirContribuicaoBatalhao(LancamentoSiatuCDL lancamento, ITransaction transaction)
        {
            ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            //var lancamento = Singleton<LancamentoSiatuBLL>.Instance.retornaLancamentoContribuicaoBatalhaoPessoa(pessoaLogada.Id, DateTime.Now.Year);

            int idDocArrecadacaoGerado = 0;
            //var transaction = Singleton<DaParcelamentoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                //calcular a data de vencimento
                int exercicio = lancamento.Exercicio;
                DateTime dataVencimento = DateTime.Now.Date.AddDays(30);
                if (dataVencimento < new DateTime(exercicio, 4, 30))
                    dataVencimento = new DateTime(exercicio, 4, 30); //a menor data de vencimento deve ser 30 de abril do exercício atual
                else if (dataVencimento.Year > DateTime.Now.Year)
                    dataVencimento = new DateTime(DateTime.Now.Year, 12, 31); //a maior data de vencimento deve ser 31 de dezembro do exercício atual
                else
                    dataVencimento = DateTime.Now.Date.AddDays(30);

                dataVencimento = Singleton<DocArrecadacaoBLL>.Instance.DiaUtilMes(dataVencimento);

                int idGuia = Singleton<DocArrecadacaoBLL>.Instance.InseriGuia(dataVencimento,
                    DateTime.Now.Date,
                    "EMISSÃO DE " + lancamento.Tributo.Sigla,
                    0,
                    transaction);

                Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaLancamento(
                    idGuia,
                    0,
                    lancamento.ValorLancamento,
                    0, 0, 0, 0,
                    lancamento.ValorLancamento,
                    0,
                    lancamento.Id,
                    transaction);

                Singleton<DocArrecadacaoBLL>.Instance.AtualizaPercentualGuia(idGuia, transaction);

                idDocArrecadacaoGerado = Convert.ToInt32(
                        Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(
                                               "",
                                               dataVencimento,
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

                //transaction.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                //transaction.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao gerar o boleto.\nCódigo do erro: " + token.Token, linkContribuir);
                throw;
            }

            DocArrecadacaoCDL docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado);

            if (docArrecadacao != null)
            {
                var lanc = new DaParcelamentoCDL.Lancamento();
                lanc.IdLancamento = Convert.ToInt32(lancamento.Id);
                lanc.Exercicio = Convert.ToInt32(lancamento.Exercicio);
                lanc.PrincAtualizado = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(lancamento.ValorLancamento, DateTime.Now));
                lanc.Juros = 0;
                lanc.Multa = 0;
                lanc.Desconto = 0;
                lanc.Data = lancamento.DataEmissao;
                lanc.Total = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(lancamento.ValorLancamento, DateTime.Now));

                List<ParcelaParametroMaxicredito> listaParcelas = new List<ParcelaParametroMaxicredito>();
                listaParcelas.Add(new ParcelaParametroMaxicredito()
                {
                    Vencimento = docArrecadacao.DataVencimento,
                    Desconto = docArrecadacao.Desconto,
                    Juros = docArrecadacao.JurosPre,
                    PrincipalAtualizado = docArrecadacao.VlrPrincipal,
                    SubTotal = docArrecadacao.VlrPrincipal + docArrecadacao.JurosPre + docArrecadacao.MultaPre,
                    Total = docArrecadacao.VlrPrincipal + docArrecadacao.JurosPre + docArrecadacao.MultaPre - docArrecadacao.Desconto,
                    NumeroParcela = "1"
                });


                byte[] rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                {
                    IdTributo = 354,
                    IdPessoa = docArrecadacao.Pessoa.Id,
                    CpfCnpj = docArrecadacao.Pessoa.CpfCnpj,
                    DocArrecadacao = docArrecadacao,
                    Parcelas = listaParcelas,
                    CustasCartorio = 0.00
                }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);


                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=Contribuição_do_10º_BPM.pdf");
                Response.AddHeader("Content-Length", rel.Length.ToString());
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(rel);
                Response.End();
            }
        }
    }
}