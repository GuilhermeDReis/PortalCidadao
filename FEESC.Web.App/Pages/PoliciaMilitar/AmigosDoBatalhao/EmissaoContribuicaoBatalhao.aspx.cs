using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PoliciaMilitar.AmigosDoBatalhao
{
    public partial class EmissaoContribuicaoBatalhao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            LancamentoSiatuCDL lancamento = Singleton<LancamentoSiatuBLL>.Instance.retornaLancamentoContribuicaoBatalhaoPessoa(pessoaLogada.Id, DateTime.Now.Year);
            if (lancamento == null)
                Response.Redirect("Default.aspx");

            lblContribuinte.Text = pessoaLogada.Nome;
            lblExercício.Text = lancamento.Exercicio.ToString();
            lblValor.Text = String.Format("{0:C}", Singleton<UfirBLL>.Instance.ConverteUfirParaReal(lancamento.ValorLancamento, lancamento.Exercicio));
        }

        protected void linkContribuir_Click(object sender, EventArgs e)
        {
            ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            LancamentoSiatuCDL lancamento = Singleton<LancamentoSiatuBLL>.Instance.retornaLancamentoContribuicaoBatalhaoPessoa(pessoaLogada.Id, DateTime.Now.Year);

            int idDocArrecadacaoGerado = 0;
            var transaction = Singleton<DaParcelamentoBLL>.Instance.CurrentSession.BeginTransaction();
            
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

                transaction.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                transaction.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao gerar o boleto.\nCódigo do erro: " + token.Token, linkContribuir);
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

                var ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
                ListaLancamentos.Add(lanc);

                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
                string lg = paransBanco.Banco.Sigla + ".JPG";
                string s = Server.MapPath("~\\Images\\" + lg);

                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                Session["ImagemBoleto"] = logo;
                Session["LancamentoBoleto"] = Singleton<LancamentoBLL>.Instance.SelectByKey(lancamento.Id);
                Session["LancamentosGuia"] = ListaLancamentos;
                Session["TributoBoleto"] = lancamento.Tributo;
                Session["DocBoleto"] = docArrecadacao;
                Session["ParcelamentoBoleto"] = null;
                Session["ParcelaSelecionada"] = "1";
                Session["tipoDocumento"] = "contrib_batalhao";
                Session["TituloGuia"] = "GUIA DE RECOLHIMENTO";

                Response.Redirect("~/Pages/Siatu/Dividas/DividasBoleto.aspx");
            }

        }
    }
}