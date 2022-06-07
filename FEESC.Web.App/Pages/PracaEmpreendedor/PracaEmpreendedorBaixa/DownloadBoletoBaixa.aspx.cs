using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa
{
    public partial class DownloadBoletoBaixa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var idBoletim = Request.Params["b"] == null ? 0 : Convert.ToInt32(new ClassUCrypt().Decrypt(Request.Params["b"]));
            var idLancamento = Request.Params["idl"] == null ? 0 : Convert.ToInt32(new ClassUCrypt().Decrypt(Request.Params["idl"]));
            var idPessoaPjContribuinte = Request.Params["idp"] == null ? 0 : Convert.ToInt32(new ClassUCrypt().Decrypt(Request.Params["idp"]));
            var nomeArquivo = Request.Params["n"] == null ? string.Empty : new ClassUCrypt().Decrypt(Request.Params["n"]);
                      

            if (idLancamento > 0 || idLancamento == null)
            {
                var transct = Singleton<PessoaPjContribuinteBLL>.Instance.CurrentSession.BeginTransaction();

                var lancamento = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(idLancamento);

                var docArrecadacao = GeraGuiaEDocArrecadacao(lancamento, idPessoaPjContribuinte, transct);

                var boleto = GerarBoleto(idPessoaPjContribuinte, docArrecadacao, lancamento, transct);

                BaixarBoleto(nomeArquivo, boleto);

                if (!transct.WasCommitted)
                {
                    transct.Commit();
                }
            }
            else
            {
                Response.End();
            }

        }

        private void BaixarBoleto(string fileName, byte[] boleto)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.AddHeader("Content-Length", boleto.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(boleto);
            Response.End();
        }

        public DocArrecadacaoCDL GeraGuiaEDocArrecadacao(LancamentoSiatuCDL lancamento, int idPessoaPjContribuinte, ITransaction trans)
        {
            int exercicio = lancamento.Exercicio;
            DateTime dataVencimento = DateTime.Now.Date.AddDays(30);
            //if (dataVencimento < new DateTime(exercicio, 4, 30))
            //    dataVencimento = new DateTime(exercicio, 4, 30); //a menor data de vencimento deve ser 30 de abril do exercício atual
            //else 
            if (dataVencimento.Year > DateTime.Now.Year)
                dataVencimento = new DateTime(DateTime.Now.Year, 12, 31); //a maior data de vencimento deve ser 31 de dezembro do exercício atual
            else
                dataVencimento = DateTime.Now.Date.AddDays(30);

            int idGuia = Singleton<DocArrecadacaoBLL>.Instance.InseriGuia(dataVencimento,
                DateTime.Now.Date,
                "EMISSÃO DE " + lancamento.Tributo.Sigla,
                0,
                trans);

            Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaLancamento(
                idGuia,
                0,
                lancamento.ValorLancamento,
                0, 0, 0, 0,
                lancamento.ValorLancamento,
                0,
                lancamento.Id,
                trans);

            Singleton<DocArrecadacaoBLL>.Instance.AtualizaPercentualGuia(idGuia, trans);

            var idDocArrecadacaoGerado = Convert.ToInt32(
                    Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(
                                           "",
                                           dataVencimento,
                                           idGuia,
                                           lancamento.Tributo.Id,
                                           idPessoaPjContribuinte,
                                           null,
                                           1,//modalidade
                                           "N",
                                           true,
                                           null,//Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu)
                                           DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO,
                                           0,
                                           trans));

            var docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado);

            return docArrecadacao;
        }

        /// <summary>
        /// Gera uma taxa (não é a taxa do alvará) quando o boletim for para alteração de razão social e/ou sócios
        /// </summary>
        /// <param name="boletim"></param>
        private byte[] GerarBoleto(int idPessoaPjContribuinte, DocArrecadacaoCDL docArrecadacao, LancamentoSiatuCDL lancamento, ITransaction trans)
        {
            var valor = Math.Round(Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversa(21, 11), 6);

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

                string observacoes = @" Pagamento referente a Taxa Diversa: Baixa da Empresa. INFORMAÇÕES: (47) 3381-6981.";
                string informacoesDePagamento = @"O processo só seguirá para análise de documentação após o pagamento e compensação desta guia.";

                FEESC.Report.Siatu.Boleto.IBoletoFEESC boleto;

                if (paransBanco.Banco.Codigo == "237")
                {
                    boleto = new FEESC.Report.Siatu.Boleto.Boleto2016() { Observacao = observacoes, InformacoesDePagamento = informacoesDePagamento };
                }
                else
                {
                    boleto = new FEESC.Report.Siatu.Boleto.Boleto() { Observacao = observacoes };
                }
                boleto.InserirImagem(logo);

                boleto.GerarBoleto(paransBanco, Singleton<LancamentoBLL>.Instance.SelectByKey(lancamento.Id), docArrecadacao, false, null);

                MemoryStream mem = new MemoryStream();
                boleto.GetXtraReport().ExportToPdf(mem);
                return mem.ToArray();
            }

            return null;
        }
    }

}