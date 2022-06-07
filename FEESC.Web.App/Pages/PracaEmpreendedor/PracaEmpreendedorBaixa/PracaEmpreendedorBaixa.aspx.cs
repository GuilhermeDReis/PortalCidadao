using DevExpress.Web;
using FEESC.Componentes.Generico;
using FEESC.Framework;
using FEESC.Model;
using FEESC.Model.BLL;
using FEESC.Model.BLL.ERP;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa
{
    public partial class PracaEmpreendedorBaixa : System.Web.UI.Page
    {
        public PessoaPjContribuinteCDL PessoaPjContribuinte { get; private set; }

        public RetornoUsuario RetornoUsuario { get; set; }

        //public Pendencias Pendencias { get; set; }

        public ASPxHiddenField hfInformacoes { get { return hiddenFieldInformacoes; } }

        //public LancamentoSiatuCDL LancamentoTaxaDiversa { get; private set; }

        public int IdBoletimInformacao { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            VerificaLoginUsuario();
        }

        public RetornoUsuario VerificaseExisteProcessoDeBaixaEmAndamento(string cmc)
        {
            return Singleton<BcBoletimInformacaoBLL>.Instance.VerificaSeJaTemUmProcessoDeBaixaAbertoParaCMCInformado(cmc);
        }

        private void VerificaLoginUsuario()
        {
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null && Session["Contador"] == null)
                Response.Redirect("~/Default.aspx");
        }

        protected void callbackBuscarContribuinte_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            var cmc = UCLocalizarContribuinte.RetornaCmcInformado();

            var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            PessoaPjContribuinte = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(cmc);

            if (PessoaPjContribuinte == null)
            {
                panelTodosDados.ClientVisible = false;
                Master.FPopupMensagem1.ApresentarMensagemCallback("Não foi encontrado nenhum contribuinte com o CMC " + cmc, "Aviso", 520, FPopupMensagem.TipoMensagemFPopup.Aviso, callbackBuscarContribuinte);
                return;
            }

            var retorno = VerificaseExisteProcessoDeBaixaEmAndamento(cmc);

            if (retorno.BooleanRetorno)
            {
                Master.FPopupAvisoBarra1.ApresentarMensagemCallback(retorno.MensagemUsuarioToString(retorno.Notifications), 6000, Color.Red, Color.Black, callbackBuscarContribuinte);
                return;
            }


            //TODO: FAZER UMA FUNCIONALIDADE PARA PESQUISAR CONTADOR TBM PARA CRIAR O BICIM
            //if (pessoaLogada.Id != PessoaPjContribuinte.Id || pessoaLogada.Id != PessoaPjContribuinte.Id)
            //{
            //UCLocalizarContribuinte.LimparCampos();
            //Master.FPopupAvisoBarra1.ApresentarMensagemCallback("O CMC digitado não pertence à pessoa logada no Portal do Cidadão.",5000,Color.Red,Color.Black,callbackBuscarContribuinte);
            //return;
            //}

            UCContribuinte.LimparCampos();
            UCEndereco.LimparCampos();
            UCAtividadesEconomicas.LimparGrid();
            UCContador.LimparCampos();
            UCEscolhaTipoBaixa.LimparCampos();
            UCEscolhaTipoBaixa.IdPessoaContribuinte = PessoaPjContribuinte.Id;
            UCEscolhaTipoBaixa.DefineTipoServico(BcBoletimTipoServico.BaixaNormal);


            if (PessoaPjContribuinte.DataEncerramento.HasValue || PessoaPjContribuinte.IdPessoaSituacaoAlvara == 8)
            {
                panelTodosDados.ClientVisible = false;
                Master.FPopupMensagem1.ApresentarMensagemCallback("O contribuinte com o CMC " + cmc + " já encontra-se inativo/baixado, não é possível abrir um boletim de baixa para o mesmo", "Aviso", 520, FPopupMensagem.TipoMensagemFPopup.Aviso, callbackBuscarContribuinte);
                return;
            }

            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(PessoaPjContribuinte.Id);

            if (pessoa == null)
            {
                panelTodosDados.ClientVisible = false;

                //var mensagem =string.Format("{0}", (Notification.BICIM_Erro_Cadastro_Contribuinte).Mensagem); //"Ops! Desculpe, mas este contribuinte encontra-se com erro, entre em contato com a Praça do Empreendedor informando essa mensagem e o CMC do contribuinte";
                Master.FPopupMensagem1.ApresentarMensagemCallback((Notification.BICIM_Erro_Cadastro_Contribuinte).Mensagem, "Erro", 500, FPopupMensagem.TipoMensagemFPopup.Erro, callbackBuscarContribuinte);
                return;
            }

            Session["PRACA_EMP_BAIXA_INF_ID_PESSOA"] = pessoa.Id;

            UCContribuinte.CarregarInformacoes(PessoaPjContribuinte);
            UCEndereco.CarregarInformacoes(pessoa, PessoaPjContribuinte.AreaUtilizada.ToString());
            UCAtividadesEconomicas.CarregarInformacoes(cmc);
            UCContador.CarregarInformacoes(PessoaPjContribuinte);

            panelTodosDados.ClientVisible = true;
        }

        private BcBoletimInformacaoBLL.GravarBoletimParam PreencheBoletim(ITransaction trans)
        {
            var tipoServico = (int)UCEscolhaTipoBaixa.TipoServico;
            if (tipoServico == 0)
            {
                Master.FPopupMensagem1.ApresentarMensagemCallback("É necessário escolher um tipo de processo (Baixa Normal /Baixa Retroativa)", "Aviso", 520, FPopupMensagem.TipoMensagemFPopup.Aviso, callbackBuscarContribuinte);
                return null;
            }

            var cmc = UCLocalizarContribuinte.RetornaCmcInformado();

            var boletim = new BcBoletimInformacaoBLL.GravarBoletimParam();

            UCContribuinte.PegarInformacoes(boletim);
            UCEndereco.PegarInformacoes(boletim);
            UCAtividadesEconomicas.PegarInformacoes(boletim, cmc);
            UCContador.PegarInformacoes(boletim);
            boletim.TipoServico = tipoServico;
            boletim.Cmc = cmc;
            boletim.EhMei = PessoaPjContribuinte.EhMei == "N" ? false : true;

            var tipoprocesso = new BcBoletimInformacaoBLL.TipoProcesso((BcBoletimTipoServico)boletim.TipoServico);
            boletim.TipoProcesso = tipoprocesso;

            var pessoaPorCMC = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(cmc);
            boletim.IdPessoaCadastro = pessoaPorCMC.Id;

            int idProcesso = Singleton<ProcessoErpBLL>.Instance.CriaProcessoERP(
                    "39",
                    boletim.TipoProcesso.CodGrupo,
                    boletim.TipoProcesso.CodAssunto,
                    boletim.Pessoa.ChaveErp,
                    "Processo Criado Via Poral do Cidadão - baixa de estabelecimento.",
                    boletim.TipoProcesso.Sintese,
                    "17184",
                    "17184",
                    "N",
                    15,
                    trans);

            boletim.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            return boletim;
        }

        public LancamentoSiatuCDL GeraLancamento(int idprocesso, int idPessoaPjContribuinte, int idTributo, int idTaxaDiversa)
        {
            var valor = Math.Round(Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversa(idTributo, idTaxaDiversa), 6);

            var transc = Singleton<LancamentoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                //gera taxa (é necessário gerar a taxa para o SIATU nao duplicar o lançamento no final da operação 'no ato do pagamento')
                //var taxa = new TaxaCDL();
                ////idprocesso, valor, idTaxaDiversa
                //taxa.Processo = idprocesso;
                //taxa.VlrTotal = valor;
                //taxa.TributoTaxaDiversa = idTaxaDiversa;

                //Singleton<TaxaBLL>.Instance.Insert(taxa);


                //gera o lançamento
                //LancamentoSiatuCDL lancamento = new LancamentoSiatuCDL();
                //lancamento.IdPessoa = idPessoaPjContribuinte;
                //lancamento.Tributo = Singleton<TributoBLL>.Instance.SelectByKey(21);
                //lancamento.IdTaxa = idTaxaDiversa;
                //lancamento.ValorLancamento = valor;
                //lancamento.Exercicio = DateTime.Now.Year;
                //lancamento.DataEmissao = DateTime.Now.Date;
                //lancamento.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);
                //lancamento.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(1);

                //lancamento.IdProcesso = idprocesso; // COLOCAR ID PROCESSO NOS CASOS QUE GERAM TAXAS RETROATIVA E ME

                var tributo = Singleton<TributoBLL>.Instance.SelectByKey(21);
                //Singleton<LancamentoSiatuBLL>.Instance.Insert(lancamento);
                var idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                        DateTime.Now.Date,
                        DateTime.Now.Year,
                        valor,
                        idPessoaPjContribuinte,
                        idprocesso,
                        tributo.Id,
                        transc);

                Singleton<LancamentoSiatuBLL>.Instance.InseriLancClassContabil(idLancamento, 0, "");

                //gera componente e tributo contabil
                var tributoClassContabil = Singleton<TributoClassContabilBLL>.Instance.GetClassContabilTributo(DateTime.Now.Year, tributo);

                LancamentoComponenteCDL componente = new LancamentoComponenteCDL();
                componente.Descricao = tributoClassContabil.ContaReceitaPrincipal.Descricao;
                componente.IdLancamento = idLancamento;
                componente.Percentual = 100;
                componente.Valor = valor;
                componente.IdReceitaConta = tributoClassContabil.ContaReceitaPrincipal.Id;

                Singleton<LancamentoComponenteBLL>.Instance.Insert(componente);

                return Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(idLancamento);
            }
            catch (Exception ex)
            {

                throw new Exception("erro ao gerar lancamento" + ex.Message);
            }


        }

        public BcBoletimLancamentoTaxaCDL GeraBoletimLancamentoTaxa(int idBoletimInformacao, int idPessoaPjContribuinte, int idTributo, int idTaxaDiversa, int idLancamento)
        {
            BcBoletimLancamentoTaxaCDL bcimLancamentoTaxa = new BcBoletimLancamentoTaxaCDL();
            bcimLancamentoTaxa.IdBoletimInformacao = idBoletimInformacao;
            bcimLancamentoTaxa.IdPessoaPjContribuinte = idPessoaPjContribuinte;
            bcimLancamentoTaxa.IdTributo = idTributo;
            bcimLancamentoTaxa.IdTaxa = idTaxaDiversa;
            bcimLancamentoTaxa.IdLancamento = idLancamento;
            bcimLancamentoTaxa.DefineDataCriacao();

            Singleton<BcBoletimLancamentoTaxaBLL>.Instance.Insert(bcimLancamentoTaxa);

            return bcimLancamentoTaxa;
        }

        private void GeraTaxasBaixaNormal(int idProcesso, int idBoletim, EnumTipoEmpresa tipoEmpresa)
        {
            var retorno = new ObjetoRetornoBICIM();

            if (tipoEmpresa != EnumTipoEmpresa.MEI)
            {
                var lancamento = GeraLancamento(idProcesso, PessoaPjContribuinte.Id, 21, 11);
                var blt = GeraBoletimLancamentoTaxa(idBoletim, PessoaPjContribuinte.Id, 21, 11, lancamento.Id);
                retorno.IdBcBoletimLancamentoTaxaCDL = blt.Id;
                retorno.IdLancamentoTaxaDiversa = lancamento.Id;
            }
        }

        private void GeraTaxasBaixaRetroativa(int idProcesso, int idBoletim, EnumTipoEmpresa tipoEmpresa)
        {
            LancamentoSiatuCDL lancamento;

            switch (tipoEmpresa)
            {
                case EnumTipoEmpresa.MEI:

                    var multaMEI = GeraLancamento(idProcesso, PessoaPjContribuinte.Id, 21, 1963); //1963 multa MEI em siatublu.tributo_taxa_diversa
                    var blt = GeraBoletimLancamentoTaxa(idBoletim, PessoaPjContribuinte.Id, 21, 1963, multaMEI.Id);

                    break;
                case EnumTipoEmpresa.ME:

                    lancamento = GeraLancamento(idProcesso, PessoaPjContribuinte.Id, 21, 11);//Taxas diversas
                    GeraBoletimLancamentoTaxa(idBoletim, PessoaPjContribuinte.Id, 21, 11, lancamento.Id);

                    var multaME = GeraLancamento(idProcesso, PessoaPjContribuinte.Id, 21, 1964);//1964 multa MEI em siatublu.tributo_taxa_diversa
                    blt = GeraBoletimLancamentoTaxa(idBoletim, PessoaPjContribuinte.Id, 21, 1964, multaME.Id);

                    break;
                case EnumTipoEmpresa.Empresa:
                    lancamento = GeraLancamento(idProcesso, PessoaPjContribuinte.Id, 21, 11);//Taxas diversas
                    GeraBoletimLancamentoTaxa(idBoletim, PessoaPjContribuinte.Id, 21, 11, lancamento.Id);

                    var multaEmpresa = GeraLancamento(idProcesso, PessoaPjContribuinte.Id, 21, 8);//8 multa EMPRESA em siatublu.tributo_taxa_diversa
                    blt = GeraBoletimLancamentoTaxa(idBoletim, PessoaPjContribuinte.Id, 21, 8, multaEmpresa.Id);

                    break;
                default:
                    break;
            }
        }

        public EnumTipoEmpresa RetornaTipoDeEmpresa(PessoaPjContribuinteCDL pessoaPjContribuinte)
        {
            EnumTipoEmpresa retorno = EnumTipoEmpresa.Empresa;

            if (VerificaSeEhMEI(pessoaPjContribuinte))
            {
                retorno = EnumTipoEmpresa.MEI;
            }
            else if (VerificaSeEhME(pessoaPjContribuinte))
            {
                retorno = EnumTipoEmpresa.ME;
            }

            return retorno;
        }

        private bool VerificaSeEhMEI(PessoaPjContribuinteCDL pessoaPjContribuinte)
        {
            var retorno = false;

            if (pessoaPjContribuinte.EhMei.Equals("S") && pessoaPjContribuinte.DataFimMei == null)
            {
                retorno = true;
            }
            return retorno;
        }

        private bool VerificaSeEhME(PessoaPjContribuinteCDL pessoaPjContribuinte)
        {
            var retorno = false;

            if (pessoaPjContribuinte.EhMei.Equals("N") && (string.IsNullOrEmpty(pessoaPjContribuinte.EhMe) || pessoaPjContribuinte.EhMe.Equals("S")))
            {
                retorno = true;
            }
            return retorno;
        }

        private void AtualizaPessoaComProcesso(int idProcesso, int idPessoaPjContribuinte)
        {
            try
            {
                var pessoa = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(idPessoaPjContribuinte);
                pessoa.IdProcessoEncerramento = idProcesso;
            }
            catch (Exception ex)
            {

                throw new Exception("Erro ao atualizar pessoa com processo.");
            }
        }

        public RetornoUsuario TemPendencias(int idPessoa) // retornar o objeto do retorno com a mensagem.
        {
            return Singleton<LancamentoBLL>.Instance.VerificaSeTemAlgumLancamentoPendentePorIdPessoa(idPessoa);
        }

        protected void callbackGravarBoletim_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            string cmc = string.Empty;

            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            //RetornoUsuarioMensagem = TemPendencias(idPessoa);

            //e.Result = RetornoUsuarioMensagem.MensagemUsuarioToString(RetornoUsuarioMensagem.Notifications);

            try
            {
                cmc = UCLocalizarContribuinte.RetornaCmcInformado();

                PessoaPjContribuinte = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(cmc);



                RetornoUsuario = TemPendencias(PessoaPjContribuinte.Id);

                //e.Result = RetornoUsuarioMensagem.MensagemUsuarioToString(RetornoUsuarioMensagem.Notifications);

                if (!RetornoUsuario.BooleanRetorno)
                {
                    var tipoEmpresa = RetornaTipoDeEmpresa(PessoaPjContribuinte);

                    var boletim = PreencheBoletim(trans);

                    AtualizaPessoaComProcesso(boletim.Processo.Id, boletim.IdPessoaCadastro.Value);

                    IdBoletimInformacao = Singleton<BcBoletimInformacaoBLL>.Instance.GravarBoletim(boletim, trans, false);

                    if (boletim.TipoServico == (int)BcBoletimTipoServico.BaixaNormal)
                    {
                        GeraTaxasBaixaNormal(boletim.Processo.Id, IdBoletimInformacao, tipoEmpresa);
                    }
                    else
                    {
                        GeraTaxasBaixaRetroativa(boletim.Processo.Id, IdBoletimInformacao, tipoEmpresa);
                    }

                    //  GeraErroParaTestes();

                    //retorna o BcBoletimLancamentoTaxa com a tava diversa
                    var BcBoletimLancamentoTaxaCDL = Singleton<BcBoletimLancamentoTaxaBLL>.Instance.RetornarBcBoletimLancamentoTaxaTaxasDiversas(IdBoletimInformacao);
                    var idp = BcBoletimLancamentoTaxaCDL == null ? PessoaPjContribuinte.Id : BcBoletimLancamentoTaxaCDL.IdPessoaPjContribuinte;
                    var idl = BcBoletimLancamentoTaxaCDL == null ? 0 : BcBoletimLancamentoTaxaCDL.IdLancamento;

                    callbackGravarBoletim.JSProperties["cp_idl"] = new ClassUCrypt().Encrypt(idl.ToString());
                    callbackGravarBoletim.JSProperties["cp_idp"] = new ClassUCrypt().Encrypt(idp.ToString());
                    callbackGravarBoletim.JSProperties["cp_idBoletim"] = new ClassUCrypt().Encrypt(IdBoletimInformacao.ToString());
                    callbackGravarBoletim.JSProperties["cp_n"] = new ClassUCrypt().Encrypt("Boleto_Baixa_Taxa.pdf");

                    if (!trans.WasCommitted)
                    {
                        trans.Commit();
                    }

                    //if (cbEnviarEmail.Checked)
                    //{
                    //    //ENVIAR EMAIL
                    //    //DESCOMENTAR QUANDO ENTRAR EM PRODUCAO
                    //    var boletimCDL = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(IdBoletimInformacao);
                    //    new EmailPracaEmpreendedorBaixa(boletimCDL).EnviaEmailAoGravarBoletimBaixa();
                    //}
                }
                else
                {
                    e.Result = RetornoUsuario.MensagemUsuarioToString(RetornoUsuario.Notifications);
                }

            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log("Erro ao tentar gravar boletim de baixa!!! CMC usado: " + cmc, ex);
                //e.Result = "Ops! Desculpe, algo inesperado aconteceu. Código do erro: " + tk.Token;

                e.Result = string.Format("{0} {1}", (Notification.BICIM_Erro_Generico).Mensagem, tk.Token);
            }
        }

        public void GeraErroParaTestes()
        {
            throw new Exception("Erro Forçado para testes");
        }

        protected void callBackRedirecionamento_Callback(object source, CallbackEventArgs e)
        {
            callBackRedirecionamento.JSProperties["cp_idBoletim"] = new ClassUCrypt().Encrypt(IdBoletimInformacao.ToString());

            //Response.Redirect("www.google.com");

        }
    }

    public enum EnumTipoEmpresa
    {
        MEI = 0,
        ME = 1,
        Empresa = 2,

    }

    public class ObjetoRetornoBICIM
    {
        public int IdLancamentoTaxaDiversa { get; set; }
        public int IdLancamentoMultaMEI { get; set; }
        public int IdLancamentoMultaME { get; set; }
        public int IdLancamentoMultaEmpresa { get; set; }
        public bool EnMei { get; set; }
        public int IdPessoaContribuinte { get; set; }
        public int IdBoletim { get; set; }
        public int IdBcBoletimLancamentoTaxaCDL { get; set; }
    }

    //public class Pendencias
    //{
    //    public bool TemPendencias { get; set; }
    //    public string Mensagem { get; set; }

    //    public Pendencias(bool temPendencias, string mensagem)
    //    {
    //        if (temPendencias)
    //        {
    //            TemPendencias = true;
    //            Mensagem = string.Format("{0}", mensagem);
    //        }
    //    }

    //}
}

