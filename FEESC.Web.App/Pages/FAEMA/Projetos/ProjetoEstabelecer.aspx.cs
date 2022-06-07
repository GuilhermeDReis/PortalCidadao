using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using NHibernate;
using NHibernate.Criterion;
using System.Collections;
using DevExpress.Web;
using System.Data;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.BLL;
using FEESC.Model.CDL;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.DynamicFactory.Mensagens;
using UCrypt.vb.ClassUCrypt;


namespace FEESC.Web.App.Pages.FAEMA.Projetos
{
    public partial class AberturaProjeto : System.Web.UI.Page
    {
        const int TIPO_ASSUNTO_ESTABELECER = 492; 
        const int CA_TIPO_CONSULTA_IMOB_ESTABELECER = 2;

        private bool ValidarLPLILO
        {
            set { Session["ProjetoEstabelecer_ValidarLPLILO"] = value; }
            get
            {
                if (Session["ProjetoEstabelecer_ValidarLPLILO"] != null)
                    return (bool)Session["ProjetoEstabelecer_ValidarLPLILO"];
                else
                    return false;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
                Response.Redirect("~/Default.aspx");

            //LicencasRequeridasProjeto1.PermitirAberturaNovosProcessos = false;
            if (!IsPostBack)
            {
                listaConsultas();
                //Licencas_LP_LI_LO1.LicencaRequerida = "LO";
            }
            lblErro.Visible = false;
        }

        private void listaConsultas()
        {
            IList<CaConsultaCDL> listConsultas = null;

            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() != null)
            {
                listConsultas = Singleton<CaConsultaBLL>.Instance.GetCaConsultaEstabelecerPessoa(
                    Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);                                
                gridConsultas1.DataSource = listConsultas;
                gridConsultas1.DataBind();
            }
        }

        private void buscaConsulta(int idConsulta)
        {
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(idConsulta);
            //verifica se já existe um projeto Estabelecer para a consulta selecionada
            /*if (existeProjetoEstabelecerParaConsulta(consulta))
            {
                linkProsseguir.Enabled = false;
                chkPermitirAberturaProcesso.Enabled = false;
                throw new Exception("Já existe um projeto para estabelecer aberto para a consulta selecionada.");
            }
            else
            {
             */
            linkProsseguir.Enabled = true;
            chkPermitirAberturaProcesso.Enabled = true;
            //}

            DetalhesProcesso1.TipoProcesso = "Abertura de processo: Estabelecer";
            DetalhesProcesso1.preencherUsandoconsulta(consulta, consulta.Sefaz.IdRequerente);

            multiViewConsulta.SetActiveView(viewDados);

            Session["idConsulta"] = idConsulta;

            LicencasRequeridasProjeto1.Consulta = idConsulta;
            LicencasRequeridasProjeto1.ListarLPLILO = true;
            LicencasRequeridasProjeto1.listaLicencasRequeridas();

            //se possui consemas, deve verificar se existe licenciamento requerido
            if (consulta.AtividadesFaema.Count > 0)
                chkPermitirAberturaProcesso.Enabled = LicencasRequeridasProjeto1.NecessitaUploadLicenca;

            liberaGravacaoSeNaoPossuiPendencias();
          //configurarProcesso();
            if (consulta.Situacao.Id == 29)
            {
                linkProsseguir.Enabled = false;
                linkProsseguir.Text = "Prosseguir *Consulta REGIN nao finalizada.";
            }
            else
            {
                linkProsseguir.Enabled = true;
                linkProsseguir.Text = "Prosseguir";
            }
        }

        protected void linkVoltarConsulta_Click(object sender, EventArgs e)
        {
            multiViewConsulta.SetActiveView(viewConsulta);
            pnlDetalhesProcesso.Visible = false;
        }

        /*
        protected void gridConsultas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "select")
                {
                    Session["idConsulta"] = e.CommandArgument.ToString();
                    buscaConsulta(int.Parse(e.CommandArgument.ToString()));
                    LicencasRequeridasProjeto1.Consulta = int.Parse(Session["idConsulta"].ToString());
                    pnlDetalhesProcesso.Visible = true;
                }
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageAviso(ex.Message);
            }
        }
        */

        protected void btCriarProjeto_Click(object sender, EventArgs e)
        {
            int idProjeto = 0;
            int idPessoaEstabelecida = 0;
            try
            {
                Singleton<GnProcessoBLL>.Instance.CurrentSession.Clear();
                CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Session["idConsulta"].ToString()));
                /*GnRetornoReginCDL retornoRegin;
                if (!Singleton<GnRetornoReginBLL>.Instance.consultaPossuiRetornoRegin(consulta.Id, out retornoRegin))
                {
                    CooliteMsg.ShowMessageAviso("O processo para requerimento do alvará de instalação/funcionamento não pode ser aberto pois a consulta selecionada ainda não obteve aprovação do Regin.");
                    return;
                } */             
                ITransaction transc = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
                //CRIA NOVA PESSOA 
                GnPermissaoVisualizacaoProcCDL permissaoAux = new GnPermissaoVisualizacaoProcCDL();
               /* if (retornoRegin != null)
                {
                    Singleton<GnRetornoReginBLL>.Instance.inserirPJResultanteProcessoEstabelecer(consulta, 0, out idPessoaEstabelecida, transc);
                    GnPermissaoVisualizacaoProcCDL permissao = new GnPermissaoVisualizacaoProcCDL();                    
                    permissao.IdPessoaSiatu = idPessoaEstabelecida;
                    Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.Insert(permissao);
                    permissaoAux = permissao;
                }*/
                try
                {//os projetos de estabelecer devem ser criados já em nome da pessoa criada apartir dos dados da importação do REGIN.
                    idProjeto =
                                Singleton<GnProcessoBLL>.Instance.inserirProcesso(
                                    consulta,
                                    GnProcessoTipo.Normal,
                                    TIPO_ASSUNTO_ESTABELECER,
                                    Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                                    new GnClassificacaoCDL(),
                                    new List<GnFinalidadeCDL>(),
                                    "",
                                    Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                                    0,
                                    null,
                                    null,
                                    null,
                                    null,
                                    ListaDocumentosRequeridos1.DocumentosProcesso,
                                    transc
                                );
                    GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProjeto);
                    /*if (permissaoAux != null) {                        
                        permissaoAux.GnProcesso = processo;
                        Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.Update(permissaoAux);
                    }*/
                    //gera taxas

                    Singleton<GnProcessoBLL>.Instance.gerarLancamentoTaxaAlvaraLocalizacaoFuncionamento(processo, Singleton<PessoaLogada>.Instance.GetPessoaLogada(), transc);

                    //monta uma lista de licenças ambientais
                    Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
                    List<SwFiscTipoProcessoCDL> licencasAmbientais = new List<SwFiscTipoProcessoCDL>();
                    licencasAmbientais.Add(confLicencas["LP"]);
                    licencasAmbientais.Add(confLicencas["LI"]);
                    licencasAmbientais.Add(confLicencas["LO"]);
                    licencasAmbientais.Add(confLicencas["LPLI"]);
                    licencasAmbientais.Add(confLicencas["LILO"]);
                    licencasAmbientais.Add(confLicencas["LPLILO"]);

                    //vincular os licenciamentos
                    Singleton<GnLicencaProjetoBLL>.Instance.CurrentSession.Flush();
                    foreach (KeyValuePair<int, int> licenca in LicencasRequeridasProjeto1.licencasEncontradas)
                    {
                        GnLicencaProjetoCDL licencaProjeto = null;
                        GnProcessoCDL processoAcessorio = Singleton<GnProcessoBLL>.Instance.SelectByKey(licenca.Value);
                        SwFiscTipoProcessoCDL tipoLicenca = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(licenca.Key);
                        if (licencasAmbientais.Contains(tipoLicenca))
                        {
                            string strLicenca = "";
                            if (licenca.Key == confLicencas["LP"].Id)
                                strLicenca = "LP";
                            else if (licenca.Key == confLicencas["LI"].Id)
                                strLicenca = "LI";
                            else
                                strLicenca = "LO";

                            licencaProjeto = Singleton<GnLicencaProjetoBLL>.Instance.SelectByProcessoTipoLicencaAmbiental(
                                processo,
                                Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasEquivalentes(strLicenca));
                        }
                        else
                        {
                            licencaProjeto = Singleton<GnLicencaProjetoBLL>.Instance.SelectByProcessoTipoLicenca(
                                processo,
                                tipoLicenca);
                        }

                        licencaProjeto.ProcessoLicencaFaema = processoAcessorio;
                        Singleton<GnLicencaProjetoBLL>.Instance.Update(licencaProjeto);
                    }

                    //solicitar documentação referente a licenças não encontradas no sistema
                    foreach (SwFiscTipoProcessoCDL licenca in LicencasRequeridasProjeto1.licencasNaoEncontradas)
                        Singleton<GnProcessoBLL>.Instance.solicitarDocumentoLicenca(processo, licenca);
                    transc.Commit();
                }
                catch (Exception)
                {
                    transc.Rollback();
                    throw;
                }
                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(idProjeto.ToString());
                Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript);
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageErro("Erro ao criar o processo. " + ex.Message);
            }
        }

        protected void gridLicencas_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void chkPermitirAberturaProcesso_CheckedChanged(object sender, EventArgs e)
        {
            if (!LicencasRequeridasProjeto1.ProcessosDeLicenciamentoEmAndamento)
            {
                //if (LicencasRequeridasProjeto1.NecessitaUploadLicenca)
                linkProsseguir.Enabled = chkPermitirAberturaProcesso.Checked;
            }
            else
            {
                linkProsseguir.Enabled = false;
            }
        }

        protected bool existeProjetoEstabelecerParaConsulta(CaConsultaCDL consulta)
        {
            SwFiscTipoProcessoCDL tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(TIPO_ASSUNTO_ESTABELECER);
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.pesquisaProjetoConsulta(consulta, tipoProcesso);

            return (processo != null);
        }

        protected void liberaGravacaoSeNaoPossuiPendencias()
        {
            /*if (LicencasRequeridasProjeto1.ProcessosDeLicenciamentoEmAndamento
                || LicencasRequeridasProjeto1.NecessitaUploadLicenca)
            {
                chkPermitirAberturaProcesso.Enabled = true;
                linkProsseguir.Enabled = false;
            }
            else
            {
                chkPermitirAberturaProcesso.Enabled = false;
                linkProsseguir.Enabled = true;
            }*/
        }

        protected void configurarProcesso()
        {
            SwFiscTipoProcessoCDL tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(TIPO_ASSUNTO_ESTABELECER);
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Session["idConsulta"].ToString()));
            ListaDocumentosRequeridos1.TiposProcesso.Add(tipoProcesso);                                  
            
            //normas
            ListaDocumentosRequeridos1.Normas.Clear();
            IList<GnNormaCDL> listaNormas = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(tipoProcesso);
            if (listaNormas != null)
                foreach (GnNormaCDL norma in listaNormas)
                    ListaDocumentosRequeridos1.Normas.Add(norma);

            //normas consema e consemas
            IList<FmConsemaCDL> consemas = new List<FmConsemaCDL>();
           /* foreach (CaConsultaAtivFaemaCDL ativFaema in consulta.AtividadesFaema)
                if (ativFaema.Consema != null)
                    consemas.Add(ativFaema.Consema);
            */
            foreach (FmConsemaCDL consema in consemas)
            {
                //consema
                ListaDocumentosRequeridos1.Consemas.Add(consema);

                //normas consema
                listaNormas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(consema);
                if (listaNormas != null)
                    foreach (GnNormaCDL norma in listaNormas)
                        ListaDocumentosRequeridos1.Normas.Add(norma);
            }
            ListaDocumentosRequeridos1.preencheTabelaDocumentos();
        }

        protected void linkProsseguir_Click(object sender, EventArgs e)
        {
            multiViewConsulta.SetActiveView(viewResumoProcesso);
            double valorTaxaDiversas = Math.Round((Singleton<UfirBLL>.Instance.GetUfirExercicio() * Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversa(172, 11)), 4);
            lblTaxa.Text = valorTaxaDiversas.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
            configurarProcesso();
        }

        protected void gridConsultas1_SelectionChanged(object sender, EventArgs e)
        {
            Session["idConsulta"] = gridConsultas1.GetSelectedFieldValues("Id")[0];                      
        }

        protected void btnProsseguir_Click(object sender, EventArgs e)
        {
            if (Session["idConsulta"] == null)
                CooliteMsg.ShowMessageAviso("Favor selecione uma consulta para prosseguir.");
            else
            {
                buscaConsulta(int.Parse(Session["idConsulta"].ToString()));
                LicencasRequeridasProjeto1.Consulta = int.Parse(Session["idConsulta"].ToString());
                pnlDetalhesProcesso.Visible = true;
            }
        }

        
    }
}
