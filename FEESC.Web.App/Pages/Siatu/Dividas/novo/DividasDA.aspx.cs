using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Web.App.WSParcelamento;
using System.Web.Configuration;
using System.Web.Services.Protocols;
using FEESC.Report.Siatu.Boleto.DividasAtivas;
using FEESC.Model.CDL.Siatu;
using DevExpress.Web;
using System.IO;
using CodigoDeBarras;
using FEESC.Model.BLL;
using FEESC.Report.Siatu.Boleto;
using FEESC.Framework.CDL;
using FEESC.Report.Siatu;

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasDA : System.Web.UI.Page
    {
        private int IdTributo
        {
            get
            {
                var id = 0;
                if (string.IsNullOrEmpty(Request.Params["t"]))
                    return id;

                return Convert.ToInt32(new ClassUCrypt().Decrypt(Request.Params["t"]));
            }
        }

        private enum TipoTributo { Imovel, Pessoa }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IdTributo == 0)
            {
                Response.Redirect("DividasTributarias.aspx");
                return;
            }

            CarregaCadastros();

            if (!IsPostBack)
            {
                deDtVenc.Date = DateTime.Now;
                deDtVenc.MinDate = DateTime.Now;
                deDtVenc.MaxDate = DateTime.Now.AddDays(30);
            }

            if (IsCallback)
                AtualizarParcelas();
        }

        private void CarregaCadastros()
        {
            if (RetornaTipoTributo() == TipoTributo.Imovel)
            {
                fsdsCadastros.SelectCommand = Singleton<LancamentoBLL>.Instance.SqlRetornaCadastrosDividasDA(IdTributo, Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                gridCadastros.DataBind();
            }
            else
            {
                gridCadastros.ClientVisible = false;
                fsdsLancamentos.SelectCommand = Singleton<LancamentoBLL>.Instance.SqlRetornaLancamentosCadastroDividasDA(IdTributo, Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, 0);
                gridLancamentos.DataBind();
            }
        }

        #region Eventos

        protected void gridLancamentos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gridLancamentos.Selection.UnselectAll();
            AtualizarGridLancamentos();
            CarregaCadastros();
        }

        protected void callbackPanel_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (e.Parameter == "imprimirSimulacao")
            {
                ImprimirSimulacao();
            }
            else if (e.Parameter == "gerarBoletos")
            {
                if (Convert.ToInt32(spParc.Value) > 1)
                    GerarBoletos();
                else
                    GerarGuia();
            }
            else
            {
                AtualizarParcelas();
            }
        }

        #endregion

        private void AtualizarGridLancamentos()
        {
            var list = gridCadastros.GetSelectedFieldValues("ID_IMOVEL");
            if (list == null || list.Count == 0)
            {
                gridLancamentos.DataSource = null;
                gridLancamentos.DataBind();
                return;
            }
            var idImovel = Convert.ToInt32(list[0]);
            if (idImovel == 0)
                return;

            fsdsLancamentos.SelectCommand = Singleton<LancamentoBLL>.Instance.SqlRetornaLancamentosCadastroDividasDA(IdTributo, Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, idImovel);
            gridLancamentos.DataBind();

            CarregaCadastros();
        }

        private Parcelamento AtualizarParcelas()
        {
            if (gridLancamentos.Selection.Count == 0)
            {
                gridParcelas.DataSource = null;
                gridParcelas.DataBind();
                return null;
            }

            try
            {
                decimal pValorReducaoMulta = (decimal)Singleton<DocArrecadacaoBLL>.Instance.GetReducaoJurosMulta(Convert.ToInt32(spParc.Value), IdTributo) * gridLancamentos.GetSelectedFieldValues("MULTA").Cast<decimal>().Sum();
                var total = (gridLancamentos.GetSelectedFieldValues("TOTAL").Cast<decimal>().Sum() + gridLancamentos.GetSelectedFieldValues("DESCONTO").Cast<decimal>().Sum()) - pValorReducaoMulta;
                int qtParcelas = Convert.ToInt32(spParc.Value);

                var servico = new ParcelamentoService();
                servico.Url = WebConfigurationManager.AppSettings["url_wsparcelamento"];
                Parcela[] parcelasGeradas = null;

                if (qtParcelas > 1)
                    parcelasGeradas = PagamentoParcelado(total, qtParcelas, servico);
                else
                    parcelasGeradas = PagamentoAVista(total, 1, servico);

                var parcelas = new List<DaParcelamentoCDL.Parcela>();
                foreach (var parcela in parcelasGeradas)
                {
                    var parcelaDA = new DaParcelamentoCDL.Parcela();
                    parcelaDA.Valor = parcela.Valor;
                    parcelaDA.DataPagamento = parcela.DataPagamento;
                    parcelaDA.SaldoDevedor = parcela.SaldoDevedor;
                    parcelaDA.Numero = parcela.Numero;
                    parcelaDA.Juros = parcela.Juros;

                    parcelas.Add(parcelaDA);
                }

                var lancamentos = new List<DaParcelamentoCDL.Lancamento>();
                var lancamentosCampos = gridLancamentos.GetSelectedFieldValues("ID_LANCAMENTO", "EXERCICIO", "PRINCIPAL_ATUALIZADO", "JUROS", "MULTA", "TOTAL", "DATA_EMISSAO");
                foreach (object[] linhaLancamento in lancamentosCampos)
                {
                    var lanc = new DaParcelamentoCDL.Lancamento();
                    lanc.IdLancamento = Convert.ToInt32(linhaLancamento[0]);
                    lanc.Exercicio = Convert.ToInt32(linhaLancamento[1]);
                    lanc.PrincAtualizado = Convert.ToDecimal(linhaLancamento[2]);
                    lanc.Juros = Convert.ToDecimal(linhaLancamento[3]);
                    lanc.Multa = Convert.ToDecimal(linhaLancamento[4]);
                    lanc.Total = lanc.PrincAtualizado + lanc.Juros + lanc.Multa;
                    lanc.Data = Convert.ToDateTime(linhaLancamento[6]);

                    lancamentos.Add(lanc);
                }

                gridParcelas.DataSource = parcelasGeradas;
                gridParcelas.DataBind();

                return new Parcelamento
                {
                    Parcelas = parcelas,
                    Lancamentos = lancamentos,
                    ValorTotal = total,
                    ValorReducaoMulta = pValorReducaoMulta
                };
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                Master.MostrarAvisoCallback("Não foi possível gerar as parcelas!<br />Código do erro: " + token.Token + "<br />" + RetornaMensagemException(ex), callbackPanel);
                return null;
            }
        }

        private Parcela[] PagamentoParcelado(decimal total, int qtParcelas, ParcelamentoService servico)
        {
            var parcelasGeradas = servico.ParcelarLancamento(total, new RegrasParcelamento
            {
                QuantidadeParcelas = qtParcelas,
                DataPrimeiraParcela = deDtVenc.Date,
                Juros = 0.01m,
                ValorMinimo = 10m
            });
            return parcelasGeradas;
        }

        private Parcela[] PagamentoAVista(decimal total, int qtParcelas, ParcelamentoService servico)
        {
            deDtVenc.Date = RetornaDataVencimentoGuia();

            var parcelasGeradas = servico.ParcelarLancamento(total, new RegrasParcelamento
            {
                QuantidadeParcelas = qtParcelas,
                DataPrimeiraParcela = deDtVenc.Date,
                Juros = 0.0m,
                ValorMinimo = 1m
            });
            return parcelasGeradas;
        }

        private void ImprimirSimulacao()
        {
            var idsLancamentos = gridLancamentos.GetSelectedFieldValues("ID_LANCAMENTO").ConvertAll(item => Convert.ToInt32(item)).ToList<int>();
            if (idsLancamentos.Count > 0)
            {
                var parcelamento = AtualizarParcelas();

                var parametros = new SimulacaoParcDA.ParametrosRelatorio();
                parametros.ValorReducaoMulta = parcelamento.ValorReducaoMulta;
                parametros.ValorTotal = parcelamento.ValorTotal;
                parametros.Parcelas = parcelamento.Parcelas;
                parametros.Lancamentos = parcelamento.Lancamentos;
                parametros.Tributo = Singleton<TributoBLL>.Instance.SelectByKey(IdTributo);
                parametros.Identificacao = Singleton<DaParcelamentoBLL>.Instance.CarregarIdentificacaoRelatorioParcelamentoDA(IdTributo, Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, RetornaIdImovel(), idsLancamentos);

                var relatorio = new SimulacaoParcDA();
                relatorio.Parametros = parametros;

                MemoryStream streamRelatorio = new MemoryStream();
                relatorio.ExportToPdf(streamRelatorio);

                byte[] bytes = streamRelatorio.GetBuffer();

                Session["da_tipo_relatorio"] = "simulacao";
                Session["da_relatorio"] = bytes;

                ASPxWebControl.RedirectOnCallback("DividasDaDownload.aspx");
            }
            else Master.MostrarAvisoCallback("Selecione um lançamento", callbackPanel);
        }

        private void GerarBoletos()
        {
            var parcelamento = AtualizarParcelas();

            var transaction = Singleton<DaParcelamentoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var idPessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;

                if (Session["Contador"] != null)
                {
                    idPessoa = ((ViPessoaTodasCDL)Session["Contador"]).Id;
                }
                if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() != null)
                {
                    idPessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                }

                var parcelamentoGerado = Singleton<DaParcelamentoBLL>.Instance.GerarParcelamentoDA(idPessoa, RetornaIdImovel(), IdTributo, parcelamento.ValorTotal, parcelamento.Parcelas, parcelamento.Lancamentos, transaction);

                transaction.Commit();

                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(parcelamento.Lancamentos[0].IdLancamento);

                IList<DocArrecadacaoCDL> listaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(
                       lancamento,
                       idPessoa,
                       "EMISSÃO DE " + lancamento.Tributo.Sigla,
                       parcelamentoGerado.Parcelas.Select(item => item.Id).ToList<int>(),
                       null,
                       2,
                       Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(),
                       DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);


                List<byte[]> listaImagensBoletos = new List<byte[]>();
                foreach (DocArrecadacaoCDL docArrecadacao in listaDocArrecadacao)
                {
                    listaImagensBoletos.Add(ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito(){
                       DocArrecadacao = docArrecadacao,
                       IdTributo = Convert.ToInt32(lancamento.IdTributo),
                       IdPessoa = docArrecadacao.Pessoa.Id,
                       CpfCnpj = docArrecadacao.Pessoa.CpfCnpj
                    }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaImagemBoleto));
                }


                var relatorio = new GuiaRecolhimentoDA();
                relatorio.imagensBoletos = listaImagensBoletos;

                relatorio.ParamsRelatorio = new GuiaRecolhimentoDA.Parametros
                {
                    Parcelamento = parcelamentoGerado.DaParcelamento,
                    Identificacao = Singleton<DaParcelamentoBLL>.Instance.CarregarIdentificacaoRelatorioParcelamentoDA(IdTributo, Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, RetornaIdImovel(), parcelamento.Lancamentos.Select(item => item.IdLancamento).ToList()),
                    Parcelas = parcelamento.Parcelas,
                    Lancamentos = parcelamento.Lancamentos,
                    ValorTotal = parcelamento.ValorTotal,
                    Cadastros = RetornaCadastrosStr(),
                    BoletoImagem = RetornaLogoBoleto(),
                    DocsArrecadacao = listaDocArrecadacao.ToList(),
                    ParcelasGeradas = parcelamentoGerado.Parcelas,
                    ValorReducaoMulta = parcelamento.ValorReducaoMulta,
                    Atendente = Singleton<UsuarioBLL>.Instance.SelectByKey(Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado())
                    //Singleton<UsuarioBLL>.Instance.SelectByKey(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id)
                };

                MemoryStream streamRelatorio = new MemoryStream();
                relatorio.ExportToPdf(streamRelatorio);

                byte[] bytes = streamRelatorio.GetBuffer();

                Session["da_tipo_relatorio"] = "parcelamentoDA";
                Session["da_relatorio"] = bytes;

                ASPxWebControl.RedirectOnCallback("DividasDaDownload.aspx");
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                transaction.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um erro ao gerar o boleto!<br />Código do erro: " + token.Token, callbackPanel);
            }
        }

        private DateTime RetornaDataVencimentoGuia()
        {

            int mesAtual;
            string dataFinal;
            DateTime dataVenc = deDtVenc.Date.Date;

            mesAtual = DateTime.Now.Month;
            dataFinal = "30/12/2019";

            if (mesAtual == 12)
            {
                deDtVenc.MaxDate = Convert.ToDateTime(dataFinal);
                if (deDtVenc.Date > Convert.ToDateTime(dataFinal))
                {
                    dataVenc = Convert.ToDateTime(dataFinal);
                }
            }
            else
                deDtVenc.MaxDate = DateTime.Now.AddDays(30);

            return dataVenc;
        }


        private void GerarGuia()
        {
            deDtVenc.Date = RetornaDataVencimentoGuia();

            var idsLancamentoIPTUSelecionado = gridLancamentos.GetSelectedFieldValues("ID_LANCAMENTO");
            if (idsLancamentoIPTUSelecionado.Count > 0)
            {
                int idLancamentoIPTUSelecionado = Convert.ToInt32(idsLancamentoIPTUSelecionado[0]);
                LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamentoIPTUSelecionado);
                int idDocArrecadacaoGerado = 0;
                var transaction = Singleton<DaParcelamentoBLL>.Instance.CurrentSession.BeginTransaction();
                var ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
                try
                {
                    int idGuia = Singleton<DocArrecadacaoBLL>.Instance.InseriGuia(deDtVenc.Date.Date,
                                   DateTime.Now.Date,
                                   "EMISSÃO DE " + lancamento.Tributo.Sigla,
                                   0,
                                   transaction);

                    var lancamentosCampos = gridLancamentos.GetSelectedFieldValues("ID_LANCAMENTO", "EXERCICIO", "PRINCIPAL_ATUALIZADO", "JUROS", "MULTA", "DESCONTO", "TOTAL", "DATA_EMISSAO");
                    foreach (object[] linhaLancamento in lancamentosCampos)
                    {
                        var lanc = new DaParcelamentoCDL.Lancamento();
                        lanc.IdLancamento = Convert.ToInt32(linhaLancamento[0]);
                        lanc.Exercicio = Convert.ToInt32(linhaLancamento[1]);
                        lanc.PrincAtualizado = Convert.ToDecimal(linhaLancamento[2]);
                        lanc.Juros = Convert.ToDecimal(linhaLancamento[3]);
                        lanc.Multa = Convert.ToDecimal(linhaLancamento[4]);
                        lanc.Desconto = Convert.ToDecimal(linhaLancamento[5]);
                        lanc.Data = Convert.ToDateTime(linhaLancamento[7]);
                        lanc.Total = lanc.PrincAtualizado + lanc.Juros + lanc.Multa - lanc.Desconto;

                        ListaLancamentos.Add(lanc);

                        Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaLancamento(idGuia, 0.0, Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(linhaLancamento[2]), DateTime.Now.Year), 0.0,
                                                                                  Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(linhaLancamento[3]), DateTime.Now.Year), Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(linhaLancamento[4]), DateTime.Now.Year),
                                                                                   Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(linhaLancamento[5]), DateTime.Now.Year), Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(lanc.Total), DateTime.Now.Year),
                                                                                   0.0, Convert.ToInt32(linhaLancamento[0]), transaction);
                    }

                    Singleton<DocArrecadacaoBLL>.Instance.AtualizaPercentualGuia(idGuia, transaction);

                    transaction.Commit();

                    DateTime dataVencimento = deDtVenc.Date;

                    transaction = Singleton<DaParcelamentoBLL>.Instance.CurrentSession.BeginTransaction();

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
                    Master.MostrarAvisoCallback("Ocorreu um erro ao gerar o boleto!<br />Código do erro: " + token.Token, callbackPanel);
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

                    ASPxWebControl.RedirectOnCallback("../../../../Pages/Siatu/Dividas/DividasBoleto.aspx");
                }
            }
            else Master.MostrarAvisoCallback("Selecione um lançamento", callbackPanel);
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

        private TipoTributo RetornaTipoTributo()
        {
            switch (IdTributo)
            {
                case TributoCDL.ID_IPTU_DA:
                case TributoCDL.ID_CONTRIB_MELHORIA_DA:
                    return TipoTributo.Imovel;
                default:
                    return TipoTributo.Pessoa;
            }
        }

        private int RetornaIdImovel()
        {
            int idImovel = 0;
            var listImovel = gridCadastros.GetSelectedFieldValues("ID_IMOVEL");
            if (listImovel != null && listImovel.Count > 0)
                idImovel = Convert.ToInt32(listImovel[0]);
            return idImovel;
        }

        private string RetornaCadastrosStr()
        {
            string cadastros = "";
            if (RetornaTipoTributo() == TipoTributo.Imovel)
            {
                var cadastrosGrid = gridCadastros.GetSelectedFieldValues("NUMERO_CADASTRO");
                if (cadastrosGrid != null && cadastrosGrid.Count > 0)
                    cadastros = Convert.ToString(cadastrosGrid[0]);
            }
            else
            {
                cadastros = Singleton<PessoaLogada>.Instance.GetPessoaLogada().CpfCnpjFormatado;
            }
            return cadastros;
        }

        private byte[] RetornaLogoBoleto()
        {
            var paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(Singleton<TributoBLL>.Instance.SelectByKey(IdTributo), DateTime.Now.Year);
            var lg = paransBanco.Banco.Sigla + ".JPG";
            var s = Server.MapPath("~\\Images\\" + lg);

            var fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
            var sr = new BinaryReader(fs);
            var logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));
            return logo;
        }

        class Parcelamento
        {
            public decimal ValorReducaoMulta { get; set; }
            public decimal ValorTotal { get; set; }
            public List<DaParcelamentoCDL.Parcela> Parcelas { get; set; }
            public List<DaParcelamentoCDL.Lancamento> Lancamentos { get; set; }
        }

    }
}
