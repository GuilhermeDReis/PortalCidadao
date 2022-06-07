
using System;
using NHibernate;
using Coolite.Ext.Web;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Consultas;
using DevExpress.Web;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Cartografia.Secretaria;
using FEESC.Report.Utils;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.DynamicFactory.Mensagens;
using DevExpress.XtraReports.UI;
using FEESC.Report.FAEMA.Requerimento;
using System.IO;
using FEESC.Framework.BLL;
using System.Text;
using FEESC.Framework.BLL.WSEmail;
using UCrypt.vb.ClassUCrypt;
using FEESC.Componentes.Log.Token;
using System.Linq;
using FEESC.Framework.CDL;

namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental
{
    public partial class TipoLicenciamento : System.Web.UI.Page
    {
        #region Constantes
        //const int TIPO_ASSUNTO_ESTABELECER = 153;
        private const string TIPO_PROCESSO_ABERTURA = "ObterLicenciamentoAmbiental_TIPO_PROCESSO_ABERTURA";
        private const string MARCAR_LP = "ObterLicenciamentoAmbiental_MARCAR_LP";
        private const string MARCAR_LI = "ObterLicenciamentoAmbiental_MARCAR_LI";
        private const string SOLICITAR_DOCUMENTO_LP = "ObterLicenciamentoAmbiental_SOLICITAR_DOCUMENTO_LP";
        private const string SOLICITAR_DOCUMENTO_LI = "ObterLicenciamentoAmbiental_SOLICITAR_DOCUMENTO_LI";
        private const string VALOR_LICENCA = "ObterLicenciamentoAmbiental_VALOR_LICENCA";
        #endregion

        #region Propriedades, Enumeradores

        private string ssINCRAEnderecoRural
        {
            get { return (string)Session["__INCRA_ENDERECO_RURAL"]; }
            set { Session["__INCRA_ENDERECO_RURAL"] = value; }
        }

        private string ssEmailRequerente
        {
            get { return Session["__EMAIL_REQUERENTE"] == null ? null : (string)Session["__EMAIL_REQUERENTE"]; }

        }

        private string ssEmailSolicitante
        {
            get { return Session["__EMAIL_SOLICITANTE"] == null ? null : (string)Session["__EMAIL_SOLICITANTE"]; }

        }

        private string ssComplementoAdicional
        {
            get { return Session["__COMPLEMENTO_ADICIONAL"] == null ? null : (string)Session["__COMPLEMENTO_ADICIONAL"]; }
            set { Session["__COMPLEMENTO_ADICIONAL"] = value; }
        }

        private string ssMatriculaEnderecoRural
        {
            get { return (string)Session["__MATRICULA_ENDERECO_RURAL"]; }
            set { Session["__MATRICULA_ENDERECO_RURAL"] = value; }
        }

        private EnderecoCDL ssEnderecoRural
        {
            get { return (EnderecoCDL)Session["__ENDERECO_RURAL"]; }
            set { Session["__ENDERECO_RURAL"] = value; }
        }

        public string NumeroLicenca
        {
            get
            {
                return (string)Session["Numero_licenca_renovacao"];
            }
        }

        public string ExercicioLicenca
        {
            get
            {
                return (string)Session["Exercicio_licenca_renovacao"];
            }
        }
        private CaConsultaCDL ssConsultaLicenca
        {
            get { return (CaConsultaCDL)Session["ssConsultaLicenca"]; }
            set { Session["ssConsultaLicenca"] = value; }
        }
        //  private FmTipoSolicitacaoProcessoCDL ssTipoSolicitacaoLicenca = null;
        private string ssIdsConsemas
        {
            get { return (string)Session["ssIdsConsemas"]; }
            set { Session["ssIdsConsemas"] = value; }
        }

        private bool ssPossuiLicenca
        {
            get { return Session["PossuiLicenca"] == null ? false : (bool)Session["PossuiLicenca"]; }
            set { Session["PossuiLicenca"] = value; }
        }

        public bool LicencaSemConsema
        {
            get { return Session["ssLicencaSemConsema"] == null ? false : (bool)Session["ssLicencaSemConsema"]; }
        }

        public bool ConsultaSemAtividade
        {
            get { return Session["ssConsultaSemAtividade"] == null ? false : (bool)Session["ssConsultaSemAtividade"]; }
        }
        private Dictionary<string, string> ssPortePotencial
        {
            get { return (Dictionary<string, string>)Session["ssPortePotencial"]; }
        }
        public bool RenovarLicenca
        {
            get { return Session["RenovarLicenca"] == null ? false : (Boolean)Session["RenovarLicenca"]; }
            set { Session["RenovarLicenca"] = value; }
        }
        private FmTipoSolicitacaoProcessoCDL ssTipoSolicitacaoLicenca
        {
            get { return Session["ssTipoSolicitacaoLicenca"] == null ? null : (FmTipoSolicitacaoProcessoCDL)Session["ssTipoSolicitacaoLicenca"]; }
            set { Session["ssTipoSolicitacaoLicenca"] = value; }
        }
        public enum IdentificaCampo
        {
            AreaConstruida = 1,
            AreaUtilizada = 2,
            AreaEdificada = 3,
            EfluenteSanitario = 4,
            NumeroFuncionarios = 5,
            UsaVeiculo = 6,
            ResiduosSolidos = 7
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("Tipo de licenciamento", this)); //Insere a página atual no mapa de etapas
                }
                Master.AtualizarEtapas();

                rpModalidade.ClientVisible = false;
                rpTipoSolicitacao.ClientVisible = true;
                cbpQuestoesLI.ClientVisible = false;
                cbpQuestoesLO.ClientVisible = false;
                rpLicenciamento.ClientVisible = false;
                cbpConfigLicenca.ClientVisible = false;
                
              
             

                hfSemAtividade.Set("semConsema", LicencaSemConsema);
                hfSemAtividade.Set("semAtiv", ConsultaSemAtividade);
                if (!string.IsNullOrWhiteSpace(ssIdsConsemas))
                    hfSemAtividade.Set("consema710000", ssIdsConsemas.Split(',').Any(x => x.Equals("621")));

                if (ConsultaSemAtividade)
                {
                    //rbDeclaraçãoAtividadeConstante.ClientVisible = true;
                    rbLicencaInstalacao.ClientVisible = rbLicencaOperacao.ClientVisible =
                        rbLicencaPrevia.ClientVisible = rbAutorizacaoAmbiental.ClientVisible = !ConsultaSemAtividade;
                }
                else {
                    //rbDeclaraçãoAtividadeConstante.Visible = false;
                }
                if (LicencaSemConsema)
                {
                    rbDeclaraçãoAtividadeConstante.Visible = true;
                    rbDeclaraçãoAtividadeConstante.ClientVisible = true;
                }
            }
            else
            {
                rblModalidade.DataBind();
                rblstSolicitacoes.DataBind();
                Master.AtualizarEtapas(); //Atualiza o mapa de etapas
            }
        }

        private int GetContribuinteProcesso(SwFiscTipoProcessoCDL tipoProcesso)
        {
            var processo = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            var pessoa = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(processo.Id);
            if (pessoa != null)
                if (pessoa.EhMei == "S")
                {
                    ASPxLabel2.Text = "Micro Empreendendores Indivudais MEIs são insentos de taxas. Processo no valor de ";
                }   
            if (Session["ssIdRequerenteProjeto"] != null)
                return (int)Session["ssIdRequerenteProjeto"];
            else return (int)Session["ssIdRequerentenLicenca"];
          
        }

        private void configuraAberturaProcessoLO(bool alteradoLiLO)
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();

            SwFiscTipoProcessoCDL tipoProcesso = confLicencas["LO"];
            //bool possuiLI = false;
            //bool possuiLP = false;
            //bool abrirLILO = false;
            //bool abrirLPLILO = false;
            bool marcarLP = false;
            bool marcarLI = false;
            bool solicitardocumentoLi = false;
            bool solicitarDocumentoLP = false;
            if (ssTipoSolicitacaoLicenca != null && !ssTipoSolicitacaoLicenca.Id.Equals(1))//diferente de novo
            {
                if (alteradoLiLO)
                {
                    marcarLI = true;
                    if (rbLOPossuiLP.Checked)
                    {
                        //possuiLP = true;
                        solicitarDocumentoLP = true;
                    }
                    //não possui LP, e quer abrir LPLI
                    else
                    {
                        //possuiLP = false;
                        marcarLP = true;
                    }
                }
                else
                {
                    //Se possui LI
                    if (rbLOPossuiLI.Checked)
                    {
                        //possuiLI = true;
                        solicitardocumentoLi = true;
                    }
                    //não possui LI
                    else
                    {
                        //possuiLI = false;
                        //não possui LI, e possui LP
                        if (rbLOPossuiLP.Checked)
                        {
                            //  abrirLILO = true;
                            marcarLI = true;
                            solicitarDocumentoLP = true;
                        }
                        //não possui LI, e deseja abrir LPLILO
                        else
                        {
                            //abrirLPLILO = true;
                            marcarLI = true;
                            marcarLP = true;
                        }
                    }
                }
            }
            //determinar o valor da licença
            double valorLicenca = 0;
            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            valorLicenca = Singleton<GnProcessoBLL>.Instance.getPreviaValorTaxaLicAmbiental(ssPortePotencial, ssConsultaLicenca, ssIdsConsemas, confLicencas["LO"], marcarLP, marcarLI);
            valorLicenca = valorLicenca * valorUfir;
            lblValor.Text = valorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
            Session[VALOR_LICENCA] = valorLicenca;
            Session[SOLICITAR_DOCUMENTO_LP] = solicitarDocumentoLP;
            Session[SOLICITAR_DOCUMENTO_LI] = solicitardocumentoLi;
            Session[MARCAR_LI] = marcarLI;
            Session[MARCAR_LP] = marcarLP;
            Session[TIPO_PROCESSO_ABERTURA] = tipoProcesso;
            pnlOpcoes.Visible = true;
            //mvLI.Visible = false;
            //pnlLI.Visible = false;
            ListaDocumentosRequeridos1.Consemas.Clear();
            IList<CaConsultaAtivFaemaCDL> ativFaema = null;
            if (ssConsultaLicenca != null)
            {
                ativFaema = Singleton<CaConsultaAtivFaemaBLL>.Instance.RetornaAtivFaemaConsulta(ssConsultaLicenca.Id);
                if (ativFaema != null)
                {
                    foreach (CaConsultaAtivFaemaCDL aF in ativFaema)
                        if (aF.Consema != null)
                            ListaDocumentosRequeridos1.Consemas.Add(aF.Consema);
                }
            }
            IList<FmConsemaCDL> consemas;
            if (ssIdsConsemas != null)
            {
                consemas = Singleton<FmConsemaBLL>.Instance.SelectConsemas(ssIdsConsemas);
                if (consemas != null)
                {
                    foreach (FmConsemaCDL c in consemas)
                        ListaDocumentosRequeridos1.Consemas.Add(c);
                }
            }
            ListaDocumentosRequeridos1.TiposProcesso.Clear();
            ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LO"]);
            if (marcarLI)
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LI"]);
            if (marcarLP)
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LP"]);

            if (marcarLI && marcarLP)// LO/LI/LP = REGULARIZAÇÃO
                ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(2);
            else
                ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);

            ListaDocumentosRequeridos1.ListaTipoSolicitacao.Clear();
            ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);
            //normas
            ListaDocumentosRequeridos1.Normas.Clear();
            IList<GnNormaCDL> listaNormas = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["LO"]);
            if (listaNormas != null)
                foreach (GnNormaCDL norma in listaNormas)
                    ListaDocumentosRequeridos1.Normas.Add(norma);
            if (marcarLI)
            {
                listaNormas = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["LI"]);
                if (listaNormas != null)
                    foreach (GnNormaCDL norma in listaNormas)
                        ListaDocumentosRequeridos1.Normas.Add(norma);

                if (marcarLP)
                {
                    listaNormas = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["LP"]);
                    if (listaNormas != null)
                        foreach (GnNormaCDL norma in listaNormas)
                            ListaDocumentosRequeridos1.Normas.Add(norma);
                }
            }

            foreach (FmConsemaCDL consema in ListaDocumentosRequeridos1.Consemas)
            {
                listaNormas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(consema);
                if (listaNormas != null)
                    foreach (GnNormaCDL norma in listaNormas)
                        ListaDocumentosRequeridos1.Normas.Add(norma);
            }
            ConfigurarPanelInfoProcesso(tipoProcesso, marcarLI, marcarLP);
            rpTipoSolicitacao.Visible = false;
            rpModalidade.Visible = false;
            if (ListaDocumentosRequeridos1.TiposProcesso.Count == 3)
            {
                var processo = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(504);
                var documentos = Singleton<DocumentoBLL>.Instance.RetornaDocsPorProcesso(processo.Id);
                ListaDocumentosRequeridos1.DocumentosProcesso = documentos;
                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(processo);
            }
            else if (ListaDocumentosRequeridos1.TiposProcesso.Count == 2 && marcarLI && !marcarLP)
            {
                var processo = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(230);
                var documentos = Singleton<DocumentoBLL>.Instance.RetornaDocsPorProcesso(processo.Id);
                ListaDocumentosRequeridos1.DocumentosProcesso = documentos;
                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(processo);
            }
            else if (ListaDocumentosRequeridos1.ListaTipoSolicitacao[0].Descricao == "Renovação" && !marcarLI && !marcarLP && ListaDocumentosRequeridos1.Modalidade.Descricao != "Condomínio")
            {
                var processo = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(225);
                var documentos = Singleton<DocumentoBLL>.Instance.RetornaDocsPorProcesso(processo.Id);
                ListaDocumentosRequeridos1.DocumentosProcesso = documentos;
                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(processo);

            }
            else if (ListaDocumentosRequeridos1.Modalidade.Descricao == "Condomínio" && ListaDocumentosRequeridos1.ListaTipoSolicitacao[0].Descricao == "Renovação" && !marcarLI && !marcarLP)
            {
                var processo = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(629);
                var documentos = Singleton<DocumentoBLL>.Instance.RetornaDocsPorProcesso(processo.Id);
                ListaDocumentosRequeridos1.DocumentosProcesso = documentos;
                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(processo);
            }
            ListaDocumentosRequeridos1.preencheTabelaDocumentos();
        }

        private void configuraAberturaProcessoLP()
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            SwFiscTipoProcessoCDL tipoProcesso = null;
            //bool possuiLP = false;
            //bool abrirLPLI = false;
            bool marcarLP = true;
            bool solicitarDocumentoLP = false;
            Session[SOLICITAR_DOCUMENTO_LI] = false;
            Session[SOLICITAR_DOCUMENTO_LP] = solicitarDocumentoLP;
            tipoProcesso = confLicencas["LP"];
            //determinar o valor da licença
            double valorLicenca = 0;
            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            valorLicenca = Singleton<GnProcessoBLL>.Instance.getPreviaValorTaxaLicAmbiental(ssPortePotencial, ssConsultaLicenca, ssIdsConsemas, confLicencas["LP"], false, false);
            valorLicenca = valorLicenca * valorUfir;
            lblValor.Text = valorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
            Session[VALOR_LICENCA] = valorLicenca;
            Session[MARCAR_LI] = false;
            Session[MARCAR_LP] = false;
            Session[TIPO_PROCESSO_ABERTURA] = tipoProcesso;
            pnlOpcoes.Visible = true;
            //pnlLP.Visible = false;
            ListaDocumentosRequeridos1.Consemas.Clear();
            IList<CaConsultaAtivFaemaCDL> ativFaema = null;
            if (ssConsultaLicenca != null)
            {
                ativFaema = Singleton<CaConsultaAtivFaemaBLL>.Instance.RetornaAtivFaemaConsulta(ssConsultaLicenca.Id);
                if (ativFaema != null)
                {
                    foreach (CaConsultaAtivFaemaCDL aF in ativFaema)
                        if (aF.Consema != null)
                            ListaDocumentosRequeridos1.Consemas.Add(aF.Consema);
                }
            }
            IList<FmConsemaCDL> consemas;
            if (ssIdsConsemas != null)
            {
                consemas = Singleton<FmConsemaBLL>.Instance.SelectConsemas(ssIdsConsemas);
                if (consemas != null)
                {
                    foreach (FmConsemaCDL c in consemas)
                        ListaDocumentosRequeridos1.Consemas.Add(c);
                }
            }
            ListaDocumentosRequeridos1.TiposProcesso.Clear();
            ListaDocumentosRequeridos1.ListaTipoSolicitacao.Clear();
            ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LP"]);
            //ListaDocumentosRequeridos1.TipoSolicitacao = ssTipoSolicitacaoLicenca;
            ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);
            ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
            ListaDocumentosRequeridos1.Normas.Clear();
            //normas do consema
            IList<GnNormaCDL> listaNormas = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["LI"]);
            foreach (FmConsemaCDL consema in ListaDocumentosRequeridos1.Consemas)
            {
                listaNormas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(consema);
                if (listaNormas != null)
                    foreach (GnNormaCDL norma in listaNormas)
                        ListaDocumentosRequeridos1.Normas.Add(norma);
            }

            //normas do tipo do processo
            IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["LI"]);
            if (normasTipoProcesso != null)
                foreach (GnNormaCDL norma in normasTipoProcesso)
                    ListaDocumentosRequeridos1.Normas.Add(norma);
            if (marcarLP)
            {
                normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["LP"]);
                if (normasTipoProcesso != null)
                    foreach (GnNormaCDL norma in normasTipoProcesso)
                        ListaDocumentosRequeridos1.Normas.Add(norma);
            }

            ConfigurarPanelInfoProcesso(tipoProcesso, false, false);
            rpTipoSolicitacao.Visible = false;
            rpModalidade.Visible = false;
            if (ListaDocumentosRequeridos1.Modalidade.Descricao == "Condomínio")
            {
                var processo = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(633);
                var documentos = Singleton<DocumentoBLL>.Instance.RetornaDocsPorProcesso(processo.Id);
                ListaDocumentosRequeridos1.DocumentosProcesso = documentos;
                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(processo);
            }
            ListaDocumentosRequeridos1.preencheTabelaDocumentos();
        }

        private void configuraAberturaProcessoLI()
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();

            SwFiscTipoProcessoCDL tipoProcesso = null;
            //bool possuiLP = false;
            //bool abrirLPLI = false;
            bool marcarLP = false;
            bool solicitarDocumentoLP = false;
            Session[SOLICITAR_DOCUMENTO_LI] = false;

            tipoProcesso = confLicencas["LI"];
            //se possui a LP em papel
            if (ssTipoSolicitacaoLicenca != null && !ssTipoSolicitacaoLicenca.Id.Equals(2))//diferente de regularização
            {
                if (rbLIPossuiLP.Checked)
                {
                    //possuiLP = true;
                    solicitarDocumentoLP = true;
                }
                //não possui LP, e quer abrir LPLI
                else
                {
                    //possuiLP = false;
                    marcarLP = true;
                }
            }
            //determinar o valor da licença
            double valorLicenca = 0;
            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            valorLicenca = Singleton<GnProcessoBLL>.Instance.getPreviaValorTaxaLicAmbiental(ssPortePotencial, ssConsultaLicenca, ssIdsConsemas, confLicencas["LI"], marcarLP, false);
            valorLicenca = valorLicenca * valorUfir;
            lblValor.Text = valorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
            Session[VALOR_LICENCA] = valorLicenca;
            Session[SOLICITAR_DOCUMENTO_LP] = solicitarDocumentoLP;
            Session[MARCAR_LI] = false;
            Session[MARCAR_LP] = marcarLP;
            Session[TIPO_PROCESSO_ABERTURA] = tipoProcesso;
            pnlOpcoes.Visible = true;
            //pnlLP.Visible = false;
            ListaDocumentosRequeridos1.Consemas.Clear();
            IList<CaConsultaAtivFaemaCDL> ativFaema = null;
            if (ssConsultaLicenca != null)
            {
                ativFaema = Singleton<CaConsultaAtivFaemaBLL>.Instance.RetornaAtivFaemaConsulta(ssConsultaLicenca.Id);
                if (ativFaema != null)
                {
                    foreach (CaConsultaAtivFaemaCDL aF in ativFaema)
                        if (aF.Consema != null)
                            ListaDocumentosRequeridos1.Consemas.Add(aF.Consema);
                }
            }
            IList<FmConsemaCDL> consemas;
            if (ssIdsConsemas != null)
            {
                consemas = Singleton<FmConsemaBLL>.Instance.SelectConsemas(ssIdsConsemas);
                if (consemas != null)
                {
                    foreach (FmConsemaCDL c in consemas)
                        ListaDocumentosRequeridos1.Consemas.Add(c);
                }
            }

            ListaDocumentosRequeridos1.TiposProcesso.Clear();
            ListaDocumentosRequeridos1.ListaTipoSolicitacao.Clear();
            ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LI"]);
            ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);
            if (marcarLP)
            {
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LP"]);
                //tipo de solicitação processo
                // ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);
                // EM PROCESSO DE LI ONDE SOLISITA-SE LP ADICIONA-SE O TIPO REGULARIZAÇÃO PARA SELECIONAR A DOCUMENTAÇÃO
                //ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.SelectByKey(2));
            }
            // else ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);

            ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
            ListaDocumentosRequeridos1.Normas.Clear();
            //normas do consema
            IList<GnNormaCDL> listaNormas = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["LI"]);
            foreach (FmConsemaCDL consema in ListaDocumentosRequeridos1.Consemas)
            {
                listaNormas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(consema);
                if (listaNormas != null)
                    foreach (GnNormaCDL norma in listaNormas)
                        ListaDocumentosRequeridos1.Normas.Add(norma);
            }

            //normas do tipo do processo
            IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["LI"]);
            if (normasTipoProcesso != null)
                foreach (GnNormaCDL norma in normasTipoProcesso)
                    ListaDocumentosRequeridos1.Normas.Add(norma);
            if (marcarLP)
            {
                normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["LP"]);
                if (normasTipoProcesso != null)
                    foreach (GnNormaCDL norma in normasTipoProcesso)
                        ListaDocumentosRequeridos1.Normas.Add(norma);
            }
            ConfigurarPanelInfoProcesso(tipoProcesso, false, marcarLP);
            rpTipoSolicitacao.Visible = false;
            rpModalidade.Visible = false;
            if (ListaDocumentosRequeridos1.TiposProcesso.Count == 2 && ListaDocumentosRequeridos1.Modalidade.Descricao != "Condomínio")
            {
                var processo = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(157);
                var documentos = Singleton<DocumentoBLL>.Instance.RetornaDocsPorProcesso(processo.Id);
                ListaDocumentosRequeridos1.DocumentosProcesso = documentos;
                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(processo);
            }
            else if (ListaDocumentosRequeridos1.TiposProcesso.Count == 2 && ListaDocumentosRequeridos1.Modalidade.Descricao == "Condomínio")
            {
                var processo = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(628);
                var documentos = Singleton<DocumentoBLL>.Instance.RetornaDocsPorProcesso(processo.Id);
                ListaDocumentosRequeridos1.DocumentosProcesso = documentos;
                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(processo);
            }
            else if (ListaDocumentosRequeridos1.TiposProcesso.Count == 1 && ListaDocumentosRequeridos1.TiposProcesso[0].Id.Equals(161) && ListaDocumentosRequeridos1.Modalidade.Descricao == "Condomínio")
            {
                var processo = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(632);
                var documentos = Singleton<DocumentoBLL>.Instance.RetornaDocsPorProcesso(processo.Id);
                ListaDocumentosRequeridos1.DocumentosProcesso = documentos;
                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(processo);
            }
            ListaDocumentosRequeridos1.preencheTabelaDocumentos();

        }

        private void configuraAutorizacaoAmbiental()
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            SwFiscTipoProcessoCDL tipoProcesso = null;
            Session[SOLICITAR_DOCUMENTO_LI] = false;
            Session[SOLICITAR_DOCUMENTO_LP] = false;
            tipoProcesso = confLicencas["Aua"];

            double valorLicenca = 0;
            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            valorLicenca = Singleton<GnProcessoBLL>.Instance.RetornaValorTaxaLicAmbientalDilaOrAua(confLicencas["Aua"].Id);
            valorLicenca = valorLicenca * valorUfir;
            lblValor.Text = valorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
            Session[VALOR_LICENCA] = valorLicenca;
            Session[MARCAR_LI] = false;
            Session[MARCAR_LP] = false;
            Session[TIPO_PROCESSO_ABERTURA] = tipoProcesso;
            pnlOpcoes.Visible = true;

            if (Session["ssConsultaLicenca"] == null)
            {
                ListaDocumentosRequeridos1.Consemas.Clear();
                ListaDocumentosRequeridos1.Normas.Clear();
                if (Session["ssIdsConsemas"] != null)
                {
                    IList<FmConsemaCDL> con = Singleton<FmConsemaBLL>.Instance.SelectConsemas((string)Session["ssIdsConsemas"]);
                    foreach (FmConsemaCDL c in con)
                    {
                        ListaDocumentosRequeridos1.Consemas.Add(c);
                        IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(c);
                        foreach (GnNormaCDL norma in normas)
                            if (!normas.Contains(norma))
                                normas.Add(norma);
                    }
                }
                //normas do tipo do processo
                IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["Aua"]);
                if (normasTipoProcesso != null)
                    foreach (GnNormaCDL norma in normasTipoProcesso)
                        ListaDocumentosRequeridos1.Normas.Add(norma);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.ListaTipoSolicitacao.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["Aua"]);
                ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);
                ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
                ListaDocumentosRequeridos1.preencheTabelaDocumentos();
                carregaConsulta(0);
            }
            else
            {
                carregaConsulta(((CaConsultaCDL)Session["ssCons ultaLicenca"]).Id);
            }
            ConfigurarPanelInfoProcesso(tipoProcesso, false, false);
        }

         private void configuraCertidãoconformidadeAmbiental()
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            SwFiscTipoProcessoCDL tipoProcesso = null;
            Session[SOLICITAR_DOCUMENTO_LI] = false;
            Session[SOLICITAR_DOCUMENTO_LP] = false;
            tipoProcesso = confLicencas["CCA"];

            double valorLicenca = 0;
            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            valorLicenca = Singleton<GnProcessoBLL>.Instance.RetornaValorTaxaLicAmbientalDilaOrAua(confLicencas["CCA"].Id);
            valorLicenca = valorLicenca * valorUfir;
            lblValor.Text = valorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
            Session[VALOR_LICENCA] = valorLicenca;
            Session[MARCAR_LI] = false;
            Session[MARCAR_LP] = false;
            Session[TIPO_PROCESSO_ABERTURA] = tipoProcesso;
            pnlOpcoes.Visible = true;

            if (Session["ssConsultaLicenca"] == null)
            {
                ListaDocumentosRequeridos1.Consemas.Clear();
                ListaDocumentosRequeridos1.Normas.Clear();
                if (Session["ssIdsConsemas"] != null)
                {
                    IList<FmConsemaCDL> con = Singleton<FmConsemaBLL>.Instance.SelectConsemas((string)Session["ssIdsConsemas"]);
                    foreach (FmConsemaCDL c in con)
                    {
                        ListaDocumentosRequeridos1.Consemas.Add(c);
                        IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(c);
                        foreach (GnNormaCDL norma in normas)
                            if (!normas.Contains(norma))
                                normas.Add(norma);
                    }
                }
                //normas do tipo do processo
                IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["CCA"]);
                if (normasTipoProcesso != null)
                    foreach (GnNormaCDL norma in normasTipoProcesso)
                        ListaDocumentosRequeridos1.Normas.Add(norma);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.ListaTipoSolicitacao.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["CCA"]);
                ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);
                ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
                ListaDocumentosRequeridos1.preencheTabelaDocumentos();
                carregaConsulta(0);
            }
            else
            {
                carregaConsulta(((CaConsultaCDL)Session["ssCons ultaLicenca"]).Id);
            }
            ConfigurarPanelInfoProcesso(tipoProcesso, false, false);
        }

         private void DeclaraçãoAtividadeNAoConstante()
         {
             Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
             SwFiscTipoProcessoCDL tipoProcesso = null;
             Session[SOLICITAR_DOCUMENTO_LI] = false;
             Session[SOLICITAR_DOCUMENTO_LP] = false;
             tipoProcesso = confLicencas["DANC"];

             double valorLicenca = 0;
             double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
             valorLicenca = Singleton<GnProcessoBLL>.Instance.RetornaValorTaxaLicAmbientalDilaOrAua(confLicencas["DANC"].Id);
             valorLicenca = valorLicenca * valorUfir;
             lblValor.Text = valorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
             Session[VALOR_LICENCA] = valorLicenca;
             Session[MARCAR_LI] = false;
             Session[MARCAR_LP] = false;
             Session[TIPO_PROCESSO_ABERTURA] = tipoProcesso;
             pnlOpcoes.Visible = true;

             if (Session["ssConsultaLicenca"] == null)
             {
                 ListaDocumentosRequeridos1.Consemas.Clear();
                 ListaDocumentosRequeridos1.Normas.Clear();
                 if (Session["ssIdsConsemas"] != null)
                 {
                     IList<FmConsemaCDL> con = Singleton<FmConsemaBLL>.Instance.SelectConsemas((string)Session["ssIdsConsemas"]);
                     foreach (FmConsemaCDL c in con)
                     {
                         ListaDocumentosRequeridos1.Consemas.Add(c);
                         IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(c);
                         foreach (GnNormaCDL norma in normas)
                             if (!normas.Contains(norma))
                                 normas.Add(norma);
                     }
                 }
                 //normas do tipo do processo
                 IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["DANC"]);
                 if (normasTipoProcesso != null)
                     foreach (GnNormaCDL norma in normasTipoProcesso)
                         ListaDocumentosRequeridos1.Normas.Add(norma);

                 ListaDocumentosRequeridos1.TiposProcesso.Clear();
                 ListaDocumentosRequeridos1.ListaTipoSolicitacao.Clear();
                 ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["DANC"]);
                 ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);
                 ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
                 ListaDocumentosRequeridos1.preencheTabelaDocumentos();
                 carregaConsulta(0);
             }
             else
             {
                 carregaConsulta(((CaConsultaCDL)Session["ssCons ultaLicenca"]).Id);
             }
             ConfigurarPanelInfoProcesso(tipoProcesso, false, false);
         }

        private void carregaConsulta(int idConsulta)
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(idConsulta);

            ListaDocumentosRequeridos1.Consemas.Clear();

            if (consulta != null)
            {
                foreach (CaConsultaAtivFaemaCDL ativFaema in consulta.AtividadesFaema)
                    if (ativFaema.Consema != null)
                        ListaDocumentosRequeridos1.Consemas.Add(ativFaema.Consema);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["Aua"]);
                ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);

                ListaDocumentosRequeridos1.Normas.Clear();
                //normas do consema
                foreach (CaConsultaAtivFaemaCDL ativFaema in consulta.AtividadesFaema)
                {
                    if (ativFaema.Consema != null)
                    {
                        IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(ativFaema.Consema);
                        if (normas != null)
                            foreach (GnNormaCDL norma in normas)
                                ListaDocumentosRequeridos1.Normas.Add(norma);
                    }
                }
            }

            IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["Aua"]);
            if (normasTipoProcesso != null)
                foreach (GnNormaCDL norma in normasTipoProcesso)
                    ListaDocumentosRequeridos1.Normas.Add(norma);

            ListaDocumentosRequeridos1.preencheTabelaDocumentos();
        }



        void ConfigurarLicenciamentoCTADCTA()
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            SwFiscTipoProcessoCDL tipoProcesso = null;
            Session[SOLICITAR_DOCUMENTO_LI] = false;
            Session[SOLICITAR_DOCUMENTO_LP] = false;
            string tipoProc = rbCertidaoTratamentoAcustico.Checked ? "CTA" : rbDispensaCTA.Checked ? "DCTA" : string.Empty;
            tipoProcesso = confLicencas[tipoProc];

            double valorLicenca = 0;
            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            valorLicenca = Singleton<GnProcessoBLL>.Instance.RetornaValorTaxaLicAmbientalDilaOrAua(confLicencas[tipoProc].Id);
            valorLicenca = valorLicenca * valorUfir;
            lblValor.Text = valorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
            Session[VALOR_LICENCA] = valorLicenca;
            Session[MARCAR_LI] = false;
            Session[MARCAR_LP] = false;
            Session[TIPO_PROCESSO_ABERTURA] = tipoProcesso;
            pnlOpcoes.Visible = true;

            if (Session["ssConsultaLicenca"] == null)
            {
                ListaDocumentosRequeridos1.Consemas.Clear();
                ListaDocumentosRequeridos1.Normas.Clear();
                if (Session["ssIdsConsemas"] != null)
                {
                    IList<FmConsemaCDL> con = Singleton<FmConsemaBLL>.Instance.SelectConsemas((string)Session["ssIdsConsemas"]);
                    foreach (FmConsemaCDL c in con)
                    {
                        ListaDocumentosRequeridos1.Consemas.Add(c);
                        IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(c);
                        foreach (GnNormaCDL norma in normas)
                            if (!normas.Contains(norma))
                                normas.Add(norma);
                    }
                }
                //normas do tipo do processo
                IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas[tipoProc]);
                if (normasTipoProcesso != null)
                    foreach (GnNormaCDL norma in normasTipoProcesso)
                        ListaDocumentosRequeridos1.Normas.Add(norma);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.ListaTipoSolicitacao.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas[tipoProc]);
                ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);
                ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
                ListaDocumentosRequeridos1.preencheTabelaDocumentos();
                carregaConsulta(0);
            }
            else
            {
                carregaConsulta(((CaConsultaCDL)Session["ssConsultaLicenca"]).Id);
            }
            ConfigurarPanelInfoProcesso(tipoProcesso, false, false);
        }


        private void configuraDispensaLicenciamento()
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            SwFiscTipoProcessoCDL tipoProcesso = null;
            Session[SOLICITAR_DOCUMENTO_LI] = false;
            Session[SOLICITAR_DOCUMENTO_LP] = false;
            tipoProcesso = confLicencas["Disp"];

            double valorLicenca = 0;
            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            valorLicenca = Singleton<GnProcessoBLL>.Instance.RetornaValorTaxaLicAmbientalDilaOrAua(confLicencas["Disp"].Id);
            valorLicenca = valorLicenca * valorUfir;
            lblValor.Text = valorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
            Session[VALOR_LICENCA] = valorLicenca;
            Session[MARCAR_LI] = false;
            Session[MARCAR_LP] = false;
            Session[TIPO_PROCESSO_ABERTURA] = tipoProcesso;
            pnlOpcoes.Visible = true;

            if (Session["ssConsultaLicenca"] == null)
            {
                ListaDocumentosRequeridos1.Consemas.Clear();
                ListaDocumentosRequeridos1.Normas.Clear();
                if (Session["ssIdsConsemas"] != null)
                {
                    IList<FmConsemaCDL> con = Singleton<FmConsemaBLL>.Instance.SelectConsemas((string)Session["ssIdsConsemas"]);
                    foreach (FmConsemaCDL c in con)
                    {
                        ListaDocumentosRequeridos1.Consemas.Add(c);
                        IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(c);
                        foreach (GnNormaCDL norma in normas)
                            if (!normas.Contains(norma))
                                normas.Add(norma);
                    }
                }
                //normas do tipo do processo
                IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["Disp"]);
                if (normasTipoProcesso != null)
                    foreach (GnNormaCDL norma in normasTipoProcesso)
                        ListaDocumentosRequeridos1.Normas.Add(norma);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.ListaTipoSolicitacao.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["Disp"]);
                ListaDocumentosRequeridos1.ListaTipoSolicitacao.Add(ssTipoSolicitacaoLicenca);
                ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
                ListaDocumentosRequeridos1.preencheTabelaDocumentos();
                carregaConsultaDisp(null, confLicencas["Disp"]);
            }
            else
            {
                carregaConsultaDisp(((CaConsultaCDL)Session["ssConsultaLicenca"]), confLicencas["Disp"]);
            }
            ConfigurarPanelInfoProcesso(tipoProcesso, false, false);
        }

        private void carregaConsultaDisp(CaConsultaCDL consulta, SwFiscTipoProcessoCDL tipoProcesso)
        {
            ListaDocumentosRequeridos1.Consemas.Clear();

            if (consulta != null)
            {
                foreach (CaConsultaAtivFaemaCDL ativFaema in consulta.AtividadesFaema)
                    if (ativFaema.Consema != null)
                        ListaDocumentosRequeridos1.Consemas.Add(ativFaema.Consema);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(tipoProcesso);
                ListaDocumentosRequeridos1.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
                ListaDocumentosRequeridos1.Normas.Clear();
                //normas do consema
                foreach (CaConsultaAtivFaemaCDL ativFaema in consulta.AtividadesFaema)
                {
                    if (ativFaema.Consema != null)
                    {
                        IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(ativFaema.Consema);
                        if (normas != null)
                            foreach (GnNormaCDL norma in normas)
                                ListaDocumentosRequeridos1.Normas.Add(norma);
                    }
                }
            }

            IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(tipoProcesso);
            if (normasTipoProcesso != null)
                foreach (GnNormaCDL norma in normasTipoProcesso)
                    ListaDocumentosRequeridos1.Normas.Add(norma);

            ListaDocumentosRequeridos1.preencheTabelaDocumentos();
        }

        protected void btCriarProcessoLicenciamento_Click(object sender, EventArgs e)
        {
            Singleton<GnProcessoBLL>.Instance.CurrentSession.Clear();
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas;
            SwFiscTipoProcessoCDL tipoProcesso;
            GnProcessoCDL processo = null;
            int idRequerenteProjeto;
            ParametrizaProcesso(out confLicencas, out tipoProcesso, out idRequerenteProjeto);
            ITransaction transc = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                int idProcesso = Singleton<GnProcessoBLL>.Instance.inserirProcesso(
                        ssConsultaLicenca,
                        GnProcessoTipo.LicencaAmbiental,
                        tipoProcesso.Id,
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                        new GnClassificacaoCDL(),
                        new List<GnFinalidadeCDL>(),
                        "PROCESSO ABERTO PELO NOVO SISTEMA DA FAEMA DE SOLICITAÇÃO DE LICENCIAMENTO AMBIENTAL VIA PORTAL DO CIDADÃO",
                        idRequerenteProjeto,
                        Session["ssIdImovelProjeto"] == null ? 0 : (int)Session["ssIdImovelProjeto"],
                        ssIdsConsemas,
                        ssPortePotencial,
                        Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value),
                        ssTipoSolicitacaoLicenca,
                        ListaDocumentosRequeridos1.DocumentosProcesso,
                        transc);
                processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);
                SalvaRespostas(processo);
                PessoaLogadaRequerenteProjeto(idRequerenteProjeto, processo);
                //EncaminhaConsultaEmAnexo(processo);
                SalvaComplementacaoProcesso(ssPortePotencial, processo);
                Singleton<GnProcessoBLL>.Instance.marcarFlagsLicencaAmbiental(processo, (bool)Session[MARCAR_LP], (bool)Session[MARCAR_LI]);
                Singleton<GnProcessoBLL>.Instance.gerarLancamentoTaxaLicenciamento(ssConsultaLicenca, ssIdsConsemas, ssPortePotencial, processo, Singleton<PessoaLogada>.Instance.GetPessoaLogada(), transc);


                var usuarioLogado = Session["USUARIO_PRACA"] as SisUsuarioCDL;
                var contadorLogado = Session["Contador"] as ViPessoaTodasCDL;

                if (usuarioLogado != null)
                    processo.Usuario = usuarioLogado;
                else if (contadorLogado != null)
                    processo.UsuarioContador = contadorLogado;

                Singleton<GnProcessoBLL>.Instance.Update(processo);

                transc.Commit();
                EnviaEmailAberturaProcesso(processo);
                pnlOpcoes.Visible = false;

                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(idProcesso.ToString());
                Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript, false);
            }
            catch (Exception ex)
            {
                transc.Rollback();
                LogToken lt = Global.Log(ex);
                ClientScript.RegisterClientScriptBlock(GetType(), "token exception", "console.log('" + lt.Token + "');", true);
                string msg = ex.Message;
                if (ex.InnerException != null)
                    msg = msg + "<br />Detalhes: " + ex.InnerException.Message;
                Master.MostrarAviso("Ocorreu um erro ao tentar criar o processo:<br />" + msg + "<br /><br/ >Código do erro: " + lt.Token);
            }

            try
            {
                if (processo != null)
                    if (processo.Pessoa.Tipo == "J")
                    {
                        var pessoa = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(processo.Pessoa.Id);
                        if (pessoa != null)
                            if (pessoa.EhMei == "S")
                                Singleton<GnLancamentoProcessoBLL>.Instance.cancelaLancamentosAtivosProcessoFaema(processo.Id, "Isenção de taxa deferida para o micro empreendedor individual");
                    }
                    else if (processo.Pessoa.Tipo == "F")
                    {
                        var pessoa = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(processo.Pessoa.Id);
                        if (pessoa != null)
                            if (pessoa.EhMei == "S")
                                Singleton<GnLancamentoProcessoBLL>.Instance.cancelaLancamentosAtivosProcessoFaema(processo.Id, "Isenção de taxa deferida para o micro empreendedor individual");
                    }
            }
            catch (Exception ex)
            {
                LogToken lt = Global.Log(ex);
                ClientScript.RegisterClientScriptBlock(GetType(), "token exception", "console.log('" + lt.Token + "');", true);
                string msg = ex.Message;
                if (ex.InnerException != null)
                    msg = msg + "<br />Detalhes: " + ex.InnerException.Message;
                Master.MostrarAviso("Ocorreu um erro ao tentar isentar a taxa:<br />" + msg + "<br /><br/ >Código do erro: " + lt.Token);
            }
        }

        private void EnviaEmailAberturaProcesso(GnProcessoCDL gnProcesso)
        {
            MemoryStream streamRelatorio = new MemoryStream();
            try
            {
                if (gnProcesso.TipoProcesso.Id == 227)
                {
                    XtraReport report = new RequerimentoFAEMAAua();
                    DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = gnProcesso.Id;
                    report.Parameters.Add(par);
                    report.CreateDocument();
                    report.ExportToPdf(streamRelatorio);

                }
                else if (gnProcesso.TipoProcesso.Id == 228)
                {
                    XtraReport report = new RequerimentoFAEMAIsencao();
                    DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = gnProcesso.Id;
                    report.Parameters.Add(par);
                    report.CreateDocument();
                    report.ExportToPdf(streamRelatorio);

                }
                else if (gnProcesso.TipoProcesso.Id == 156 || gnProcesso.TipoProcesso.Id == 161 || gnProcesso.TipoProcesso.Id == 229 || gnProcesso.TipoProcesso.Id == 624 || gnProcesso.TipoProcesso.Id == 625)
                {
                    XtraReport report = new RequerimentoFAEMA();
                    DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = gnProcesso.Id;
                    report.Parameters.Add(par);
                    report.CreateDocument();
                    report.ExportToPdf(streamRelatorio);
                }

                byte[] relatorio = null;
                relatorio = streamRelatorio.ToArray();
                ProcessoCDL pro = Singleton<ProcessoBLL>.Instance.SelectProcessoByIdProcesso(gnProcesso.IdProcessoSiatu);
                IList<GnPermissaoVisualizacaoProcCDL> permissao = Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.RetornaPermissaoProcesso(gnProcesso);
                StringBuilder msgcorpo = new StringBuilder();
                StringBuilder corpo = new StringBuilder();
                msgcorpo.AppendLine(string.Concat("Abertura de processo FAEMA: ", pro.ToString(), " - ", gnProcesso.TipoProcesso.DescricaoAssunto, "<br>",
                     "Envio do Requerimento de abertura de processo FAEMA. Em anexo", "<br> ",
                     " Situação: ", gnProcesso.StatusProcesso.Descricao));
                msgcorpo.AppendLine("<br><br>");
                string idProcesso = Singleton<ClassUCrypt>.Instance.Encrypt(gnProcesso.Id.ToString());
                msgcorpo.AppendLine(string.Concat("Para acessar o processo clique aqui: ", "http://www.blumenau.sc.gov.br/cidadao/Pages/faema/listaLicenciamentos.aspx", " e selecione o processo."));
                msgcorpo.AppendLine("<br>");
                msgcorpo.AppendLine("<br>");
                msgcorpo.AppendLine("Para dar prosseguimento ao processo todos os documentos devem ser enviados ou entregues e a taxa deve ser paga.");
                corpo.AppendLine(GnProcessoBLL.RetornaCabecalhoEmail());
                corpo.AppendLine(msgcorpo.ToString());
                corpo.AppendLine(GnProcessoBLL.RetornaRodapeAberturaProcesso());

                ParametroEnvioEmail parEmail = new ParametroEnvioEmail
                {
                    Assunto = string.Concat("Abertura de processo FAEMA - ", pro.ToString(), " - ", gnProcesso.TipoProcesso.DescricaoAssunto),
                    Mensagem = corpo.ToString(),
                    Remetente = "egoverno@blumenau.sc.gov.br",
                    Anexos = new Anexo[] { new Anexo { Arquivo = relatorio, Nome = string.Concat("Requerimento_", pro.Numero, "_", pro.Exercicio.ToString(), ".pdf"), } }
                };

                FmComplementacaoProcessoCDL compl = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(gnProcesso.Id);

                List<string> destinatarios = new List<string>();
                if (!string.IsNullOrEmpty(compl.EmailSolicitante))
                {
                    destinatarios.Add(compl.EmailSolicitante);
                }
                else if (permissao != null)
                {
                    foreach (GnPermissaoVisualizacaoProcCDL per in permissao)
                    {
                        ViPessoaPfPjSiatuCDL pess = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectPessoaByIdPessoa(per.IdPessoaSiatu);
                        if (!string.IsNullOrEmpty(pess.Email))
                        {
                            destinatarios.Add(pess.Email);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(compl.EmailRequerente))
                {
                    destinatarios.Add(compl.EmailRequerente);
                }
                else if (!string.IsNullOrEmpty(gnProcesso.Pessoa.Email))
                {
                    destinatarios.Add(gnProcesso.Pessoa.Email);
                }

                if (destinatarios.Count > 0)
                {
                    parEmail.Destinatarios = destinatarios.ToArray();
                    EmailService.Enviar(parEmail);
                }


                /*fase de testes*/
                ParametroEnvioEmail par1 = new ParametroEnvioEmail
                {
                    Assunto = string.Concat("* FEESC * Abertura de processo FAEMA - ", pro.ToString(), " - ", gnProcesso.TipoProcesso.DescricaoAssunto),
                    Destinatarios = new string[] { "carloslucion@feesc.org.br" },
                    Mensagem = corpo.ToString(),
                    Remetente = "egoverno@blumenau.sc.gov.br",
                    Anexos = new Anexo[] { new Anexo { Arquivo = relatorio, Nome = string.Concat("Requerimento_", pro.Numero, "_", pro.Exercicio.ToString(), ".pdf"), } }
                };
                RetornoEnvioEmail retorno1 = EmailService.Enviar(par1);

            }
            catch (Exception ex)
            {
                //TRATAMENTO DE ERRO OPCIONAL, SOMENTE COLOCADO CATCH PARA
                //NÃO PARAR O PROCESSO DE ABERTURA, POIS O ENVIO DE E-MAIL É OPCIONAL
                Global.Log(ex);
            }
        }

        /// <summary>
        /// Salva complementação do processo.
        /// </summary>
        /// <param name="processo"></param>
        private void SalvaComplementacaoProcesso(Dictionary<string, string> ssPortePotencial, GnProcessoCDL processo)
        {

            if (ssTipoSolicitacaoLicenca != null)
            {
                //Coloca o id imovel do processo no processo siatu
                //OC - 1978
                ProcessoCDL procSiatu = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);
                procSiatu.IdImovel = processo.IdimovelSiatu;
                Singleton<ProcessoBLL>.Instance.Update(procSiatu);

                FmComplementacaoProcessoCDL comp = new FmComplementacaoProcessoCDL();
                comp.Processo = processo;
                comp.EmailRequerente = ssEmailRequerente;
                comp.EmailSolicitante = ssEmailSolicitante;
                comp.ComplementoAdicional = ssComplementoAdicional;
                comp.Modalidade = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
                FmTipoSolicitacaoProcessoCDL tiposolicitacao = (FmTipoSolicitacaoProcessoCDL)Session["ssTipoSolicitacaoLicenca"];
                comp.TipoSolicitacao = tiposolicitacao;
                if (Session["ssDescAtividadeRealizada"] != null)
                    comp.DescAtivRealizada = (string)Session["ssDescAtividadeRealizada"];
                else if (processo.Consulta > 0)
                    comp.DescAtivRealizada = Singleton<CaSefazBLL>.Instance.GetAtividadeSEFAZConsulta(processo.Consulta);
                else
                    comp.DescAtivRealizada = "Não informada pelo requerente do processso";

                if (ssPortePotencial != null)
                {
                    comp.Porte = ssPortePotencial["ID_PORTE"];
                    comp.Potencial = ssPortePotencial["ID_PORTE_POTENCIAL"];
                }

                if (processo.Consulta > 0)
                {

                    //foreach (CaConsultaAtivFaemaCDL af in ssConsultaLicenca.AtividadesFaema)
                    //{
                    //    int i = 0;
                    //    if ((af.Consema != null))
                    //    {
                    //        if (i == 0)
                    //        {
                    //            ssIdsConsemas = string.Concat(af.Id.ToString());
                    //            i=i+1;
                    //        }
                    //        else ssIdsConsemas = string.Concat(ssIdsConsemas, ",", af.Id.ToString());
                    //    }
                    //}
                    ssIdsConsemas = string.Join(",",
                        string.Join(",", ssConsultaLicenca.AtividadesFaema.Select(x => x.Consema == null ? string.Empty : x.Consema.Id.ToString())).Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries));

                    Dictionary<string, string> ssRespostas = (Dictionary<string, string>)Session["ssRespostas"];
                    ssPortePotencial = new Dictionary<string, string>();
                    CaPorteCDL cp = Singleton<CaPorteBLL>.Instance.GetMaiorPorteConsemas(ssIdsConsemas, ssRespostas, processo.Consulta);
                    if (cp != null)
                    {
                        string portePotencial;
                        CaPorteCDL pPorteAtiv = new CaPorteCDL();
                        ssPortePotencial.Add("ID_PORTE", cp.Id.ToString());
                        FmPotPoluidorConsemaCDL portePoluidor = Singleton<FmPotPoluidorConsemaBLL>.Instance.retornaPotencialPoluidorConsulta(cp.Id, ssIdsConsemas, out pPorteAtiv);
                        if (portePoluidor != null)
                            portePotencial = portePoluidor.PorteAtividade.Sigla.Trim();
                        else
                        {
                            CaPorteCDL porte = Singleton<CaPorteBLL>.Instance.SelectByKey(26);
                            portePotencial = porte.Sigla.Trim();
                        }
                        ssPortePotencial.Add("ID_PORTE_POTENCIAL", portePotencial);

                        comp.Porte = cp.Sigla.Trim();
                        comp.Potencial = portePotencial;
                    }
                    else
                    {
                        CaPorteCDL porte = Singleton<CaPorteBLL>.Instance.SelectByKey(26);
                        comp.Porte = porte.Sigla.Trim();
                    }
                }

                if (ssEnderecoRural != null)
                {
                    Singleton<EnderecoBLL>.Instance.Insert(ssEnderecoRural);
                    comp.Endereco = ssEnderecoRural;
                    comp.NumeroINCRA = ssINCRAEnderecoRural;
                    comp.MatriculaImovel = ssMatriculaEnderecoRural;
                }

                Singleton<FmComplementacaoProcessoBLL>.Instance.Insert(comp);
            }

            AnexarArquivo(processo);
        }

        protected void AnexarArquivo(GnProcessoCDL gnProcesso)
        {
            XtraReport relatorio = null;
            switch (gnProcesso.TipoProcesso.Id)
            {
                case 227:
                    relatorio = new RequerimentoFAEMAAua();
                    break;
                case 228:
                    relatorio = new RequerimentoFAEMAIsencao();
                    break;
                case 156:
                case 161:
                case 229:
                case 624:
                case 625:
                    relatorio = new RequerimentoFAEMA();
                    break;
                default:
                    break;
            }

            var parameter = new DevExpress.XtraReports.Parameters.Parameter();
            parameter.Name = "idProcesso";
            parameter.Value = gnProcesso.Id;
            relatorio.Parameters.Add(parameter);

            MemoryStream streamRelatorio = new MemoryStream();
            relatorio.CreateDocument();
            relatorio.ExportToPdf(streamRelatorio);

            byte[] bytes = streamRelatorio.GetBuffer();

            ArquivoCDL arquivo = new ArquivoCDL();
            arquivo.Arquivo = bytes;
            arquivo.DataInclusao = DateTime.Now;
            arquivo.Descricao = Singleton<ProcessoBLL>.Instance.GetNumeroExercicioFormattedByGnProcesso(gnProcesso.Id, '/', true);
            arquivo.Formato = "PDF";

            FmAnexoGnProcessoCDL anexoGnProcesso = new FmAnexoGnProcessoCDL();
            anexoGnProcesso.Arquivo = arquivo;
            anexoGnProcesso.Usuario = null;
            anexoGnProcesso.IdGnProcesso = gnProcesso.Id;

            Singleton<ArquivoBLL>.Instance.Insert(arquivo);
            Singleton<FmAnexoGnProcessoBLL>.Instance.Insert(anexoGnProcesso);
        }

        private void ParametrizaProcesso(out Dictionary<string, SwFiscTipoProcessoCDL> confLicencas, out SwFiscTipoProcessoCDL tipoProcesso, out int idRequerenteProjeto)
        {
            confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            tipoProcesso = null;
            tipoProcesso = (SwFiscTipoProcessoCDL)Session[TIPO_PROCESSO_ABERTURA];
            if (tipoProcesso == null)
                tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(int.Parse(Request.Params["TipoProcesso"].ToString()));
            idRequerenteProjeto = GetContribuinteProcesso(tipoProcesso);
        }

        private void EncaminhaConsultaEmAnexo(GnProcessoCDL processo)
        {
            if (Session["ssEncaminhoconsultaAnexo"] != null)
            {
                if ((bool)Session["ssEncaminhoconsultaAnexo"])
                {
                    DocumentoCDL d = null;
                    if (processo.TipoProcesso.Id == 156)//LO                    
                        d = Singleton<DocumentoBLL>.Instance.SelectByKey(482);  //consulta estabelacer                                          
                    else if (processo.TipoProcesso.Id != 228)
                    {
                        d = Singleton<DocumentoBLL>.Instance.SelectByKey(468);//consulta de viabilidade                                     
                        if (!Singleton<GnDocProcessoBLL>.Instance.ProcessoPossuiDocumento(processo, d))
                            Singleton<GnDocProcessoBLL>.Instance.InsertDocProcesso(processo.Id, d.Id,
                                Singleton<SwFiscTipoProcessoBLL>.Instance.getIdSecretariaTipoProcesso(processo.TipoProcesso.Id));
                    }
                }
            }
        }

        private static void PessoaLogadaRequerenteProjeto(int idRequerenteProjeto, GnProcessoCDL processo)
        {
               
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id != idRequerenteProjeto)
            {
                GnPermissaoVisualizacaoProcCDL permissao = new GnPermissaoVisualizacaoProcCDL();
                permissao.GnProcesso = processo;
                permissao.IdPessoaSiatu = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                permissao.Ativo = true;
                Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.Insert(permissao);
            }
        }

        /// <summary>
        /// Salva as respostas informadas pelo usuário.
        /// </summary>
        /// <param name="processo"></param>
        private void SalvaRespostas(GnProcessoCDL processo)
        {
            if (processo.Consulta > 0)
            {
                IList<CaConsultaAtivFaemaCDL> ativFAEMA = Singleton<CaConsultaAtivFaemaBLL>.Instance.RetornaAtivFaemaConsulta(processo.Consulta);
                Dictionary<string, string> ssResp = new Dictionary<string, string>();
                if (ativFAEMA == null || ativFAEMA.Count == 0)
                {
                    Session["ssRespostas"] = ssResp;
                    return;
                }
               

                List<CaCampoCDL> t = new List<CaCampoCDL>();
                foreach (CaConsultaAtivFaemaCDL a in ativFAEMA)
                {
                    if (!t.Contains(a.Campo))
                    {
                        FmCampoLicenciamentoCDL fcl = new FmCampoLicenciamentoCDL();
                        fcl.Ativo = true;
                        fcl.Campo = a.Campo;
                        fcl.Valor = (a.ValorInformado / 0.0001).ToString();
                        fcl.Processo = processo;
                        Singleton<FmCampoLicenciamentoBLL>.Instance.Insert(fcl);
                        ssResp.Add(a.Campo.Id.ToString(), fcl.Valor.ToString());
                        t.Add(a.Campo);
                    }
                }
                Session["ssRespostas"] = ssResp;
            }

            if (Session["ssRespostas"] != null)
            {
                Dictionary<string, string> ssRespostas = (Dictionary<string, string>)Session["ssRespostas"];
                foreach (KeyValuePair<string, string> s in ssRespostas)
                {
                    FmCampoLicenciamentoCDL fcl = new FmCampoLicenciamentoCDL();
                    fcl.Ativo = true;
                    fcl.Campo = Singleton<CaCampoBLL>.Instance.SelectByKey(int.Parse(s.Key.ToString()));
                    if (fcl.Campo.IdentificaCampo != null)
                    {
                        if (fcl.Campo.IdentificaCampo.Id == (int)CartografiaUtils.IdentificaCampo.AreaUtilizada)
                            fcl.Valor = (double.Parse(s.Value.ToString())).ToString();
                        else
                            fcl.Valor = s.Value.ToString();
                    }
                    else
                        fcl.Valor = s.Value.ToString();
                    fcl.Processo = processo;
                    Singleton<FmCampoLicenciamentoBLL>.Instance.Insert(fcl);
                }
            }
        }

        protected void ConfigurarAUA()
        {
            pnlOpcoes.Visible = false;
            configuraAutorizacaoAmbiental();
            rpTipoSolicitacao.Visible = false;
            rpModalidade.Visible = false;
        }

        protected void ConfigurarDILA()
        {
            pnlOpcoes.Visible = false;
            configuraDispensaLicenciamento();
            rpTipoSolicitacao.Visible = false;
            rpModalidade.Visible = false;
        }

        void ConfigurarCTADCTA()
        {
            pnlOpcoes.Visible = false;
            ConfigurarLicenciamentoCTADCTA();
            rpTipoSolicitacao.Visible = false;
            rpModalidade.Visible = false;
        }

        void ConfigurarCCA() 
        {
            pnlOpcoes.Visible = false;
            configuraCertidãoconformidadeAmbiental();
            rpTipoSolicitacao.Visible = false;
            rpModalidade.Visible = false;
        }
        void ConfigurarDANC()
        {
            pnlOpcoes.Visible = false;
            DeclaraçãoAtividadeNAoConstante();
            rpTipoSolicitacao.Visible = false;
            rpModalidade.Visible = false;
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }

        protected void ConfigurarPanelInfoProcesso(SwFiscTipoProcessoCDL tipoProcesso, bool requerLI, bool requerLP)
        {
            string requerente = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornNomePessoa(GetContribuinteProcesso(tipoProcesso));
            ViImovelCDL imovel = null;
            if (Session["ssConsultaLicenca"] != null)
            {
                CaConsultaCDL consulta = (CaConsultaCDL)Session["ssConsultaLicenca"];
                IList<CaConsultaImovelUnidadeCDL> unidades = Singleton<CaConsultaImovelUnidadeBLL>.Instance.GetConsultaImovelInidade(consulta.Localizacao.Id);
                if (unidades != null && unidades.Count.Equals(1))
                {
                    imovel = unidades.First().ImovelUnidade.Imovel;
                }
                else
                {
                    imovel = Singleton<ViImovelBLL>.Instance.SelecionaImovelPorIC(consulta.Localizacao.Ic);
                }
            }
            else if (Session["ssIdImovelProjeto"] != null)
            {
                imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(((int)Session["ssIdImovelProjeto"]).ToString());
            }

            lblTipoProcesso.Text = "Tipo de processo: " + tipoProcesso.AssuntoErp.Assunto;
            if (ssTipoSolicitacaoLicenca != null)
                lblTipoSolicit.Text = string.Concat("Tipo solicitação: ", ssTipoSolicitacaoLicenca.Descricao);
            else lblTipoSolicit.Text = string.Concat("Tipo solicitação ", "não selecionada");

            FmModalidadeProcessoCDL fm = Singleton<FmModalidadeProcessoBLL>.Instance.SelectByKey(rblModalidade.SelectedItem.Value);
            if (fm != null)
                lblModalidadeProc.Text = string.Concat("Modalidade: ", fm.Descricao);
            else lblModalidadeProc.Text = string.Concat("Modalidade ", "não selecionada");

            lblRequerente.Text = "Requerente: " + requerente;
            if (tipoProcesso.Id == 229 || tipoProcesso.Id == 228 || tipoProcesso.Id == 227)
            {
                lblRequerLI.Visible = false;
                lblRequerLP.Visible = false;
            }
            else
            {
                if (!requerLI)
                {
                    lblRequerLI.Text = "Requer LI: Não";
                    lblRequerLI.Visible = false;
                }
                else
                {
                    lblRequerLI.Text = "Requer LI: Sim";
                    lblRequerLI.Visible = true;
                }

                if (!requerLP)
                {
                    lblRequerLP.Text = "Requer LP: Não";
                    lblRequerLP.Visible = false;
                }
                else
                {
                    lblRequerLP.Text = "Requer LP: Sim";
                    lblRequerLP.Visible = true;
                }

                //lblRequerLI.Text = requerLI ? "Requer LI: Sim" : "Requer LI: Não";
                //lblRequerLP.Text = requerLP ? "Requer LP: Sim" : "Requer LP: Não";
            }

            if (imovel != null)
            {

                lblImovelIc.Text = "Inscrição cadastral: " + imovel.InscricaoCadastral;
                string imovelNumero = imovel.NumeroImovel != null ? imovel.NumeroImovel : "s/ Nº";
                lblImovelLogra.Text = "Localização: RUA " + imovel.LogradouroImovel + ", " + imovelNumero + ", Bairro: " + imovel.BairroImovel + ", CEP: " + imovel.CepImovel;
                lblImovelNumeroCad.Text = imovel.NumeroCadastro != 0 ? "Número de cadastro: " + imovel.NumeroCadastro.ToString() : "Número de cadastro: Não possui";
            }
            else if (ssEnderecoRural != null)
            {
                lblImovelIc.Text = "Matrícula: " + (string.IsNullOrEmpty(ssMatriculaEnderecoRural) ? "Não informado" : ssMatriculaEnderecoRural);
                lblImovelLogra.Text = "Localização: " + ssEnderecoRural.DescLogradouro + ", Bairro: " + ssEnderecoRural.DescBairro + ", Complemento: " + ssEnderecoRural.Complemento;
                lblImovelNumeroCad.Text = "INCRA: " +
                    (string.IsNullOrEmpty(ssINCRAEnderecoRural) ? "Não informado" : ssINCRAEnderecoRural);
            }
            lblImovelNumero.Visible = false; // o numero foi movido para a label lblImovelLogra e só foi definido para nao ser mostrado. 
            pnlInfoProcesso.Visible = true;
            PnlTipoProcesso.Visible = false;
        }

        protected void cbpConfigLicenca_Callback(object sender, CallbackEventArgsBase e)
        {
            string tipoLicenca = e.Parameter;
            if (!string.IsNullOrEmpty(tipoLicenca))
            {
                if (RenovarLicenca)
                {
                    ssTipoSolicitacaoLicenca =
                        Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.SelectByKey(3);
                }
                else
                {
                    ssTipoSolicitacaoLicenca =
                        Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.SelectByKey((int)rblstSolicitacoes.SelectedItem.Value);
                }
                if (LicencaSemConsema)
                {
                    ssTipoSolicitacaoLicenca = Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.SelectByKey(1);//novo
                }
                switch (tipoLicenca)
                {
                    case "LI":
                        configuraAberturaProcessoLI();
                        ssTipoSolicitacaoLicenca = Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.SelectByKey(1);
                        break;
                    case "LP":
                        configuraAberturaProcessoLP();
                        ssTipoSolicitacaoLicenca = Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.SelectByKey(1);
                        break;
                    case "LO":
                        configuraAberturaProcessoLO(false);
                        break;
                    case "AUA":
                        ConfigurarAUA();
                        break;
                    case "DILA":
                        ConfigurarDILA();
                        break;
                    case "CTA":
                    case "DCTA":
                        ConfigurarCTADCTA();
                        break;
                    case "CCA":
                        ConfigurarCCA();
                        break;
                    case "DANC":
                        ConfigurarDANC();
                        break;
                }
            }
        }

        protected void rblstSolicitacoes_DataBound(object sender, EventArgs e)
        {
            if (ssPossuiLicenca)
            {
                RenovarLicenca = ssPossuiLicenca;
                rblstSolicitacoes.Items.Remove(rblstSolicitacoes.Items.FindByValue(1)); //Nova
                rblstSolicitacoes.Items.Remove(rblstSolicitacoes.Items.FindByValue(2)); //Regularizar

                rbLicencaInstalacao.ClientVisible = !RenovarLicenca;
                rbLicencaOperacao.ClientVisible = !RenovarLicenca;
                rbLicencaPrevia.ClientVisible = !RenovarLicenca;
                rbDispensaLicenciamento.ClientVisible = !RenovarLicenca;
                rbAutorizacaoAmbiental.ClientVisible = !RenovarLicenca;

                rbLicencaOperacao.ClientVisible = RenovarLicenca;

                hfSemAtividade.Set("renovacao", RenovarLicenca);
            }
            else
            {
                rblstSolicitacoes.Items.Remove(rblstSolicitacoes.Items.FindByValue(3)); //Renovação
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
            {
            IList<DocumentoCDL> listaDocumentos = new List<DocumentoCDL>();

            DocumentoCDL documento;
            SwFiscTipoProcessoCDL tipoProcesso;
            SwFiscDocTipoProcessoCDL docTipoProcesso;

            //Documento DANC/CCA
            //tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(624); //CCA
            tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(554);

            ITransaction trans = Singleton<DocumentoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                //documento 1
                documento = new DocumentoCDL();
                documento.Descricao = " Requerimento de Certidão de Tratamento Acústico – CTA devidamente preenchido conforme modelo disponível no site;";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 2
                documento = new DocumentoCDL();
                documento.Descricao = "Procuração para representação do interessado junto a FAEMA, quando o proprietário/sócio administrador não for o responsável pelos tramites do processo";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 3
                documento = new DocumentoCDL();
                documento.Descricao = "Registro Geral - RG e Cadastro de Pessoa Física - CPF do procurador, quando for o caso";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 4
                documento = new DocumentoCDL();
                documento.Descricao = " Cadastro Nacional de Pessoa Jurídica - CNPJ do requerente";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 5
                documento = new DocumentoCDL();
                documento.Descricao = " Consulta de Viabilidade urbanística e ambiental para Estabelecer realizada junto a PMB ou Alvará de Licença para Localização e Funcionamento";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 6
                documento = new DocumentoCDL();
                documento.Descricao = " Contrato Social consolidado ou similar, se pessoa jurídica";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 7
                documento = new DocumentoCDL();
                documento.Descricao = "Laudo de avaliação sonora e projetos do isolamento acústico com ART do responsável técnico, exceto para dispensa de certidão";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = true;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 8
                documento = new DocumentoCDL();
                documento.Descricao = "Declaração do responsável legal pelo estabelecimento quanto às condições de controle sonoro compatíveis com a legislação. (conforme modelo disponível no site), exceto para dispensa de certidão";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 9
                documento = new DocumentoCDL();
                documento.Descricao = "Registro fotográfico de todos os equipamentos de controle";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 10
                documento = new DocumentoCDL();
                documento.Descricao = " Atestado de vistoria para funcionamento do Corpo de Bombeiros, posterior a instalação do sistema de isolamento acústico, exceto para dispensa de certidão";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);
                ////documento 6
                //documento = new DocumentoCDL();
                //documento.Descricao = "Declaração de Conformidade Ambiental subscrita por profissional legalmente habilitado, declarando que o empreendimento/atividade está de acordo com a legislação ambiental vigente, que trata de forma adequada seus efluentes líquidos, emissão atmosféricas, resíduos sólidos e ruídos sonoros e que o empreendimento/atividade não se encontra em área de preservação permanente, conforme modelo disponível no sítio eletrônico oficial do município de Blumenau";
                //documento.TamanhoMaximoUpload = 100;
                //documento.Fisico = false;
                //documento.Aplicacao = 2;
                //Singleton<DocumentoBLL>.Instance.Insert(documento);
                //listaDocumentos.Add(documento);

                ////documento 7
                //documento = new DocumentoCDL();
                //documento.Descricao = "Formulário para Certidão de Conformidade Ambiental, conforme modelo disponível no sítio eletrônico oficial do município de Blumenau;";
                //documento.TamanhoMaximoUpload = 100;
                //documento.Fisico = false;
                //documento.Aplicacao = 2;
                //Singleton<DocumentoBLL>.Instance.Insert(documento);
                //listaDocumentos.Add(documento);

                ////documento 8
                //documento = new DocumentoCDL();
                //documento.Descricao = "Desenho técnico (croqui) de situação ambiental contendo toda a área do empreendimento/atividade com localização dos controles ambientais e áreas de preservação permanente, inclusive as áreas dos setores de apoio, as áreas destinadas à estocagem, à circulação, às manobras e ao estacionamento de veículos pesados e as áreas efetivamente utilizadas ou reservadas para disposição ou tratamento de efluentes e resíduos";
                //documento.TamanhoMaximoUpload = 100;
                //documento.Fisico = true;
                //documento.Aplicacao = 2;
                //Singleton<DocumentoBLL>.Instance.Insert(documento);
                //listaDocumentos.Add(documento);

                ////documento 9
                //documento = new DocumentoCDL();
                //documento.Descricao = "ART de desenho técnico de situação ambiental";
                //documento.TamanhoMaximoUpload = 100;
                //documento.Fisico = false;
                //documento.Aplicacao = 2;
                //Singleton<DocumentoBLL>.Instance.Insert(documento);
                //listaDocumentos.Add(documento);

                ////documento 10
                //documento = new DocumentoCDL();
                //documento.Descricao = "ART de controle ambiental, correspondente ao monitoramento dos controles ambientais da atividade da empresa. Esta ART deve fazer menção à Declaração de Conformidade Ambiental e deve ser emitida obrigatoriamente pelo responsável por esta Declaração. O tempo de validade da Certidão de Conformidade Ambiental é equivalente à validade da referida ART";
                //documento.TamanhoMaximoUpload = 100;
                //documento.Fisico = false;
                //documento.Aplicacao = 2;
                //Singleton<DocumentoBLL>.Instance.Insert(documento);
                //listaDocumentos.Add(documento);

                ////documento 11
                //documento = new DocumentoCDL();
                //documento.Descricao = "Procuração com firma reconhecida para representação do interessado junto a FAEMA, acompanhado do RG e CPF do procurador, quando não for o requerente ou sócio administrador da empresa o responsável pelos trâmites do processo, conforme modelo disponível no sítio eletrônico oficial do município de Blumenau";
                //documento.TamanhoMaximoUpload = 100;
                //documento.Fisico = false;
                //documento.Aplicacao = 2;
                //Singleton<DocumentoBLL>.Instance.Insert(documento);
                //listaDocumentos.Add(documento);

                ////documento 12
                //documento = new DocumentoCDL();
                //documento.Descricao = "Cadastro Nacional de Pessoa Jurídica – CNPJ";
                //documento.TamanhoMaximoUpload = 100;
                //documento.Fisico = false;
                //documento.Aplicacao = 2;
                //Singleton<DocumentoBLL>.Instance.Insert(documento);
                //listaDocumentos.Add(documento);

                ////documento 13
                //documento = new DocumentoCDL();
                //documento.Descricao = "Contrato social ou similar do requerente. ";
                //documento.TamanhoMaximoUpload = 100;
                //documento.Fisico = false;
                //documento.Aplicacao = 2;
                //Singleton<DocumentoBLL>.Instance.Insert(documento);
                //listaDocumentos.Add(documento);

                foreach (var doc in listaDocumentos)
                {
                    docTipoProcesso = new SwFiscDocTipoProcessoCDL();
                    docTipoProcesso.Documento = doc;
                    docTipoProcesso.TipoProcesso = tipoProcesso;

                    Singleton<SwFiscDocTipoProcessoBLL>.Instance.Insert(docTipoProcesso);

                }
                trans.Commit();
            }

            catch
            {
                trans.Rollback();
                throw;
            }

            Response.Redirect("TipoLicenciamento.aspx");
        }
    }
}
