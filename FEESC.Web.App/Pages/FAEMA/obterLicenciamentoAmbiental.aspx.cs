using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Erp;
using FEESC.Model.BLL.Erp;
using NHibernate;
using FEESC.Model.BLL.Faema;
using NHibernate.Criterion;
using NHibernate.Mapping;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using Coolite.Ext.Web;
using DevExpress.Web;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using FEESC.Framework.DynamicFactory.Mensagens;
using UCrypt.vb.ClassUCrypt;


namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class obterLicenciamentoAmbiental : System.Web.UI.Page
    {
        //const int TIPO_ASSUNTO_ESTABELECER = 153;
        private const string TIPO_PROCESSO_ABERTURA = "ObterLicenciamentoAmbiental_TIPO_PROCESSO_ABERTURA";
        private const string MARCAR_LP = "ObterLicenciamentoAmbiental_MARCAR_LP";
        private const string MARCAR_LI = "ObterLicenciamentoAmbiental_MARCAR_LI";
        private const string SOLICITAR_DOCUMENTO_LP = "ObterLicenciamentoAmbiental_SOLICITAR_DOCUMENTO_LP";
        private const string SOLICITAR_DOCUMENTO_LI = "ObterLicenciamentoAmbiental_SOLICITAR_DOCUMENTO_LI";
        private const string VALOR_LICENCA = "ObterLicenciamentoAmbiental_VALOR_LICENCA";

        private Stack<System.Web.UI.WebControls.View> PilhaView
        {
            get { return Session["pilha_view"] == null ? null : (Stack<System.Web.UI.WebControls.View>)Session["pilha_view"]; }
            set { Session["pilha_view"] = value; }
        }

        public CaConsultaCDL SessionConsulta
        {
            set { Session["SessionConsulta"] = value; }
            get { return (CaConsultaCDL)Session["SessionConsulta"]; }
        }

        private void listaConsultas()
        {
            IList<CaConsultaCDL> listConsultas = null;
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() != null)
            {
                //CaTipoConsultaImobCDL tipoConsultaImob = Singleton<CaTipoConsultaImobBLL>.Instance.SelectByKey(2);
                listConsultas = Singleton<CaConsultaBLL>.Instance.GetCaConsultaEstabelecerPessoa(
                    Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            }
            pnlConsultaSelecionada.Visible = false;
            pnlOpcoes.Visible = false;
            gridConsultas1.DataSource = listConsultas;
            gridConsultas1.DataBind();
            pnlDetalhesConsulta.Visible = true;
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
                Response.Redirect("~/Default.aspx");

            if (!IsPostBack)
            {
                Session[VALOR_LICENCA] = null;
                PilhaView = new Stack<System.Web.UI.WebControls.View>();

                if (Request.Params["TipoProcesso"] != null || Request.Params["idConsulta"] != null)
                {
                    SwFiscTipoProcessoCDL tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(int.Parse(Request.Params["TipoProcesso"].ToString()));
                    Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
                    if (tipoProcesso == confLicencas["LO"])
                    {
                        //verifica se já possui LI. Se não possui, mostra o panel questionando.
                        GnProcessoCDL processoEquivalente = Singleton<FmConfiguracoesLicencaBLL>.Instance.processoPossuiLicenca(
                                            int.Parse(Request.Params["idConsulta"].ToString()),
                                            confLicencas["LI"]);
                        bool possuiLi = (processoEquivalente != null);
                        if (possuiLi)
                        {
                            pnlLI.Visible = true;
                            mvLI.SetActiveView(viewLIEncontrada);
                            string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(processoEquivalente.Id.ToString());

                            linkLI.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript;
                            if (processoEquivalente.DataConclusao == null)
                            {
                                //lblLI.Text = processoEquivalente.Numero + "/" + processoEquivalente.Exercicio;
                                linkLI.Text = processoEquivalente.Id + " (processo ainda não concluído)";
                                linkCriarProcessoLicenciamento.Enabled = false;
                            }
                            else
                            {
                                linkLI.Text = processoEquivalente.Numero + "/" + processoEquivalente.Exercicio;
                                linkCriarProcessoLicenciamento.Enabled = true;

                                linkConfigurarLO.Visible = false;
                                pnlOpcoes.Visible = true;
                            }
                        }
                        else
                        {
                            mvLI.SetActiveView(viewLINaoEncontrada);
                        }
                    }
                    else
                    {
                        pnlLI.Visible = false;
                        pnlLP.Visible = true;
                        //verifica se já possui LP. Se não possui, mostra o panel questionando.
                        GnProcessoCDL processoEquivalente = Singleton<FmConfiguracoesLicencaBLL>.Instance.processoPossuiLicenca(
                                            int.Parse(Request.Params["idConsulta"].ToString()),
                                            confLicencas["LP"]);
                        bool possuiLP = processoEquivalente != null;
                        if (possuiLP)
                        {
                            pnlLP.Visible = true;
                            mvLP.SetActiveView(viewLPEncontrada);
                            string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(processoEquivalente.Id.ToString());

                            linkLP.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript;
                            if (processoEquivalente.DataConclusao == null)
                            {
                                //linkLP.Text = processoEquivalente.Numero + "/" + processoEquivalente.Exercicio;
                                linkLP.Text = processoEquivalente.Numero + " (processo ainda não concluído)";
                                linkCriarProcessoLicenciamento.Enabled = false;
                            }
                            else
                            {
                                linkLP.Text = String.Format("{0}/{1}", processoEquivalente.Numero, processoEquivalente.Exercicio);
                                linkCriarProcessoLicenciamento.Enabled = true;

                                linkConfigurarLI.Visible = false;
                                pnlOpcoes.Visible = true;
                            }
                        }
                        else
                        {
                            CaConsultaCDL c = null;
                            if (SessionConsulta != null)
                                if (SessionConsulta.Id.ToString() != Request.Params["idConsulta"].ToString())
                                    c = Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Request.Params["idConsulta"].ToString()));
                                else
                                    c = SessionConsulta;
                            else
                                c = Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Request.Params["idConsulta"].ToString()));
                            if (c.TipoConsultaImob.Id == 2)//ESTABELECER
                                if ((Request.Params["TipoProcesso"]) == "161")
                                {
                                    linkConfigurarLI.Visible = false;
                                    lknProximoExercendoAtiv.Visible = true;
                                }
                                else
                                {
                                    linkConfigurarLI.Visible = true;
                                    lknProximoExercendoAtiv.Visible = false;
                                }

                            mvLP.SetActiveView(viewLPNaoEncontrada);
                        }
                    }
                    Session["Consulta"] = Request.Params["idConsulta"];
                    Session["TipoProcesso"] = Request.Params["TipoProcesso"];
                    buscaConsulta(int.Parse(Request.Params["idConsulta"].ToString()));
                    pnlPesquisaConsulta.Visible = false;
                }
                else
                {
                    pnlLI.Visible = false;
                    listaConsultas();
                }
            }
        }

        private void listaConsultasPessoa()
        {
            if (Session["TipoProcesso"] != null)
            {
                SwFiscTipoProcessoCDL ProcessoMapeado = Singleton<SwFiscTipoProcessoBLL>.Instance.GetProcessoMapeado(
                    50,
                    int.Parse(Session["TipoProcesso"].ToString())
                    );

                Session["TipoProcesso"] = ProcessoMapeado.Id;
            }

            Session.Remove("Consulta");
            pnlConsultaSelecionada.Visible = false;
            pnlOpcoes.Visible = false;
            IList<CaConsultaCDL> listConsultas = Singleton<CaConsultaBLL>.Instance.SelectByIdPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            gridConsultas1.DataSource = listConsultas;
            gridConsultas1.DataBind();
            pnlDetalhesConsulta.Visible = true;
        }

        protected void linkCriarProcessoLicenciamento_Click(object sender, EventArgs e)
        {
            Singleton<GnProcessoBLL>.Instance.CurrentSession.Clear();
            CaConsultaCDL consulta = SessionConsulta;// Singleton<CaConsultaBLL>.Instance.SelectByKey((Session["Consulta"] as CaConsultaCDL).Id);
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            SwFiscTipoProcessoCDL tipoProcesso = null;
            tipoProcesso = (SwFiscTipoProcessoCDL)Session[TIPO_PROCESSO_ABERTURA];
            if (tipoProcesso == null)
                tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(int.Parse(Request.Params["TipoProcesso"].ToString()));
            int idRequerenteProjeto = GetContribuinteProcesso(tipoProcesso);
            ITransaction transc = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                int idProcesso =
                    Singleton<GnProcessoBLL>.Instance.inserirProcesso(
                        consulta, GnProcessoTipo.LicencaAmbiental,
                        tipoProcesso.Id,
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                        new GnClassificacaoCDL(),
                        new List<GnFinalidadeCDL>(),
                        "PROCESSO ABERTO PELO SISTEMA PORTAL DO CIDADÃO",
                        idRequerenteProjeto,
                        0,
                        null,
                        null,
                        null,
                        null,
                        ListaDocumentosRequeridos1.DocumentosProcesso,
                        transc);
                //gerar taxas
                GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);
                ///COMENTADA PARA TESTES
                // Singleton<GnProcessoBLL>.Instance.gerarLancamentoTaxaLicenciamento(processo, Singleton<PessoaLogada>.Instance.GetPessoaLogada(), transc);
                
                if (Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id != idRequerenteProjeto)
                {
                    GnPermissaoVisualizacaoProcCDL permissao = new GnPermissaoVisualizacaoProcCDL();
                    permissao.GnProcesso = processo;
                    permissao.IdPessoaSiatu = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                    Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.Insert(permissao);
                }
                pnlOpcoes.Visible = false;
                //marcar se a licença equivale a LP e/ou LI                
                Singleton<GnProcessoBLL>.Instance.marcarFlagsLicencaAmbiental(processo, (bool)Session[MARCAR_LP], (bool)Session[MARCAR_LI]);
                Singleton<GnProcessoBLL>.Instance.Update(processo);

                //solicitar documentação a licencas não entregues
                if ((bool)Session[SOLICITAR_DOCUMENTO_LP])
                    Singleton<GnProcessoBLL>.Instance.solicitarDocumentoLicenca(processo, confLicencas["LP"]);

                if ((bool)Session[SOLICITAR_DOCUMENTO_LI])
                    Singleton<GnProcessoBLL>.Instance.solicitarDocumentoLicenca(processo, confLicencas["LI"]);

                //solicitar os documentos referente a LP e LI, caso seja equivalente
                IList<DocumentoCDL> documentos;

                if ((bool)Session[MARCAR_LP])
                {
                    int idSecretaria = Singleton<SwFiscTipoProcessoBLL>.Instance.getIdSecretariaTipoProcesso(processo.TipoProcesso.Id);
                    documentos = Singleton<DocumentoBLL>.Instance.getDocumentosTipoProcesso(confLicencas["LP"]);
                    if (documentos != null)
                    {
                        foreach (DocumentoCDL doc in documentos)
                            if (!Singleton<GnDocProcessoBLL>.Instance.ProcessoPossuiDocumento(processo, doc))
                                Singleton<GnDocProcessoBLL>.Instance.InsertDocProcesso(processo.Id, doc.Id, idSecretaria);
                    }
                }
                if ((bool)Session[MARCAR_LI])
                {
                    documentos = Singleton<DocumentoBLL>.Instance.getDocumentosTipoProcesso(confLicencas["LI"]);
                    int idSecretaria = Singleton<SwFiscTipoProcessoBLL>.Instance.getIdSecretariaTipoProcesso(processo.TipoProcesso.Id);
                    if (documentos != null)
                    {
                        foreach (DocumentoCDL doc in documentos)
                            if (!Singleton<GnDocProcessoBLL>.Instance.ProcessoPossuiDocumento(processo, doc))
                                Singleton<GnDocProcessoBLL>.Instance.InsertDocProcesso(processo.Id, doc.Id, idSecretaria);
                    }
                }
                transc.Commit();
                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(idProcesso.ToString());
                Ext.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript);
            }
            catch (Exception ex)
            {
                if (transc != null)
                    transc.Rollback();
                string msg = ex.Message;
                if (ex.InnerException != null)
                    msg = msg + " Erro:" + ex.InnerException;
               DevExpressMessage.ShowMessage("ERRO: Processo não concluído. " + msg);
            }
        }

        private int GetContribuinteProcesso(SwFiscTipoProcessoCDL tipoProcesso)
        {
            // SE O PROCESSO FOR LI E O CONTRIBUINTE DE PROCESSO FOR DIFERENTE DA CONSULTA
            if (rblRequerenteMesmoConsulta.SelectedIndex == 1)
                return UcPesquisaPessoaFAEMA.sSessionIdPessoa;
            else return SessionConsulta.Sefaz.IdRequerente; //Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;         
        }

        private void configuraAberturaProcessoLO(bool alteradoLiLO)
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();

            SwFiscTipoProcessoCDL tipoProcesso = confLicencas["LO"];
            bool possuiLI = false;
            bool possuiLP = false;
            bool abrirLILO = false;
            bool abrirLPLILO = false;
            bool marcarLP = false;
            bool marcarLI = false;
            bool solicitardocumentoLi = false;
            bool solicitarDocumentoLP = false;
            
            if (alteradoLiLO)
            {
                marcarLI = true;
                if (rbLPPossuiLP.Checked)
                {
                    possuiLP = true;
                    solicitarDocumentoLP = true;
                }
                //não possui LP, e quer abrir LPLI
                else
                {
                    possuiLP = false;
                    marcarLP = true;
                }
            }
            else
            {
                //Se possui LI
                if (rbPossuiLI.Checked)
                {
                    possuiLI = true;
                    solicitardocumentoLi = true;
                }
                //não possui LI
                else
                {
                    possuiLI = false;
                    //não possui LI, e possui LP
                    if (rbNaoPossuiLI_AbrirLicencaConjunta_Sim.Checked)
                    {
                        abrirLILO = true;
                        marcarLI = true;
                        solicitarDocumentoLP = true;
                    }
                    //não possui LI, e deseja abrir LPLILO
                    else
                    {
                        abrirLPLILO = true;
                        marcarLI = true;
                        marcarLP = true;
                    }
                }
            }
            //determinar o valor da licença
            double valorLicenca = 0;
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Request.Params["idConsulta"].ToString()));

            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            valorLicenca = Singleton<GnProcessoBLL>.Instance.getPreviaValorTaxaLicAmbiental(null,consulta,null, confLicencas["LO"], marcarLP, marcarLI);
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
            pnlLI.Visible = false;

            ListaDocumentosRequeridos1.Consemas.Clear();
            IList<CaConsultaAtivFaemaCDL> ativFaema = Singleton<CaConsultaAtivFaemaBLL>.Instance.RetornaAtivFaemaConsulta(consulta.Id);

            foreach (CaConsultaAtivFaemaCDL aF in ativFaema)
                if (aF.Consema != null)
                    ListaDocumentosRequeridos1.Consemas.Add(aF.Consema);

            ListaDocumentosRequeridos1.TiposProcesso.Clear();
            ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LO"]);
            if (marcarLI)
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LI"]);
            if (marcarLP)
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LP"]);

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

            ListaDocumentosRequeridos1.preencheTabelaDocumentos();
        }

        private void configuraAberturaProcessoLI()
        {

            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();

            SwFiscTipoProcessoCDL tipoProcesso = null;
            bool possuiLP = false;
            bool abrirLPLI = false;
            bool marcarLP = false;
            bool solicitarDocumentoLP = false;
            Session[SOLICITAR_DOCUMENTO_LI] = false;

            tipoProcesso = confLicencas["LI"];

            //se possui a LP em papel
            if (rbLPPossuiLP.Checked)
            {
                possuiLP = true;
                solicitarDocumentoLP = true;
            }
            //não possui LP, e quer abrir LPLI
            else
            {
                possuiLP = false;
                marcarLP = true;
            }

            //determinar o valor da licença
            double valorLicenca = 0;
            CaConsultaCDL consulta = SessionConsulta;
            //Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Request.Params["idConsulta"].ToString()));
            double valorUfir = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            valorLicenca = Singleton<GnProcessoBLL>.Instance.getPreviaValorTaxaLicAmbiental(null,consulta,null,confLicencas["LI"], marcarLP, false);
            valorLicenca = valorLicenca * valorUfir;
            lblValor.Text = valorLicenca.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
            Session[VALOR_LICENCA] = valorLicenca;
            Session[SOLICITAR_DOCUMENTO_LP] = solicitarDocumentoLP;
            Session[MARCAR_LI] = false;
            Session[MARCAR_LP] = marcarLP;
            Session[TIPO_PROCESSO_ABERTURA] = tipoProcesso;
            pnlOpcoes.Visible = true;
            //mvLP.Visible = false;
            pnlLP.Visible = false;
            ListaDocumentosRequeridos1.Consemas.Clear();
            IList<CaConsultaAtivFaemaCDL> ativFaema = Singleton<CaConsultaAtivFaemaBLL>.Instance.RetornaAtivFaemaConsulta(consulta.Id);
            foreach (CaConsultaAtivFaemaCDL aF in ativFaema)
            {
                if (aF.Consema != null)
                    ListaDocumentosRequeridos1.Consemas.Add(aF.Consema);
            }
            ListaDocumentosRequeridos1.TiposProcesso.Clear();
            ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LI"]);
            if (marcarLP)
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["LP"]);

            ListaDocumentosRequeridos1.Normas.Clear();
            //normas do consema
            foreach (CaConsultaAtivFaemaCDL aF in ativFaema)
            {
                if (aF.Consema != null)
                {
                    IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(aF.Consema);
                    if (normas != null)
                        foreach (GnNormaCDL norma in normas)
                            ListaDocumentosRequeridos1.Normas.Add(norma);
                }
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

            ListaDocumentosRequeridos1.preencheTabelaDocumentos();
        }

        private void buscaConsulta(int idConsulta)
        {
            CaConsultaCDL list = null;
            if (SessionConsulta != null)
            {
                if (SessionConsulta.Id != idConsulta)
                    list = Singleton<CaConsultaBLL>.Instance.SelectByKey(idConsulta);
                else list = SessionConsulta;
            }
            else
                list = Singleton<CaConsultaBLL>.Instance.SelectByKey(idConsulta);
            if (list != null)
            {
                CaConsultaCDL consulta = list;
                SessionConsulta = consulta;
                SwFiscTipoProcessoCDL tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(int.Parse(Session["TipoProcesso"].ToString()));
                DetalhesProcesso1.TipoProcesso = "Abertura de processo: " + tipoProcesso.AssuntoErp.Assunto;
                if (Session[VALOR_LICENCA] != null)
                    DetalhesProcesso1.Taxa = "R$" + Session[VALOR_LICENCA].ToString();
                int idReqProjeto = GetContribuinteProcesso(tipoProcesso);
                DetalhesProcesso1.preencherUsandoconsulta(consulta, idReqProjeto);

                IList<GnProcessoCDL> listProcesso = Singleton<GnProcessoBLL>.Instance.ProcessoByTipoProcAndConsulta(tipoProcesso, consulta);

                if (listProcesso != null)
                {
                    if (listProcesso.Count > 0)
                    {
                        //já existe licenciamento para esta consulta
                        lblErro.Text = "Já existe processo de licenciamento do tipo selecionado para esta consulta.";
                        lblErro.Visible = true;
                        linkCriarProcessoLicenciamento.Enabled = false;
                    }
                    else
                    {
                        //não existe
                        lblErro.Text = "";
                        lblErro.Visible = false;
                        linkCriarProcessoLicenciamento.Enabled = true;
                    }
                }
                else
                {
                    //não existe
                    lblErro.Text = "";
                    lblErro.Visible = false;
                    linkCriarProcessoLicenciamento.Enabled = true;
                }

                Session.Add("Consulta", consulta);

                pnlConsultaSelecionada.Visible = true;
                pnlDetalhesConsulta.Visible = true;
                //pnlOpcoes.Visible = true;
            }
            else
            {
                lblErro.Text = "A consulta informada não foi localizada.";
                lblErro.Visible = true;
            }
        }

        /// <summary>
        /// Verifica se as licenças LP e LI são necessárias.
        /// </summary>
        /// <param name="tipoLicenca">Objeto referente a licença LP, LI ou LO</param>
        /// <returns>Retorna um array com as strings referentes as licenças necessárias. P.Ex.: "LP", "LI"</returns>
        protected ArrayList licencasRequeridas(SwFiscTipoProcessoCDL tipoLicenca)
        {
            ArrayList retorno = new ArrayList();
            Hashtable a = new Hashtable();
            a["LP"] = new ArrayList();
            a["LI"] = new ArrayList() { "LP" };
            a["LO"] = new ArrayList() { "LI", "LP" };
            a["LILO"] = new ArrayList() { "LP" };
            a["LPLI"] = new ArrayList() { "LI", "LP" };
            a["LPLILO"] = new ArrayList();

            //verificar qual o tipo da licenca. p.ex.:"LP" "LI" "LO"
            Dictionary<string, SwFiscTipoProcessoCDL> licencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();

            foreach (KeyValuePair<string, SwFiscTipoProcessoCDL> licenca in licencas)
            {
                if (licenca.Value.Id == tipoLicenca.Id)
                {
                    retorno = (ArrayList)a[licenca.Key];
                }
            }
            return retorno;
        }

        protected void verificaNecessidadeLicencas()
        {
            SwFiscTipoProcessoCDL tipoLicenca = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(int.Parse(Session["TipoProcesso"].ToString()));
            ArrayList licencas = licencasRequeridas(tipoLicenca);
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();

            ArrayList licencasParaRemover = new ArrayList();

            if (licencas != null)
            {
                foreach (string licenca in licencas)
                {
                    GnProcessoCDL processo = Singleton<FmConfiguracoesLicencaBLL>.Instance.processoPossuiLicenca(
                        (Session["Consulta"] as CaConsultaCDL).Id,
                        confLicencas[licenca]
                        );

                    if (processo != null)
                        licencasParaRemover.Add(licenca);
                }

                foreach (string licencaParaRemover in licencasParaRemover)
                {
                    if (licencas.Contains(licencaParaRemover))
                        licencas.Remove(licencaParaRemover);
                }

                if (licencas.Count > 0)
                {
                    //pnlTermo.Visible = true;
                    linkCriarProcessoLicenciamento.Enabled = false;
                }
            }
            Session.Add("licencas", licencas);
        }

        protected void rbPossuiLI_CheckedChanged(object sender, EventArgs e)
        {
        }

        protected void rbNaoPossuiLI_CheckedChanged(object sender, EventArgs e)
        {
        }

        protected void rbLINaoPossuiLI_AbrirLicencaConjunta_CheckedChanged(object sender, EventArgs e)
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            pnlLILP_AbrirLicencaConjunta.Visible = rbLINaoPossuiLI_AbrirLicencaConjunta.Checked;

            if (rbLINaoPossuiLI_AbrirLicencaConjunta.Checked)
            {
                //verifica se já possui LP. Se não possui, mostra o panel questionando.
                GnProcessoCDL processoEquivalente = Singleton<FmConfiguracoesLicencaBLL>.Instance.processoPossuiLicenca(
                                    int.Parse(Request.Params["idConsulta"].ToString()),
                                    confLicencas["LP"]
                                );
                bool possuiLp = (processoEquivalente != null);
                if (possuiLp)
                {
                    mvLILP.SetActiveView(viewLILPPossuiLI);
                    string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(processoEquivalente.Id.ToString());

                    linkLILPLI.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript;
                    if (processoEquivalente.DataConclusao == null)
                    {
                        //linkLILPLI.Text = processoEquivalente.Numero + "/" + processoEquivalente.Exercicio;
                        linkLILPLI.Text = processoEquivalente.Id + " (processo ainda não concluído)";
                        linkCriarProcessoLicenciamento.Enabled = false;
                    }
                    else
                    {
                        linkLILPLI.Text = processoEquivalente.Numero + "/" + processoEquivalente.Exercicio;
                        linkCriarProcessoLicenciamento.Enabled = true;
                    }
                }
                else
                {
                    mvLILP.SetActiveView(viewLILONaoPossuiLI);
                }
            }
        }

        protected void linkConfigurarLO_Click(object sender, EventArgs e)
        {
            linkConfigurarLO.Visible = false;
            LinkButton6.Visible = false;
            configuraAberturaProcessoLO(false);
        }


        protected void gridConsultas_SelectedIndexChanged(object sender, EventArgs e)
        {
            //CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(gridConsultas.SelectedDataKey.Value);
            //LicencasRequeridasProjeto1.Consulta = consulta.Id;
            LicencasRequeridasProjeto1.ListarLPLILO = true;
            LicencasRequeridasProjeto1.listaLicencasRequeridas();
            //buscaConsulta(consulta.Id);
        }

        protected void gridConsultas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                ASPxLabel lbl = (ASPxLabel)e.Row.FindControl("lblLocalizacao");
                CaConsultaCDL consulta = (CaConsultaCDL)e.Row.DataItem;

                string endereco = null;
                ViImovelCDL imovel = null;
                if (consulta.TipoConsultaImob.Id == 2)//ESTABELECER
                    imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(consulta.Localizacao.Lote.Id.ToString());
                else
                {
                    if (Singleton<CaConsultaLoteBLL>.Instance.RetornaListaImoveisConsulta(consulta.Id) != null)
                        imovel = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaImoveisConsulta(consulta.Id)[0];
                }
                if (imovel != null)
                {
                    if (!String.IsNullOrEmpty(imovel.NumeroImovel))
                        endereco += imovel.LogradouroImovel;

                    if (!String.IsNullOrEmpty(imovel.NumeroImovel))
                        endereco += ", " + imovel.NumeroImovel;

                    if (!String.IsNullOrEmpty(imovel.BairroImovel))
                        endereco += ", " + imovel.BairroImovel;
                }
                else endereco = "Consulta com problema no endereço.";

                lbl.Text = endereco;
            }
        }

        protected void gridConsultas1_SelectionChanged(object sender, EventArgs e)
        {
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(gridConsultas1.GetSelectedFieldValues("Id")[0]);
            SessionConsulta = consulta;
            LicencasRequeridasProjeto1.Consulta = consulta.Id;
            LicencasRequeridasProjeto1.ListarLPLILO = true;
            LicencasRequeridasProjeto1.listaLicencasRequeridas();

        }

        protected void linkConfigurarLI_Click(object sender, EventArgs e)
        {
            if (rblRequerenteMesmoConsulta.SelectedIndex == 1 && UcPesquisaPessoaFAEMA.sSessionIdPessoa == 0)
                DevExpressMessage.ShowMessage("Localize um requerente para o projeto");
            else
            {
                if (rlbExercerAtividade.SelectedIndex == 0)
                {
                    Session["TipoProcesso"] = 156;//LICENÇA OPERAÇAO
                    buscaConsulta((Session["Consulta"] as CaConsultaCDL).Id);
                    configuraAberturaProcessoLO(true);
                    //mvLP.Visible = false;
                    pnlLP.Visible = false;
                }
                else
                    configuraAberturaProcessoLI();

                linkConfigurarLI.Visible = false;
                LinkButton5.Visible = false;
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            linkConfigurarLI.Visible = true;
            lknProximoExercendoAtiv.Visible = false;
            buscaConsulta((Session["Consulta"] as CaConsultaCDL).Id);
            mvLP.SetActiveView(viewOperandoAtividade);
        }

        protected void rbLPPossuiLP_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void rblRequerenteMesmoConsulta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblRequerenteMesmoConsulta.SelectedIndex == 0)
                UcPesquisaPessoaFAEMA.Visible = false;
            else
                UcPesquisaPessoaFAEMA.Visible = true;
        }
    }
}
