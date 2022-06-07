using CodigoDeBarras;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu;
using FEESC.Web.App.Pages.Siatu;
using NHibernate;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace FEESC.Web.App.Pages.PracaEmpreendedor
{
    public partial class EmissaoDeTaxaBicim : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //OBS: BICIM de INSCRIÇÃO ja tem PJC, é inserido ao finalizar o bicim no praça.
            if (!IsPostBack)
            {
                //Precisa estar logado e ser PJC, caso nao esteja, realizar o login
                if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null || Singleton<PessoaLogada>.Instance.GetPessoaLogada().Cmc == null)
                    Response.Redirect("~/Default.aspx?returnUrl=/Pages/PracaEmpreendedor/EmissaoDeTaxaBicim.aspx");

                var cmcPessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Cmc;
                var pessoaPj = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(cmcPessoaLogada);
                if (pessoaPj == null)
                {
                    (Master as Page).MostrarAviso("Não existe pessoa jurídica contribuinte com o CMC: " + cmcPessoaLogada);
                    return;
                }
                else
                {
                    txtCmc.Text = pessoaPj.Cmc;
                    PesquisarLancamentosCMC(Convert.ToInt32(pessoaPj.Cmc));
                }
            }
        }

        /// <summary>
        /// Irá gerar a docArrecadação de acordo com o tipo de bicim
        /// </summary>
        /// <param name="lancamento"></param>
        /// <param name="trans"></param>
        /// <param name="pessoaPJ"></param>
        /// <returns></returns>
        public List<DocArrecadacaoCDL> geraDocArrecadacao(LancamentoCDL lancamento, ITransaction trans, PessoaPjContribuinteCDL pessoaPJ)
        {

            List<DocArrecadacaoCDL> listDocArrecadacao = new List<DocArrecadacaoCDL>();



            if (lancamento.Tributo.Id == 4)//GUIA
            {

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
                trans);



                var juros = Singleton<LancamentoBLL>.Instance.GetValorJuroAtualizadoUfir(dataVencimento, new DateTime(lancamento.Exercicio, 1, 1), lancamento.ValorLancamentoUfir);



                //juros = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(juros, DateTime.Now.Year);



                var multa = Singleton<MultaBLL>.Instance.GetMultaDANovo(lancamento.Tributo.Id, new DateTime(lancamento.Exercicio, 1, 1), 0, lancamento.ValorLancamentoUfir);
                var correcao = Singleton<Correcao>.Instance.GetCorrecao(DateTime.Now, new DateTime(lancamento.Exercicio, 1, 1), lancamento.ValorLancamentoUfir);
                var debitoAtualizado = lancamento.ValorLancamentoUfir + multa + juros;
                var reducao = multa * Convert.ToDouble(Singleton<MultaBLL>.Instance.RetornaReducaoMulta(DateTime.Now.Year, lancamento.Tributo.Id, 1));



                var totalReduzido = debitoAtualizado - reducao;



                Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaLancamento(
                idGuia,
                100,
                lancamento.ValorLancamentoUfir,
                correcao,
                juros,
                multa,
                reducao,
                totalReduzido,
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
                pessoaPJ.Id,
                null,
                1,//modalidade
                "N",
                true,
                Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu),
                DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO,
                0,
                trans));



                listDocArrecadacao.Add(Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado));
            }
            else if (lancamento.Tributo.Id == 3)
            {
                var parcelasDoUltimoLancAlvara = Singleton<ViParcelaCarneBLL>.Instance.GetParcelasLancamento(lancamento.Id);



                ViParcelaCarneCDL parcelaParaDoc;



                if (parcelasDoUltimoLancAlvara == null || parcelasDoUltimoLancAlvara.Count == 0)
                {
                    parcelaParaDoc = Singleton<ViParcelaCarneBLL>.Instance.RetornarTodasAsParcelasDoLancamento(lancamento.Id)[0];
                    if (parcelaParaDoc.SaldoParcela < 2)
                        return listDocArrecadacao;
                    //throw new EncerrarAnaliseException("O Contribuinte " + pessoa.Nome + " apresenta o lançamento " + lancamento.Id + "/" + lancamento.Exercicio + " em aberto, o total do valor em aberto é: " + string.Format(CultureInfo.GetCultureInfo("pt-BR"), "{0:C}", lancamento.ValorLancamento));
                }
                else
                    parcelaParaDoc = parcelasDoUltimoLancAlvara[0];



                DateTime dataVencimento;
                if (parcelaParaDoc.DataVencimento >= DateTime.Now.Date)
                    dataVencimento = parcelaParaDoc.DataVencimento;
                else
                    dataVencimento = DateTime.Now.AddDays(5);



                listDocArrecadacao.Add(Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(
                parcelaParaDoc.IdLancamento,
                pessoaPJ.Id,
                "EMISSÃO ISS ON-LINE",
                parcelaParaDoc.Id,
                dataVencimento.ToString("dd/MM/yyyy"),
                Convert.ToInt32(111396),
                DocArrecadacaoOrigemCDL.ORIGEM_SIATU_WEB));



            }
            return listDocArrecadacao;
        }

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCmc.Text))
            {
                (Master as Page).MostrarAviso("Digite o CMC!");
                return;
            }

            //verificar no banco
            int? cmc = Singleton<LancamentoBLL>.Instance.RetornaCMCSeExistir(txtCmc.Text);

            if (cmc == null)
            {
                (Master as Page).MostrarAviso("CMC não encontrado");
                return;
            }

            PesquisarLancamentosCMC((int)cmc);
        }

        /// <summary>
        /// Metodo que busca os lancamentos e preenche o gridLancamentos
        /// </summary>
        /// <param name="cmc">CMC</param>
        private void PesquisarLancamentosCMC(int cmc)
        {
            IList<Hashtable> listaLancamento = Singleton<LancamentoBLL>.Instance.RetornaLancamentoBicimPessoa(cmc.ToString());
            if (listaLancamento != null && listaLancamento.Count > 0)
            {
                List<ViewModelLancamento> LancamentoViewModel = new List<ViewModelLancamento>();
                foreach (var item in listaLancamento)
                {
                    LancamentoViewModel.Add(new ViewModelLancamento(item));
                }

                gridLancamentos.DataSource = LancamentoViewModel;
                gridLancamentos.DataBind();
                gridLancamentos.ClientVisible = true;

                btnEmitirBoleto.ClientVisible = true;
            }
            else
            {
                (Master as Page).MostrarAviso("Não foi encontrado lancamentos para o CMC " + cmc);
                return;
            }
        }

        protected void btnEmitirBoleto_Click(object sender, EventArgs e)
        {

            var lanc = gridLancamentos.GetSelectedFieldValues("Id_Lancamento");
            if (lanc.Count == 0)
                lanc = hfLancamentos.Get("dados").ToString().Split(';').ToList<object>();

            if (lanc.Count < 1)
            {
                (Master as Page).MostrarAviso("Não foi possivel recuperar os lancamentos. Tente novamente");
                return;
            }

            var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(Convert.ToInt32(lanc[0]));
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.RetornaBoletinPeloLancamento(Convert.ToInt32(lanc[0]));
            var pessoaPJ = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(lancamento.Pessoa.Id);
            List<DocArrecadacaoCDL> listDocArrecadacao = new List<DocArrecadacaoCDL>();

            if ((boletim == null) || (pessoaPJ == null))
            {
                (Master as Page).MostrarAviso("Ocorreu um erro ao buscar todos os dados. Tente novamente.");
                return;

            }

            ITransaction trans = Singleton<BcAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();

            #region Boletos/Taxas


            if (boletim.TipoServico == BcBoletimTipoServico.Inclusao && !pessoaPJ.EhMe.Contains('S') ||
                (boletim.TipoServico == BcBoletimTipoServico.Reativacao))
            {

                var parcelas = Singleton<ViParcelaCarneBLL>.Instance.GetParcelasLancamento(lancamento.Id);


                foreach (var parcela in parcelas)
                {
                    listDocArrecadacao.Add(
                    Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaCarne(
                    Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(lancamento.Id),
                    Singleton<ParcelaBLL>.Instance.SelectByKey(parcela.Id),
                    2,
                   111396,
                    7,
                    trans,
                    false));
                }
            }

            if (boletim.TipoServico == BcBoletimTipoServico.AlterEnderecoEAtividade ||
                boletim.TipoServico == BcBoletimTipoServico.AlterRazaoSocialESocio)
            // || boletim.TipoServico == BcBoletimTipoServico.Metragem retirado devido ao chamado 1781- estava imprimindo boleto  anterior ao gerado com valor da metragem nova.
            {
                listDocArrecadacao.AddRange(geraDocArrecadacao(lancamento, trans, pessoaPJ));
            }

            if (boletim.TipoServico == BcBoletimTipoServico.AlterRazaoSocialESocio ||
                (boletim.TipoServico == BcBoletimTipoServico.Reativacao))
            {

                DateTime dataVencimento = DateTime.Now.Date.AddDays(30);
                if (dataVencimento < new DateTime(lancamento.Exercicio, 4, 30))
                    dataVencimento = new DateTime(lancamento.Exercicio, 4, 30); //a menor data de vencimento deve ser 30 de abril do exercício atual
                else if (dataVencimento.Year > DateTime.Now.Year)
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
                pessoaPJ.Id,
                null,
                1,//modalidade
                "N",
                true,
                Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu),
                DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO,
                0,
                trans));



                listDocArrecadacao.Add(Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado));


            }

            if (((boletim.TipoServico == BcBoletimTipoServico.AlterEnderecoEAtividade) ||
                boletim.TipoServico == BcBoletimTipoServico.Metragem) &&
                (pessoaPJ.EhMe.Equals('N') || pessoaPJ.EhMe.Equals('S') && pessoaPJ.DataAbertura.AddYears(1) <= DateTime.Now))
            {
                var dataVencPrim = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Now);

                if (Singleton<DocArrecadacaoBLL>.Instance.GetDiffDate(DateTime.Now, dataVencPrim, 5, trans))
                    dataVencPrim = dataVencPrim.AddMonths(1);

                var usuarioLogado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

                int idCarne = Singleton<DocArrecadacaoBLL>.Instance.GeraLancamentoMobiliario(
                    pessoaPJ.Id,
                    DateTime.Now.Year,
                    DateTime.Now,
                    dataVencPrim,
                    Convert.ToInt32(usuarioLogado.IdUsuarioSiatu),
                    trans);

                if (idCarne > 0)
                {

                    if (lancamento.ValorLancamento >= 10)
                    {
                        listDocArrecadacao.AddRange(geraDocArrecadacao(lancamento, trans, pessoaPJ));

                    }
                    else
                    {
                        Singleton<LancamentoBLL>.Instance.CancelaLancamentoBICIM(
                            DateTime.Now,
                            null,
                            null,
                            "Cancelamento feito pelo BICIM pois a taxa é menor que dez reais.",
                            lancamento.Id,
                            2,
                            4,
                            lancamento.Processo.Id,
                            Convert.ToInt32(usuarioLogado.IdUsuarioSiatu),
                            trans);
                    }
                }
            }

            #endregion

            trans.Commit();

            byte[] rel = null;

            if (listDocArrecadacao.Count < 1)
            {
                (Master as Page).MostrarAviso("Ocorreu um erro ao gerar o boleto. Tente novamente mais tarde.");
                return;
            }

            #region API SIATU DOCUMENTOS - Geração do relatorio e download
            try
            {
                rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                {

                    DocArrecadacao = listDocArrecadacao.FirstOrDefault(),
                    IdPessoa = pessoaPJ.Id,
                    IdTributo = lancamento.Tributo.Id,
                }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaPdfBoleto);
            }
            catch (Exception exeptition)
            {
                (Master as Page).MostrarAviso("Ocorreu um erro ao gerar a guia. Erro:" + exeptition.Message.ToString());
            }
            if (rel == null)
            {
                (Master as Page).MostrarAviso("Ocorreu um erro ao gerar a guia");
                return;
            }



            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", ("attachment; filename=Boleto BICIM " + boletim.Numero + ".pdf"));

            Response.BinaryWrite(rel);

            Response.Flush();
            #endregion
        }
    }
    
    /// <summary>
    /// Classe usada apenas pra colocar no gridLancamentos.
    /// </summary>
    class ViewModelLancamento
    {
        public string Id_Lancamento { get; set; }
        public string Numero_Consulta { get; set; }
        public string CMC { get; set; }
        public string Status { get; set; }
        public string Exercicio { get; set; }
        public string Valor { get; set; }

        /// <summary>
        /// Converter um item hastable para o objeto da classe
        /// </summary>
        /// <param name="Item">Hashtable, item que vem do banco.</param>
        public ViewModelLancamento(Hashtable Item)
        {
            Id_Lancamento = Item["ID_LANCAMENTO"].ToString();
            Numero_Consulta = Item["NUMERO_CONSULTA"] != null ? Item["NUMERO_CONSULTA"].ToString() : "";
            CMC = Item["CMC"].ToString();
            Status = Item["STATUS"].ToString();
            Exercicio = Item["EXERCICIO"].ToString();
            Valor = Item["VALOR"].ToString();

        }
    }

}