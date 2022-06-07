using DevExpress.Utils;
using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu.Renovar;
using FEESC.Report.Siatu.Renovar._2019;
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


namespace FEESC.Web.App.Pages.Siatu.Renovar
{
    public partial class Renovar2019 : System.Web.UI.Page
    {
        private bool MostraBtnEmite = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            //Torna o programa renovar inacessível. Diego Paulin - 06/01/2020
            Response.Redirect("~/Pages/Siatu/renovar/RenovarOffline.aspx");
            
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
                        RetornarLancamentosRenovar2019(idPessoa: idPessoaLogada.Value));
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


        public void atualizaValores()
        {
            JArray arrayJson = new JArray();
            if (txtCMC.Text != "")
                arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                    RetornarLancamentosRenovar2019(cmc: int.Parse(txtCMC.Text), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
            else if (txtCPFCNPJ.Text != "")
                arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                    RetornarLancamentosRenovar2019(cpfCnpj: txtCPFCNPJ.Text, dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
            else if (txtNumCadastro.Text != "")
                arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                    RetornarLancamentosRenovar2019(numeroCadastro: int.Parse(txtNumCadastro.Text), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));

            gdvLancamentos.DataSource =
                        ViewModelLancamento.CreateList(JArray.Parse(arrayJson.ToString()), GetTipoValorDinamico((int)cbxTributos.Value),
                        (int)cbxTributos.Value).OrderBy(l => l.ValorDinamico);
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
                        RetornarLancamentosRenovar2019(cmc: int.Parse(parameters.First()), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
                    break;
                case "cpfcnpj":
                    arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosRenovar2019(cpfCnpj: parameters.First(), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
                    break;
                case "numcad":
                    int idImovel = Singleton<ViImovelBLL>.Instance.RetornaIdImovelNumCadastro(parameters.First());
                    arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosRenovar2019(numeroCadastro: int.Parse(parameters.First()), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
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
            else if (idTributo.EqualsIn(16, 19, 174, 173, 346, 348, 504, 505)) { tipoValor = TipoValorDinamico.Notificacao; }
            else if (idTributo.Equals(6)) { tipoValor = TipoValorDinamico.Edital; }
            else if (idTributo.EqualsIn(20,24)) { tipoValor = TipoValorDinamico.AutoInfracao; }
            else if (idTributo.EqualsIn(167, 168, 169, 170, 171, 406, 487)) { tipoValor = TipoValorDinamico.Multa; }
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

            /*  for (int i = 0; i < gdvLancamentos.VisibleRowCount; i++)
              {
                  if (!MostraBtnEmite)
                      MostraBtnEmite = gdvLancamentos.GetRowValues(i, "IdMotivo").EqualsIn(1, 3, 6);

                  if (Convert.ToInt32(gdvLancamentos.GetRowValues(i, "IdMotivo")).EqualsIn(3) &&
                      Convert.ToInt32(gdvLancamentos.GetRowValues(i, "LancAjuizadoEProtestado")).EqualsIn(1))
                      MostraBtnEmite = false;
              }*/

            btn.ClientVisible = true;

            ViewModelLancamento lanc = cont.Grid.GetChildRow(cont.ItemIndex, 0) as ViewModelLancamento;
            int? campo = lanc.CMC ?? lanc.NumeroCadastro;
        }

        protected void btnEmitirGuia_Click(object sender, EventArgs e)
        {
            if ((Boolean)Session["PessoaSemCPFCNPJ"])
            {
                return;
            }

            ASPxButton btn = sender as ASPxButton;
            GridViewGroupFooterCellTemplateContainer cont = btn.NamingContainer as GridViewGroupFooterCellTemplateContainer;

            List<string> listLancamentos = new List<string>();
            for (int i = 0; i < gdvLancamentos.GetChildRowCount(cont.VisibleIndex); i++)
            {
                object key = ((ViewModelLancamento)(gdvLancamentos.GetChildRow(cont.VisibleIndex, i))).Id;
                bool isRowSelected = gdvLancamentos.Selection.IsRowSelectedByKey(key);
                if (isRowSelected)
                    listLancamentos.Add(key.ToString());
            }
            string ids = string.Join(",", listLancamentos);

            atualizaValores();

            IList<ViewModelLancamento> lancSelecionados =
                 (gdvLancamentos.DataSource as IEnumerable<ViewModelLancamento>).In(l => l.Id.ToString(), ids.Split(',')).ToList();

            ITransaction trans = Singleton<GuiaBLL>.Instance.CurrentSession.BeginTransaction();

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
                JArray jsonLanc = JArray.Parse(hfLancamentos["lancamentos"].ToString());
                foreach (ViewModelLancamento lanc in lancSelecionados)
                {
                    IList<LancamentoCDL> LancParcLanc = Singleton<LancamentoBLL>.Instance.VerificaParcelamento(lanc.Id);
                    if (LancParcLanc != null && LancParcLanc.Count() > 0)
                    {
                        Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.CancelarParcelamentoDA(lanc.IdTributo,
                                idUsuarioSiatuPraca, "ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2019 - WEB. " + nomePessoaLogada,
                                "PARCELAMENTO CANCELADO POR ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2019 - WEB. " + nomePessoaLogada,
                                 trans,
                                 lanc.Id);
                        LancamentoCDL lancModificado = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.Id);
                        JObject jLanc = jsonLanc.FirstOrDefault(o => (o as JObject).Value<int>("ID_LANCAMENTO").Equals(lanc.Id)) as JObject;
                        jLanc.Property("MOTIVO").Value = JToken.FromObject(lancModificado.LancamentoSituacaoMotivo.Descricao);
                        jLanc.Property("ID_MOTIVO").Value = JToken.FromObject(lancModificado.LancamentoSituacaoMotivo.Id);
                        jLanc.Property("ID_SITUACAO").Value = JToken.FromObject(lancModificado.LancamentoSituacao.Id);
                    }
                }


                GuiaCDL guia = new GuiaCDL();
                guia.DataGeracao = DateTime.Now;
                guia.Observacoes = "RENOVAR BLUMENAU 2019";

                //10% de honorários para lançamentos ajuizados

                double vlrCustasCartorio = lancSelecionados.Where(l => l.CobrarHonor.Equals("Sim")).Sum(l => l.SaldoPrincipal) * 0.1;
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

                    Renovar2019LancamentoCDL renovarLanc = Singleton<Renovar2019LancamentoBLL>.Instance.GetByLancamento(lanc.Id) ?? new Renovar2019LancamentoCDL();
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
                        Singleton<Renovar2019LancamentoBLL>.Instance.Update(renovarLanc);
                    }
                    else
                    {
                        Singleton<Renovar2019LancamentoBLL>.Instance.Insert(renovarLanc);
                    }
                }

                ViewModelLancamento lancRef = lancSelecionados.First();
                string retorno = Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(null,
                    Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dataVencimento), guia.Id, lancRef.IdTributo,
                    lancRef.IdPessoa, lancRef.IdImovel, 1, "N", true, idUsuarioSiatuPraca, 15, 0, trans, guia.VlrHonorarioAdv);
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

                // Antigo
                byte[] bytes;

                bytes = ms.GetBuffer();

                Session["DocBoleto"] = "conteudo";
                Session["tipoDocumento"] = "GuiaDa";
                Session["ByteBoleto"] = bytes;

                Session[ViewPDF.ARQUIVO_BYTES] = ms.ToArray();
                trans.Rollback();

                bytes = ms.ToArray();

                bytes = ms.GetBuffer();

                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "text/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                Response.BinaryWrite(bytes);

                Response.Flush();

                Response.End();
            }
            catch (Exception ex)
            {
                //trans.Rollback();
            }
        }

        protected void gdvLancamentos_CommandButtonInitialize(object sender, ASPxGridViewCommandButtonEventArgs e)
        {
            if (e.ButtonType.Equals(ColumnCommandButtonType.SelectCheckbox))
            {
                e.Visible = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo")).EqualsIn(1, 3);

                int idTributo = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdTributo"));

                if ((idTributo.Equals(16) || idTributo.Equals(173) || idTributo.Equals(174) || idTributo.Equals(346) || idTributo.Equals(348) || idTributo.Equals(504) || idTributo.Equals(505))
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
            ExtratoLancamentoRenovar2019 extrato = new ExtratoLancamentoRenovar2019(lancSelecionados.Select(l =>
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

        private void VerificaPessoaSemCPFCNPJ(int idImovel)
        {
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());

            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(imovel.IdPessoaProprietDireito);
            if ((imovel.IdPessoaProprietFato > 0) && (pessoa.CpfCnpj.Trim() == ""))
                pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(imovel.IdPessoaProprietFato);

            Session["PessoaSemCPFCNPJ"] = pessoa.CpfCnpj.Trim() == "";
        }
    }
}