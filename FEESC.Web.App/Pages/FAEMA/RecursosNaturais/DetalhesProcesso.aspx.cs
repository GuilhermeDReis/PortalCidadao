using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA.RecursosNaturais
{

    public partial class DetalhesProcesso : System.Web.UI.Page
    {

        private const string SOLICITAR_DOCUMENTO_LP = "ObterLicenciamentoAmbiental_SOLICITAR_DOCUMENTO_LP";
        private const string SOLICITAR_DOCUMENTO_LI = "ObterLicenciamentoAmbiental_SOLICITAR_DOCUMENTO_LI";
        private const string MARCAR_LP = "ObterLicenciamentoAmbiental_MARCAR_LP";
        private const string MARCAR_LI = "ObterLicenciamentoAmbiental_MARCAR_LI";
        double ValorLicenca { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("Abertura do processo", this));
                }
                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();
            }
            else
            {
                Master.AtualizarEtapas();
            }
            PreencherDadosProcesso();
        }

        void PreencherDadosProcesso()
        {
            //Dados do requerente
            ViPessoaTodasCDL requerente = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Master.AberturaProcesso.IdRequerente);
            lblNomeRequerente.Text = requerente.Nome;
            lblCPFCNPJRequerente.Text = requerente.CpfCnpjFormatado;
            lblEmailRequerente.Text = requerente.Email ?? "Não cadastrado";
            lblTelefoneRequerente.Text = requerente.Telefone ?? "Não cadastrado";

            //Dados de localização do imóvel
            lblMatricula.Text = Master.AberturaProcesso.NumeroMatricula;
            lblAreaUtilizada.Text = Master.AberturaProcesso.AreaUtilizada.ToString("###,###,##0.00");
            lblAreaTotal.Text = Master.AberturaProcesso.AreaTotalLote.ToString("###,###,##0.00");
            if (Master.AberturaProcesso.TipoArea.Equals(TipoArea.Urbana))
            {
                ViImovelCDL imovel = Master.AberturaProcesso.Imovel;
                lblEnderecoImovel.Text = imovel.ToString("tpl lgr, nrm, cpl - brr");
                ASPxLabel9.Text = "Inscrição cadastral:";
                lblInscCadastral.Text = imovel.InscricaoCadastral;
            }
            else
            {
                lblEnderecoImovel.Text = Master.AberturaProcesso.LogradouroRural;
                if (!string.IsNullOrEmpty(Master.AberturaProcesso.ComplementoRural))
                {
                    lblEnderecoImovel.Text += ", " + Master.AberturaProcesso.ComplementoRural;
                }
                ASPxLabel9.Text = "Número INCRA:";
                lblInscCadastral.Text = Master.AberturaProcesso.NumeroINCRA;
            }

            //Dados do processo
            string naoSeAplica = "Não se aplica";
            lblTipoProcesso.Text = Master.AberturaProcesso.TipoProcesso.DescricaoAssunto;

            GnClassificacaoCDL classificacao = Master.AberturaProcesso.Classificacao;
            lblClassificacaoProcesso.Text = classificacao.Nome;

            if (Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.CorteVegetacao) && Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.AvervacaoAreaVerde))
            {
                lblNroCadastroIBAMA.Text = Master.AberturaProcesso.NumeroCadastroIBAMA.HasValue ? Master.AberturaProcesso.NumeroCadastroIBAMA.Value.ToString() : naoSeAplica;
                lblReutilizacaoMadeira.Text =
                    Master.AberturaProcesso.HaveraReutilizacaoMadeira.Value ? "Sim" : "Não";
            }
            else
            {
                lblReutilizacaoMadeira.Text = naoSeAplica;
                lblNroCadastroIBAMA.Text = naoSeAplica;
            }

            if (Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.AverbacaoReservaLegal))
            {
                bool? pequenoProdutor = Master.AberturaProcesso.IsPequenoProdutor;
                lblPequenoProdutor.Text = pequenoProdutor.Value ? "Sim" : "Não";
            }
            else
            {
                lblPequenoProdutor.Text = naoSeAplica;
            }

            lblQuantidadeArvores.Text = naoSeAplica;
            if (Master.AberturaProcesso.QuantidadeArvores.HasValue)
            {
                lblQuantidadeArvores.Text = Master.AberturaProcesso.QuantidadeArvores.ToString();
            }

            IList<GnFinalidadeCDL> finalidades = Master.AberturaProcesso.Finalidades;
            lblFinalidadesProcesso.Text = "Não necessária";
            lblFinalidadesProcesso.ClientVisible = finalidades == null;
            lstFinalidades.ClientVisible = finalidades != null;
            lstFinalidades.DataSource = finalidades;
            lstFinalidades.DataBind();

            memoInfoAdicional.Text = Master.AberturaProcesso.InformacaoAdicional;

            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            if (Master.AberturaProcesso.Classificacao.TipoCalculo.Equals(1) &&
                    Master.AberturaProcesso.Classificacao.Unidade.Equals("UN"))
            {
                ValorLicenca = Singleton<FmTabelaValorClassificacaoBLL>.Instance.getValorClassificacaoQuantidade(Master.AberturaProcesso.Classificacao, Master.AberturaProcesso.QuantidadeArvores.Value);

            }
            else
            {
                ValorLicenca = Singleton<FmTabelaValorClassificacaoBLL>.Instance.getValorClassificacaoQuantidade(Master.AberturaProcesso.Classificacao, Master.AberturaProcesso.AreaUtilizada);
            }

            ValorLicenca *= valorUfir;
            lblValorTaxaProcesso.Text = ValorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));

            DocumentosRequeridosProcesso.BuscarDocumentos(Master.AberturaProcesso.TipoProcesso);
            IList<DocumentoCDL> docsClassificacao =
                Singleton<GnDocumentoClassificacaoBLL>.Instance.listaDocumentosClassificacao(Master.AberturaProcesso.Classificacao);
            if (docsClassificacao != null)
            {
                IList<DocumentoCDL> docsRequeridos = DocumentosRequeridosProcesso.DocumentosRequeridos;

                if (docsRequeridos == null || !docsRequeridos.Any())
                {
                    docsRequeridos = docsClassificacao;
                }
                else
                {
                    docsRequeridos = 
                        docsRequeridos.Union(docsClassificacao, new RetirarObjetosRepetidos<DocumentoCDL>("Id")).ToList();
                }
                DocumentosRequeridosProcesso.DocumentosRequeridos = docsRequeridos;
            }

            DocumentosRequeridosProcesso.CarregarDocumentos();
        }

        public class RetirarObjetosRepetidos<T> : IEqualityComparer<T>
        {
            string PropertyComparer { get; set; }

            public RetirarObjetosRepetidos() { }
            public RetirarObjetosRepetidos(string propridadeComparativa) { PropertyComparer = propridadeComparativa; }

            public bool Equals(T obj1, T obj2)
            {
                if (string.IsNullOrEmpty(PropertyComparer)) { return obj1.Equals(obj2); }

                object valor = obj1.GetType().GetProperty(PropertyComparer).GetValue(obj1);

                return valor == null ? false : valor.Equals(obj2.GetType().GetProperty(PropertyComparer).GetValue(obj2));
            }

            public int GetHashCode(T obj) { return obj.GetHashCode(); }
        }

        protected void btCriarProcesso_Click(object sender, EventArgs e)
        {
            Singleton<GnProcessoBLL>.Instance.CurrentSession.Clear();
            ITransaction trans = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
               
                int idProcesso = Singleton<GnProcessoBLL>.Instance.inserirProcesso(
                        null,
                        GnProcessoTipo.LicencaAmbiental,
                        Master.AberturaProcesso.TipoProcesso.Id,
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                        Master.AberturaProcesso.Classificacao,
                        Master.AberturaProcesso.Finalidades,
                        "PROCESSO ABERTO PELO NOVO SISTEMA DA FAEMA DE SOLICITAÇÃO DE RECURSOS NATURAIS VIA PORTAL DO CIDADÃO",
                        Master.AberturaProcesso.IdRequerente,
                        Master.AberturaProcesso.Imovel == null ? 0 : Master.AberturaProcesso.Imovel.IdImovel,
                        null,
                        null,
                        null,
                        null,
                        DocumentosRequeridosProcesso.DocumentosRequeridos,
                        trans);
                GnProcessoCDL gnProcesso = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);
                Singleton<GnProcessoBLL>.Instance.marcarFlagsLicencaAmbiental(gnProcesso, (bool)Session[MARCAR_LP], (bool)Session[MARCAR_LI]);
                PessoaLogadaRequerenteProjeto(Master.AberturaProcesso.IdRequerente, gnProcesso);
                SalvarComplementacaoProcesso(gnProcesso);
                ViPessoaTodasCDL requerente = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                string numeroExercicio = Singleton<ProcessoBLL>.Instance.GetNumeroExercicioFormattedByProcesso(idProcesso, '/', true);

                Singleton<GnProcessoBLL>.Instance.gerarTaxaLicenciamentoGenericoSemConsulta(gnProcesso,
                    ValorLicenca, gnProcesso.TipoProcesso,
                    "Lançamento referente ao processo de recursos naturais " +
                    gnProcesso.TipoProcesso.AssuntoErp + " - " + numeroExercicio,
                    trans);

                Singleton<GnOcorrenciaProcessoBLL>.Instance.InseriOcorrenciaInterno(gnProcesso,
                    TipoOcorrenciaProcesso.LancamentoGerado, requerente.Id, "Lançamento(s) gerado(s)",
                    null, 5);
                //EnviaEmailAberturaProcesso(processo); FUTURAMENTE quando houver os requerimentos
                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(idProcesso.ToString());
                Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript, false);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                LogToken lt = Global.Log(ex);
                Master.MostrarAviso("Ocorreu um erro ao tentar abrir o processo.<br /> Por favor tente novamente.<br /> Código do erro: " + lt.Token);
            }
        }

        private void SalvarComplementacaoProcesso(GnProcessoCDL gnProcesso)
        {
            FmComplementacaoProcessoCDL compl = new FmComplementacaoProcessoCDL();
            if (Master.AberturaProcesso.TipoArea.Equals(TipoArea.Rural))
            {
                EnderecoCDL enderecoRural = new EnderecoCDL();
                enderecoRural.DescBairro = Master.AberturaProcesso.BairroRural;
                enderecoRural.Complemento = Master.AberturaProcesso.ComplementoRural;
                enderecoRural.DescLogradouro = Master.AberturaProcesso.LogradouroRural;
                enderecoRural.DescMunicipio = "BLUMENAU";
                Singleton<EnderecoBLL>.Instance.Insert(enderecoRural);

                compl.Endereco = enderecoRural;
                compl.AreaTotalLote = Master.AberturaProcesso.AreaTotalLote;
                compl.NumeroINCRA = Master.AberturaProcesso.NumeroINCRA;
            }
            compl.AreaUtilizada = Master.AberturaProcesso.AreaUtilizada;
            compl.HaveraReutilizacaoMadeira = Master.AberturaProcesso.HaveraReutilizacaoMadeira;
            compl.InformacaoAdicional = Master.AberturaProcesso.InformacaoAdicional;
            compl.IsPequenoProdutor = Master.AberturaProcesso.IsPequenoProdutor;
            compl.MatriculaImovel = Master.AberturaProcesso.NumeroMatricula;
            compl.NumeroCadastroIBAMA = Master.AberturaProcesso.NumeroCadastroIBAMA;
            compl.DescricaoFinalidadeOutros = Master.AberturaProcesso.DescricaoFinalidadeOutros;
            compl.Processo = gnProcesso;
            compl.QuantidadeArvores = Master.AberturaProcesso.QuantidadeArvores;
            Singleton<FmComplementacaoProcessoBLL>.Instance.Insert(compl);
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }

        private static void PessoaLogadaRequerenteProjeto(int idRequerenteProjeto, GnProcessoCDL processo)
        {
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id != idRequerenteProjeto)
            {
                GnPermissaoVisualizacaoProcCDL permissao = new GnPermissaoVisualizacaoProcCDL();
                permissao.GnProcesso = processo;
                permissao.IdPessoaSiatu = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.Insert(permissao);
            }
        }
    }
}