using DevExpress.Utils;
using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu;
using FEESC.Report.Siatu.Renovar;
using FEESC.Report.Siatu.Renovar._2019;
using FEESC.Web.App.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NHibernate;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace FEESC.Web.App.Pages.Siatu.Renovar
{
    public partial class Renovar2021 : System.Web.UI.Page
    {
        private List<string> CnpjsBloqueados
        {
            get
            {
                return new List<string> 
                {
                    "83779462000186", // SAMAE
                    "82665001000110", // FUNDAÇÃO PROMOTORA DE EXPOSIÇÕES DE BLUMENAU
                    "07821223000169", // FUNDO MUNICIPAL DE SAÚDE DE BLUMENAU
                    "83108357000115"  // MUNICIPIO DE BLUMENAU
                };
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            //Data inicial do Renovar - O item no menu é programavel atraves do Menu_portal.xml
            if (DateTime.Now < Convert.ToDateTime("01/09/2021 00:00:00") && (System.Configuration.ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString.Contains("ORABLU")))
                Response.Redirect("~/Pages/Siatu/renovar/RenovarOffline.aspx");


            //Apos data final retirar acesso
            if (DateTime.Now > Convert.ToDateTime("18/12/2021"))
                Response.Redirect("~/Pages/Siatu/renovar/RenovarOffline.aspx");

            if (!IsPostBack)
            {


                int? idContador = Singleton<PessoaLogada>.Instance.RetornaIdPessoaContadorLogado();
                idContador = idContador.Value.Equals(0) ? null : idContador;

                int? idPessoaLogada = null;
                ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoaLogada != null) 
                { 
                    idPessoaLogada = pessoaLogada.Id;
 
                    //string cnpjDigitado = pessoaLogada.CpfCnpj;
                    //if (CnpjsBloqueados.Contains(cnpjDigitado))
                    //{
                    //    Response.Redirect("~/Pages/Siatu/renovar/RenovarOffline.aspx");
                    //}
                }

                int? idUsuarioSiatuPraca = Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado();
                idUsuarioSiatuPraca = idUsuarioSiatuPraca.Value.Equals(0) ? null : idUsuarioSiatuPraca;

                if (idPessoaLogada.HasValue)
                {
                    JArray arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        RetornarLancamentosRenovar2021(idPessoa: idPessoaLogada.Value));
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

                //Configuração da data de vencimento
                ParametroRenovarCDL parametrosAno = Singleton<ParametroRenovarBLL>.Instance.RetornaParametroAVistaExecicio(DateTime.Now.Year);

                //Permitido vencimento maximo para 30/12
                dtVencimento.MaxDate = DateTime.Now.AddDays(parametrosAno.LimiteVencimento);
                DateTime ultimoDiaUtilRenovar = Singleton<ParametroRenovarBLL>.Instance.RetornaUltimoDiaUtilVencimentoRenovar(DateTime.Now.Year);
                if (dtVencimento.MaxDate > ultimoDiaUtilRenovar )
                    dtVencimento.MaxDate = ultimoDiaUtilRenovar;

                dtVencimento.MinDate = DateTime.Now.AddDays(parametrosAno.DiaVencimentoPrimeiraParcela);
                dtVencimento.Value = dtVencimento.MinDate;

                //Limpar dados anteriores 
                hfLancamentos.Set("dados", "");

                //
                //
                //
                //================ Quando tiver parcelado tem que mudar o btnEmitir pra chamar o popupConfirmar.Show(), nele o botão conformar chama o popup pras parcelas
                //
                //
                //


                //Caso não tenha parametros parcelado então desativar o parcelamento
                //ParametroRenovarCDL parametrosAnoParcelado = Singleton<ParametroRenovarBLL>.Instance.RetornaParametroParceladoExecicio(DateTime.Now.Year);
                //btnConfirmar.Enabled = parametrosAnoParcelado != null;

            }
        }


        enum TipoValorDinamico
        {
            NumeroCadastro,
            CMC,
            Edital,
            AutoInfracao,
            Multa,
            Notificacao,
            Exercicio,
            IdPessoa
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
            public double ValorHonorario { get; set; }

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
                if (CobrarHonor == "Sim")
                {
                    ParametroRenovarCDL parametrosAno = Singleton<ParametroRenovarBLL>.Instance.RetornaParametroAVistaExecicio(DateTime.Now.Year);
                    double vlrCustasCartorio = SaldoPrincipal * (parametrosAno.PercentualHonorarios * 0.01);
                    //guia.VlrHonorarioAdv = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(vlrCustasCartorio, DateTime.Now.Year), 6);
                    ValorHonorario = vlrCustasCartorio;
                }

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
                //var lista = lancamentos.Where(l => (l.IdMotivo == 3 || l.IdMotivo == 1) && l.LancAjuizadoEProtestado == 0).ToList<ViewModelLancamento>();
                return lancamentos;
            }
        }
        /// <summary>
        /// GetValorDinamico para mostrar os lancamentos no grid
        /// </summary>
        /// <param name="idTributo"></param>
        /// <returns></returns>
        TipoValorDinamico GetTipoValorDinamico(int idTributo)
        {
            TipoValorDinamico tipoValor = TipoValorDinamico.AutoInfracao;
            if (idTributo.EqualsIn(2, 4, 351)) { tipoValor = TipoValorDinamico.Exercicio; }
            else if (idTributo.EqualsIn(16, 19, 174, 173, 346, 348, 504, 505)) { tipoValor = TipoValorDinamico.Notificacao; }
            else if (idTributo.Equals(6)) { tipoValor = TipoValorDinamico.Edital; }
            else if (idTributo.EqualsIn(20, 24)) { tipoValor = TipoValorDinamico.AutoInfracao; }
            else if (idTributo.EqualsIn(167, 168, 169, 170, 171, 406, 487)) { tipoValor = TipoValorDinamico.Multa; }
            return tipoValor;
        }

        /// <summary>
        /// GetValor para agrupamento dos lancamentos na parte de emissao
        /// </summary>
        /// <param name="idTributo"></param>
        /// <returns></returns>
        TipoValorDinamico GetTipoValorDinamicoParaImpressao(int idTributo)
        {
            TipoValorDinamico tipoValor = TipoValorDinamico.AutoInfracao;

            //IPTU e ITBI - DA - Separar por numero cadastro iptu
            //4527 - 31.08 13:47 CONTRIB. MELHORIA-DA
            if (idTributo.EqualsIn(2, 351, 6))
            {
                tipoValor = TipoValorDinamico.NumeroCadastro;
            }
            //ISS/TLL - DA e 
            else if (idTributo.EqualsIn(4))
            {
                tipoValor = TipoValorDinamico.CMC;
            }
            //ISS CONSTRUÇÃO e  TAXA LICENÇA DE OBRAS NOTIFICAÇÃO
            else if (idTributo.EqualsIn(346, 348, 504, 505))
            {
                tipoValor = TipoValorDinamico.CMC;
            }
            //AUTOs INFRACAO
            else if (idTributo.EqualsIn(20, 24))
            {
                tipoValor = TipoValorDinamico.CMC;
            }
            //Multa de Obras e Posturas DA , Multa FAEMA DA(169)
            else if (idTributo.EqualsIn(167, 171, 169))
            {
                tipoValor = TipoValorDinamico.IdPessoa;
            }
            //Multas FAEMA, PROCON, PSIU, CONTRATUAIS
            else if (idTributo.EqualsIn(168, 170, 406, 487))
            {
                tipoValor = TipoValorDinamico.CMC;
            }
            //ISS Notificações - Separar por CMC
            else if (idTributo.EqualsIn(16, 19, 174, 173))
            {
                tipoValor = TipoValorDinamico.CMC;
            }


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



        #region Emissao de guia a vista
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

            //btn.ClientVisible = true;

            ViewModelLancamento lanc = cont.Grid.GetChildRow(cont.ItemIndex, 0) as ViewModelLancamento;
            int? campo = lanc.CMC ?? lanc.NumeroCadastro;
        }

        ///Emissão de boleto. Guia, GuiaLançamento,Renovar2019LancamentoCDL, vlrCustasCartorio e VlrHonorarioAdv
        protected void btnEmitirGuia_Click(object sender, EventArgs e)
        {
            //Botão não consegue pegar do grid, mas o grid insere no hf os ids selecionados atravez do index change
            if (string.IsNullOrEmpty(hfLancamentos.Get("dados").ToString()))
            {
                (Master as Page).MostrarAviso("Não foi selecionado nenhum lançamento. Tente novamente.");
                return;
            }

            string ids = hfLancamentos.Get("dados").ToString();
            ids = ids.Replace(";", ",");

            IList<ViewModelLancamento> lancSelecionadosGrid =
                 (gdvLancamentos.DataSource as IEnumerable<ViewModelLancamento>).In(l => l.Id.ToString(), ids.Split(',')).ToList();

            TipoValorDinamico tipoDinamico = GetTipoValorDinamicoParaImpressao(Convert.ToInt32(lancSelecionadosGrid.FirstOrDefault().IdTributo));

            //Deve-se emitir uma guia de recolhimento por cadastro. Ex: Selecionou parcelas de 2 cadastro de IPTU, deve-se emitir uma guia renovar para cada cadastro. 
            IEnumerable<string> cadastros = null;

            //Caso alterar aqui, deve-se alterar tambem na linha 403 - switch dos lancamentos
            switch (tipoDinamico)
            {
                case TipoValorDinamico.NumeroCadastro: cadastros = lancSelecionadosGrid.Select(l => l.NumeroCadastro.ToString()).Distinct();
                    break;
                case TipoValorDinamico.CMC: cadastros = lancSelecionadosGrid.Select(l => l.CMC.ToString()).Distinct();
                    break;
                case TipoValorDinamico.Edital: cadastros = lancSelecionadosGrid.Select(l => l.ValorDinamico).Distinct();
                    break;
                case TipoValorDinamico.AutoInfracao: cadastros = lancSelecionadosGrid.Select(l => l.ValorDinamico).Distinct();
                    break;
                case TipoValorDinamico.Multa: cadastros = lancSelecionadosGrid.Select(l => l.IdMulta.ToString()).Distinct();
                    break;
                case TipoValorDinamico.Notificacao: cadastros = lancSelecionadosGrid.Select(l => l.ValorDinamico).Distinct();
                    break;
                case TipoValorDinamico.Exercicio: cadastros = lancSelecionadosGrid.Select(l => l.ValorDinamico.ToString()).Distinct();
                    break;
                case TipoValorDinamico.IdPessoa: cadastros = lancSelecionadosGrid.Select(l => l.IdPessoa.ToString()).Distinct();
                    break;
                default:
                    break;
            }

            if ((cadastros == null) || (string.IsNullOrEmpty(cadastros.FirstOrDefault())) || (cadastros.Count() == 0))
            {
                (Master as Page).MostrarAviso("Houve um problema ao agrupar os lançamentos. Atualize a pagina e tente novamente");
                return;
            }


            ITransaction trans = Singleton<GuiaBLL>.Instance.CurrentSession.BeginTransaction();
            List<ParametrosGuiaPadraoMaxicredito> listaParametrosEmissao = new List<ParametrosGuiaPadraoMaxicredito>();


            #region Validação data de vencimento
            DateTime dataVencimento = (DateTime)dtVencimento.Value;
            //Renovar foi extendido até 17/12 mas só pode ser pago até 30/12
            DateTime ultimoDiaVencimentoRenovar = Singleton<ParametroRenovarBLL>.Instance.RetornaUltimoDiaUtilVencimentoRenovar(DateTime.Now.Year);
            if (dataVencimento > ultimoDiaVencimentoRenovar)
            {
                (Master as Page).MostrarAviso("Vencimento maximo para "  + ultimoDiaVencimentoRenovar.ToShortDateString());
                return;
            }
            #endregion

            foreach (var item in cadastros)
            {
                try
                {
                    IList<ViewModelLancamento> lancSelecionados = null;

                    switch (tipoDinamico)
                    {
                        case TipoValorDinamico.NumeroCadastro: lancSelecionados = lancSelecionadosGrid.Where(l => l.NumeroCadastro == Convert.ToInt32(item)).ToList<ViewModelLancamento>();
                            break;
                        case TipoValorDinamico.CMC: lancSelecionados = lancSelecionadosGrid.Where(l => l.CMC == Convert.ToInt32(item)).ToList<ViewModelLancamento>();
                            break;
                        case TipoValorDinamico.Edital: lancSelecionados = lancSelecionadosGrid.Where(l => l.ValorDinamico == item.ToString()).ToList<ViewModelLancamento>();
                            break;
                        case TipoValorDinamico.AutoInfracao: lancSelecionados = lancSelecionadosGrid.Where(l => l.ValorDinamico == item.ToString()).ToList<ViewModelLancamento>();
                            break;
                        case TipoValorDinamico.Multa: lancSelecionados = lancSelecionadosGrid.Where(l => l.ValorDinamico == item.ToString()).ToList<ViewModelLancamento>();
                            break;
                        case TipoValorDinamico.Notificacao: lancSelecionados = lancSelecionadosGrid.Where(l => l.ValorDinamico == item.ToString()).ToList<ViewModelLancamento>();
                            break;
                        case TipoValorDinamico.Exercicio: lancSelecionados = lancSelecionadosGrid.Where(l => l.ValorDinamico == item.ToString()).ToList<ViewModelLancamento>();
                            break;
                        case TipoValorDinamico.IdPessoa: lancSelecionados = lancSelecionadosGrid.Where(l => l.IdPessoa.ToString() == item.ToString()).ToList<ViewModelLancamento>();
                            break;
                        default:
                            break;
                    }


                    if (lancSelecionados == null)
                    {
                        (Master as Page).MostrarAviso("Houve um problema na seleção de lançamentos " + item.ToString());
                        return;
                    }

                    if (lancSelecionados.Count > 12)
                    {
                        (Master as Page).MostrarAviso("Só é permitido 12 parcelas por cadastro! Verifique a seleção do cadastro " + item.ToString());
                        return;
                    }

                    ParametroRenovarCDL parametrosAno = Singleton<ParametroRenovarBLL>.Instance.RetornaParametroAVistaExecicio(DateTime.Now.Year);

                    #region RetornaPessoaLogada
                    int? idContador;
                    int? idPessoaLogada;
                    int? idUsuarioSiatuPraca;
                    string nomePessoaLogada;
                    ViPessoaTodasCDL pessoa;
                    RetornaPessoaLogada(lancSelecionados, out idContador, out idPessoaLogada, out idUsuarioSiatuPraca, out nomePessoaLogada, out pessoa);
                    #endregion

                    //4741 - bloqueio de órgão públicos no renovar
                    if (CnpjsBloqueados.Contains(pessoa.CpfCnpj))
                    {
                        (Master as Page).MostrarAviso("Não é possível realizar o Renovar com este contribuinte");
                        //Response.Redirect("~/Pages/Siatu/renovar/RenovarOffline.aspx");
                        return;
                    }
               
                    if (pessoa.Tipo.Contains("PJ"))
                    {
                        if (lancSelecionados.Any(l => l.SaldoPrincipal < parametrosAno.ValorMinimoPj))
                        {
                            (Master as Page).MostrarAviso("Valor minimo para PJ é R$" + parametrosAno.ValorMinimoPj);
                            return;
                        }
                    }
                    else
                    {
                        if (lancSelecionados.Any(l => l.SaldoPrincipal < parametrosAno.ValorMinimoPf))
                        {
                            (Master as Page).MostrarAviso("Valor minimo para PF é R$" + parametrosAno.ValorMinimoPj);
                            return;
                        }
                    }


                    foreach (ViewModelLancamento lanc in lancSelecionados)
                    {
                        // Em 2021 conforme passado no chamado 4346, acompanhamento 29-06-2021 09:48
                        // Parcelamentos normais ou DA poderão aderir ao programa

                        IList<LancamentoCDL> LancParcLanc = Singleton<LancamentoBLL>.Instance.VerificaParcelamento(lanc.Id);
                        if (LancParcLanc != null && LancParcLanc.Count() > 0)
                        {
                            Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.CancelarParcelamentoDA(lanc.IdTributo,
                                    idUsuarioSiatuPraca, "ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2021 - WEB. " + nomePessoaLogada,
                                    "PARCELAMENTO CANCELADO POR ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2021 - WEB. " + nomePessoaLogada,
                                     trans,
                                     lanc.Id);

                        }

                    }


                    GuiaCDL guia = new GuiaCDL();
                    guia.DataGeracao = DateTime.Now;
                    guia.Observacoes = "RENOVAR BLUMENAU 2021";

                    //10% de honorários para lançamentos ajuizados em 2021
                    // Valor lancamento * (percentural * 0,01) EX: 1000 * (10 * 0,01) = 100
                    double vlrCustasCartorio = lancSelecionados.Where(l => l.CobrarHonor.Equals("Sim")).Sum(l => l.SaldoPrincipal) * (parametrosAno.PercentualHonorarios * 0.01);
                    double vlrHonorarioAdv = Math.Round(vlrCustasCartorio, 6);
                    guia.VlrHonorarioAdv = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(vlrCustasCartorio, DateTime.Now.Year), 6);
                    Singleton<GuiaBLL>.Instance.Insert(guia);


                    List<ParcelaParametroMaxicredito> parcelasEmissao = new List<ParcelaParametroMaxicredito>();

                    foreach (ViewModelLancamento lanc in lancSelecionados)
                    {
                        GuiaLancamentoCDL guiaLanc = new GuiaLancamentoCDL();
                        guiaLanc.Guia = guia;

                        double jurosDa = 0.00, multaDa = 0.00;

                        //DESCONTO então = Juros - (% do total de juros) EX: (1000 * 0,9) = 900 - 1000 = 100 reais de multa/juros
                        jurosDa = lanc.ValorJuros - (lanc.ValorJuros * (parametrosAno.DescontoMulta01 * 0.01));
                        multaDa = lanc.ValorMulta - (lanc.ValorMulta * (parametrosAno.DescontoMulta01 * 0.01));


                        guiaLanc.JurosDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(jurosDa, DateTime.Now.Year), 6);
                        guiaLanc.MultaDa = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(multaDa, DateTime.Now.Year), 6);
                        guiaLanc.Desconto = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.ValorJuros + lanc.ValorMulta, DateTime.Now.Year), 6);
                        guiaLanc.VlrPrincipal = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoTotal, DateTime.Now.Year), 6);
                        guiaLanc.VlrTotal = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoPrincipal, DateTime.Now.Year), 6);
                        guiaLanc.Percentual = Math.Round((lanc.SaldoPrincipal / lancSelecionados.Sum(l => l.SaldoPrincipal)) * 100, 6);
                        guiaLanc.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.Id);
                        Singleton<GuiaLancamentoBLL>.Instance.Insert(guiaLanc);

                        parcelasEmissao.Add(new ParcelaParametroMaxicredito()
                        {
                            PrincipalAtualizado = lanc.SaldoPrincipal,
                            NumeroParcela = lanc.ValorDinamico,
                            Juros = lanc.ValorJuros,
                            Multa = lanc.ValorMulta,
                            Desconto = lanc.ValorJuros + lanc.ValorMulta,
                            SubTotal = lanc.SaldoPrincipal + lanc.ValorJuros + lanc.ValorMulta,
                            Total = lanc.SaldoPrincipal
                        });


                        //Criar lancamento renovar
                        RenovarLancamentoCDL renovarLanc = Singleton<RenovarLancamentoBLL>.Instance.GetByLancamento(lanc.Id) ?? new RenovarLancamentoCDL();
                        renovarLanc.Data = DateTime.Now;
                        renovarLanc.IdLancamento = lanc.Id;
                        renovarLanc.VlrDescJuros = guiaLanc.JurosDa;
                        renovarLanc.VlrDescMulta = guiaLanc.MultaDa;
                        //renovarLanc.VlrHonorarioAdv =Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir((lanc.CobrarHonor.Equals("Sim") ? (lanc.SaldoPrincipal * 0.1) : 0), DateTime.Now.Year), 6);
                        renovarLanc.VlrHonorarioAdv = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.CobrarHonor.Equals("Sim") ? lanc.SaldoPrincipal * (parametrosAno.PercentualHonorarios * 0.01) : 0, DateTime.Now.Year);
                        renovarLanc.VlrSaldoLancamento = Math.Round(Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lanc.SaldoPrincipal, DateTime.Now.Year), 6);
                        renovarLanc.IdPessoaContador = idContador;
                        renovarLanc.IdPessoaLogada = idPessoaLogada;
                        renovarLanc.IdUsuarioSiatu = idUsuarioSiatuPraca;
                        renovarLanc.Exercicio = DateTime.Now.Year;

                        if (renovarLanc.Id > 0)
                            Singleton<RenovarLancamentoBLL>.Instance.Update(renovarLanc);
                        else
                            Singleton<RenovarLancamentoBLL>.Instance.Insert(renovarLanc);
                    }

                    ViewModelLancamento lancRef = lancSelecionados.First();


                    //Criação da doc_arrecadação - PK_FEESC
                    string retorno = Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(null,
                        Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dataVencimento), guia.Id, lancRef.IdTributo,
                        lancRef.IdPessoa, lancRef.IdImovel, 1, "N", true, idUsuarioSiatuPraca, 17, 0, trans, guia.VlrHonorarioAdv);
                    int idDocArrecadacao;
                    if (!int.TryParse(retorno, out idDocArrecadacao))
                    {
                        throw new Exception(retorno);
                    }


                    listaParametrosEmissao.Add(new ParametrosGuiaPadraoMaxicredito()
                    {
                        CpfCnpj = pessoa != null ? pessoa.CpfCnpj : null,
                        IdPessoa = pessoa != null ? pessoa.Id : 0,
                        IdImovel = lancRef.IdImovel != null ? Convert.ToInt32(lancRef.IdImovel) : 0,
                        IdTributo = lancRef.IdTributo,
                        Honorarios = vlrHonorarioAdv,
                        Parcelas = parcelasEmissao,
                        Observacoes = guia.Observacoes,
                        DocArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacao),
                    });
                }

                catch (Exception ex)
                {
                    trans.Rollback();
                    (Master as Page).MostrarAviso(string.Format("Erro ao gerar arrecadação do renovar. Token: " + Global.Log("Erro ao gerar arrecadação do renovar 2021", ex).Token));
                    return;
                }

            }

            byte[] bytes = null;
            try
            {
                bytes = ApiSiatuDocumentos.Instance.RetornaRelatorios(listaParametrosEmissao, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiasRecolhimento);
            }
            catch (Exception exApi)
            {
                trans.Rollback();
                (Master as Page).MostrarAviso(string.Format("Erro ao gerar PDF do renovar. Token: " + Global.Log("Erro ao gerar PDF Renovar 2021", exApi).Token));
                return;
            }

            if (bytes == null)
            {
                trans.Rollback();
                (Master as Page).MostrarAviso(string.Format("Erro ao gerar PDF do renovar"));
                return;
            }

            trans.Commit();
            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + (listaParametrosEmissao.Count > 1 ? "Guias de Recolhimento Renovar 2021.pdf" : "Guia de Recolhimento Renovar 2021.pdf"));
            Response.BinaryWrite(bytes);
            Response.Flush();


        }

        private void RetornaPessoaLogada(IList<ViewModelLancamento> lancSelecionados, out int? idContador, out int? idPessoaLogada, out int? idUsuarioSiatuPraca, out string nomePessoaLogada, out ViPessoaTodasCDL pessoa)
        {
            idContador = Singleton<PessoaLogada>.Instance.RetornaIdPessoaContadorLogado();
            idContador = idContador.Value.Equals(0) ? null : idContador;

            idPessoaLogada = null;
            ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (pessoaLogada != null) { idPessoaLogada = pessoaLogada.Id; }

            idUsuarioSiatuPraca = Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado();
            idUsuarioSiatuPraca = idUsuarioSiatuPraca.Value.Equals(0) ? null : idUsuarioSiatuPraca;

            nomePessoaLogada = "";
            if (idContador != null)
                nomePessoaLogada = "Contador : " + Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador).Nome;
            else if (idUsuarioSiatuPraca != null)
                nomePessoaLogada = "Praça : " + Singleton<UsuarioBLL>.Instance.SelectByKey(idUsuarioSiatuPraca).Nome;

            pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancSelecionados.FirstOrDefault().IdPessoa);
            if (pessoa == null)
                pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(lancSelecionados.FirstOrDefault().CpfCnpj);
            else
            {
                idPessoaLogada = pessoa.Id;
                nomePessoaLogada = pessoa.Nome;
            }


        }
        #endregion

        #region Tabela de lançamentos
        //Retorna lista lançamentos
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
            try
            {


                switch (parameters.Last())
                {
                    case "cmc":
                        arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                            RetornarLancamentosRenovar2021(cmc: int.Parse(parameters.First()), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
                        break;
                    case "cpfcnpj":
                        //string cnpjDigitado = parameters.First();
                        //if (CnpjsBloqueados.Contains(cnpjDigitado))
                        //{
                        //    DevExpress.Web.ASPxWebControl.RedirectOnCallback("~/Pages/Siatu/renovar/RenovarOffline.aspx");
                        //}
                        //else
                        //{
                        //    arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                        //        RetornarLancamentosRenovar2021(cpfCnpj: parameters.First(), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
                        //}
                        arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                            RetornarLancamentosRenovar2021(cpfCnpj: parameters.First(), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
                        break;
                    case "numcad":
                        //4571 - Permitir emissao de imovel desativado
                        int idImovel = Singleton<ViImovelBLL>.Instance.RetornaIdImovelNumCadastro(parameters.First());
                        if (idImovel > 0)
                        {

                            arrayJson = JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.
                                RetornarLancamentosRenovar2021(numeroCadastro: int.Parse(parameters.First()), dataAtualizacao: dtVencimento.Date.ToString("dd/MM/yyyy")));
                            VerificaPessoaSemCPFCNPJ(idImovel);
                        }
                        else
                        {
                            (Master as Page).MostrarAvisoCallback("Não foi possivel encontrar o imovel com este numero de cadastro", source as ASPxWebControl);
                            return;
                        }
                        break;
                }

            }
            catch (Exception ex)
            {
                string token = Global.Log("Erro ao buscar lançamento para renovar.", ex).Token;
                (Master as Page).MostrarAvisoCallback(string.Format("Erro ao buscar lançamento para renovar.\n\r TOKEN ERRO: " + token), source as ASPxWebControl);
                return;
            }
            cbBuscarLancamentos.JSProperties["cpPesquisa"] = e.Parameter;
            cbBuscarLancamentos.JSProperties["cpPessoaSemCPFCNPJ"] = (Boolean)Session["PessoaSemCPFCNPJ"];
            e.Result = arrayJson.Any() ? arrayJson.ToString() : string.Empty;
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


        /// <summary>
        /// Retorna bool se o botão selecionar pode ou nao ser ativado dependendo do tributo,exercico, motivo e se esta ajuizado/protestado
        /// </summary>
        /// <param name="codigoTributo"></param>
        /// <param name="exercicio"></param>
        /// <param name="motivo"></param>
        /// <param name="ajuizadoProtestado">1 - Esta protestado ou ajuizado; 0 - Não esta;</param>
        /// <returns></returns>
        private bool RetornaPermiteRenovar(int codigoTributo, int exercicio, int motivo, int ajuizadoProtestado)
        {
            List<int> tributos2021 = new List<int> { 989, 990, 503, 504, 308, 935, 172, 171, 901, 988, 996, 111, 999, 150, 928, 927, 161, 160, 159, 152, 156, 158, 157, 154, 153, 151, 960, 950, 961, 987, 300, 162, 131, 997, 992, 932, 993, 995, 303, 304, 301, 302, 305, 306, 933, 934, 940, 941, 900, 929, 800, 229, 230, 501, 502, 500, 158, 994, 902, 930, 555, 556, 931, 200, 991, 307, 400, 401 };

            List<int> motivos2021 = new List<int> { 3, 1 };

            if (exercicio == 2021)
            {
                //if (tributos2021.Contains(codigoTributo))
                {
                    if (motivos2021.Contains(motivo))
                        return ajuizadoProtestado == 0;
                }
            }

            return false;

        }

        //Selecionar lançamento; Botão de selecionar - Quais tributos e situações é permitido 
        protected void gdvLancamentos_CommandButtonInitialize(object sender, ASPxGridViewCommandButtonEventArgs e)
        {
            if (e.ButtonType.Equals(ColumnCommandButtonType.SelectCheckbox))
            {
                //e.Visible = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo")).EqualsIn(1, 3);

                int idTributo = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdTributo"));
                int idMotivo = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo"));
                int ajuizadoProtestado = Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "LancAjuizadoEProtestado"));

                //if ((idTributo.Equals(16) || idTributo.Equals(173) || idTributo.Equals(174) || idTributo.Equals(346) || idTributo.Equals(348) || idTributo.Equals(504) || idTributo.Equals(505))
                //    && Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo")).EqualsIn(8))
                //{
                //int? idContador = Singleton<PessoaLogada>.Instance.RetornaIdPessoaContadorLogado();
                //idContador = idContador.Value.Equals(0) ? null : idContador;

                //int? idPessoaLogada = null;
                //ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                //if (pessoaLogada != null) { idPessoaLogada = pessoaLogada.Id; }

                //if (idContador != null || idPessoaLogada != null)
                e.Visible = RetornaPermiteRenovar(idTributo, DateTime.Now.Year, idMotivo, ajuizadoProtestado);
                //}

                //if (Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "IdMotivo")).EqualsIn(3) &&
                //    Convert.ToInt32(gdvLancamentos.GetRowValues(e.VisibleIndex, "LancAjuizadoEProtestado")).EqualsIn(1))

                //Caso estiver invisivel, tirar a seleção pra nao permitir impressao
                if (!e.Visible)
                {
                    gdvLancamentos.Selection.UnselectRow(e.VisibleIndex);
                }
            }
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
        #endregion

        #region Extrato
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
        #endregion

        private void VerificaPessoaSemCPFCNPJ(int idImovel)
        {
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());

            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(imovel.IdPessoaProprietDireito);
            if ((imovel.IdPessoaProprietFato > 0) && (pessoa.CpfCnpj.Trim() == ""))
                pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(imovel.IdPessoaProprietFato);

            Session["PessoaSemCPFCNPJ"] = pessoa.CpfCnpj.Trim() == "";
        }

        #region Parcelamento
        IList<ViewModelLancamento> listaLancamento { get; set; }
        public IList<ParcelaCDL> ListaParcelas { get; set; }
        double Honorarios { get; set; }
        double jurosMulta = 0.00, descontoJuros = 0.00, descontoMulta = 0.00;
        List<ParcelaParametroMaxicredito> ListaParcelaParametros = new List<ParcelaParametroMaxicredito>();

        /// <summary>
        /// Calculo das parcelas (vencimento, valores,..)
        /// </summary>
        /// <param name="parametros">Array string onde o index 0 é a ação(atualizar ou parcelar) e os proximos são os idsLancamentos para parcelar. Divididos por ;</param>
        private void MontarParcelas(string[] parametros)
        {
            /*===========================================================================================================================
              *                                 ATENÇÂO, visão geral do calculo
              * 
              *     Recupera-se os dados dos laçamentos;
             *      
             *      Calculo honorarios 
             *         ° Somar saldo princial pela porcentagem do parametroRenovar em lançamentos onde CobrarHonor é SIM
             *      
             *      Calculo juros e multa com base nos lançamentos
             *         ° Pega-se a o valor do juros pela porcentagem do parametroRenovar Ex: Dar 90%  de desconto ate 6 parcelas
             *         ° Adiciona na variavel valorSaldo o saldo principal + juros e multas calculados
             *         ° Adiciona-se informações na ParcelaParametroMaxicredito para impressao do boleto
              *        ° Adiciona-se no txtSaldoDevedor o saldo original, sem honorario, juros e multa
             *         ° Adiciona-se os honorarios no saldo
             *          
             *      Total negociado 
             *         ° Saldo principal dos lancamentos + jurosMulta e honorarios
             * 
             *      Data vencimento da parcelas 
             *         ° Data atual mais a quantidade estabelecida no parametrosRenovar
             *         ° A primeira parcela pode ter quantidade de dias diferente Ex: 1° pra 15 dias e demais pra 30
             *          
             * 
             *      Calculo da parcela
             *         ° Copia-se o saldoDevedor para a variavel saldoDevedorParcela
             *         ° Usa-se juros composto de 1% no saldoDevedorParcela
             *         ° Pega-se o valor de 1% do saldoDevedorParcela  + saldoDevedorRestante / quantidadeParcelas
             *         ° Retira-se do saldoDevedorParcela o valor da parcela criada
             *          
             *      Total parcelamento = Sum valorParcela listaParcelas
              * */


            if (string.IsNullOrEmpty(txtQtdParcelas.Text))
                throw new Exception("Informe a quantidade de parcelas");

            ParametroRenovarCDL parametrosParcelamento = Singleton<ParametroRenovarBLL>.Instance.RetornaParametroParceladoExecicio(DateTime.Now.Year);

            int quantidadeParcelas = Convert.ToInt32(txtQtdParcelas.Text);
            if (quantidadeParcelas > parametrosParcelamento.QuantidadeParcelas)
                throw new Exception("Numero maximo de parcelas é " + parametrosParcelamento.QuantidadeParcelas);
            else if (quantidadeParcelas < 2)
                throw new Exception("Numero minimo de parcelas é 2");

            #region Recuperar os lançamentos selecionados
            LancamentoCDL lancamentoReferencia = Singleton<LancamentoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[1]));

            parametros = parametros.Where(val => val.ToString() != "atualizar" && val.ToString() != "parcelar" && val.ToString() != "").ToArray();
            listaLancamento = ViewModelLancamento.CreateList(
                JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.RetornarLancamentosRenovar2021(null, null, null, null, parametros, null)), GetTipoValorDinamico((int)lancamentoReferencia.IdTributo), (int)lancamentoReferencia.IdTributo);

            if (listaLancamento.Count < 1)
                throw new Exception("Não foi encontrado nenhum lançamento");
            #endregion




            Honorarios = listaLancamento.Where(l => l.CobrarHonor.Equals("Sim")).Sum(l => l.SaldoPrincipal) * (parametrosParcelamento.PercentualHonorarios * 0.01);
            txtHonorarios.Text = "R$" + Math.Round(Honorarios, 2).ToString();

            #region Calculo juros e multa + descontos + honorarios. Não é considerado juros composto de parcela aqui

            double valorSaldo = 0.00;
            foreach (var lanc in listaLancamento)
            {
                //DESCONTO então = Juros - (% do total de juros) EX: (1000 * 0,9) = 900 - 1000 = 100 reais de multa/juros

                if (quantidadeParcelas <= 6)
                {
                    jurosMulta += lanc.ValorJuros - (lanc.ValorJuros * (parametrosParcelamento.DescontoMulta06 * 0.01));
                    jurosMulta += lanc.ValorMulta - (lanc.ValorMulta * (parametrosParcelamento.DescontoMulta06 * 0.01));

                    descontoMulta += (lanc.ValorJuros * (parametrosParcelamento.DescontoMulta06 * 0.01));
                    descontoJuros += (lanc.ValorMulta * (parametrosParcelamento.DescontoMulta06 * 0.01));
                }
                else
                {
                    jurosMulta += lanc.ValorJuros - (lanc.ValorJuros * (parametrosParcelamento.DescontoMulta12 * 0.01));
                    jurosMulta += lanc.ValorMulta - (lanc.ValorMulta * (parametrosParcelamento.DescontoMulta12 * 0.01));

                    descontoMulta += (lanc.ValorJuros * (parametrosParcelamento.DescontoMulta12 * 0.01));
                    descontoJuros += (lanc.ValorMulta * (parametrosParcelamento.DescontoMulta12 * 0.01));
                }

                valorSaldo += lanc.SaldoPrincipal + jurosMulta;

                ListaParcelaParametros.Add(new ParcelaParametroMaxicredito()
                {
                    NumeroParcela = lanc.ValorDinamico,
                    Vencimento = DateTime.Now,
                    PrincipalAtualizado = lanc.SaldoPrincipal,
                    Juros = lanc.ValorJuros + lanc.ValorMulta,
                    SubTotal = lanc.SaldoTotal,
                    Desconto = (lanc.ValorJuros + lanc.ValorMulta) - jurosMulta,
                    Total = lanc.SaldoPrincipal + jurosMulta
                });

            }

            //Saldo devedor original sem honorarios.
            txtSaldoDevedor.Text = "R$" + Math.Round(listaLancamento.Sum(l => l.SaldoPrincipal), 2);

            valorSaldo += Honorarios;

            txtRedJurosMulta.Text = "R$" + Math.Round(descontoJuros + descontoMulta, 2);
            txtJurosMulta.Text = "R$" + Math.Round(jurosMulta, 2);

            #endregion

            txtTotalNegociado.Text = "R$" + Math.Round((listaLancamento.Sum(l => l.SaldoPrincipal) + jurosMulta + Honorarios), 2).ToString();

            #region Validações simples saldo / qtdeParcelas
            if (lancamentoReferencia.Pessoa != null)
            {

                if (lancamentoReferencia.Pessoa.Tipo == "J")
                {
                    if ((valorSaldo / quantidadeParcelas) < parametrosParcelamento.ValorMinimoPj)
                        throw new Exception("Para PJ, o valor minimo das parcelas é de R$" + parametrosParcelamento.ValorMinimoPj);
                }
                else
                {
                    if ((valorSaldo / quantidadeParcelas) < parametrosParcelamento.ValorMinimoPf)
                        throw new Exception("Para PF, o valor minimo das parcelas é de R$" + parametrosParcelamento.ValorMinimoPf);
                }
            }
            else if (lancamentoReferencia.Imovel != null)
            {
                ViPessoaTodasCDL pessoa = Singleton<ImovelProprietarioBLL>.Instance.SelectProprietarios((int)lancamentoReferencia.IdImovel).FirstOrDefault().Pessoa;
                if (pessoa.Tipo == "PJ")
                {
                    if ((valorSaldo / quantidadeParcelas) < parametrosParcelamento.ValorMinimoPj)
                        throw new Exception("Para PJ, o valor minimo das parcelas é de R$" + parametrosParcelamento.ValorMinimoPj);
                }
                else
                {
                    if ((valorSaldo / quantidadeParcelas) < parametrosParcelamento.ValorMinimoPf)
                        throw new Exception("Para PF, o valor minimo das parcelas é de R$" + parametrosParcelamento.ValorMinimoPf);
                }
            }
            #endregion


            DateTime dataVencimentoPrimeraParcela = DateTime.Now.AddDays(parametrosParcelamento.DiaVencimentoPrimeiraParcela);
            txtVenc1Parcela.Text = dataVencimentoPrimeraParcela.ToShortDateString();

            #region Criação das parcelasCDL, considera juros composto para o valor da parcela.
            double saldoDevedorParcela = valorSaldo;
            ListaParcelas = new List<ParcelaCDL>();

            for (int i = 1; i <= quantidadeParcelas; i++)
            {
                ParcelaCDL parcela = new ParcelaCDL();
                parcela.NroParcela = i;

                //Adicionar ao valor da parcela 1% do saldo devedor (Juros composto)
                double valorJurosSaldo = saldoDevedorParcela * (1 * 0.01);

                parcela.ValorParcela = Math.Round(((valorSaldo / quantidadeParcelas)) + valorJurosSaldo, 2);

                saldoDevedorParcela -= parcela.ValorParcela;

                parcela.TipoParcela = 2;
                if (i == 1)
                    parcela.DataVencimento = dataVencimentoPrimeraParcela;
                else
                {
                    if (i == 2)
                    {
                        parcela.DataVencimento = dataVencimentoPrimeraParcela.AddDays(parametrosParcelamento.VencimentoSegundaParcelaAPartirPrimeira);
                    }
                    else
                        parcela.DataVencimento = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Parse(txtVenc1Parcela.Text).AddMonths(i - 1));
                }
                ListaParcelas.Add(parcela);

            }

            txtTotalParcelamento.Text = "R$" + Math.Round(ListaParcelas.Sum(p => p.ValorParcela), 2);

            #endregion

            gvSelecao.DataSource = ListaParcelas;
            gvSelecao.DataBind();
            gvSelecao.ClientVisible = ListaParcelas.Count > 1;
            btnParcelar.Enabled = ListaParcelas.Count > 1;
        }

        protected void cbParcelamento_Callback(object sender, CallbackEventArgsBase e)
        {
            try
            {
                string[] parametros = e.Parameter.Split(';');
                if (parametros[0].Equals("atualizar"))
                {
                    MontarParcelas(parametros);
                }
                else
                {
                    //Recalcular tudo;
                    MontarParcelas(parametros);
                    if (ParcelarLancamentos(parametros))
                    {
                        lblMensagensErro.Text = "Parcelamento concluido!";
                        //linkSegundaVia.ClientVisible = true;
                    }
                    else
                        lblMensagensErro.Text = "Ocorreu um problema ao gerar o parcelamento!";

                }
            }
            catch (Exception ex)
            {
                lblMensagensErro.Text = "Erro: " + ex.Message;
            }
        }

        /// <summary>
        /// Irá cancelar os lancamentos; gerar parcelamento da; lanc_parc; insert das parcelasCDL; gerar doc_arrecadação; gerar pdf com os boletos e baixar;
        /// </summary>
        /// <param name="parametros">listaLancamento; ListaParcelas; Honorarios; ListaParcelaParametros; descontoJurosMulta; valorSaldo; jurosMulta;</param>
        /// <returns></returns>
        private bool ParcelarLancamentos(string[] parametros)
        {
            /*===========================================================================================================================
             *                   ATENÇÂO, o fluxo do parcelamento renovar é:
             * 
             * 1° - Cancelar os lancamentos;
             * 2° - Gerar o parcelamento, atraves da pk_lanc_saldo -> GeraRefisParcelamento
             * 3° - Gerar lancamento parcelamento, atraves da pk_lanc_saldo -> GeraParclancRefis
             * 4° - Inserir da tabela de ParcelaCDL, em 2013 existia a ParcelaOriginalRefis2013CDL, que nao é mais usada
             * 5° - Gerar doc arrecadação
             * 6° - Gerar PDF dos boletos usando SiatuDocumentos
             * 
             * */


            LancamentoCDL lancamentoReferencia = Singleton<LancamentoBLL>.Instance.SelectByKey(Convert.ToInt32(parametros[1]));
            parametros = parametros.Where(val => val.ToString() != "atualizar" && val.ToString() != "parcelar" && val.ToString() != "").ToArray();
            if (listaLancamento == null)
                listaLancamento = ViewModelLancamento.CreateList(
                    JsonItem.RetornaListaHashtableConvertidoArray(Singleton<LancamentoBLL>.Instance.RetornarLancamentosRenovar2021(null, null, null, null, parametros, null)), GetTipoValorDinamico((int)lancamentoReferencia.IdTributo), (int)lancamentoReferencia.IdTributo);



            // USUARIO RENOVARWEB - Como não é necessario login em 2021 para particiar, registrar como renovarweb user
            int idPessoaLogada = 111396;
            int idUsuarioSiatuPraca = 111396;
            string nomePessoaLogada = "RENOVAR WEB";


            ITransaction trans = Singleton<LancamentoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                #region Cancelar lancamentos
                foreach (ViewModelLancamento lanc in listaLancamento)
                {
                    ViParcelamentosAbertoPessoaCDL ListaParc = Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.SelectByKey(lanc.Id);

                    if (ListaParc != null)
                        Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.CancelaDaParcelamento(ListaParc.Id, (int)idPessoaLogada, ListaParc.IdTributo, nomePessoaLogada);
                    else
                        Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.CancelarLancamentoDA(lanc.IdTributo,
                                        idUsuarioSiatuPraca, "ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2021 - WEB. " + nomePessoaLogada,
                                        "PARCELAMENTO CANCELADO POR ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2021 - WEB. " + nomePessoaLogada,
                                         trans,
                                         lanc.Id);
                }

                #endregion

                #region Gerar parcelamento

                //Quando é IPTU, o lancamento nao tem pessoa. Buscar o proprietario do imovel
                int idPessoaParcelamento = 0;
                if (lancamentoReferencia.Pessoa == null)
                    idPessoaParcelamento = Singleton<ImovelProprietarioBLL>.Instance.SelectProprietarios((int)lancamentoReferencia.IdImovel).FirstOrDefault().Pessoa.Id;
                else
                    idPessoaParcelamento = lancamentoReferencia.Pessoa.Id;


                int idDaParcelamento = Singleton<LancamentoBLL>.Instance.GeraRefisParcelamento(
                                ListaParcelas.Count,
                                ListaParcelas.Sum(p => p.ValorParcela),
                                DateTime.Parse(txtVenc1Parcela.Text),
                                DateTime.Now,
                                idPessoaParcelamento,
                                listaLancamento.FirstOrDefault().IdTributo,
                                (int)idPessoaLogada,
                                nomePessoaLogada,
                                descontoJuros,
                                descontoMulta,
                                0,
                                0,
                                trans);
                #endregion


                if (idDaParcelamento > 0)
                {
                    /*gera parc lanc*/
                    foreach (var item in listaLancamento)
                    {
                        Singleton<LancamentoBLL>.Instance.GeraParclancRefis(
                            item.Id,
                            item.IdTributo,
                            idDaParcelamento,
                            item.ValorJuros,
                            item.ValorMulta,
                            item.SaldoPrincipal,
                            item.SaldoTotal,
                            item.ValorDesconto,
                            trans);

                    }

                    /*atualiza percentual do parcelamento */
                    Singleton<LancamentoBLL>.Instance.AtualizaPercentualParcRefis(idDaParcelamento, listaLancamento[0].IdTributo, trans);

                    /*insert na tabela parcela*/
                    double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
                    foreach (var item in ListaParcelas)
                    {
                        if ((listaLancamento[0].IdTributo == 16) || (listaLancamento[0].IdTributo == 173))
                            item.IdIssParcelamento = idDaParcelamento;
                        else
                            item.IdDaParcelamento = idDaParcelamento;

                        Singleton<ParcelaBLL>.Instance.Insert(item);
                    }



                    /* Gerar doc arrecadacao*/
                    string idsDoc = "";
                    //Metodo pra gerar doc arrecadação só aceita model lanc siatu
                    LancamentoSiatuCDL lancamento = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(lancamentoReferencia.Id);


                    foreach (ParcelaCDL parcela in ListaParcelas)
                    {
                        if (string.IsNullOrEmpty(idsDoc))
                            idsDoc = (Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaCarne(lancamento, parcela, 3, idPessoaLogada, 2, trans, true)).Id.ToString();
                        else
                            idsDoc += ";" + (Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaCarne(lancamento, parcela, 3, idPessoaLogada, 2, trans, true)).Id;
                    }


                    #region Geração e download dos boletos
                    byte[] bytes = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                    {
                        IdPessoa = idPessoaParcelamento,
                        CpfCnpj = lancamentoReferencia.Pessoa != null ? lancamentoReferencia.Pessoa.CpfCnpj : "",
                        IdTributo = (int)lancamentoReferencia.IdTributo,
                        IdImovel = lancamentoReferencia.IdImovel != null ? (int)lancamentoReferencia.IdImovel : 0,
                        Honorarios = Honorarios,
                        Parcelas = ListaParcelaParametros,
                        ListaIdsDocArrecadacao = idsDoc
                    }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadraoVariosBoletos);

                    Response.Buffer = true;
                    Response.Clear();

                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment; filename=Parcelamento_Renovar_2021.pdf");

                    Response.BinaryWrite(bytes);
                    Response.Flush();

                    #endregion

                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                trans.Rollback();
                Global.Log(e);
                throw e;
            }
            finally
            {
                if (!trans.WasRolledBack)
                    trans.Commit();

            }

            return true;
        }

        protected void txtQtdParcelas_Init(object sender, EventArgs e)
        {
            ASPxSpinEdit spin = sender as ASPxSpinEdit;
            ParametroRenovarCDL parametrosAnoParcelado = Singleton<ParametroRenovarBLL>.Instance.RetornaParametroParceladoExecicio(DateTime.Now.Year);
            if (parametrosAnoParcelado != null)
                spin.MaxValue = parametrosAnoParcelado.QuantidadeParcelas;
            else
                spin.MaxValue = 2;

        }

        #endregion

    }
}