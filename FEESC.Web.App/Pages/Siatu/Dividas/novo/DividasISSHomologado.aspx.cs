using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Web.App.WSParcelamento;
using FEESC.Report.Siatu.Boleto;
using System.IO;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu.Boleto.ISSHomologado;
using CodigoDeBarras;
using System.Web.Services.Protocols;
using System.Web.Configuration;
using System.Text;
using DevExpress.Web;

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasISSHomologado : System.Web.UI.Page
    {
        decimal tempMultareduzida = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (pessoaLogada == null)
                return;

            fsdsFiscalizacoes.SelectCommand = Singleton<FiscalizacaoBLL>.Instance.SqlRetornaFiscalizacaoPessoa(pessoaLogada.Id);

            if (!IsPostBack)
            {
                var date = Singleton<ISSParcelamentoBLL>.Instance.RetornaProximoDiaUtil(DateTime.Now);
                deVencimento.Date = date;
                deVencimento.MinDate = date;
                deVencimento.MaxDate = date.AddDays(30);
            }

            if (IsCallback)
            {
                AtualizarParcelas(false);
                gridFiscalizacoes.Selection.SelectAll();
            }

            AtualizaVisibilidadeParcelas();
            gridFiscalizacoes.DataBind();
            gridFiscalizacoes.Selection.SelectAll();
        }

        protected void gridNotificacoes_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gridNotificacoes.Selection.UnselectAll();
            var idList = gridFiscalizacoes.GetSelectedFieldValues("ID_FISCALIZACAO");
            string ListaIdFiscalizacao = "";
            bool primeira = true;
            if (idList.Count == 0)
                ListaIdFiscalizacao = "0";

            foreach (var id in idList)
            {
                if (primeira)
                {
                    ListaIdFiscalizacao = id.ToString();
                    primeira = false;
                }
                else
                    ListaIdFiscalizacao += "," + id.ToString();

                Singleton<FiscalizNotificacaoBLL>.Instance.ReajustarSaldoISSHomologL(Convert.ToInt32(id));
            }

            // if (ListaIdFiscalizacao == "")
            //     return;


            fsdsNotificacoes.SelectCommand = Singleton<FiscalizNotificacaoBLL>.Instance.SqlRetornaNotificacoesPorFiscalizacao(ListaIdFiscalizacao);
            gridNotificacoes.DataBind();
        }

        protected void gridNotificacoes_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            var dataAceiteObj = gridNotificacoes.GetRowValues(e.ListSourceRowIndex, "DATA_ACEITE");
            DateTime dataAceite = dataAceiteObj is DBNull ? DateTime.Now : Convert.ToDateTime(dataAceiteObj);
            var usarDataAceite = dataAceite.Month == 12 && DateTime.Now.Month == 1 && DateTime.Today <= dataAceite.AddMonths(1);

            var idFiscalizNotificacao = int.Parse(gridNotificacoes.GetRowValues(e.ListSourceRowIndex, "ID_FISCALIZ_NOTIFICACAO").ToString());
            e.Value = Singleton<FiscalizNotificacaoBLL>.Instance.RetornaValorColunaCalculadaNotificacao(idFiscalizNotificacao, e.Column.FieldName, usarDataAceite);
        }

        protected void callbackPanel1_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (e.Parameter == "imprimirSimulacao")
            {
                ImprimirSimulacao();
            }
            else if (e.Parameter == "gerarBoletos")
            {
                GerarBoletos();
            }
            else
            {
                AtualizarParcelas(false);
            }
        }

        private Parcelamento AtualizarParcelas(bool ParcelasLimites)
        {
            try
            {
                var qtNotifSelec = gridNotificacoes.Selection.Count;
                AtualizaVisibilidadeParcelas();

                if (qtNotifSelec == 0)
                    return null;

                var qtParcelas = 0;

                // Regra caso a parcela tenha sido menor que 50 para pessoa juridica ou 20 para pessoa fisica
                // Sistema recalcula como se fosse 1 parcela apenas para não mostrar as parcelas menores e o usuário refazer o parcelamento

                if (ParcelasLimites)
                    qtParcelas = 1;
                else
                    qtParcelas = int.Parse(seParcelas.Value.ToString());

                var receita = gridNotificacoes.GetSelectedFieldValues("RECEITA").Cast<decimal>().Sum();
                var imposto = gridNotificacoes.GetSelectedFieldValues("IMPOSTO").Cast<decimal>().Sum();
                var correcao = gridNotificacoes.GetSelectedFieldValues("CORRECAO").Cast<decimal>().Sum();
                var juros = gridNotificacoes.GetSelectedFieldValues("JUROS").Cast<decimal>().Sum();
                var multa = gridNotificacoes.GetSelectedFieldValues("MULTA").Cast<decimal>().Sum();
                var subtotal = gridNotificacoes.GetSelectedFieldValues("SUBTOTAL").Cast<decimal>().Sum();
                var jurosMora = gridNotificacoes.GetSelectedFieldValues("JUROS_MORA").Cast<decimal>().Sum();
                var total = gridNotificacoes.GetSelectedFieldValues("TOTAL").Cast<decimal>().Sum();

                var percentReducaoMulta = Singleton<MultaBLL>.Instance.RetornaReducaoMultaAsDecimal(DateTime.Now.Year, 16, qtParcelas);
                var tempJurosMoraTot = 0M;
                var tempJurosMultaTot = 0M;

                for (var i = 0; i < qtNotifSelec; i++)
                {
                    var impostoTemp = (decimal)gridNotificacoes.GetSelectedFieldValues("IMPOSTO")[i];
                    var correcaoTemp = (decimal)gridNotificacoes.GetSelectedFieldValues("CORRECAO")[i];
                    var aliquotaTemp = (decimal)gridNotificacoes.GetSelectedFieldValues("ALIQUOTA_FH")[i];
                    var multaTemp = (decimal)gridNotificacoes.GetSelectedFieldValues("MULTA")[i];

                    decimal tempJurosMora = (impostoTemp + correcaoTemp) * aliquotaTemp;
                    tempJurosMoraTot += tempJurosMora;

                    decimal tempMultareduzida = multaTemp - (multaTemp * percentReducaoMulta);

                    decimal tempJurosMulta = tempMultareduzida * aliquotaTemp;
                    tempJurosMultaTot += tempJurosMulta;
                }

                decimal devedor = imposto + correcao + juros + (multa - (multa * percentReducaoMulta)) + tempJurosMoraTot + tempJurosMultaTot;

                var servico = new ParcelamentoService();
                servico.Url = WebConfigurationManager.AppSettings["url_wsparcelamento"];
                var parcelasWS = servico.ParcelarLancamento(devedor, new RegrasParcelamento
                {
                    DataPrimeiraParcela = deVencimento.Date,
                    Juros = 0.01M,
                    QuantidadeMaximaParcela = 60,
                    QuantidadeMinimaParcela = 1,
                    QuantidadeParcelas = qtParcelas,
                    ValorMinimo = 10
                });

                int idPessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;

                PessoaCDL pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(idPessoa);

                var parcelas = new List<ISSParcelamentoCDL.Parcela>();
                foreach (var parcela in parcelasWS)
                {
                    var parcelaISS = new ISSParcelamentoCDL.Parcela();

                    if (parcela.Valor < 50 && (pessoa.PessoaTipo == 2 || pessoa.PessoaTipo == 4))
                    {
                        Master.MostrarAvisoCallback("Não permitido parcelamentos com parelas abaixo de 50 reais para pessoas jurídicas!<br />", callbackPanel1);
                        return AtualizarParcelas(true);
                    }

                    if (parcela.Valor < 20 && (pessoa.PessoaTipo == 1 || pessoa.PessoaTipo == 3))
                    {
                        Master.MostrarAvisoCallback("Não permitido parcelamentos com parcelas abaixo de 20 reais para pessoas físicas!<br />", callbackPanel1);
                        return AtualizarParcelas(true);
                    }

                    parcelaISS.Valor = parcela.Valor;
                    parcelaISS.DataPagamento = parcela.DataPagamento;
                    parcelaISS.SaldoDevedor = parcela.SaldoDevedor;
                    parcelaISS.Numero = parcela.Numero;
                    parcelaISS.Juros = parcela.Juros;

                    parcelas.Add(parcelaISS);
                }

                gridParcelas.DataSource = parcelasWS;
                gridParcelas.DataBind();

                return new Parcelamento { ValorTotal = devedor, Parcelas = parcelas, Notificacoes = RetornaNotificacoesCarregadosGrid(), PercentReducaoMulta = percentReducaoMulta };
            }
            catch (Exception ex)
            {
                Global.Log(ex);
                Master.MostrarAvisoCallback("Não foi possível gerar as parcelas!<br />" + RetornaMensagemException(ex), callbackPanel1);
                return null;
            }
        }

        private void AtualizaVisibilidadeParcelas()
        {
            var qtNotifSelec = gridNotificacoes.Selection.Count;
            ASPxRoundPanel1.ClientVisible = qtNotifSelec > 0;
            gridParcelas.ClientVisible = ASPxRoundPanel1.ClientVisible;
            btImprimirSimul.ClientVisible = ASPxRoundPanel1.ClientVisible;
            btParcelar.ClientVisible = ASPxRoundPanel1.ClientVisible;
        }

        private void ImprimirSimulacao()
        {
            var parcelamento = AtualizarParcelas(false);
            var qtParcelas = int.Parse(seParcelas.Value.ToString());
            var percentReducaoMulta = Singleton<MultaBLL>.Instance.RetornaReducaoMultaAsDecimal(DateTime.Now.Year, 16, qtParcelas);

            var parametros = new SimulacaoParcISSHomolog.ParametrosRelatorio();
            parametros.Pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada(); ;
            parametros.ValorTotal = parcelamento.ValorTotal;
            parametros.NomeFiscal = gridFiscalizacoes.GetSelectedFieldValues("NOME_FISCAL")[0].ToString();
            parametros.Notificacoes = parcelamento.Notificacoes;
            parametros.Parcelas = parcelamento.Parcelas;
            parametros.PercentualReducaoMulta = percentReducaoMulta;

            var relatorio = new SimulacaoParcISSHomolog();
            relatorio.Parametros = parametros;

            MemoryStream streamRelatorio = new MemoryStream();
            relatorio.ExportToPdf(streamRelatorio);

            byte[] bytes = streamRelatorio.GetBuffer();

            Session["isshomolog_tipo_relatorio"] = "simulacao";
            Session["isshomolog_relatorio"] = bytes;

            ASPxWebControl.RedirectOnCallback("DividasISSHomologadoDownload.aspx");
        }

        private void GerarBoletos()
        {
            var transc = Singleton<ISSParcelamentoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var parcelamento = AtualizarParcelas(false);
                if (parcelamento == null)
                    return;

                var percentReducaoMulta = Singleton<MultaBLL>.Instance.RetornaReducaoMultaAsDecimal(DateTime.Now.Year, 16, parcelamento.Parcelas.Count);

                double vlrjuros = Convert.ToDouble(gridNotificacoes.GetSelectedFieldValues("JUROS").Cast<decimal>().Sum() + gridNotificacoes.GetSelectedFieldValues("JUROS_MORA").Cast<decimal>().Sum());
                vlrjuros = vlrjuros - (vlrjuros * Convert.ToDouble(percentReducaoMulta));
                double vlrmulta = Convert.ToDouble(gridNotificacoes.GetSelectedFieldValues("MULTA").Cast<decimal>().Sum() - (gridNotificacoes.GetSelectedFieldValues("MULTA").Cast<decimal>().Sum() * percentReducaoMulta));

                var parcelamentoGerado = Singleton<ISSParcelamentoBLL>.Instance.GerarParcelamentoISSHomologado(parcelamento.ValorTotal, parcelamento.Parcelas, parcelamento.Notificacoes, vlrjuros, vlrmulta, transc);
                var lancamento = parcelamento.Notificacoes[0].NotificacaoCDL.Lancamento;

                //var idFisc = Convert.ToInt32(gridFiscalizacoes.GetSelectedFieldValues("ID_FISCALIZACAO")[0]);

                transc.Commit();

                int idPessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                if (Session["Contador"] != null)
                {
                    idPessoa = ((ViPessoaTodasCDL)Session["Contador"]).Id;
                }

                IList<DocArrecadacaoCDL> listaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(
                       lancamento,
                       idPessoa,
                       "EMISSÃO DE " + lancamento.Tributo.Sigla,
                       parcelamentoGerado.ParcelasGeradas.Select(item => item.Id).ToList<int>(),
                       null,
                       2,
                       Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(),
                       DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

                if (listaDocArrecadacao == null || listaDocArrecadacao.Count == 0)
                {
                    return;
                }

                var paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(Singleton<TributoBLL>.Instance.SelectByKey(16), DateTime.Now.Year);
                var lg = paransBanco.Banco.Sigla + ".JPG";
                var s = Server.MapPath("~\\Images\\" + lg);

                var fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                var sr = new BinaryReader(fs);
                var logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                var relatorio = new GuiaRecolhimentoISSHomologado(lancamento.IdTributo);
                relatorio.IdIssParcelamento = parcelamentoGerado.Parcelamento.Id;
                relatorio.IdPessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                relatorio.NrTermoConfissao = parcelamentoGerado.NrTermoConfissao;
                relatorio.Parcelas = parcelamento.Parcelas;
                relatorio.Notificacoes = parcelamento.Notificacoes;
                relatorio.BoletoImagem = logo;
                relatorio.Lancamento = lancamento;
                relatorio.DocsArrecadacao = listaDocArrecadacao.ToList();
                relatorio.ParcelasGeradas = parcelamentoGerado.ParcelasGeradas;
                relatorio.ValorTotal = parcelamento.ValorTotal;
                relatorio.PercentReducaoMulta = percentReducaoMulta;
                relatorio.DataTermo = DateTime.Now.Date;

                MemoryStream streamRelatorio = new MemoryStream();
                relatorio.ExportToPdf(streamRelatorio);

                byte[] bytes = streamRelatorio.GetBuffer();

                Session["isshomolog_tipo_relatorio"] = "boletos";
                Session["isshomolog_relatorio"] = bytes;

                ASPxWebControl.RedirectOnCallback("DividasISSHomologadoDownload.aspx");
            }
            catch (Exception ex)
            {
                Global.Log(ex);
                transc.Rollback();
                Master.MostrarAvisoCallback("Não foi possível gerar os boletos! " + ex.Message, callbackPanel1);
            }
        }

        private List<ISSParcelamentoCDL.Notificacao> RetornaNotificacoesCarregadosGrid()
        {
            var notificacoes = gridNotificacoes.GetSelectedFieldValues("ID_FISCALIZ_NOTIFICACAO").ConvertAll(item => Convert.ToInt32(item));
            var notificacoesCDL = Singleton<FiscalizNotificacaoBLL>.Instance.InstanciaListaPorId(notificacoes);

            var listaTotaisNotificacoes = gridNotificacoes.GetSelectedFieldValues("ID_FISCALIZ_NOTIFICACAO", "RECEITA", "IMPOSTO", "CORRECAO", "JUROS", "MULTA", "SUBTOTAL", "JUROS_MORA", "TOTAL");
            var notificacoesParcelamento = new List<ISSParcelamentoCDL.Notificacao>();

            for (int i = 0; i < listaTotaisNotificacoes.Count; i++)
            {
                var itemAtual = listaTotaisNotificacoes[i] as object[];
                var idNotif = Convert.ToInt32(itemAtual[0]);

                var cdl = notificacoesCDL.First(item => item.Id == idNotif);

                var novaNotif = new ISSParcelamentoCDL.Notificacao();
                novaNotif.NotificacaoCDL = cdl;
                novaNotif.Receita = (decimal)itemAtual[1];
                novaNotif.Imposto = (decimal)itemAtual[2];
                novaNotif.Correcao = (decimal)itemAtual[3];
                novaNotif.Juros = (decimal)itemAtual[4];
                novaNotif.Multa = (decimal)itemAtual[5];
                novaNotif.SubTotal = (decimal)itemAtual[6];
                novaNotif.JurosMora = (decimal)itemAtual[7];
                novaNotif.Total = (decimal)itemAtual[8];

                notificacoesParcelamento.Add(novaNotif);
            }

            return notificacoesParcelamento;
        }

        public static string RetornaMensagemException(Exception ex)
        {
            if (ex is SoapException)
            {
                var msg = ex.Message;
                return msg.Substring(0, msg.IndexOf(" --->")).Replace("System.Web.Services.Protocols.SoapException: ", "");
            }
            else
            {
                return ex.Message;
            }
        }

        class Parcelamento
        {
            public decimal ValorTotal { get; set; }
            public decimal PercentReducaoMulta { get; set; }
            public List<ISSParcelamentoCDL.Parcela> Parcelas { get; set; }
            public List<ISSParcelamentoCDL.Notificacao> Notificacoes { get; set; }
        }
    }
}
