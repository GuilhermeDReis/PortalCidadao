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
    public partial class ParcelamentoDividaAtiva : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e) { }

        private void VerificaPessoaSemCPFCNPJ(int idImovel)
        {
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());

            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(imovel.IdPessoaProprietDireito);
            if ((imovel.IdPessoaProprietFato > 0) && (pessoa.CpfCnpj.Trim() == ""))
                pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(imovel.IdPessoaProprietFato);

            Session["PessoaSemCPFCNPJ"] = pessoa.CpfCnpj.Trim() == "";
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

            Session["PessoaSemCPFCNPJ"] = false;
            JArray arrayJson = new JArray();
            IList<LancamentoSiatuWrapper> lancamentos = new List<LancamentoSiatuWrapper>();
            switch (parameters.Last())
            {
                case "cmc":
                    PessoaCDL pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaPorCMC(int.Parse(parameters.First()));
                    if (pessoa == null) { break; }
                    lancamentos = LancamentoSiatuWrapper.CriarLista(
                                  Singleton<DaParcelamentoBLL>.Instance.RetornoParcelamentoDAAtivo(
                                  pessoa.Id, null), GetDataVencimento());
                    break;
                case "cpfcnpj":
                    pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaPorCPFCNPJ(parameters.First()).FirstOrDefault();
                    if (pessoa == null) { break; }
                    lancamentos = LancamentoSiatuWrapper.CriarLista(
                                  Singleton<DaParcelamentoBLL>.Instance.RetornoParcelamentoDAAtivo(
                                  pessoa.Id, null), GetDataVencimento());

                    break;
                case "numcad":
                    int idImovel = Singleton<ViImovelBLL>.Instance.RetornaIdImovelNumCadastro(parameters.First());
                    lancamentos = LancamentoSiatuWrapper.CriarLista(
                                  Singleton<DaParcelamentoBLL>.Instance.RetornoParcelamentoDAAtivo(
                                  null, idImovel), GetDataVencimento());
                    VerificaPessoaSemCPFCNPJ(idImovel);
                    break;
            }

            arrayJson = JArray.Parse(JsonConvert.SerializeObject(lancamentos));
            cbBuscarLancamentos.JSProperties["cpPesquisa"] = e.Parameter;
            cbBuscarLancamentos.JSProperties["cpPessoaSemCPFCNPJ"] = (Boolean)Session["PessoaSemCPFCNPJ"];

            e.Result = arrayJson.Any() ? arrayJson.ToString() : string.Empty;
        }

        protected void cbxTributos_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (hfLancamentos.Contains("lancamentos") && !string.IsNullOrWhiteSpace(hfLancamentos["lancamentos"].ToString()))
            {
                cbxTributos.Items.Clear();
                IList<LancamentoSiatuWrapper> lancamentos =
                                     JsonConvert.DeserializeObject<IList<LancamentoSiatuWrapper>>(hfLancamentos["lancamentos"].ToString());
                foreach (var lanc in lancamentos)
                {
                    int idTributo = (int)lanc.ParcelamentoDASiatu.IdTributo;
                    if (cbxTributos.Items.FindByValue(idTributo) == null)
                    {
                        cbxTributos.Items.Add(lanc.ParcelamentoDASiatu.Tributo, idTributo);
                    }
                }
                cbxTributos.DataBind();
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

        protected void gdvLancamentos_BeforePerformDataSelect(object sender, EventArgs e)
        {
            if (cbxTributos.Value != null && hfLancamentos.Contains("lancamentos"))
            {
                int idtributo = (int)cbxTributos.Value;

                IList<LancamentoSiatuWrapper> lancamentos =
                                     JsonConvert.DeserializeObject<IList<LancamentoSiatuWrapper>>(hfLancamentos["lancamentos"].ToString());


                IList<LancamentoSiatuWrapper> listaLanc = lancamentos.Where(l => (int)l.ParcelamentoDASiatu.IdTributo == idtributo).ToList();

                gdvLancamentos.DataSource = listaLanc;
            }
        }

        protected void btnEmitirGuiaParcelas_Click(object sender, EventArgs e)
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


                IList<DaParcLancCDL> carnelanc = Singleton<DaParcLancBLL>.Instance.GetDaParcLanc((int)lanc.ParcelamentoDASiatu.IdDaParcelamento);

                LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.GetLancamentoIdLancamento(carnelanc[0].Lancamento.Id);
                IList<DocArrecadacaoCDL> listaDocArrecadacao = null;

                TributoCDL tributo = lancamento.Tributo;
                //Se o tipo for = 5 é renovar
                if (lanc.ParcelamentoDASiatu.IdTipoParcelamento == 5)
                    tributo = Singleton<TributoBLL>.Instance.SelectByKey(266);

                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(tributo, DateTime.Now.Year);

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

                PessoaCDL pessoa = new PessoaCDL();


                if (lancamento.Pessoa == null)
                {
                    pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(lancamento.Imovel.IdPessoaProprietDireito);
                    if ((lancamento.Imovel.IdPessoaProprietFato > 0) && (pessoa.CpfCnpj == null))
                        pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(lancamento.Imovel.IdPessoaProprietFato);
                }


                if (lancamento.Tributo.EhDividaAtiva)
                {
                    if ((lancamento.Pessoa == null) && (pessoa == null))
                        pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(lanc.ParcelamentoDASiatu.IdPessoa);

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


                    ParcelaCDL parcRef = Singleton<ParcelaBLL>.Instance.SelectByKey(idsParcelas.First());
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaDA(
                        idContador.HasValue ? idContador.Value : idPessoaLogada.HasValue ? idPessoaLogada.Value :
                        lancamento.Pessoa != null ? lancamento.Pessoa.Id : pessoa.Id,
                            string.Join(",", idsParcelas), tributo.Id, dataVencimento.Date, 3, parcRef.IdDaParcelamento.Value,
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
                       "EMISSAO DE " + tributo.Sigla, idsParcelas, dataVencimento.ToShortDateString(),
                       hfParcelas["tipoDocumento"].Equals("C") ? 0 : 1, Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(),
                       DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

                    if (listaDocArrecadacao != null)
                    {

                        Session["ImagemBoleto"] = logo;
                        Session["LancamentoBoleto"] = lancamento;
                        Session["TributoBoleto"] = lancamento.Tributo;
                        Session["DocBoleto"] = listaDocArrecadacao.FirstOrDefault();
                        Session["ParcelamentoBoleto"] = null;

                        if (lancamento.IdImovel.HasValue)
                        {
                            Session["Cadastros"] =
                                Convert.ToString(Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(lancamento.IdImovel.ToString()).NumeroCadastro) ?? string.Empty;
                        }
                    }
                }

                //GuiaRecolhimento gr = new GuiaRecolhimento();
                //DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
                //LancamentoCDL Listalancamentos = lancamento;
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


                List<ParcelaParametroMaxicredito> listaParcelasParametros = new List<ParcelaParametroMaxicredito>();
                foreach (var parcela in parcelasSelecionadas)
                {
                    listaParcelasParametros.Add(new ParcelaParametroMaxicredito()
                    {
                        NumeroParcela = parcela.NroParcela.ToString(),
                        Vencimento = parcela.DataVencimento,
                        PrincipalAtualizado = parcela.SaldoAtualizado,
                        Juros = parcela.Juros,
                        Multa = parcela.Multa,
                        SubTotal = parcela.SaldoAtualizado + parcela.Juros + parcela.Multa,
                        Desconto = 0.00,
                        Total = (parcela.SaldoAtualizado + parcela.Juros + parcela.Multa)

                    });
                }
                DocArrecadacaoCDL docArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
                if (docArrecadacao == null)
                    docArrecadacao = listaDocArrecadacao == null ? listaDocArrecadacao.FirstOrDefault() : null;

                byte[] rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
            {
                IdPessoa = docArrecadacao.Pessoa.Id,
                IdImovel = lancamento.IdImovel != 0 && lancamento.Id != null ? Convert.ToInt32(lancamento.IdImovel) : 0,
                CpfCnpj = pessoa.CpfCnpj,
                IdTributo = Convert.ToInt32(tributo.Id),
                DocArrecadacao = docArrecadacao,
                Honorarios = 0.00,
                CustasCartorio = 0.00,
                Parcelas = listaParcelasParametros
            }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);


                MemoryStream mem = new MemoryStream();
                //gr.ExportToPdf(mem);
                //byte[] rel = mem.ToArray();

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
                Global.Log("Erro na emissao de guia do portal", ex);
                throw ex;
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

        protected void lblSaldoAtualizadoParcela_Init(object sender, EventArgs e)
        {
            ASPxLabel lbl = sender as ASPxLabel;
            GridViewDataItemTemplateContainer cont = lbl.NamingContainer as GridViewDataItemTemplateContainer;

            ParcelaWrapper parc = cont.Grid.GetRow(cont.ItemIndex) as ParcelaWrapper;
            if (parc != null)
            {
                lbl.ClientVisible = !parc.DataPagamento.HasValue;
            }
        }

        DateTime GetDataVencimento(DateTime? dataReferencia = null)
        {
            DateTime dataVenc = dataReferencia.HasValue ? dataReferencia.Value : DateTime.Now;
            if (dataVenc.AddDays(30).Year > DateTime.Now.Year)
            {
                dataVenc = new DateTime(DateTime.Now.Year, 12, 31);
                while (dataVenc.DayOfWeek.EqualsIn(DayOfWeek.Sunday, DayOfWeek.Saturday))
                {
                    dataVenc = dataVenc.AddDays(-1);
                }
            }
            else
            {
                dataVenc = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dataVenc.AddDays(30));
            }

            return dataVenc;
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
                    var MaisParcelas = lanc.Parcelas.Where(p => p.NroParcela > 0 && Singleton<ParcelaBLL>.Instance.GetSaldoParcelaUfir(p.Id) > 0).ToList();

                    if (MaisParcelas.Count() > 0)
                        grid.DataSource = MaisParcelas;
                    else
                    {
                        var ParcelUnica = lanc.Parcelas.Where(p => (p.DataPagamento == null && p.NroParcela == 0) ||
                                                                   (p.DataPagamento != null && p.NroParcela == 0 && Singleton<ParcelaBLL>.Instance.GetSaldoParcelaUfir(p.Id) > 0)).ToList();
                        var MaxIdParcelUnica = ParcelUnica.Max(p => p.Id);
                        grid.DataSource = lanc.Parcelas.Where(p => p.Id == MaxIdParcelUnica).ToList();
                    }
                }
            }
            catch { }
        }

        protected void gdvLancamentos_DetailRowGetButtonVisibility(object sender, ASPxGridViewDetailRowButtonEventArgs e)
        {
            LancamentoSiatuWrapper lanc = gdvLancamentos.GetRow(e.VisibleIndex) as LancamentoSiatuWrapper;
            if (lanc == null) { return; }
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
            // gdvLancamentos.GroupBy(gdvLancamentos.Columns["Termo confissão"]);
            // gdvLancamentos.ExpandAll();
        }


        class LancamentoSiatuWrapper
        {
            public static IList<LancamentoSiatuWrapper> CriarLista(IList<DaParcelamentoBLL.ParcelamentoDividaAtiva> parcelamentos, DateTime dataVencimento)
            {
                IList<LancamentoSiatuWrapper> lancsWrapper = new List<LancamentoSiatuWrapper>();
                if (parcelamentos != null)
                {
                    foreach (DaParcelamentoBLL.ParcelamentoDividaAtiva lanc in parcelamentos)
                    {
                        LancamentoSiatuWrapper lancWrapper = new LancamentoSiatuWrapper(lanc);
                        if (lanc.IdImovel > 0)
                        {
                            lancWrapper.ContribuinteNumeroCadastro =
                                Singleton<ViImovelBLL>.Instance.SelecaoPorAtributo((int)lanc.IdImovel, "NumeroCadastro", ViImovelBLL.NomeClasse()).ToString();
                        }
                        else if (lanc.IdPessoa > 0)
                        {
                            lancWrapper.ContribuinteNumeroCadastro =
                                Singleton<PessoaBLL>.Instance.SelecaoPorAtributo((int)lanc.IdPessoa, "Nome", PessoaBLL.NomeClasse()).ToString();
                        }

                        IList<ParcelaCDL> parcelas = Singleton<ParcelaBLL>.Instance.GetParcelasEmAbertoDaParcelamento((int)lanc.IdDaParcelamento);
                        lancWrapper.Parcelas = new List<ParcelaWrapper>();
                        if (parcelas != null && parcelas.Any())
                        {
                            ParcelaCDL parcela = parcelas.FirstOrDefault(p => p.DataPagamento == null);
                            DateTime dataGeracaoCarne = Convert.ToDateTime(lancWrapper.ParcelamentoDASiatu.DataGeracao);

                            foreach (ParcelaCDL parcSiatu in parcelas)
                            {
                                double saldoAtualizado = DocArrecadacaoBLL.ToReal(parcSiatu.ValorParcela, Convert.ToDateTime(lancWrapper.ParcelamentoDASiatu.DataGeracao));

                                if (saldoAtualizado <= 0)
                                {
                                    continue;
                                }

                                ParcelaWrapper parcWrapper = new ParcelaWrapper();
                                parcWrapper.DataVencimento = parcSiatu.DataVencimento;
                                parcWrapper.Id = parcSiatu.Id;
                                parcWrapper.TipoParcela = parcSiatu.TipoParcela.Value;
                                parcWrapper.NroParcela = parcSiatu.NroParcela;


                                parcWrapper.Juros =
                                    Singleton<ParcelaBLL>.Instance.calculaJurosParcela((int)lanc.IdTributo, DateTime.Now,
                                    parcSiatu.DataVencimento, saldoAtualizado);

                                parcWrapper.Multa =
                                         Singleton<ParcelaBLL>.Instance.calculaMultaParcela((int)lanc.IdTributo, DateTime.Now, parcSiatu.DataVencimento,
                                         saldoAtualizado);

                                parcWrapper.SaldoAtualizado = saldoAtualizado;
                                //parcWrapper.SaldoAtualizado =
                                //    saldoAtualizado + Singleton<Correcao>.Instance.GetCorrecao(
                                //    DateTime.Now, parcSiatu.DataVencimento, saldoAtualizado);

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
                            }
                            lancWrapper.SaldoDevedor = lancWrapper.Parcelas.Sum(p => p.NroParcela > 0 ? p.Total : 0);
                        }
                        lancsWrapper.Add(lancWrapper);
                    }
                }
                return lancsWrapper;
            }
            public LancamentoSiatuWrapper(DaParcelamentoBLL.ParcelamentoDividaAtiva parcelamento)
            {
                this.ParcelamentoDASiatu = parcelamento;
            }

            public DaParcelamentoBLL.ParcelamentoDividaAtiva ParcelamentoDASiatu { get; set; }
            public IList<ParcelaWrapper> Parcelas { get; set; }
            public double SaldoDevedor { get; set; }
            public string ContribuinteNumeroCadastro { get; set; }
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
    }
}