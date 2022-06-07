using DevExpress.Utils;
using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu.Renovar;
using FEESC.Report.Siatu.Renovar._2017;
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

namespace FEESC.Web.App.Pages.Renovar._2017
{
    public partial class ConsultarLancamentos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           // ASPxLabel1.Text = "IPTU " + DateTime.Now.Year; 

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

                if (idPessoaLogada.HasValue)
                {
                    JArray arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosRenovar2017(idPessoa: idPessoaLogada.Value));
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
            JArray arrayJson = new JArray();
            switch (parameters.Last())
            {
                case "cmc":
                    arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosRenovar2017(cmc: int.Parse(parameters.First())));
                    break;
                case "cpfcnpj":
                    arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosRenovar2017(cpfCnpj: parameters.First()));
                    break;
                case "numcad":
                    arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosRenovar2017(numeroCadastro: int.Parse(parameters.First())));
                    break;
            }
            cbBuscarLancamentos.JSProperties["cpPesquisa"] = e.Parameter;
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

            public ViewModelLancamento(JObject jsonLanc, TipoValorDinamico tipoValor)
            {
                Id = jsonLanc.Value<int>("ID_LANCAMENTO");
                DataAceite = jsonLanc.Value<DateTime?>("DATA_ACEITE");
                Situacao = jsonLanc.Value<string>("MOTIVO");
                IdMotivo = jsonLanc.Value<int>("ID_MOTIVO");
                IdSituacao = jsonLanc.Value<int>("ID_SITUACAO");
                SaldoTotal = Math.Round(jsonLanc.Value<double>("TOTAL"), 6);
                SaldoPrincipal = Math.Round(jsonLanc.Value<double>("SALDO"), 6);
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

            ViewModelLancamento lanc = cont.Grid.GetChildRow(cont.ItemIndex, 0) as ViewModelLancamento;
            if (lanc != null)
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
                                    MostrarAvisoPopup('Selecione ao menos 1 (um) lançamento do grupo desejado!');
                                }}
                            }});
                        }} else {{
                            MostrarAvisoPopup('Selecione ao menos 1 (um) lançamento para ser emitido!');
                        }}
                    }}", cont.Grid.ClientInstanceName, lanc.CMC ?? lanc.NumeroCadastro, cbEmitirGuia.ClientInstanceName);
            }
        }

        protected void cbEmitirGuia_Callback(object source, CallbackEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.Parameter)) { e.Result = "Guia não gerada. Não foi enviado nenhum lançamento para geração da guia!"; return; }
            IList<ViewModelLancamento> lancSelecionados =
                (gdvLancamentos.DataSource as IEnumerable<ViewModelLancamento>).In(l => l.Id.ToString(), e.Parameter.Split(',')).ToList();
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

                // Lista de Lancamentos do Parcelamento do lançamento selecionado na grid
                JArray jsonLanc = JArray.Parse(hfLancamentos["lancamentos"].ToString());
                foreach (ViewModelLancamento lanc in lancSelecionados)
                {
                    IList<LancamentoCDL> LancParcLanc = Singleton<LancamentoBLL>.Instance.VerificaParcelamento(lanc.Id);
                    /* MONTAR NA OBSERVAÇÃO (ADESÃO AO PROGRAMA... NOME DA PESSOA LOGADA...    */
                    if (LancParcLanc != null && LancParcLanc.Count() > 0)
                    {
                        Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.CancelarParcelamentoDA(lanc.IdTributo,
                                idUsuarioSiatuPraca, "ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2017 - WEB. " + nomePessoaLogada,
                                "PARCELAMENTO CANCELADO POR ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2017 - WEB. " + nomePessoaLogada,
                                 trans,
                                 lanc.Id);
                        LancamentoCDL lancModificado = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.Id);
                        JObject jLanc = jsonLanc.FirstOrDefault(o => (o as JObject).Value<int>("ID_LANCAMENTO").Equals(lanc.Id)) as JObject;
                        jLanc.Property("MOTIVO").Value = JToken.FromObject(lancModificado.LancamentoSituacaoMotivo.Descricao);
                        jLanc.Property("ID_MOTIVO").Value = JToken.FromObject(lancModificado.LancamentoSituacaoMotivo.Id);
                        jLanc.Property("ID_SITUACAO").Value = JToken.FromObject(lancModificado.LancamentoSituacao.Id);
                        cbEmitirGuia.JSProperties["cpRefreshGrid"] = true;
                    }
                }
                if (cbEmitirGuia.JSProperties.ContainsKey("cpRefreshGrid") && cbEmitirGuia.JSProperties["cpRefreshGrid"].Equals(true))
                {
                    cbEmitirGuia.JSProperties["cpLancamentos"] = jsonLanc.ToString();
                }

                GuiaCDL guia = new GuiaCDL();
                guia.DataGeracao = DateTime.Now;
                guia.Observacoes = "RENOVAR BLUMENAU 2017";

                //10% de honorários para lançamentos ajuizados

                double vlrCustasCartorio = lancSelecionados.Where(l => l.CobrarHonor.Equals("Sim")).Sum(l => l.SaldoPrincipal) * 0.1;
                //  double vlrCustasCartorio = lancSelecionados.Where(l => l.CobrarHonor.Equals(3)).Sum(l => l.SaldoPrincipal) * 0.1;
                guia.VlrHonorarioAdv = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(vlrCustasCartorio, DateTime.Now.Year), 6);
                Singleton<GuiaBLL>.Instance.Insert(guia);

                foreach (ViewModelLancamento lanc in lancSelecionados)
                {
                    GuiaLancamentoCDL guiaLanc = new GuiaLancamentoCDL();
                    guiaLanc.Guia = guia;
                    guiaLanc.JurosDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.ValorJuros, DateTime.Now.Year), 6);
                    guiaLanc.MultaDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.ValorMulta, DateTime.Now.Year), 6);
                    guiaLanc.Desconto =
                        Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoTotal - lanc.SaldoPrincipal, DateTime.Now.Year), 6);
                    guiaLanc.VlrPrincipal = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoPrincipal, DateTime.Now.Year), 6);
                    guiaLanc.VlrTotal = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoPrincipal, DateTime.Now.Year), 6);
                    guiaLanc.Percentual = Math.Round((lanc.SaldoPrincipal / lancSelecionados.Sum(l => l.SaldoPrincipal)) * 100, 6);
                    guiaLanc.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.Id);
                    Singleton<GuiaLancamentoBLL>.Instance.Insert(guiaLanc);

                    Renovar2017LancamentoCDL renovarLanc = Singleton<Renovar2017LancamentoBLL>.Instance.GetByLancamento(lanc.Id) ?? new Renovar2017LancamentoCDL();
                    renovarLanc.Data = DateTime.Now;
                    renovarLanc.IdLancamento = lanc.Id;
                    renovarLanc.VlrDescJuros = guiaLanc.JurosDa;
                    renovarLanc.VlrDescMulta = guiaLanc.MultaDa;
                    renovarLanc.VlrHonorarioAdv =
                        Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir((lanc.CobrarHonor.Equals("Sim") ? (lanc.SaldoPrincipal * 0.1) : 0), DateTime.Now.Year), 6);
                    renovarLanc.VlrSaldoLancamento = guiaLanc.VlrPrincipal;
                    renovarLanc.IdPessoaContador = idContador;
                    renovarLanc.IdPessoaLogada = idPessoaLogada;
                    renovarLanc.IdUsuarioSiatu = idUsuarioSiatuPraca;
                    if (renovarLanc.Id > 0)
                    {
                        Singleton<Renovar2017LancamentoBLL>.Instance.Update(renovarLanc);
                    }
                    else
                    {
                        Singleton<Renovar2017LancamentoBLL>.Instance.Insert(renovarLanc);
                    }
                }

                ViewModelLancamento lancRef = lancSelecionados.First();
                string retorno = Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(null,
                    Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(guia.DataGeracao.AddDays(30)), guia.Id, lancRef.IdTributo,
                    lancRef.IdPessoa, lancRef.IdImovel, 1, "N", true, idUsuarioSiatuPraca, 12, 0, trans, guia.VlrHonorarioAdv);
                int idDocArrecadacao;
                if (!int.TryParse(retorno, out idDocArrecadacao))
                {
                    throw new Exception(retorno);
                }

                GuiaRecolhimento guiaRenovar = new GuiaRecolhimento(lancSelecionados.Select(l =>
                    new GuiaRecolhimento.LancamentoModel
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
                        DescricaoValorDinamico = l.DescricaoValorDinamico
                    }).ToList(),
                    idDocArrecadacao, vlrCustasCartorio);
                MemoryStream ms = new MemoryStream();
                guiaRenovar.ExportToPdf(ms);
                Session[ViewPDF.ARQUIVO_BYTES] = ms.ToArray();
                cbEmitirGuia.JSProperties["cpEmitirGuia"] = true;
                trans.Rollback();
                e.Result = "A guia foi emitida com sucesso!";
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
                e.Visible = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo")).EqualsIn(1);


                // ATIVA CASO ESTEJA LOGADO, TRIBUTO É ISS NOTIFICAÇÃO E MOTIVO PARCELAMENTO

                int idTributo = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdTributo"));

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
                }


                // NÃO DEIXA SELECIONAR CASO O LANÇAMENTO É JUIZADO  E FOI PARA PROTESTO, E CASA É POR CAUSA
                // DE VALORES HONORARIOS PAGOS.
                if (Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo")).EqualsIn(3) &&
                    Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "LancAjuizadoEProtestado")).EqualsIn(1))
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
            ExtratoLancamento extrato = new ExtratoLancamento(lancSelecionados.Select(l =>
                    new GuiaRecolhimento.LancamentoModel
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
                        DataAceite = l.DataAceite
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
    }
}