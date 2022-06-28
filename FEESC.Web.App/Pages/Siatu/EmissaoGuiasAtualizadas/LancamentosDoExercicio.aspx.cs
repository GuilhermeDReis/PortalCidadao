using CodigoDeBarras;
using DevExpress.Data;
using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.ITBI;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu;
using FEESC.Report.Siatu.Boleto;
using FEESC.Web.App.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NHibernate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace FEESC.Web.App.Pages.Siatu.EmissaoGuiasAtualizadas
{
    public partial class LancamentosDoExercicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void VerificaPessoaSemCPFCNPJ(int idImovel)
        {
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());

            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(imovel.IdPessoaProprietDireito);
            if ((imovel.IdPessoaProprietFato > 0) && (pessoa.CpfCnpj.Trim() == ""))
                pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(imovel.IdPessoaProprietFato);

            Session["PessoaSemCPFCNPJ"] = pessoa.CpfCnpj.Trim() == "";

            if (pessoa != null)
            {
                // PJC = 4-Contribuinte Pessoa Jurídica
                // PJ  = 2-Pessoa jurídica
                // PFC = 3-Contribuinte Pessoa Física
                // PF  = 1-Pessoa física
                // tipoPessoa -> 1-Pessoa física  2-Pessoa jurídica  3-Contribuinte Pessoa Física  4-Contribuinte Pessoa Jurídica
                if (pessoa.Tipo.Equals("PJC"))
                    Session["TipoPessoa"] = 4;
                else if (pessoa.Tipo.Equals("PJ"))
                    Session["TipoPessoa"] = 2;
            }
        }

        protected void cbBuscarLancamentos_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            e.Result = string.Empty;
            if (string.IsNullOrWhiteSpace(e.Parameter))
            {
                return;
            }
            string[] parameters = e.Parameter.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parameters.Count() < 2)
            {
                return;
            }


            DateTime dataVencimento = GetDataVencimento();


            if (gdvParcelasExpandido != null)
            {
                ASPxDateEdit dtVencimento = gdvLancamentos.FindDetailRowTemplateControl(
                            gdvLancamentos.FindVisibleIndexByKeyValue(gdvParcelasExpandido.GetMasterRowKeyValue()), "dtVencimento") as ASPxDateEdit;
                dataVencimento = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dtVencimento.Date);

            }


            Session["PessoaSemCPFCNPJ"] = false;
            JArray arrayJson = new JArray();
            int[] tributos = { 1, 3 };//apenas IPTU e ISS/TLL
            IList<LancamentoSiatuWrapper> lancamentos = new List<LancamentoSiatuWrapper>();
            switch (parameters.Last())
            {
                case "cmc":
                    PessoaCDL pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaPorCMC(int.Parse(parameters.First()));
                    if (pessoa == null) { break; }

                    Session["TipoPessoa"] = pessoa.PessoaTipo;
                    lancamentos = LancamentoSiatuWrapper.CriarLista(Singleton<LancamentoSiatuBLL>.Instance.
                        GetLancamentosDividasTributariasPorPessoaImovel(idPessoa: pessoa.Id, idsTributo: tributos).ToList(), dataVencimento);
                    break;
                case "cpfcnpj":
                    pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaPorCPFCNPJ(parameters.First()).FirstOrDefault();
                    //pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(720342);
                    if (pessoa == null) { break; }

                    Session["TipoPessoa"] = pessoa.PessoaTipo;
                    lancamentos = LancamentoSiatuWrapper.CriarLista(Singleton<LancamentoSiatuBLL>.Instance.
                        GetLancamentosDividasTributariasPorPessoaImovel(idPessoa: pessoa.Id, idsTributo: tributos).ToList(), dataVencimento);
                    break;
                case "numcad":
                    int idImovel = Singleton<ViImovelBLL>.Instance.RetornaIdImovelNumCadastro(parameters.First());
                    lancamentos = LancamentoSiatuWrapper.CriarLista(
                        Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosDividasTributariasPorPessoaImovel(idImovel: idImovel, idsTributo: tributos), dataVencimento);
                    VerificaPessoaSemCPFCNPJ(idImovel);
                    break;
            }

            arrayJson = JArray.Parse(JsonConvert.SerializeObject(lancamentos));
            cbBuscarLancamentos.JSProperties["cpPesquisa"] = e.Parameter;
            cbBuscarLancamentos.JSProperties["cpPessoaSemCPFCNPJ"] = (Boolean)Session["PessoaSemCPFCNPJ"];

            e.Result = arrayJson.Any() ? arrayJson.ToString() : string.Empty;
        }

        protected void gdvLancamentos_BeforePerformDataSelect(object sender, EventArgs e)
        {
            if (cbxTributos.Value != null && hfLancamentos.Contains("lancamentos"))
            {
                gdvLancamentos.DataSource = JsonConvert.DeserializeObject<IList<LancamentoSiatuWrapper>>(hfLancamentos["lancamentos"].ToString()).
                    Where(l => l.LancamentoSiatu.Tributo.Id.Equals((int)cbxTributos.Value));
            }
        }

        protected void cbxTributos_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (hfLancamentos.Contains("lancamentos") && !string.IsNullOrWhiteSpace(hfLancamentos["lancamentos"].ToString()))
            {
                IList<LancamentoSiatuWrapper> lancamentos =
                    JsonConvert.DeserializeObject<IList<LancamentoSiatuWrapper>>(hfLancamentos["lancamentos"].ToString());
                //AQUI PODE VIR VÁRIOS TRIBUTOS IGUAIS, ENTÃO FAZ UM "DISTINCT" PELO GROUP BY E DEPOIS PEGA SÓ OS OBJETOS TRIBUTOS
                cbxTributos.DataSource = lancamentos.Select(l => l.LancamentoSiatu.Tributo).GroupBy(t => t.Id).Select(g => g.FirstOrDefault()).ToList();
                cbxTributos.DataBind();
            }
        }

        protected void gdvLancamentos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            LancamentoSiatuWrapper lancWrapper = gdvLancamentos.GetRow(e.ListSourceRowIndex) as LancamentoSiatuWrapper;
            if (e.Column.FieldName.Equals("CONTRIBUINTE_CADASTRO"))
            {
                e.Value = "Valor não encontrado";
                if (lancWrapper != null)
                {
                    e.Value = lancWrapper.ContribuinteNumeroCadastro;
                }
            }
            else if (e.Column.FieldName.Equals("SALDO_TOTAL"))
            {
                if (lancWrapper == null)
                {
                    return;
                }
                e.Value = lancWrapper.SaldoDevedor;
            }
            else if (e.Column.FieldName.Equals("DATA_ACEITE"))
            {
                if (lancWrapper != null)
                {
                    e.Value = lancWrapper.LancamentoSiatu.DataAceite.HasValue ?
                        lancWrapper.LancamentoSiatu.DataAceite.Value : lancWrapper.LancamentoSiatu.DataEmissao;
                }
            }
        }

        protected void btnEmitirGuia_Init(object sender, EventArgs e)
        {
            ASPxButton btn = sender as ASPxButton;
            GridViewDataItemTemplateContainer cont = btn.NamingContainer as GridViewDataItemTemplateContainer;

            LancamentoSiatuWrapper lancWrapper = cont.Grid.GetRow(cont.ItemIndex) as LancamentoSiatuWrapper;

            if (lancWrapper != null)
            {
                LancamentoSiatuCDL lanc = lancWrapper.LancamentoSiatu;
                //motivos de enviado cartorio, protesto, ajuizado não deve ser emitida a guia
                if (lanc.LancamentoSituacaoMotivo.Id.EqualsIn(322, 342, 341, 321, 383, 382, 381, 3, 121, 8))
                {
                    btn.ToolTip = "Você deverá comparecer à Prefeitura para emitir esta guia";
                    btn.ClientEnabled = false;
                }
                else if (lancWrapper.Parcelas != null && lancWrapper.Parcelas.Any())
                //(lanc.LancamentoSituacaoMotivo.Id.Equals(8) || lanc.Tributo.Id.EqualsIn(1, 3, 16)) //IPTU, ISS/TLL, ISS NOTIFICAÇÃO
                {
                    btn.ToolTip = "Para emitir este lançamento expanda esta linha";
                    btn.ClientEnabled = false;
                }
                //Situações em que não poderão ser emitidas as guias
                else
                {
                    if (lanc.Tributo.Id.Equals(26))
                    {
                        btn.ClientSideEvents.Click = "function(s, e) {{ window.open(' https://nfse.blumenau.sc.gov.br/contrib/Account/Login', '_blank'); }";
                    }
                    else
                    {
                        /* btn.ClientSideEvents.Click =
                             string.Format(@"function(s, e) {{ {0}.PerformCallback('{1}'); }}", cbEmitirGuia.ClientInstanceName, lanc.Id);*/
                    }
                }
            }
        }

        DateTime GetDataVencimento(DateTime? dataReferencia = null)
        {
            DateTime dataVenc = dataReferencia.HasValue ? dataReferencia.Value : DateTime.Now;

            //if (dataVenc.AddDays(30).Year > DateTime.Now.Year)
            //{
            //    dataVenc = new DateTime(DateTime.Now.Year, 12, 31);
            //    while (dataVenc.DayOfWeek.EqualsIn(DayOfWeek.Sunday, DayOfWeek.Saturday))
            //    {
            //        dataVenc = dataVenc.AddDays(-1);
            //    }
            //}
            //else
            //{
            //    dataVenc = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dataVenc.AddDays(30));
            //}

            return dataVenc;
        }

        protected void cbEmitirGuia_Callback(object source, CallbackEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.Parameter)) { e.Result = "Guia não gerada. Não foi enviado nenhum lançamento para geração da guia!"; return; }
            ITransaction trans = Singleton<GuiaBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                int? idContador = Singleton<PessoaLogada>.Instance.RetornaIdPessoaContadorLogado();
                idContador = idContador.Value.Equals(0) ? null : idContador;

                int? idPessoaLogada = null;
                ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoaLogada != null) { idPessoaLogada = pessoaLogada.Id; }

                int? idUsuarioSiatuPraca = Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado();
                idUsuarioSiatuPraca = idUsuarioSiatuPraca.Value.Equals(0) ? null : idUsuarioSiatuPraca;

                string nomePessoaLogada = "";
                if (idContador != null)
                    nomePessoaLogada = "Contador : " + Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador).Nome;
                else if (idUsuarioSiatuPraca != null)
                    nomePessoaLogada = "Praça : " + Singleton<UsuarioBLL>.Instance.SelectByKey(idUsuarioSiatuPraca).Nome;

                LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(int.Parse(e.Parameter));
                GuiaCDL guia = new GuiaCDL();
                guia.DataGeracao = DateTime.Now;
                guia.Observacoes = "EMISSÃO DE GUIAS ATUALIZADAS DO EXERCÍCIO | PORTAL DO CIDADÃO";
                Singleton<GuiaBLL>.Instance.Insert(guia);

                DateTime dataVenc = GetDataVencimento();

                RetornaValoresDA valores = new RetornaValoresDA();
                valores.CarregaValoresDaPorLancamento(lanc.Id, lanc.IdTributo.Value, dataVenc.ToShortDateString());

                GuiaLancamentoCDL guiaLanc = new GuiaLancamentoCDL();
                guiaLanc.Guia = guia;
                guiaLanc.JurosDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(valores.Juros + valores.JurosFiscais, DateTime.Now.Year), 6);
                guiaLanc.MultaDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(valores.Multa + valores.MultaInfracao, DateTime.Now.Year), 6);
                guiaLanc.Desconto = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(valores.Desconto, DateTime.Now.Year), 6); ;
                guiaLanc.VlrPrincipal = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(valores.Principal, DateTime.Now.Year), 6);
                guiaLanc.VlrTotal = (guiaLanc.VlrPrincipal + guiaLanc.JurosDa + guiaLanc.MultaDa) - guiaLanc.Desconto;
                guiaLanc.Percentual = 100;
                guiaLanc.Lancamento = lanc;
                Singleton<GuiaLancamentoBLL>.Instance.Insert(guiaLanc);

                string retorno = Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(null, dataVenc, guia.Id, lanc.IdTributo,
                    lanc.Pessoa != null ? (int?)lanc.Pessoa.Id : null, lanc.IdImovel, 1, "N", true, idUsuarioSiatuPraca, 2, 0, trans);
                int idDocArrecadacao;
                if (!int.TryParse(retorno, out idDocArrecadacao))
                {
                    throw new Exception(retorno);
                }

                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lanc.Tributo, DateTime.Now.Year);
                string lg = paransBanco.Banco.Sigla + ".JPG";
                string s = Server.MapPath("~\\Images\\" + lg);

                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                Session["ImagemBoleto"] = logo;
                Session["LancamentoBoleto"] = lanc;
                Session["LancamentosGuia"] = new List<DaParcelamentoCDL.Lancamento> { 
                    new DaParcelamentoCDL.Lancamento { Data = lanc.DataEmissao, Desconto = (decimal)valores.Desconto, 
                        Exercicio = lanc.DataEmissao.Year, IdLancamento = lanc.Id, 
                        Juros = (decimal)(valores.Juros + valores.JurosFiscais), Multa = (decimal)(valores.Multa + valores.MultaInfracao), 
                        PrincAtualizado = (decimal)valores.Principal, 
                        Total = (decimal)Singleton<UfirBLL>.Instance.ConverteUfirParaReal(guiaLanc.VlrTotal, DateTime.Now.Year) } };
                Session["TributoBoleto"] = lanc.Tributo;
                Session["DocBoleto"] = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacao); ;
                Session["ParcelamentoBoleto"] = null;
                Session["ParcelaSelecionada"] = "1";
                Session["tipoDocumento"] = "guia_recolhimentoDA";
                Session["TituloGuia"] = "GUIA RECOLHIMENTO";

                //cbEmitirGuia.JSProperties["cpEmitirGuia"] = true;
                trans.Rollback();
                e.Result = "A guia foi emitida com sucesso!";
            }
            catch (Exception ex)
            {
                trans.Rollback();
                LogToken lt = Global.Log(ex);
                Global.Log("Erro na emissao de guia do portal", ex);
                e.Result = "Ocorreu um erro ao emitir a guia.<br /><br />Código do erro: " + lt.Token;
            }

        }

        class ParcelaWrapper
        {
            public DateTime? DataPagamento { get; set; }
            public double ValorOriginal { get; set; }
            public double ValorDevido { get; set; }
            public double ValorPago { get; set; }
            public DateTime DataVencimento { get; set; }
            public int Id { get; set; }
            public int NroParcela { get; set; }
            public double SaldoAtualizado { get; set; }
            public double Juros { get; set; }
            public double Multa { get; set; }
            public double Total { get; set; }
            public int TipoParcela { get; set; }
        }

        class ParcelaUnificada
        {
            public int IdParcela { get; set; }
            public int NroParcela { get; set; }
        }

        enum Tributo
        {
            IPTU = 1,
            ISSTLL = 3,
            //ITBI = 22
        }

        class LancamentoSiatuWrapper
        {
            public static IList<LancamentoSiatuWrapper> CriarLista(IList<LancamentoSiatuCDL> lancamentos, DateTime dataVencimento)
            {
                IList<LancamentoSiatuWrapper> lancsWrapper = new List<LancamentoSiatuWrapper>();
                if (lancamentos != null)
                {
                    //Primeiro filtra para tributos que só podem emitir no exerício atual
                    foreach (LancamentoSiatuCDL lanc in lancamentos.Where(l =>
                        !l.Tributo.Id.EqualsIn((int)Tributo.IPTU, (int)Tributo.ISSTLL) ? true : l.Exercicio.Equals(DateTime.Now.Year)))
                    {
                        LancamentoSiatuWrapper lancWrapper = new LancamentoSiatuWrapper(lanc);
                        if (lanc.IdImovel.HasValue)
                        {
                            lancWrapper.ContribuinteNumeroCadastro =
                                Singleton<ViImovelBLL>.Instance.SelecaoPorAtributo(lanc.IdImovel.Value, "NumeroCadastro", ViImovelBLL.NomeClasse()).ToString();
                        }
                        else if (lanc.IdPessoa.HasValue)
                        {
                            lancWrapper.ContribuinteNumeroCadastro =
                                Singleton<PessoaBLL>.Instance.SelecaoPorAtributo(lanc.IdPessoa.Value, "Nome", PessoaBLL.NomeClasse()).ToString();
                        }
                        else if (lanc.IdTaxa.HasValue)
                        {
                            ViLancamentoTaxaCDL lancTaxa = Singleton<ViLancamentoTaxaBLL>.Instance.RetornaLancamentoTaxaPorIdLancamento(lanc.Id);
                            if (lancTaxa != null && lancTaxa.IdPessoa > 0)
                            {
                                lancWrapper.ContribuinteNumeroCadastro =
                                    Singleton<PessoaBLL>.Instance.SelecaoPorAtributo(lancTaxa.IdPessoa, "Nome", PessoaBLL.NomeClasse()).ToString();
                            }
                            else
                            {
                                ProcessoCDL processoTaxa = Singleton<ProcessoBLL>.Instance.RetornarProcessoPorTaxa(lanc.IdTaxa.Value);
                                if (processoTaxa != null)
                                {
                                    lancWrapper.ContribuinteNumeroCadastro = Singleton<PessoaBLL>.Instance.SelecaoPorAtributo(
                                        processoTaxa.IdPessoa, "Nome", PessoaBLL.NomeClasse()).ToString();
                                }
                            }
                        }

                        IList<ParcelaCDL> parcelas = Singleton<ParcelaBLL>.Instance.GetParcelasEmAbertoPorLancamento(lanc.Id);
                        lancWrapper.Parcelas = new List<ParcelaWrapper>();
                        double saldoTotalAtualizado = 0;


                        if (parcelas != null && parcelas.Any())
                        {
                            ParcelaCDL parcela = parcelas.FirstOrDefault(p => p.DataPagamento == null);
                            DateTime dataGeracaoCarne = parcela == null ? parcelas.First().DataVencimento : parcela.DataVencimento;

                            foreach (ParcelaCDL parcSiatu in parcelas)
                            {
                                /* if (parcSiatu.NroParcela.Equals(0) && parcSiatu.DataVencimento < DateTime.Now)
                                 {
                                     continue;
                                 }*/

                                double saldoAtualizado = Singleton<ParcelaBLL>.Instance.GetSaldoParcelaUfir(parcSiatu.Id);

                                if (saldoAtualizado <= 0)
                                {
                                    continue;
                                }

                                ParcelaWrapper parcWrapper = new ParcelaWrapper();
                                parcWrapper.DataVencimento = parcSiatu.DataVencimento;
                                parcWrapper.Id = parcSiatu.Id;
                                parcWrapper.TipoParcela = parcSiatu.TipoParcela.Value;
                                parcWrapper.NroParcela = parcSiatu.NroParcela;


                                parcWrapper.Juros = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                                    Singleton<ParcelaBLL>.Instance.calculaJurosParcela(lanc.Tributo.Id, dataVencimento,
                                    parcSiatu.DataVencimento, saldoAtualizado), dataGeracaoCarne.Year);

                                parcWrapper.Multa = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                                         Singleton<ParcelaBLL>.Instance.calculaMultaParcela(lanc.Tributo.Id, dataVencimento, parcSiatu.DataVencimento,
                                         saldoAtualizado), dataGeracaoCarne.Year);

                                parcWrapper.SaldoAtualizado = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                                    saldoAtualizado + Singleton<Correcao>.Instance.GetCorrecao(
                                    dataVencimento, parcSiatu.DataVencimento, saldoAtualizado), dataGeracaoCarne.Year);

                                parcWrapper.Total = parcWrapper.SaldoAtualizado + parcWrapper.Juros + parcWrapper.Multa;

                                if (parcSiatu.DataPagamento.HasValue)
                                {
                                    parcWrapper.DataPagamento = parcSiatu.DataPagamento;
                                    parcWrapper.ValorOriginal = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(parcSiatu.ValorParcela, dataGeracaoCarne.Year);
                                    parcWrapper.ValorPago =
                                        Singleton<UfirBLL>.Instance.ConverteUfirParaReal(parcSiatu.ValorAutenticado.Value, dataGeracaoCarne.Year);
                                    parcWrapper.ValorDevido = parcWrapper.ValorOriginal + parcWrapper.SaldoAtualizado;
                                }

                                lancWrapper.Parcelas.Add(parcWrapper);

                                //Somar as parcelas normais (!= 1) e não somar as cotas unicas (1) por conta da regra de negócios
                                if (parcWrapper.TipoParcela != 1)
                                {
                                    saldoTotalAtualizado += parcWrapper.SaldoAtualizado;
                                }
                                //else if (parcWrapper.DataVencimento >= Convert.ToDateTime(DateTime.Now.ToShortDateString()))
                                //{
                                //    saldoTotalAtualizado += parcWrapper.SaldoAtualizado;
                                //}

                            }

                            lancWrapper.SaldoDevedor = saldoTotalAtualizado;
                            //lancWrapper.SaldoDevedor = lancWrapper.Parcelas.Sum(p => p.SaldoAtualizado);
                        }
                        else
                        {
                            RetornaValoresDA valores = new RetornaValoresDA();
                            valores.CarregaValoresDaPorLancamento(lanc.Id, lanc.Tributo.Id, dataVencimento.ToShortDateString());
                            lancWrapper.SaldoDevedor = valores.Total;
                        }
                        lancsWrapper.Add(lancWrapper);
                    }
                }
                return lancsWrapper;
            }
            public LancamentoSiatuWrapper(LancamentoSiatuCDL lancamento)
            {
                this.LancamentoSiatu = lancamento;
            }

            public LancamentoSiatuCDL LancamentoSiatu { get; set; }
            public IList<ParcelaWrapper> Parcelas { get; set; }
            public double SaldoDevedor { get; set; }
            public string ContribuinteNumeroCadastro { get; set; }
        }

        protected void gdvParcelasAbertas_BeforePerformDataSelect(object sender, EventArgs e)
        {
            try
            {
                ASPxGridView grid = sender as ASPxGridView;
                gdvParcelasExpandido = grid;
                LancamentoSiatuWrapper lanc =
                    gdvLancamentos.GetRow(gdvLancamentos.FindVisibleIndexByKeyValue(grid.GetMasterRowKeyValue())) as LancamentoSiatuWrapper;
                grid.SettingsBehavior.AllowSelectSingleRowOnly = false;
                if (hfParcelas.Contains("tipoDocumento"))
                {
                    /*if (hfParcelas["tipoDocumento"].Equals("C"))
                    {
                        grid.SettingsBehavior.AllowSelectSingleRowOnly = true;
                        grid.DataSource = lanc.Parcelas.Where(p => p.DataPagamento == null).ToList();
                    }
                    else
                    {
                        grid.DataSource = lanc.Parcelas.Where(p => p.DataPagamento == null).ToList();
                    }*/
                    //var MaisParcelas = lanc.Parcelas.Where(p => p.DataPagamento == null && p.NroParcela > 0).ToList() ;
                    // Osvaldo

                    //Aqui é onde irá retornar as parcelas ao selecionar tributo. Cotas unicas, parcelas...
                    //MaisParcelas contera apenas as parcelas normais. Depois é adicionado as cotas unicas
                    var MaisParcelas = lanc.Parcelas.Where(p => p.NroParcela < 0 && Singleton<ParcelaBLL>.Instance.GetSaldoParcelaUfir(p.Id) > 0).ToList();
                    if ((lanc.LancamentoSiatu.Tributo.Id == 1) && (lanc.LancamentoSiatu.ValorLancamento < 9.467693))
                    {
                        MaisParcelas = lanc.Parcelas.Where(p =>
                            p.DataVencimento > DateTime.Parse("10/03/" + DateTime.Now.Year.ToString()) && p.NroParcela == 0 && Singleton<ParcelaBLL>.Instance.GetSaldoParcelaUfir(p.Id) > 0).ToList();
                    }
                    if ((lanc.LancamentoSiatu.Tributo.Id == 1) && (lanc.LancamentoSiatu.ValorLancamento > 9.467693))
                    {
                        MaisParcelas = lanc.Parcelas.Where(p => p.DataPagamento == null && p.NroParcela > 0).ToList();
                    }
                    if ((lanc.LancamentoSiatu.Tributo.Id != 1) && (lanc.LancamentoSiatu.Tributo.Id != 3)) { MaisParcelas = lanc.Parcelas.Where(p => p.NroParcela >= 0 && Singleton<ParcelaBLL>.Instance.GetSaldoParcelaUfir(p.Id) > 0).ToList(); }
                    if (lanc.LancamentoSiatu.Tributo.Id == 3) { MaisParcelas = lanc.Parcelas.Where(p => p.NroParcela > 0 && Singleton<ParcelaBLL>.Instance.GetSaldoParcelaUfir(p.Id) > 0).ToList(); }

                    //Pegar todos as cotas unicas não pagas
                    var todasCotasUnicas = lanc.Parcelas.Where(p => (p.DataPagamento == null && p.NroParcela == 0));

                    //Pegar somente as cotas unicas que nao estão vencidas
                    //Parcela.DataVencimento = 14/02/2022 00:00 portanto, Date.Now = 14/02/2022 14:23, logo nao pega as que vence hoje.
                    //DateTime.Now.ToShortDateString() faz com que o DateTime.Now vire 14/02/2022 00:00
                    DateTime dataAtualSemHoras = Convert.ToDateTime(DateTime.Now.ToShortDateString());

                    var cotasUnicasNaoVencidas = todasCotasUnicas.Where(p => (p.DataVencimento >= dataAtualSemHoras) && (lanc.LancamentoSiatu.Tributo.Id != 3));
                    if (cotasUnicasNaoVencidas.Count() > 0)
                        MaisParcelas.AddRange(cotasUnicasNaoVencidas);
                    else
                    {
                        // alteração erro de valores no grid
                        // quando é tipo PJ, não estava aparecendo os valores no grid se tinha somente cota única
                        // tipoPessoa -> 1-Pessoa física  2-Pessoa jurídica  3-Contribuinte Pessoa Física  4-Contribuinte Pessoa Jurídica
                        int? tipoPessoa = (int?) Session["TipoPessoa"];
                        if (tipoPessoa != null && (tipoPessoa == 4 || tipoPessoa == 2))
                        {
                            MaisParcelas.AddRange(todasCotasUnicas);
                        }
                    }

                    if (MaisParcelas.Count() > 0)
                        grid.DataSource = MaisParcelas.OrderBy(x => x.NroParcela);


                    //int MaxIdParcelUnica = 0;
                    //if (ParcelaUnica.Count() > 0)
                    //    MaxIdParcelUnica = ParcelaUnica.Max(p => p.Id);


                    //if (MaisParcelas.Count() > 0)
                    //{
                    //    MaisParcelas.AddRange(ParcelaUnica);
                    //    grid.DataSource = MaisParcelas.OrderBy(x => x.NroParcela);
                    //}
                    //else
                    //{
                    //    grid.DataSource = lanc.Parcelas.Where(p => p.Id == MaxIdParcelUnica).ToList();
                    //}
                }
            }
            catch (Exception)
            {

            }
        }

        protected void gdvLancamentos_DetailRowGetButtonVisibility(object sender, ASPxGridViewDetailRowButtonEventArgs e)
        {
            LancamentoSiatuWrapper lanc = gdvLancamentos.GetRow(e.VisibleIndex) as LancamentoSiatuWrapper;
            if (lanc == null) { return; }
            //Situações em que não poderão ser emitidas as guias
            if (lanc.LancamentoSiatu.LancamentoSituacaoMotivo.Id.EqualsIn(322, 342, 341, 321, 383, 382, 381, 3, 121, 6))
            {
                e.ButtonState = GridViewDetailRowButtonState.Hidden;
            }
        }

        protected void gdvLancamentos_DetailRowExpandedChanged(object sender, ASPxGridViewDetailRowEventArgs e)
        {
            if (!e.Expanded)
            {
                return;
            }
            ASPxButton btnEmitirGuia = gdvLancamentos.FindRowCellTemplateControl(e.VisibleIndex,
                gdvLancamentos.Columns["colGuia"] as GridViewDataColumn, "btnEmitirGuia") as ASPxButton;
            if (btnEmitirGuia == null)
            {
                return;
            }
            //Situação para quando expandir não exibir os componentes de parcelas
            if (btnEmitirGuia.ClientEnabled)
            {
                gdvLancamentos.FindDetailRowTemplateControl(e.VisibleIndex, "dtVencimento").NamingContainer.Controls.Clear();
            }
        }

        ASPxGridView gdvParcelasExpandido;
        protected void cbEmitirParcelasGuia_Callback(object source, CallbackEventArgs e)
        {
            if ((Boolean)Session["PessoaSemCPFCNPJ"])
            {
                return;
            }

            if (gdvParcelasExpandido == null)
            {
                return;
            }

            try
            {
                LancamentoSiatuWrapper lanc =
                    gdvLancamentos.GetRow(gdvLancamentos.FindVisibleIndexByKeyValue(gdvParcelasExpandido.GetMasterRowKeyValue())) as LancamentoSiatuWrapper;

                IList<int> idsParcelas = gdvParcelasExpandido.GetSelectedFieldValues("Id").Select(Convert.ToInt32).ToList();
                IList<ParcelaWrapper> parcelasNaoSelecionadas = lanc.Parcelas.Where(p => !p.Id.EqualsIn(idsParcelas.ToArray())).ToList();

                string tipoDocumento = hfParcelas["tipoDocumento"].ToString();

                //No siatu o valor mínimo do boleto é 5 reais
                //Então não deve ser permitido gerar boleto menor que 5 reais
                /*if (parcelasNaoSelecionadas.Any(p => Math.Round(p.Total, 2) < 5))
                {
                    if (tipoDocumento.Equals("G"))
                    {
                        cbEmitirParcelasGuia.JSProperties["cpExibirAviso"] = true;
                        e.Result = "Para emissão da guia, as parcelas menores de R$5,00 deverão ser selecionadas.";
                        return;
                    }
                }*/

                IList<ParcelaWrapper> parcelasSelecionadas = lanc.Parcelas.Where(p => p.Id.EqualsIn(idsParcelas.ToArray())).ToList();

                string numParcelas = string.Join(",", gdvParcelasExpandido.GetSelectedFieldValues("NroParcela"));

                DateTime dataVencimento = GetDataVencimento();
                if (hfParcelas.Contains("tipoDocumento") && hfParcelas["tipoDocumento"].Equals("C"))
                {
                    DateTime vencParc = (DateTime)gdvParcelasExpandido.GetRowValuesByKeyValue(idsParcelas.First(), "DataVencimento");
                    if (vencParc <= DateTime.Now.Date)
                    {
                        dataVencimento = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(DateTime.Now.AddDays(1));
                    }
                }
                else
                {
                    ASPxDateEdit dtVencimento = gdvLancamentos.FindDetailRowTemplateControl(
                        gdvLancamentos.FindVisibleIndexByKeyValue(gdvParcelasExpandido.GetMasterRowKeyValue()), "dtVencimento") as ASPxDateEdit;
                    dataVencimento = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dtVencimento.Date);
                }

                int? idContador = Singleton<PessoaLogada>.Instance.RetornaIdPessoaContadorLogado();
                idContador = idContador.Value.Equals(0) ? null : idContador;

                int? idPessoaLogada = null;
                ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoaLogada != null) { idPessoaLogada = pessoaLogada.Id; }

                LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.LancamentoSiatu.Id);
                IList<DocArrecadacaoCDL> listaDocArrecadacao = null;

                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);

                string lg = paransBanco.Banco.Sigla + ".JPG";
                string s = Server.MapPath("~\\Images\\" + lg);

                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                Session["tipoDocumento"] = "carne";
                if (tipoDocumento.Equals("G"))
                {
                    Session["tipoDocumento"] = "guia_recolhimento";
                    numParcelas = "1";
                }

                Session["NroParcelas"] = numParcelas;
                Session["ParcelaSelecionada"] = numParcelas;
                Session["ParansBanco"] = paransBanco;
                if (lancamento.Tributo.EhDividaAtiva)
                {
                    ParcelaCDL parcRef = Singleton<ParcelaBLL>.Instance.SelectByKey(idsParcelas.First());
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaDA(
                        idContador.HasValue ? idContador.Value : idPessoaLogada.HasValue ? idPessoaLogada.Value :
                        lancamento.Pessoa != null ? lancamento.Pessoa.Id : 0,
                            string.Join(",", idsParcelas), lancamento.Tributo.Id, dataVencimento.Date, 3, parcRef.IdDaParcelamento.Value,
                            Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

                    Session["ImagemBoleto"] = logo;
                    Session["LancamentoBoleto"] = lancamento;
                    Session["TributoBoleto"] = lancamento.Tributo;
                    Session["DocBoleto"] = doc;
                    Session["ParcelamentoBoleto"] = null;

                    Session["Cadastros"] =
                        Singleton<ViLancamentoCarneBLL>.Instance.RetornaNumCadastrodoDaParcelamento(parcRef.IdDaParcelamento.Value, lancamento.Tributo.Id);

                    if (hfParcelas["tipoDocumento"].Equals("C"))
                    {
                        Session["ParcelamentoBoleto"] = Singleton<DaParcelamentoBLL>.Instance.SelectByKey(parcRef.IdDaParcelamento.Value);
                        Session["ParcelaSelecionada"] = idsParcelas.First();
                        Session["ListaExercicios"] = lancamento.Exercicio.ToString();
                    }
                    else
                    {
                        Session["TituloGuia"] = "GUIA RECOLHIMENTO - PARCELAMENTO";
                    }
                }
                else
                {
                    listaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(lancamento,
                       idContador.HasValue ? idContador.Value : idPessoaLogada.HasValue ? idPessoaLogada.Value :
                       lancamento.Pessoa != null ? lancamento.Pessoa.Id : 0,
                       "EMISSAO DE " + lancamento.Tributo.Sigla, idsParcelas, dataVencimento.ToShortDateString(),
                       hfParcelas["tipoDocumento"].Equals("C") ? 0 : 1, Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(),
                       DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

                    if (listaDocArrecadacao != null)
                    {

                        Session["ImagemBoleto"] = logo;
                        Session["LancamentoBoleto"] = lancamento;
                        Session["TributoBoleto"] = lancamento.Tributo;
                        Session["DocBoleto"] = listaDocArrecadacao.FirstOrDefault();
                        Session["ParcelamentoBoleto"] = null;

                        //ViLancamentoCarneCDL lancCarne = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(lancamento.Id);
                        if (lancamento.IdImovel.HasValue)
                        {
                            Session["Cadastros"] =
                                Convert.ToString(Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(lancamento.IdImovel.ToString()).NumeroCadastro) ?? string.Empty;
                            //Convert.ToString(Singleton<ViImovelBLL>.Instance.SelectByKey(lancamento.IdImovel.Value).NumeroCadastro) ?? string.Empty;
                            //Singleton<ViLancamentoCarneBLL>.Instance.RetornaNumCadastrdoLancamentoCarneIdCarneTributo(lancCarne.Id, lancCarne.IdTributo);
                        }
                    }
                }

                GuiaRecolhimento gr = new GuiaRecolhimento();
                DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
                LancamentoCDL Listalancamentos = lancamento;
                gr.Carne = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(Listalancamentos.Id);
                gr.Parcelas = Singleton<ParcelaDocArrecadacaoBLL>.Instance.retornaParcelasDocArrecadacao(da.Id);
                gr.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;
                gr.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
                gr.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
                gr.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
                gr.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
                gr.Titulo = (Session["TituloGuia"] as string);
                gr.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);

                gr.GerarRelatorio();

                MemoryStream mem = new MemoryStream();
                gr.ExportToPdf(mem);
                byte[] rel = mem.ToArray();

                // Osvaldo
                Response.Buffer = true;
                Response.Clear();

                //Response.ContentType = "text/pdf";
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                Response.BinaryWrite(rel);
                Response.Flush();

                //Response.Close();
                Response.End();
                //HttpContext.Current.ApplicationInstance.CompleteRequest();

                //cbEmitirParcelasGuia.JSProperties["cpEmitirParcelaGuia"] = true;
                e.Result = "A guia foi emitida com sucesso!";
            }
            catch (Exception ex)
            {
                LogToken lt = Global.Log(ex);
                e.Result = "Ocorreu um erro ao emitir a guia.<br /><br />Código do erro: " + lt.Token;
            }
        }


        protected void lnkSaldoAtualizadoParcela_Init(object sender, EventArgs e)
        {
            ASPxHyperLink lnk = sender as ASPxHyperLink;
            GridViewDataItemTemplateContainer cont = lnk.NamingContainer as GridViewDataItemTemplateContainer;

            ParcelaWrapper parc = cont.Grid.GetRow(cont.ItemIndex) as ParcelaWrapper;
            if (parc != null)
            {

                lnk.ClientVisible = parc.DataPagamento.HasValue;

                lnk.ClientSideEvents.Click = string.Format(@"function(s, e) {{
                                                            __ppcDetalhesSaldoParcela.PerformCallback({0});
                                                            __ppcDetalhesSaldoParcela.ShowAtElement(s.GetMainElement());
                                                        }}", cont.ItemIndex);
            }
        }

        protected void ppcDetalhesSaldoParcela_WindowCallback(object source, PopupWindowCallbackArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.Parameter)) { return; }
            ParcelaWrapper parc = gdvParcelasExpandido.GetRow(int.Parse(e.Parameter)) as ParcelaWrapper;

            txtValorParcela.Text = parc.ValorOriginal.ToString("C");
            txtValorPago.Text = parc.ValorPago.ToString("C");
            txtDataPagamento.Text = parc.DataPagamento.Value.ToShortDateString();
            txtValorDevido.Text = parc.ValorDevido.ToString("C");
        }


        protected void lblSaldoAtualizadoParcela_Init(object sender, EventArgs e)
        {
            ASPxLabel lbl = sender as ASPxLabel;
            GridViewDataItemTemplateContainer cont = lbl.NamingContainer as GridViewDataItemTemplateContainer;

            ParcelaWrapper parc = cont.Grid.GetRow(cont.ItemIndex) as ParcelaWrapper;
            if (parc != null)
                lbl.ClientVisible = !parc.DataPagamento.HasValue;
        }

        protected void gdvParcelasAbertas_CustomSummaryCalculate(object sender, DevExpress.Data.CustomSummaryEventArgs e)
        {
            if (!e.SummaryProcess.Equals(CustomSummaryProcess.Calculate))
            {
                return;
            }
            ASPxSummaryItem item = e.Item as ASPxSummaryItem;
            ParcelaWrapper parcela = (sender as ASPxGridView).GetRow(e.RowHandle) as ParcelaWrapper;
            if (parcela == null)
            {
                return;
            }
            switch (item.FieldName)
            {
                case "SaldoAtualizado":
                    e.TotalValue = Convert.ToDouble(e.TotalValue) + (parcela.NroParcela > 0 ? parcela.SaldoAtualizado : 0);
                    break;
                case "Juros":
                    e.TotalValue = Convert.ToDouble(e.TotalValue) + (parcela.NroParcela > 0 ? parcela.Juros : 0);
                    break;
                case "Multa":
                    e.TotalValue = Convert.ToDouble(e.TotalValue) + (parcela.NroParcela > 0 ? parcela.Multa : 0);
                    break;
                case "Total":
                    e.TotalValue = Convert.ToDouble(e.TotalValue) + (parcela.NroParcela > 0 ? parcela.Total : 0);
                    break;
            }
        }

        protected void gdvLancamentos_DataBound(object sender, EventArgs e)
        {
            if (gdvLancamentos.VisibleRowCount > 0)
            {
                gdvLancamentos.DetailRows.ExpandRow(0);
            }

        }

        protected void btnEmitirGuiaParcelas_Click(object sender, EventArgs e)
        {
            // Osvaldo - Verdadeiro
            if ((Boolean)Session["PessoaSemCPFCNPJ"])
            {
                return;
            }

            if (gdvParcelasExpandido == null)
            {
                return;
            }

            try
            {
                LancamentoSiatuWrapper lanc =
                    gdvLancamentos.GetRow(gdvLancamentos.FindVisibleIndexByKeyValue(gdvParcelasExpandido.GetMasterRowKeyValue())) as LancamentoSiatuWrapper;

                IList<int> idsParcelas = gdvParcelasExpandido.GetSelectedFieldValues("Id").Select(Convert.ToInt32).ToList();
                IList<ParcelaWrapper> parcelasNaoSelecionadas = lanc.Parcelas.Where(p => !p.Id.EqualsIn(idsParcelas.ToArray())).ToList();

                string tipoDocumento = hfParcelas["tipoDocumento"].ToString();

                //No siatu o valor mínimo do boleto é 5 reais
                //Então não deve ser permitido gerar boleto menor que 5 reais
                /*if (parcelasNaoSelecionadas.Any(p => Math.Round(p.Total, 2) < 5))
                {
                    if (tipoDocumento.Equals("G"))
                    {
                        cbEmitirParcelasGuia.JSProperties["cpExibirAviso"] = true;
                        e.Result = "Para emissão da guia, as parcelas menores de R$5,00 deverão ser selecionadas.";
                        return;
                    }
                }*/

                IList<ParcelaWrapper> parcelasSelecionadas = lanc.Parcelas.Where(p => p.Id.EqualsIn(idsParcelas.ToArray())).ToList();

                string numParcelas = string.Join(",", gdvParcelasExpandido.GetSelectedFieldValues("NroParcela"));

                DateTime dataVencimento = GetDataVencimento();
                if (hfParcelas.Contains("tipoDocumento") && hfParcelas["tipoDocumento"].Equals("C"))
                {
                    DateTime vencParc = (DateTime)gdvParcelasExpandido.GetRowValuesByKeyValue(idsParcelas.First(), "DataVencimento");
                    if (vencParc <= DateTime.Now.Date)
                    {
                        dataVencimento = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(DateTime.Now.AddDays(1));
                    }
                }
                else
                {
                    ASPxDateEdit dtVencimento = gdvLancamentos.FindDetailRowTemplateControl(
                        gdvLancamentos.FindVisibleIndexByKeyValue(gdvParcelasExpandido.GetMasterRowKeyValue()), "dtVencimento") as ASPxDateEdit;
                    dataVencimento = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dtVencimento.Date);
                }

                int? idContador = Singleton<PessoaLogada>.Instance.RetornaIdPessoaContadorLogado();
                idContador = idContador.Value.Equals(0) ? null : idContador;

                int? idPessoaLogada = null;
                ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoaLogada != null) { idPessoaLogada = pessoaLogada.Id; }

                LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.LancamentoSiatu.Id);
                IList<DocArrecadacaoCDL> listaDocArrecadacao = null;

                //Prioridade de usuaios passados pra criação do boleto
                // 1° Pessoa logada/ empresa
                // 2° Pessoa do lancamento
                // 3° Contador
                if (lancamento.Tributo.EhDividaAtiva)
                {
                    ParcelaCDL parcRef = Singleton<ParcelaBLL>.Instance.SelectByKey(idsParcelas.First());
                    listaDocArrecadacao.Add(Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaDA(
                        idPessoaLogada.HasValue ? idPessoaLogada.Value : lancamento.Pessoa != null ? lancamento.Pessoa.Id : idContador.HasValue ? idContador.Value : 0,
                            string.Join(",", idsParcelas), lancamento.Tributo.Id, dataVencimento.Date, 3, parcRef.IdDaParcelamento.Value,
                            Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO));
                }
                else
                {
                    listaDocArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.EmitirParcelas(
                          "",
                                  System.DateTime.Now,
                                 System.DateTime.Now,
                                 "EMISSAO DE " + lancamento.Tributo.Sigla,
                                 0, 0, 0, 0, 0, 0, 0, 0, 0,
                                 lancamento.Id,
                                 0,
                                 idPessoaLogada.HasValue ? idPessoaLogada.Value : lancamento.Pessoa != null ? lancamento.Pessoa.Id : idContador.HasValue ? idContador.Value : 0,
                                 idsParcelas,
                                 dataVencimento.ToShortDateString(),
                                 hfParcelas["tipoDocumento"].Equals("C") ? 0 : 1,
                                 Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(),
                                 DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);



                }

                List<ParcelaParametroMaxicredito> listaParcelasParametro = new List<ParcelaParametroMaxicredito>();
                foreach (var parcela in parcelasSelecionadas)
                {
                    listaParcelasParametro.Add(
                        new ParcelaParametroMaxicredito()
                        {
                            NumeroParcela = parcela.NroParcela.ToString(),
                            Vencimento = parcela.DataVencimento,
                            PrincipalAtualizado = parcela.SaldoAtualizado,
                            Juros = parcela.Juros,
                            Multa = parcela.Multa,
                            SubTotal = parcela.SaldoAtualizado + parcela.Juros + parcela.Multa,
                            Desconto = 0.00,
                            Total = (parcela.SaldoAtualizado + parcela.Juros + parcela.Multa)


                        }
                        );
                }



                PessoaCDL Pessoa = null;
                ViPessoaTodasCDL pessoaTodas = null;
                if (listaDocArrecadacao.FirstOrDefault().Pessoa != null)
                {
                    pessoaTodas = listaDocArrecadacao.FirstOrDefault().Pessoa;
                }
                else
                {
                    if (lancamento.Pessoa == null)
                    {
                        LancamentoCDL lancamentoReferencia = Singleton<LancamentoBLL>.Instance.SelectByKey(lancamento.Id);
                        if (lancamentoReferencia.IdItbi != null)
                            pessoaTodas = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Singleton<ItbiBLL>.Instance.GetAdquirentePrincialItbi((int)lancamento.IdItbi));
                        else
                            pessoaTodas = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamentoReferencia.Imovel.IdPessoaProprietDireito);
                    }
                    else
                        Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(lancamento.Pessoa.Id);
                }

                if ((Pessoa == null) && (pessoaTodas != null))
                {
                    Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(pessoaTodas.Id);
                    if (Pessoa == null)
                        Pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(pessoaTodas.CpfCnpj);
                }

                byte[] rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                {
                    CpfCnpj = Pessoa.CpfCnpj,
                    IdPessoa = Pessoa.Id,
                    IdTributo = lancamento.Tributo.Id,
                    IdImovel = lancamento.IdImovel != null ? Convert.ToInt32(lancamento.IdImovel) : 0,
                    DocArrecadacao = listaDocArrecadacao.FirstOrDefault(),
                    Parcelas = listaParcelasParametro
                }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);



                Response.Buffer = true;
                Response.Clear();


                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                Response.BinaryWrite(rel);
                Response.Flush();


                Response.End();

            }
            catch (Exception ex)
            {
            }
        }

        protected void btnEmitirGuia_Click(object sender, EventArgs e)
        {
            if ((Boolean)Session["PessoaSemCPFCNPJ"])
            {
                return;
            }

            if (gdvParcelasExpandido == null)
            {
                return;
            }

            try
            {
                LancamentoSiatuWrapper lanc =
                    gdvLancamentos.GetRow(gdvLancamentos.FindVisibleIndexByKeyValue(gdvParcelasExpandido.GetMasterRowKeyValue())) as LancamentoSiatuWrapper;

                IList<int> idsParcelas = gdvParcelasExpandido.GetSelectedFieldValues("Id").Select(Convert.ToInt32).ToList();
                IList<ParcelaWrapper> parcelasNaoSelecionadas = lanc.Parcelas.Where(p => !p.Id.EqualsIn(idsParcelas.ToArray())).ToList();

                string tipoDocumento = hfParcelas["tipoDocumento"].ToString();

                //No siatu o valor mínimo do boleto é 5 reais
                //Então não deve ser permitido gerar boleto menor que 5 reais
                /*if (parcelasNaoSelecionadas.Any(p => Math.Round(p.Total, 2) < 5))
                {
                    if (tipoDocumento.Equals("G"))
                    {
                        cbEmitirParcelasGuia.JSProperties["cpExibirAviso"] = true;
                        e.Result = "Para emissão da guia, as parcelas menores de R$5,00 deverão ser selecionadas.";
                        return;
                    }
                }*/

                IList<ParcelaWrapper> parcelasSelecionadas = lanc.Parcelas.Where(p => p.Id.EqualsIn(idsParcelas.ToArray())).ToList();

                string numParcelas = string.Join(",", gdvParcelasExpandido.GetSelectedFieldValues("NroParcela"));

                DateTime dataVencimento = GetDataVencimento();
                if (hfParcelas.Contains("tipoDocumento") && hfParcelas["tipoDocumento"].Equals("C"))
                {
                    DateTime vencParc = (DateTime)gdvParcelasExpandido.GetRowValuesByKeyValue(idsParcelas.First(), "DataVencimento");
                    if (vencParc <= DateTime.Now.Date)
                    {
                        dataVencimento = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(DateTime.Now.AddDays(1));
                    }
                }
                else
                {
                    ASPxDateEdit dtVencimento = gdvLancamentos.FindDetailRowTemplateControl(
                        gdvLancamentos.FindVisibleIndexByKeyValue(gdvParcelasExpandido.GetMasterRowKeyValue()), "dtVencimento") as ASPxDateEdit;
                    dataVencimento = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dtVencimento.Date);
                }

                int? idContador = Singleton<PessoaLogada>.Instance.RetornaIdPessoaContadorLogado();
                idContador = idContador.Value.Equals(0) ? null : idContador;

                int? idPessoaLogada = null;
                ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoaLogada != null) { idPessoaLogada = pessoaLogada.Id; }

                LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.LancamentoSiatu.Id);
                IList<DocArrecadacaoCDL> listaDocArrecadacao = null;

                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);

                string lg = paransBanco.Banco.Sigla + ".JPG";
                string s = Server.MapPath("~\\Images\\" + lg);

                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                Session["tipoDocumento"] = "carne";
                if (tipoDocumento.Equals("G"))
                {
                    Session["tipoDocumento"] = "guia_recolhimento";
                    numParcelas = "1";
                }

                Session["NroParcelas"] = numParcelas;
                Session["ParcelaSelecionada"] = numParcelas;
                Session["ParansBanco"] = paransBanco;
                if (lancamento.Tributo.EhDividaAtiva)
                {
                    ParcelaCDL parcRef = Singleton<ParcelaBLL>.Instance.SelectByKey(idsParcelas.First());
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaDA(
                        idContador.HasValue ? idContador.Value : idPessoaLogada.HasValue ? idPessoaLogada.Value :
                        lancamento.Pessoa != null ? lancamento.Pessoa.Id : 0,
                            string.Join(",", idsParcelas), lancamento.Tributo.Id, dataVencimento.Date, 3, parcRef.IdDaParcelamento.Value,
                            Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

                    Session["ImagemBoleto"] = logo;
                    Session["LancamentoBoleto"] = lancamento;
                    Session["TributoBoleto"] = lancamento.Tributo;
                    Session["DocBoleto"] = doc;
                    Session["ParcelamentoBoleto"] = null;

                    Session["Cadastros"] =
                        Singleton<ViLancamentoCarneBLL>.Instance.RetornaNumCadastrodoDaParcelamento(parcRef.IdDaParcelamento.Value, lancamento.Tributo.Id);

                    if (hfParcelas["tipoDocumento"].Equals("C"))
                    {
                        Session["ParcelamentoBoleto"] = Singleton<DaParcelamentoBLL>.Instance.SelectByKey(parcRef.IdDaParcelamento.Value);
                        Session["ParcelaSelecionada"] = idsParcelas.First();
                        Session["ListaExercicios"] = lancamento.Exercicio.ToString();
                    }
                    else
                    {
                        Session["TituloGuia"] = "GUIA RECOLHIMENTO - PARCELAMENTO";
                    }
                }
                else
                {

                    ViPessoaTodasCDL Pessoa;
                    LancamentoCDL lancamentoReferencia = Singleton<LancamentoBLL>.Instance.SelectByKey(lancamento.Id);
                    if (lancamentoReferencia.IdItbi != null)
                    {
                        Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Singleton<ItbiBLL>.Instance.GetAdquirentePrincialItbi((int)lancamentoReferencia.IdItbi));
                    }
                    else
                    {
                        if (lancamentoReferencia.Imovel != null)
                            Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamentoReferencia.Imovel.IdPessoaProprietDireito);
                        else
                            Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamentoReferencia.Pessoa.Id);
                    }

                    if (string.IsNullOrEmpty(Pessoa.CpfCnpj))
                    {
                        Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamentoReferencia.Imovel.IdPessoaProprietFato);
                        if (string.IsNullOrEmpty(Pessoa.CpfCnpj))
                        {
                            FPopupAvisoCallback1.MostraAvisoPopupPostback("Não foi encontrado um CPF/CNPJ para registro. Por favor entrar em contato com a Prefeitura para emissão.");
                            return;
                        }
                    }



                    listaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(lancamento,
                       idContador.HasValue ? idContador.Value : idPessoaLogada.HasValue ? idPessoaLogada.Value :
                       lancamento.Pessoa != null ? lancamento.Pessoa.Id : 0,
                       "EMISSAO DE " + lancamento.Tributo.Sigla, idsParcelas, dataVencimento.ToShortDateString(),
                       hfParcelas["tipoDocumento"].Equals("C") ? 0 : 1, Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(),
                       DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

                    if (listaDocArrecadacao != null)
                    {

                        Session["ImagemBoleto"] = logo;
                        Session["LancamentoBoleto"] = lancamento;
                        Session["TributoBoleto"] = lancamento.Tributo;
                        Session["DocBoleto"] = listaDocArrecadacao.FirstOrDefault();
                        Session["ParcelamentoBoleto"] = null;

                        //ViLancamentoCarneCDL lancCarne = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(lancamento.Id);
                        if (lancamento.IdImovel.HasValue)
                        {
                            Session["Cadastros"] =
                                Convert.ToString(Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(lancamento.IdImovel.ToString()).NumeroCadastro) ?? string.Empty;
                            //Convert.ToString(Singleton<ViImovelBLL>.Instance.SelectByKey(lancamento.IdImovel.Value).NumeroCadastro) ?? string.Empty;
                            //Singleton<ViLancamentoCarneBLL>.Instance.RetornaNumCadastrdoLancamentoCarneIdCarneTributo(lancCarne.Id, lancCarne.IdTributo);
                        }
                    }
                }

                GuiaRecolhimento gr = new GuiaRecolhimento();
                DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
                LancamentoCDL Listalancamentos = lancamento;
                //gr.Carne = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(Listalancamentos.Id);
                //gr.Parcelas = Singleton<ParcelaDocArrecadacaoBLL>.Instance.retornaParcelasDocArrecadacao(da.Id);
                //gr.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;
                //gr.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
                //gr.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
                //gr.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
                //gr.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
                //gr.Titulo = (Session["TituloGuia"] as string);
                //gr.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);

                //gr.GerarRelatorio();


                List<ParcelaParametroMaxicredito> listaParcelasParametro = new List<ParcelaParametroMaxicredito>();
                foreach (var parcela in parcelasSelecionadas)
                {
                    listaParcelasParametro.Add(
                        new ParcelaParametroMaxicredito()
                        {
                            NumeroParcela = parcela.NroParcela.ToString(),
                            Vencimento = parcela.DataVencimento,
                            PrincipalAtualizado = parcela.SaldoAtualizado,
                            Juros = parcela.Juros,
                            Multa = parcela.Multa,
                            SubTotal = parcela.SaldoAtualizado + parcela.Juros + parcela.Multa,
                            Desconto = 0.00,
                            Total = (parcela.SaldoAtualizado + parcela.Juros + parcela.Multa)


                        }
                        );
                }


                byte[] rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                {
                    CpfCnpj = lancamento.Pessoa.CpfCnpj,
                    IdPessoa = lancamento.Pessoa.Id,
                    IdTributo = lancamento.Tributo.Id,
                    DocArrecadacao = listaDocArrecadacao.FirstOrDefault(),
                    Parcelas = listaParcelasParametro
                }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);

                MemoryStream mem = new MemoryStream();
                //gr.ExportToPdf(mem);
                //byte[] rel = mem.ToArray();

                // Osvaldo
                Response.Buffer = true;
                Response.Clear();

                //Response.ContentType = "text/pdf";
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                Response.BinaryWrite(rel);
                Response.Flush();

                //Response.Close();
                Response.End();
                //HttpContext.Current.ApplicationInstance.CompleteRequest();

                //cbEmitirParcelasGuia.JSProperties["cpEmitirParcelaGuia"] = true;
            }
            catch (Exception ex)
            {
            }
        }
    }
}