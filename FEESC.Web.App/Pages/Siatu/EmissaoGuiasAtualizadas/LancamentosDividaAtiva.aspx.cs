using DevExpress.Utils;
using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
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
using FEESC.Report.Siatu.Boleto.GuiasAtualizadas;
using FEESC.Report.Siatu;
using FEESC.Model.BLL.ITBI;


namespace FEESC.Web.App.Pages.Siatu.EmissaoGuiasAtualizadas
{
    public partial class LancamentosDividaAtiva : System.Web.UI.Page
    {
        private bool MostraBtnEmite = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Remove(ViewPDF.ARQUIVO_BYTES);
                int? idContador = Singleton<PessoaLogada>.Instance.RetornaIdPessoaContadorLogado();
                idContador = idContador.Value.Equals(0) ? null : idContador;

                int? idPessoaLogada = null;
                ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoaLogada != null) { idPessoaLogada = pessoaLogada.Id; }

                int? idUsuarioSiatuPraca = Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado();
                idUsuarioSiatuPraca = idUsuarioSiatuPraca.Value.Equals(0) ? null : idUsuarioSiatuPraca;

                //dtVencimento.Value = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(DateTime.Today.AddDays(30));

                if (idPessoaLogada.HasValue)
                {
                    JArray arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosDA(idPessoa: idPessoaLogada.Value));
                    rndpnlIdentificacao.Visible = false;
                    hfLancamentos.Set("lancamentos", arrayJson.ToString());
                    if (arrayJson.Any())
                    {
                        rndpnlTributo.ClientVisible = true;
                        cbxTributos_Callback(cbxTributos, new CallbackEventArgs(string.Empty));
                    }
                    else
                    {
                        pnlNaoExisteLanc.ClientVisible = true;
                    }
                }
                else
                {
                    if (idContador.HasValue) //Se contador
                    {
                        //Voltar para selecionar uma pessoa
                        Session["EmpresaLogada"] = null;
                        Session["Contador_Acesso"] = null;
                        Response.Redirect("~/Default.aspx");
                    }
                    else if (idUsuarioSiatuPraca.HasValue)
                    {
                        Response.Redirect("~/Default.aspx");
                    }
                }
            }
        }

        private bool DataVencLimite(DateTime pDataVencimento)
        {
            bool retorno = false;
            string dataAtual;
            string dataFinal;

            dataAtual = DateTime.Now.ToString();
            dataFinal = "27/12/2019";

            if (DateTime.Parse(dataAtual) < DateTime.Parse(dataFinal))
            {
                if (dtVencimento.Date > DateTime.Parse(dataFinal))
                {
                    retorno = true;
                }
            }

            return retorno;
        }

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
            switch (parameters.Last())
            {
                case "cmc":
                    arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosDA(cmc: int.Parse(parameters.First()), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
                    break;
                case "cpfcnpj":
                    arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosDA(cpfCnpj: parameters.First(), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
                    break;
                case "numcad":
                    int idImovel = Singleton<ViImovelBLL>.Instance.RetornaIdImovelNumCadastro(parameters.First());
                    arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosDA(numeroCadastro: int.Parse(parameters.First()), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
                    VerificaPessoaSemCPFCNPJ(idImovel);
                    break;
            }
            cbBuscarLancamentos.JSProperties["cpPesquisa"] = e.Parameter;
            cbBuscarLancamentos.JSProperties["cpPessoaSemCPFCNPJ"] = (Boolean)Session["PessoaSemCPFCNPJ"];
            e.Result = arrayJson.Any() ? arrayJson.ToString() : string.Empty;
        }

        enum TipoValorDinamico
        {
            NumeroCadastro,
            CMC,
            Edital,
            AutoInfracao,
            Multa,
            Notificacao,
            Exercicio
        }

        class ViewModelLancamento
        {
            public int Id { get; set; }
            public string Situacao { get; set; }
            public double SaldoTotal { get; set; }
            public double SaldoPrincipal { get; set; }
            public string DescricaoValorDinamico { get; set; }
            public string ValorDinamico { get; set; }
            public int? IdPessoa { get; set; }
            public int? IdImovel { get; set; }
            public string Tributo { get; set; }
            public int IdTributo { get; set; }
            public int? IdMulta { get; set; }
            public int? IdItbi { get; set; }
            public string NomePessoa { get; set; }
            public string CpfCnpj { get; set; }
            public int IdSituacao { get; set; }
            public int IdMotivo { get; set; }
            public double ValorJuros { get; set; }
            public double ValorMulta { get; set; }
            public double ValorDesconto { get; set; }
            public int? CMC { get; set; }
            public int? NumeroCadastro { get; set; }
            public DateTime? DataAceite { get; set; }
            public int? LancAjuizadoEProtestado { get; set; }
            public string CobrarHonor { get; set; }
            public double ValorPago { get; set; }

            public ViewModelLancamento(JObject jsonLanc, TipoValorDinamico tipoValor)
            {
                Id = jsonLanc.Value<int>("ID_LANCAMENTO");
                DataAceite = jsonLanc.Value<DateTime?>("DATA_ACEITE");
                Situacao = jsonLanc.Value<string>("MOTIVO");
                IdMotivo = jsonLanc.Value<int>("ID_MOTIVO");
                IdSituacao = jsonLanc.Value<int>("ID_SITUACAO");
                SaldoTotal = Math.Round(jsonLanc.Value<double>("TOTAL"), 6);
                SaldoPrincipal = Math.Round(jsonLanc.Value<double>("PRINCIPAL_ATUALIZADO"), 6);
                ValorJuros = Math.Round(jsonLanc.Value<double>("JUROS"), 6);
                ValorMulta = Math.Round(jsonLanc.Value<double>("VLR_MULTA"), 6);
                ValorDesconto = Math.Round(jsonLanc.Value<double>("DESCONTO"), 6);
                Tributo = jsonLanc.Value<string>("TRIBUTO");
                CMC = jsonLanc.Value<int?>("CMC");
                NumeroCadastro = jsonLanc.Value<int?>("NUMERO_CADASTRO");
                IdTributo = jsonLanc.Value<int>("ID_TRIBUTO");
                IdPessoa = jsonLanc.Value<int?>("ID_PESSOA");
                IdImovel = jsonLanc.Value<int?>("ID_IMOVEL");
                IdMulta = jsonLanc.Value<int?>("ID_MULTA");
                IdItbi = jsonLanc.Value<int?>("ID_ITBI");
                NomePessoa = jsonLanc.Value<string>("NOME_PESSOA") ?? jsonLanc.Value<string>("NOME_PESSOA_PROP_IMOVEL");
                CpfCnpj = jsonLanc.Value<string>("CPF_CNPJ") ?? jsonLanc.Value<string>("CPF_CNPJ_PROP_IMOVEL");
                CobrarHonor = jsonLanc.Value<string>("COBRARHONOR");
                CobrarHonor = jsonLanc.Value<string>("COBRARHONOR");
                ValorPago = jsonLanc.Value<double>("VALOR_PAGO");
                switch (tipoValor)
                {
                    case TipoValorDinamico.NumeroCadastro:
                        ValorDinamico = jsonLanc.Value<string>("NUMERO_CADASTRO");
                        DescricaoValorDinamico = "Cadastro";
                        break;
                    case TipoValorDinamico.CMC:
                        ValorDinamico = jsonLanc.Value<string>("CMC");
                        DescricaoValorDinamico = "CMC";
                        break;
                    case TipoValorDinamico.Edital:
                        ValorDinamico = jsonLanc.Value<string>("EDITAL");
                        DescricaoValorDinamico = "Edital";
                        break;
                    case TipoValorDinamico.AutoInfracao:
                        ValorDinamico = jsonLanc.Value<string>("AUTO_INFRACAO");
                        DescricaoValorDinamico = "Auto de infração";
                        break;
                    case TipoValorDinamico.Multa:
                        ValorDinamico = jsonLanc.Value<string>("MULTA");
                        DescricaoValorDinamico = "Multa";
                        break;
                    case TipoValorDinamico.Notificacao:
                        ValorDinamico = jsonLanc.Value<string>("NOTIFICACAO");
                        DescricaoValorDinamico = "Notificação";
                        break;
                    case TipoValorDinamico.Exercicio:
                        ValorDinamico += jsonLanc.Value<string>("EXERCICIO");
                        DescricaoValorDinamico += "Exercício";
                        break;
                }
                LancAjuizadoEProtestado = jsonLanc.Value<int>("LANC_AJUIZADO_E_PROTESTADO");

                if (LancAjuizadoEProtestado == 1)
                    Situacao = Situacao + "/PROTESTADO";
            }

            public static IList<ViewModelLancamento> CreateList(JArray jsonLancamentos, TipoValorDinamico tipoValor, int idTributo)
            {
                if (!jsonLancamentos.Any())
                {
                    return new List<ViewModelLancamento>();
                }
                IList<ViewModelLancamento> lancamentos = new List<ViewModelLancamento>();
                foreach (JObject jsonLanc in jsonLancamentos.Where(o => (o as JObject).Value<int>("ID_TRIBUTO").Equals(idTributo)))
                {
                    lancamentos.Add(new ViewModelLancamento(jsonLanc, tipoValor));
                }
                return lancamentos;
            }
        }

        protected void gdvLancamentos_BeforePerformDataSelect(object sender, EventArgs e)
        {
            if (cbxTributos.Value != null && hfLancamentos.Contains("lancamentos"))
            {
                gdvLancamentos.DataSource =
                    ViewModelLancamento.CreateList(JArray.Parse(hfLancamentos["lancamentos"].ToString()), GetTipoValorDinamico((int)cbxTributos.Value),
                    (int)cbxTributos.Value).OrderBy(l => l.ValorDinamico);
            }
        }

        public void atualizaValores()
        {
            JArray arrayJson = new JArray();
            if (txtCMC.Text != "")
                arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                    RetornarLancamentosDA(cmc: int.Parse(txtCMC.Text), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
            else if (txtCPFCNPJ.Text != "")
                arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                    RetornarLancamentosDA(cpfCnpj: txtCPFCNPJ.Text, dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
            else if (txtNumCadastro.Text != "")
                arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                    RetornarLancamentosDA(numeroCadastro: int.Parse(txtNumCadastro.Text), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));

            gdvLancamentos.DataSource =
                        ViewModelLancamento.CreateList(JArray.Parse(arrayJson.ToString()), GetTipoValorDinamico((int)cbxTributos.Value),
                        (int)cbxTributos.Value).OrderBy(l => l.ValorDinamico);
        }

        TipoValorDinamico GetTipoValorDinamico(int idTributo)
        {
            TipoValorDinamico tipoValor = TipoValorDinamico.AutoInfracao;
            if (idTributo.EqualsIn(2, 4, 351)) { tipoValor = TipoValorDinamico.Exercicio; }
            else if (idTributo.EqualsIn(16, 19, 174, 173)) { tipoValor = TipoValorDinamico.Notificacao; }
            else if (idTributo.Equals(6)) { tipoValor = TipoValorDinamico.Edital; }
            else if (idTributo.Equals(20)) { tipoValor = TipoValorDinamico.AutoInfracao; }
            else if (idTributo.EqualsIn(167, 406)) { tipoValor = TipoValorDinamico.Multa; }
            return tipoValor;
        }

        protected void cbxTributos_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (hfLancamentos.Contains("lancamentos") && !string.IsNullOrWhiteSpace(hfLancamentos["lancamentos"].ToString()))
            {
                cbxTributos.Items.Clear();
                JArray jsonLancamentos = JArray.Parse(hfLancamentos["lancamentos"].ToString());
                foreach (JObject jsonLanc in jsonLancamentos)
                {
                    if (cbxTributos.Items.FindByValue(jsonLanc.Value<int>("ID_TRIBUTO")) == null)
                    {
                        cbxTributos.Items.Add(jsonLanc.Value<string>("TRIBUTO"), jsonLanc.Value<int>("ID_TRIBUTO"));
                    }
                }
                cbxTributos.DataBind();
            }
        }

        protected void gdvLancamentos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("CMC_NUM_CAD"))
            {
                e.Value = e.GetListSourceFieldValue(e.ListSourceRowIndex, "CMC") ?? e.GetListSourceFieldValue(e.ListSourceRowIndex, "NumeroCadastro");
            }
            else if (e.Column.FieldName.Equals("VALOR_DINAMICO"))
            {
                e.Value = e.GetListSourceFieldValue(e.ListSourceRowIndex, "ValorDinamico");
            }
        }

        protected void gdvLancamentos_DataBound(object sender, EventArgs e)
        {
            gdvLancamentos.GroupBy(gdvLancamentos.Columns["CMC_NUM_CAD"]);
            gdvLancamentos.ExpandAll();
        }

        protected void btnEmitirGuia_Init(object sender, EventArgs e)
        {


            ASPxButton btn = sender as ASPxButton;
            GridViewGroupFooterCellTemplateContainer cont = btn.NamingContainer as GridViewGroupFooterCellTemplateContainer;

            // btn.ClientVisible = gdvLancamentos.GetRowValues(cont.VisibleIndex, "IdMotivo").EqualsIn(1, 3);

            for (int i = 0; i < gdvLancamentos.VisibleRowCount; i++)
            {
                if (!MostraBtnEmite)
                    MostraBtnEmite = gdvLancamentos.GetRowValues(i, "IdMotivo").EqualsIn(1, 3);
            }

            btn.ClientVisible = MostraBtnEmite;

            ViewModelLancamento lanc = cont.Grid.GetChildRow(cont.ItemIndex, 0) as ViewModelLancamento;
            int? campo = lanc.CMC ?? lanc.NumeroCadastro;


            /* if (lanc != null)
             {
                 btn.ClientSideEvents.Click =
                   string.Format(@"function(s, e) {{                         
                      if ({0}.GetSelectedRowCount() > 0){{
                          {0}.GetSelectedFieldValues('CMC_NUM_CAD;Id', 
                          function(values) {{ 
                              var lancamentos = new Array();
                              values.forEach(function(v,i) {{ if (v[0].toString().trim() == '{1}') {{ lancamentos.push(v[1]); }} }});
                              if (lancamentos.length > 0){{
                                  {2}.PerformCallback(lancamentos.join(','));
                              }} else {{
                                //  LoadingPanel.SetText('Selecione ao menos 1 (um) lançamento do grupo desejado!');
                                 // LoadingPanel.Show();
                              }}
                          }});
                      }} else {{
                         // LoadingPanel.SetText('Selecione ao menos 1 (um) lançamento para ser emitido!');
                        //  LoadingPanel.Show();
                      }}
                  }}", cont.Grid.ClientInstanceName, lanc.CMC ?? lanc.NumeroCadastro, cbEmitirGuia.ClientInstanceName);
             }*/
        }

        protected void cbEmitirGuia_Callback(object source, CallbackEventArgs e)
        {
            // Passa aqui antes de comitar
            if (string.IsNullOrWhiteSpace(e.Parameter)) { e.Result = "Guia não gerada. Não foi enviado nenhum lançamento para geração da guia!"; return; }

            if ((Boolean)Session["PessoaSemCPFCNPJ"])
            {
                return;
            }

            atualizaValores();
            IList<ViewModelLancamento> lancSelecionados =
                (gdvLancamentos.DataSource as IEnumerable<ViewModelLancamento>).In(l => l.Id.ToString(), e.Parameter.Split(',')).ToList();
            ITransaction trans = Singleton<GuiaBLL>.Instance.CurrentSession.BeginTransaction();


            // mexer aqui
            DateTime dataVencimento = (DateTime)dtVencimento.Value;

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

                // Lista de Lancamentos do Parcelamento do lançamento selecionado na grid
                JArray jsonLanc = JArray.Parse(hfLancamentos["lancamentos"].ToString());
                /*if (cbEmitirGuia.JSProperties.ContainsKey("cpRefreshGrid") && cbEmitirGuia.JSProperties["cpRefreshGrid"].Equals(true))
                {
                    cbEmitirGuia.JSProperties["cpLancamentos"] = jsonLanc.ToString();
                }*/


                GuiaCDL guia = new GuiaCDL();
                guia.DataGeracao = DateTime.Now;
                guia.Observacoes = "GUIA DE RECOLHIMENTO - DÍVIDA ATIVA";

                //10% de honorários para lançamentos ajuizados

                double vlrCustasCartorio = lancSelecionados.Where(l => l.CobrarHonor.Equals("Sim")).Sum(l => l.SaldoTotal) * 0.1;
                //  double vlrCustasCartorio = lancSelecionados.Where(l => l.CobrarHonor.Equals(3)).Sum(l => l.SaldoPrincipal) * 0.1;
                guia.VlrHonorarioAdv = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(vlrCustasCartorio, DateTime.Now.Year), 6);
                Singleton<GuiaBLL>.Instance.Insert(guia);

                foreach (ViewModelLancamento lanc in lancSelecionados)
                {
                    GuiaLancamentoCDL guiaLanc = new GuiaLancamentoCDL();
                    guiaLanc.Guia = guia;
                    guiaLanc.JurosDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.ValorJuros, DateTime.Now.Year), 6);
                    guiaLanc.MultaDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.ValorMulta, DateTime.Now.Year), 6);
                    guiaLanc.Desconto = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.ValorDesconto, DateTime.Now.Year), 6);

                    // Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoTotal - lanc.SaldoPrincipal, DateTime.Now.Year), 6);
                    guiaLanc.VlrPrincipal = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoPrincipal, DateTime.Now.Year), 6);
                    guiaLanc.VlrTotal = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoTotal - lanc.ValorDesconto, DateTime.Now.Year), 6);
                    guiaLanc.Percentual = Math.Round((lanc.SaldoPrincipal / lancSelecionados.Sum(l => l.SaldoPrincipal)) * 100, 6);
                    guiaLanc.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.Id);
                    Singleton<GuiaLancamentoBLL>.Instance.Insert(guiaLanc);
                }

                ViewModelLancamento lancRef = lancSelecionados.First();
                string retorno = Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(null,
                    Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dataVencimento), guia.Id, lancRef.IdTributo,
                    lancRef.IdPessoa, lancRef.IdImovel, 1, "N", true, idUsuarioSiatuPraca, 2, 0, trans, guia.VlrHonorarioAdv);
                int idDocArrecadacao;
                if (!int.TryParse(retorno, out idDocArrecadacao))
                {
                    throw new Exception(retorno);
                }

                //GuiaRecolhimentoDA guiaDA = new GuiaRecolhimentoDA(lancSelecionados.Select(l =>
                //    new GuiaRecolhimentoDA.LancamentoModel
                //    {
                //        Id = l.Id,
                //        CpfCnpj = l.CpfCnpj,
                //        IdImovel = l.IdImovel,
                //        IdItbi = l.IdItbi,
                //        IdMotivo = l.IdMotivo,
                //        IdMulta = l.IdMulta,
                //        IdPessoa = l.IdPessoa,
                //        IdSituacao = l.IdSituacao,
                //        IdTributo = l.IdTributo,
                //        NomePessoa = l.NomePessoa,
                //        SaldoPrincipal = l.SaldoPrincipal,
                //        SaldoTotal = l.SaldoTotal,
                //        Situacao = l.Situacao,
                //        Tributo = l.Tributo,
                //        ValorDesconto = l.ValorDesconto,
                //        ValorDinamico = l.ValorDinamico,
                //        ValorJuros = l.ValorJuros,
                //        ValorMulta = l.ValorMulta,
                //        CMC = l.CMC,
                //        NumeroCadastro = l.NumeroCadastro,
                //        DescricaoValorDinamico = l.DescricaoValorDinamico,
                //        ValorPago = l.ValorPago
                //    }).ToList(),
                //    idDocArrecadacao, vlrCustasCartorio);

                //MemoryStream ms = new MemoryStream();

                //guiaDA.ExportToPdf(ms);

                //// Antigo
                //byte[] bytes;

                //bytes = ms.GetBuffer();

                var lancPadrao = lancSelecionados.FirstOrDefault();

                List<ParcelaParametroMaxicredito> listaParcelas = new List<ParcelaParametroMaxicredito>();
                foreach (var l in lancSelecionados)
                {
                    listaParcelas.Add(
                           new ParcelaParametroMaxicredito()
                           {
                               PrincipalAtualizado = l.SaldoPrincipal,
                               Total = l.SaldoTotal,
                               Desconto = l.ValorDesconto,
                               Juros = l.ValorJuros,
                               Multa = l.ValorMulta,
                               Vencimento = Convert.ToDateTime(l.DataAceite),
                           });
                };


                byte[] bytes = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                {
                    IdPessoa = Convert.ToInt32(lancPadrao.IdPessoa),
                    CpfCnpj = lancPadrao.CpfCnpj,
                    IdTributo = lancPadrao.IdTributo,
                    CustasCartorio = vlrCustasCartorio,
                    Parcelas = listaParcelas
                },ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);

                // session DocBoleto serve para apenas passar no page_load da pagina DividasBoleto
                Session["DocBoleto"] = "conteudo";
                Session["tipoDocumento"] = "GuiaDa";
                Session["ByteBoleto"] = bytes;

                //cbEmitirGuia.JSProperties["cpEmitirGuia"] = true;

                trans.Rollback();
                e.Result = "A guia foi emitida com sucesso!";

                /*Session[ViewPDF.ARQUIVO_BYTES] = ms.ToArray();
                cbEmitirGuia.JSProperties["cpEmitirGuia"] = true;
                trans.Rollback();
                e.Result = "A guia foi emitida com sucesso!";
                */
                //bytes = ms.ToArray();

                /*byte[] bytes;
                bytes = ms.GetBuffer();

                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "text/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                Response.BinaryWrite(bytes);
                Response.Flush();
                
                Response.End();
                HttpContext.Current.ApplicationInstance.CompleteRequest();

                cbEmitirGuia.JSProperties["cpEmitirGuia"] = true;
                trans.Rollback();
                e.Result = "A guia foi emitida com sucesso!";*/

                /*Session[ViewPDF.ARQUIVO_BYTES] = ms.ToArray();
                cbEmitirGuia.JSProperties["cpEmitirGuia"] = true;
                trans.Rollback();
                e.Result = "A guia foi emitida com sucesso!";*/
            }
            catch (Exception ex)
            {
                trans.Rollback();
                LogToken lt = Global.Log(ex);
                e.Result = "Ocorreu um erro ao emitir a guia: " + ex.Message + "<br /><br />Código do erro: " + lt.Token;
            }

        }

        protected void gdvLancamentos_CommandButtonInitialize(object sender, ASPxGridViewCommandButtonEventArgs e)
        {
            if (e.ButtonType.Equals(ColumnCommandButtonType.SelectCheckbox))
            {
                //ATIVA SOMENTE QUANDO É EMITIDO CDA, EM ABERTO OU AJUIZADO;
                e.Visible = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo")).EqualsIn(1, 3);


                // ATIVA CASO ESTEJA LOGADO, TRIBUTO É ISS NOTIFICAÇÃO E MOTIVO PARCELAMENTO

                /*    int idTributo = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdTributo"));

                    if ((idTributo.Equals(16) || idTributo.Equals(173) || idTributo.Equals(175)) 
                        && Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo")).EqualsIn(8))
                    {
                        int? idContador = Singleton<PessoaLogada>.Instance.RetornaIdPessoaContadorLogado();
                        idContador = idContador.Value.Equals(0) ? null : idContador;

                        int? idPessoaLogada = null;
                        ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                        if (pessoaLogada != null) { idPessoaLogada = pessoaLogada.Id; }

                        if (idContador != null || idPessoaLogada != null)
                            e.Visible = true;
                    }*/


                // NÃO DEIXA SELECIONAR CASO O LANÇAMENTO É JUIZADO  E FOI PARA PROTESTO, E CASA É POR CAUSA
                // DE VALORES HONORARIOS PAGOS.
                //if (Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo")).EqualsIn(3,8) &&
                //     Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "LancAjuizadoEProtestado")).EqualsIn(1))
                //      e.Visible = false;

                if (Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "LancAjuizadoEProtestado")).EqualsIn(1))
                    e.Visible = false;

                if (!e.Visible)
                {
                    gdvLancamentos.Selection.UnselectRow(e.VisibleIndex);
                }
            }
        }

        protected Boolean getHabilitaSelecao()
        {
            return true;
        }

        protected void gdvLancamentos_Load(object sender, EventArgs e)
        {
            if (cbxTributos.Value == null) { return; }
            ViewModelLancamento lanc = gdvLancamentos.GetRow(0) as ViewModelLancamento;
            if (lanc != null)
            {
                gdvLancamentos.Columns["VALOR_DINAMICO"].Caption = lanc.DescricaoValorDinamico;
                gdvLancamentos.Columns["CMC_NUM_CAD"].Caption = lanc.CMC.HasValue ? "CMC" : "Número de cadastro";
                if (!string.IsNullOrWhiteSpace(lanc.CpfCnpj))
                {
                    string cpfCnpj = string.Format("{0:" + (lanc.CpfCnpj.Length > 11 ? "0#\\.###\\.###/####-##" : "0##\\.###\\.###-##") + "}", long.Parse(lanc.CpfCnpj));
                    gdvLancamentos.SettingsText.Title = "Lançamentos da pessoa " + cpfCnpj + " - " + lanc.NomePessoa;
                }
            }
        }

        protected void cbEmitirExtrato_Callback(object source, CallbackEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.Parameter))
            {
                e.Result = "Extrato não gerado. Não foi enviado nenhum lançamento foi encontrado para geração do extrato!"; return;
            }

            string[] parameters = e.Parameter.Split(';');

            IList<ViewModelLancamento> lancSelecionados =
                (gdvLancamentos.DataSource as IEnumerable<ViewModelLancamento>).In(l =>
                    parameters.First().Equals("cmc") ? l.CMC.ToString() : l.NumeroCadastro.ToString(), parameters.Last()).ToList();
            ExtratoLancamentoDA extrato = new ExtratoLancamentoDA(lancSelecionados.Select(l =>
                    new GuiaRecolhimentoDA.LancamentoModel
                    {
                        Id = l.Id,
                        CpfCnpj = l.CpfCnpj,
                        IdImovel = l.IdImovel,
                        IdItbi = l.IdItbi,
                        IdMotivo = l.IdMotivo,
                        IdMulta = l.IdMulta,
                        IdPessoa = l.IdPessoa,
                        IdSituacao = l.IdSituacao,
                        IdTributo = l.IdTributo,
                        NomePessoa = l.NomePessoa,
                        SaldoPrincipal = l.SaldoPrincipal,
                        SaldoTotal = l.SaldoTotal,
                        Situacao = l.Situacao,
                        Tributo = l.Tributo,
                        ValorDesconto = l.ValorDesconto,
                        ValorDinamico = l.ValorDinamico,
                        ValorJuros = l.ValorJuros,
                        ValorMulta = l.ValorMulta,
                        CMC = l.CMC,
                        NumeroCadastro = l.NumeroCadastro,
                        DescricaoValorDinamico = l.DescricaoValorDinamico,
                        DataAceite = l.DataAceite,
                        ValorPago = l.ValorPago
                    }).ToList());
            MemoryStream ms = new MemoryStream();
            extrato.ExportToPdf(ms);
            Session[ViewPDF.ARQUIVO_BYTES] = ms.ToArray();
            cbEmitirExtrato.JSProperties["cpEmitirExtrato"] = true;
            e.Result = "O extrato foi emitida com sucesso!";
        }

        protected void btnEmitirExtrato_Init(object sender, EventArgs e)
        {
            ASPxButton btn = sender as ASPxButton;
            GridViewGroupRowTemplateContainer cont = btn.NamingContainer as GridViewGroupRowTemplateContainer;

            ViewModelLancamento lanc = cont.Grid.GetChildRow(cont.ItemIndex, 0) as ViewModelLancamento;
            if (lanc != null)
            {
                btn.ClientSideEvents.Click =
                    string.Format(@"function(s, e) {{ {0}.PerformCallback('{1}'); }}",
                    cbEmitirExtrato.ClientInstanceName, lanc.CMC.HasValue ? "cmc;" + lanc.CMC : "numcad;" + lanc.NumeroCadastro);
            }
        }

        private string PegaIdLancGrid()
        {
            var listIds = gdvLancamentos.GetSelectedFieldValues("Id");
            List<string> listLancamentos = new List<string>();
            listIds.ForEach(lancamento => listLancamentos.Add(lancamento.ToString()));
            string ids = string.Join(",", listLancamentos);

            return ids;
        }

        protected void btnEmitirGuia_Click(object sender, EventArgs e)
        {
            if (Session["PessoaSemCPFCNPJ"] != null)
            {
                if ((Boolean)Session["PessoaSemCPFCNPJ"]) { return; }
            }

            ASPxButton btn = sender as ASPxButton;
            GridViewGroupFooterCellTemplateContainer cont = btn.NamingContainer as GridViewGroupFooterCellTemplateContainer;

            List<string> listLancamentos = new List<string>();
            for (int i = 0; i < gdvLancamentos.GetChildRowCount(cont.VisibleIndex); i++)
            {
                object key = ((LancamentosDividaAtiva.ViewModelLancamento)(gdvLancamentos.GetChildRow(cont.VisibleIndex, i))).Id;
                bool isRowSelected = gdvLancamentos.Selection.IsRowSelectedByKey(key);
                if (isRowSelected)
                    listLancamentos.Add(key.ToString());
            }
            string ids = string.Join(",", listLancamentos);

            //4870 - removido atualiza valores, pois ia atualizar e deixava nulo
            //atualizaValores();
            /*emite boleto dos lançamentos selecionados de apenas um cadastro*/
            IList<ViewModelLancamento> lancSelecionados =
                 (gdvLancamentos.DataSource as IEnumerable<ViewModelLancamento>).In(l => l.Id.ToString(), ids.Split(',')).ToList();


            /*emite boleto dos lançamentos selecionados*/
            /*IList<ViewModelLancamento> lancSelecionados =
                 (gdvLancamentos.DataSource as IEnumerable<ViewModelLancamento>).In(l => l.Id.ToString(), PegaIdLancGrid().Split(',')).ToList();*/

            ITransaction trans = Singleton<GuiaBLL>.Instance.CurrentSession.BeginTransaction();

            // mexer aqui
            DateTime dataVencimento = (DateTime)dtVencimento.Value;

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

                // Lista de Lancamentos do Parcelamento do lançamento selecionado na grid
                JArray jsonLanc = JArray.Parse(hfLancamentos["lancamentos"].ToString());
                /*if (cbEmitirGuia.JSProperties.ContainsKey("cpRefreshGrid") && cbEmitirGuia.JSProperties["cpRefreshGrid"].Equals(true))
                {
                    cbEmitirGuia.JSProperties["cpLancamentos"] = jsonLanc.ToString();
                }*/


                GuiaCDL guia = new GuiaCDL();
                guia.DataGeracao = DateTime.Now;
                guia.Observacoes = "GUIA DE RECOLHIMENTO - DÍVIDA ATIVA";

                //10% de honorários para lançamentos ajuizados

                //double vlrCustasCartorio = lancSelecionados.Where(l => !l.CobrarHonor.Equals("Sim")).Sum(l => l.SaldoTotal) * 0.1;
                //guia.VlrCustasCartorio = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(vlrCustasCartorio, DateTime.Now.Year), 6);

                // Portal nunca cobra valor de cartorio;
                double vlrCustasCartorio = 0.00;

                double vlrHonorario = lancSelecionados.Where(l => l.CobrarHonor.Equals("Sim")).Sum(l => l.SaldoTotal) * 0.1;
                guia.VlrHonorarioAdv = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(vlrHonorario, DateTime.Now.Year), 6);

                //  double vlrCustasCartorio = lancSelecionados.Where(l => l.CobrarHonor.Equals(3)).Sum(l => l.SaldoPrincipal) * 0.1;

                Singleton<GuiaBLL>.Instance.Insert(guia);

                List<ParcelaParametroMaxicredito> listaParcelas = new List<ParcelaParametroMaxicredito>();

                foreach (ViewModelLancamento lanc in lancSelecionados)
                {
                    GuiaLancamentoCDL guiaLanc = new GuiaLancamentoCDL();
                    guiaLanc.Guia = guia;
                    guiaLanc.JurosDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.ValorJuros, DateTime.Now.Year), 6);
                    guiaLanc.MultaDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.ValorMulta, DateTime.Now.Year), 6);
                    guiaLanc.Desconto = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.ValorDesconto, DateTime.Now.Year), 6);

                    // Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoTotal - lanc.SaldoPrincipal, DateTime.Now.Year), 6);
                    guiaLanc.VlrPrincipal = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoPrincipal, DateTime.Now.Year), 6);
                    guiaLanc.VlrTotal = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoTotal - lanc.ValorDesconto, DateTime.Now.Year), 6);
                    guiaLanc.Percentual = Math.Round((lanc.SaldoPrincipal / lancSelecionados.Sum(l => l.SaldoPrincipal)) * 100, 6);
                    guiaLanc.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.Id);
                    Singleton<GuiaLancamentoBLL>.Instance.Insert(guiaLanc);

                    listaParcelas.Add(new ParcelaParametroMaxicredito()
                    {
                        NumeroParcela = lanc.ValorDinamico,
                        PrincipalAtualizado = lanc.SaldoPrincipal,
                        Juros = lanc.ValorJuros,
                        Multa = lanc.ValorMulta,
                        SubTotal = lanc.SaldoPrincipal + lanc.ValorMulta + lanc.ValorJuros,
                        Desconto = lanc.ValorDesconto,
                        Total = (lanc.SaldoPrincipal + lanc.ValorMulta + lanc.ValorJuros) - lanc.ValorDesconto
                    });
                }



                ViewModelLancamento lancRef = lancSelecionados.First();



                ViPessoaTodasCDL Pessoa;
                LancamentoCDL lancamentoReferencia = Singleton<LancamentoBLL>.Instance.SelectByKey(lancRef.Id);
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
                        trans.Rollback();
                        FPopupAvisoCallback1.MostraAvisoPopupPostback("Não foi encontrado um CPF/CNPJ para registro. Por favor entrar em contato com a Prefeitura para emissão.");
                        return;
                    }
                }

                // alteração para chamar a package conforme já é feito no siatu

                //string retorno = Singleton<DocArrecadacaoBLL>.Instance.IniciarGuiaUnica(null,
                //    Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dataVencimento), guia.Id, lancRef.IdTributo,
                //    lancRef.IdPessoa, lancRef.IdImovel, 1, DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO, false,
                //    idUsuarioSiatuPraca, 0, "N", "N", trans, guia.VlrHonorarioAdv);

                // como era chamado antes
                string retorno = Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(null,
                    Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dataVencimento), guia.Id, lancRef.IdTributo,
                    lancRef.IdPessoa, lancRef.IdImovel, 1, "N", true, idUsuarioSiatuPraca, 2, 0, trans, guia.VlrHonorarioAdv);

                int idDocArrecadacao;
                if (!int.TryParse(retorno, out idDocArrecadacao))
                {
                    throw new Exception(retorno);
                }

                //GuiaRecolhimentoDA guiaDA = new GuiaRecolhimentoDA(lancSelecionados.Select(l =>
                //    new GuiaRecolhimentoDA.LancamentoModel
                //    {
                //        Id = l.Id,
                //        CpfCnpj = l.CpfCnpj,
                //        IdImovel = l.IdImovel,
                //        IdItbi = l.IdItbi,
                //        IdMotivo = l.IdMotivo,
                //        IdMulta = l.IdMulta,
                //        IdPessoa = l.IdPessoa,
                //        IdSituacao = l.IdSituacao,
                //        IdTributo = l.IdTributo,
                //        NomePessoa = l.NomePessoa,
                //        SaldoPrincipal = l.SaldoPrincipal,
                //        SaldoTotal = l.SaldoTotal,
                //        Situacao = l.Situacao,
                //        Tributo = l.Tributo,
                //        ValorDesconto = l.ValorDesconto,
                //        ValorDinamico = l.ValorDinamico,
                //        ValorJuros = l.ValorJuros,
                //        ValorMulta = l.ValorMulta,
                //        CMC = l.CMC,
                //        NumeroCadastro = l.NumeroCadastro,
                //        DescricaoValorDinamico = l.DescricaoValorDinamico,
                //        ValorPago = l.ValorPago
                //    }).ToList(),
                //    idDocArrecadacao, vlrCustasCartorio);

                //MemoryStream ms = new MemoryStream();

                //guiaDA.ExportToPdf(ms);

                //bytes = ms.GetBuffer();
                // Antigo


               

                DocArrecadacaoCDL docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(Convert.ToInt32(idDocArrecadacao));
                byte[] bytes = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                {
                    CpfCnpj = Pessoa.CpfCnpj,
                    Parcelas = listaParcelas,
                    DocArrecadacao = docArrecadacao,
                    CustasCartorio = vlrCustasCartorio,
                    Honorarios = vlrHonorario,
                    IdPessoa = Pessoa.Id,
                    IdTributo = Convert.ToInt32(lancRef.IdTributo),
                    IdImovel = lancamentoReferencia.IdImovel != null && lancamentoReferencia.IdImovel != 0 ? Convert.ToInt32(lancamentoReferencia.IdImovel) : 0
                }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);






                //trans.Rollback();

                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                Response.BinaryWrite(bytes);
                Response.Flush();


                //Response.End();


                //e.Result = "A guia foi emitida com sucesso!";
            }
            catch (Exception ex)
            {
                Global.Log("Erro na emissao de guia no portal", ex);
                //trans.Rollback();
            }
        }
    }
}