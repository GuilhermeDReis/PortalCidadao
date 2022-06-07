
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Siatu;
using System.IO;
using System.Windows.Forms;
using FEESC.Web.App.Reports.Alvara;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL;
using FEESC.Web.App.Pages.Licencas;
using FEESC.Model.CDL.Visa;
using NHibernate.Mapping;
using System.Data;
using DevExpress.Web;
using FEESC.Framework.CooliteTool.MessageFactory;
using DevExpress.XtraReports.UI;
using FEESC.Web.App.Pages.FAEMA.ResumoProcesso;
using FEESC.Model.CDL.Fluxo;
using System.Collections;
using FEESC.Model.BLL.Fluxo;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework.DAL;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Alvara;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using System.Text;
using FEESC.Report.FAEMA.Requerimento;
using UCrypt.vb.ClassUCrypt;
using FEESC.Report.FAEMA.Documentacao;
using FEESC.Framework.BLL;
using FEESC.Componentes.Log.Token;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.CDL.Cartografia;
using FEESC.Report.Utils;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class dadosLicenca : System.Web.UI.Page
    {
        private const string ID_LICENCA = "dadosLicenca_idLicenca";

        private const int TIPO_PROCESSO_AUC = 168;
        private const int TIPO_PROCESSO_AVERB_AREA_VERDE = 232;
        private const int TIPO_PROCESSO_COMPENSACAO_FLORESTAL = 227;
        private const int TIPO_PROCESSO_REPOSICAO_FLORESTAL = 353;
        private const int TIPO_PROCESSO_TERRAPLANAGEM = 224;


        public GnProcessoCDL GnProcesso
        {
            set { Session["GnProcesso"] = value; }
            get { return (GnProcessoCDL)Session["GnProcesso"]; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            int idProcesso = int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString()));
            int i = Request.Files.Count;
            GnProcesso = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);
            bool usuarioPodeVisualizarProcesso = false;

            if (Singleton<GnProcessoBLL>.Instance.processoPertenceUsuario(GnProcesso, Singleton<PessoaLogada>.Instance.GetPessoaLogada()))
                usuarioPodeVisualizarProcesso = true;
            else if (Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.UsuarioTemPermissaoProcesso(Singleton<PessoaLogada>.Instance.GetPessoaLogada(), GnProcesso))
                usuarioPodeVisualizarProcesso = true;
            else
                usuarioPodeVisualizarProcesso = false;

            if (usuarioPodeVisualizarProcesso)
            {
                pnlAlterarParametrosProcesso.ClientVisible =
                    Singleton<FmRequerimentoProcessoBLL>.Instance.ExisteRequerimentoIndeferidoPendente(GnProcesso.Id);
                if (pnlAlterarParametrosProcesso.ClientVisible)
                {
                    lnkAlterarParametroProcesso.ClientSideEvents.Click =
                        string.Format(@"function(s, e){{ window.open('AlterarParametrosProcesso.aspx?processo={0}', '_self'); }}",
                        Singleton<ClassUCrypt>.Instance.Encrypt(GnProcesso.Id.ToString()));
                }
                if (GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.Arquivado) ||
                    GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardandoArquivamento) ||
                    GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.ProcCancelado) ||
                    GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.CanceladoDecursoPrazo) ||
                    GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.ProcessoFinalizado)||
                    GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.ProcessoIndeferido))
                {
                    pnlAlterarParametrosProcesso.ClientVisible = false;
                    pnlProrrogacaoPrazo.Enabled = false;
                }

                FmComplementacaoProcessoCDL MostraLabel = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(GnProcesso.Id);
                if (MostraLabel.Deferido == "N" && GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.Arquivado) || GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardandoArquivamento) && MostraLabel.Deferido == "N")
                {
                    btnRecorrer.Visible = true;
                    LbIndefirido.Visible = true;
                    lbCLAR.Visible = true;
                    lbTarifa.Visible = true;
               }
            
        


              
        
           //listaDocumentosProcesso1.Processo = GnProcesso.Id;
                UploadArquivosFaema1.IdGnProcesso = GnProcesso.Id;
                UploadArquivosFaema1.IdUsuarioLogado = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                listaOcorrenciasProcesso1.Processo = GnProcesso;
                DetalhesProcesso1.preencherUsandoProcesso(GnProcesso);
                if (GnProcesso.TipoProcesso.IdGrupoProtErp == 1)
                {
                    pnlLicencasRequeridas.Visible = true;
                    LicencasRequeridasProjeto1.Consulta = GnProcesso.Consulta;
                    LicencasRequeridasProjeto1.listaLicencasRequeridas();

                    IList<GnAtivProcessoCDL> ativFaema = Singleton<GnAtivProcessoBLL>.Instance.listaDeAtividadesFAEMA(GnProcesso);
                    if (ativFaema != null)
                    {
                        if (LicencasRequeridasProjeto1.NecessitaUploadLicenca || LicencasRequeridasProjeto1.ProcessosDeLicenciamentoEmAndamento)
                        {
                            mvAlvaras.SetActiveView(viewAlvaraInstalacaoLocalizacao);
                        }
                        else
                        {
                            mvAlvaras.SetActiveView(viewAlvaraFuncionamento);
                        }
                    }
                    else
                        mvAlvaras.SetActiveView(viewAlvaraFuncionamento);

                    //pnlAlvaras.Visible = true;
                    CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(GnProcesso.Consulta);
                    //if (consulta.CnaesAltoRisco.Count > 0)
                    //{
                    //    linkAlvaraFuncionamento.Visible = true;
                    //    linkAlvaraLocalizacao.Visible = false;
                    //}
                    //else
                    //{
                    //    linkAlvaraFuncionamento.Visible = false;
                    //    linkAlvaraLocalizacao.Visible = true;
                    //}
                }
                else
                {
                    //exibe o botão de resumo do processo caso o processo seja da faema
                    //pnlOpcoes.Visible = (processo.TipoProcesso.IdGrupoProtErp == 50);

                    pnlLicencasRequeridas.Visible = false;

                    GnLicencaImovelCDL licenca = Singleton<GnLicencaImovelBLL>.Instance.SelectByIdProcesso(GnProcesso.Id);
                    if (licenca != null)
                    {
                        // listaDocumentosProcesso1.PermitirUploadDeArquivos = false;
                        mvAlvaras.SetActiveView(viewLicencaAmbiental);
                        linkLicencaAmbiental.Text = GnProcesso.TipoProcesso.AssuntoErp.Assunto;
                        lblDocumentosDisponiveis.Text = "Licenças disponíveis";
                    }
                    else
                        pnlAlvaras.Visible = false;
                }

                IList<GnDocProcessoCDL> docsFisicoProcesso = Singleton<GnDocProcessoBLL>.Instance.GetDocumentoFisicoByProcesso(GnProcesso.Id);
                UcDocumentosFisicos.IdGnProcesso = GnProcesso.Id;
                UcDocumentosFisicos.IdPessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                ////List<DocumentoCDL> docs = new List<DocumentoCDL>();
                //List<GnDocProcessoCDL> docs = new List<GnDocProcessoCDL>();

                //if (docsFisicoProcesso != null)
                //{
                //    foreach (GnDocProcessoCDL doc in docsFisicoProcesso)
                //    {
                //        //docs.Add(doc.Documento);
                //        docs.Add(doc);
                //    }
                //}
                //gridDocumentosFisicos.DataSource = docs;
                //gridDocumentosFisicos.DataBind();

                //lblMsgDocumentacaoFisica.Visible = docs.Count > 0;
                linkImprimirCapa.Visible = docsFisicoProcesso != null && docsFisicoProcesso.Count > 0;
                lblErro.Visible = false;
                //habilita o botão de impressão do resumo de acordo com o tipo do processo
                int tipo = GnProcesso.TipoProcesso.Id;
                if (tipo.Equals(161)
                    || tipo.Equals(230)
                    || tipo.Equals(156)
                    || tipo.Equals(229)
                    || tipo.Equals(231)
                    || tipo.Equals(157)
                    || tipo.Equals(168)
                    || tipo.Equals(224)
                    || tipo.Equals(228)
                    || tipo.Equals(234)
                    || tipo.Equals(235)
                    || tipo.Equals(226)
                    || tipo.Equals(232)
                    || tipo.Equals(233)
                    || tipo.Equals(353)
                    || tipo.Equals(227)
                    || tipo.Equals(553)
                    || tipo.Equals(554)
                    || tipo.Equals(624)
                    || tipo.Equals(625)
                    ||tipo.Equals(544))
                {
                    btnImprimirResumo.Visible = true;
                }
                else
                {
                    btnImprimirResumo.Visible = false;
                }

                if (tipo == 161 || tipo == 156 || tipo == 229 || tipo == 228 || tipo == 227 || tipo.Equals(553) || tipo.Equals(554) || tipo.Equals(624) || tipo.Equals(625) || tipo.Equals(224)||tipo.Equals(232)||tipo.Equals(544))
                    btRequerimento.Visible = true;

                btnCancelarProcesso.Visible = false;
                //btnCancelarProcesso.Visible =
                //    GnProcesso.StatusProcesso.Id == (int)TipoOcorrenciaProcesso.AguardandoUpload ||
                //    GnProcesso.StatusProcesso.Id == (int)TipoOcorrenciaProcesso.AguardandoPgto;

                lancamentosProcesso.listaLancamentosProcesso(GnProcesso.Id);

                btImprimirLicenca.ClientVisible = Singleton<GnLicencaImovelBLL>.Instance.HasLicencaEntregue(GnProcesso.Id);
                verificaValidadeLicenca(GnProcesso);
                //if (licencaImovel != null)
                //{
                //    if (licencaImovel.IdArquivo != 0)
                //    {
                //        //se for AuC, todos os processos derivados devem estar concluídos para imprimir a licença
                //        if (GnProcesso.TipoProcesso.Id == TIPO_PROCESSO_AUC)
                //        {
                //            bool processosDerivadosConcluidos =
                //                Singleton<GnProcessoDerivadoBLL>.Instance.processosDerivadosConcluidos(GnProcesso.Id);

                //            if (processosDerivadosConcluidos)
                //            {
                //                Session[ID_LICENCA] = licencaImovel.Id;
                //                btImprimirLicenca.Visible = true;
                //            }
                //            else
                //                btImprimirLicenca.Visible = false;
                //        }
                //        else
                //        {
                //            Session[ID_LICENCA] = licencaImovel.Id;
                //            btImprimirLicenca.Visible = true;
                //        }
                //    }
                //    else
                //    {
                //        btImprimirLicenca.Visible = false;
                //    }
                //}
                //else
                //{
                //    btImprimirLicenca.Visible = false;
                //}

                //verifica a validade da licença para exibir a opção de renovação se necessário

                //mostra o painel de processos derivados caso o processo possua algum processo vinculado
                //comentado para liberação
                //IList<GnProcessoDerivadoCDL> processosDerivados =
                //Singleton<GnProcessoDerivadoBLL>.Instance.listaProcessosDerivadoProcesso(processo.Id);
                //gridProcessosDerivados.DataSource = processosDerivados;
                //gridProcessosDerivados.DataBind();
                //pnlProcessoDerivado.Visible = true;
                //carregaPendencias(processo.Id);

                string dataLimite = Singleton<FmAnaliseProcessoBLL>.Instance.RetornaDataLimiteEntregaDocUltimaAnalise(GnProcesso);
                lblDataLimiteDocumentacao.Text = dataLimite;
                UcNovasSolicitacoes.IdGnProcesso = GnProcesso.Id;
                UcNovasSolicitacoes.CarregarUserControl();
                pnlProrrogacaoPrazo.Visible = false;
                lnkSolicitarProrrogacao.Visible = false;
                //DILA NÃO PODE PEDIR PRORROGAÇÃO DE PRAZO
                if (!GnProcesso.TipoProcesso.Id.Equals(228) || !GnProcesso.TipoProcesso.Id.Equals(625) || !GnProcesso.TipoProcesso.Id.Equals(624))
                {                    
                    if (Singleton<GnProcessoBLL>.Instance.HabilitarSolicitacaoProrrogacaoPrazo(GnProcesso.Id))
                    {
                        FmProrrogacaoPrazoCDL pror = Singleton<FmProrrogacaoPrazoBLL>.Instance.RetornaUltimaProrrogacaoGnProcesso(GnProcesso.Id);
                        if (GnProcesso.TipoProcesso.Id.Equals(624) && pror != null)
                        {
                            if(pror.NumDias >15){
                            FmProrrogacaoPrazoCDL prorrogacao = new FmProrrogacaoPrazoCDL();
                            prorrogacao = pror;
                            prorrogacao.NumDias = 15;
                            prorrogacao.NumDiasLiberacao = 15;
                            Singleton<FmProrrogacaoPrazoBLL>.Instance.Update(prorrogacao);
                            }
                            
                        }
                        if(GnProcesso.TipoProcesso.Id.Equals(625) && pror != null)
                        {
                            if (pror.NumDias > 10)
                            {
                                FmProrrogacaoPrazoCDL prorrogacao = new FmProrrogacaoPrazoCDL();
                                prorrogacao = pror;
                                prorrogacao.NumDias = 10;
                                prorrogacao.NumDiasLiberacao = 10;
                                Singleton<FmProrrogacaoPrazoBLL>.Instance.Update(prorrogacao);
                            }
                        }
                        if (pror != null)
                        {
                            FmAnaliseProcessoCDL analise =
                                Singleton<FmAnaliseProcessoBLL>.Instance.RetornaUltimaAnaliseProcessoProrrogacao(GnProcesso.Id);
                            if (analise != null && pror.FmAnalise != null && analise.Id.Equals(pror.FmAnalise.Id))
                            {
                                lnkSolicitarProrrogacao.Visible = false;
                            }

                            pnlProrrogacaoPrazo.Visible = true;
                            StringBuilder sb = new StringBuilder();
                            sb.AppendLine(string.Concat("Prorrogação de: ", pror.NumDias.ToString(), " solicitados em: ", pror.DataSolicitacao.ToString()));
                            if (pror.DataHoraAnalise == null)
                                sb.AppendLine("Prorrogação não analisada.");
                            else
                                sb.AppendLine(string.Concat("Concedidos: ", pror.NumDiasLiberacao.ToString(), " em: ", pror.DataHoraAnalise.ToString()));
                            MemoProrog.Text = sb.ToString();
                        }
                        else
                        {
                            //Habilitar somente se a data limite for maior ou igual a data atual
                            pnlProrrogacaoPrazo.Visible = DateTime.Parse(dataLimite).CompareTo(DateTime.Now.Date) >= 0;
                            lnkSolicitarProrrogacao.Visible = pnlProrrogacaoPrazo.Visible;
                        }
                    }
                }
                else
                {
                    pnlProrrogacaoPrazo.Visible =
                        GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardCompleUsuario) || 
                        GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardAtualizaRequerimento);
                }
            }
            else
            {
                pnlOpcoes.Visible = false;
                pnlProcesso.Visible = false;
                lblErro.Visible = true;
                lblErro.Text = "O processo não pertence ao usuário logado.";
            }
            pnlAlvaras.Visible = false;
        }



        private void carregaPendencias(int p)
        {
            String SQLquery = @" select * from gn_parecer_documento pd
                                    inner join gn_doc_processo dp
                                          on dp.id = pd.id_doc_processo
                                    where dp.id_gn_processo = " + p +
                                    " and dp.deferido = 'N'";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(GnParecerDocumentoCDL));

            IList<GnParecerDocumentoCDL> list = query.List<GnParecerDocumentoCDL>();

            gridPendencias.DataSource = list;
            gridPendencias.DataBind();
        }

        private void verificaValidadeLicenca(GnProcessoCDL processo)
        {
            if (processo.TipoProcesso.Id == 156 ||
                processo.TipoProcesso.Id == 161 ||
                processo.TipoProcesso.Id == 229 ||
                processo.TipoProcesso.Id == 227 ||
                processo.TipoProcesso.Id == 168 ||
                processo.TipoProcesso.Id == 624 ||
                processo.TipoProcesso.Id == 625 ||
                processo.TipoProcesso.Id == 224 ||
                processo.TipoProcesso.Id == 544)
            {
                DateTime dataLimiteRenovacao;
                Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
                GnLicencaImovelCDL licenca = Singleton<GnLicencaImovelBLL>.Instance.SelectByIdProcesso(processo.Id);
                if (licenca != null)
                {
                    //se for AuA, e não for do tipo Empreendimento
                    if (processo.TipoProcesso.Id == 227 && processo.Classificacao.Id != 14)
                    {
                        divRenovacao.Visible = false;
                        return;
                    }
                    //se ja possui processo de renovacao, não deve mostrar o link de renovação
                    if (licenca.GnProcessoRenovacao != null)
                    {
                        divRenovacao.Visible = false;
                        return;
                    }

                    if (licenca.Validade == null || licenca.Validade == DateTime.MinValue)
                    {
                        divRenovacao.Visible = false;
                        return;
                    }

                    if (processo.TipoProcesso == confLicencas["LO"] || processo.TipoProcesso == confLicencas["Aua"])
                    {
                        dataLimiteRenovacao = licenca.Validade.Value.AddDays(-120);
                    }
                    else
                    {
                        dataLimiteRenovacao = licenca.Validade.Value;
                    }

                    if (dataLimiteRenovacao < DateTime.Now)
                    {
                        lblValidadeLicenca.Text =
                                String.Format("A data limite para renovação desta licença foi {0:dd/MM/yyyy}. É necessário entrar com um pedido para obtenção de uma nova licença.",
                                dataLimiteRenovacao
                                );
                        divRenovacao.Visible = true;
                        LinkButton1.Visible = false;
                        return;
                    }
                    else
                    {
                        divRenovacao.Visible = true;
                        lblValidadeLicenca.Text =
                            string.Format("Esta licença é válida até o dia {0:dd/MM/yyyy}, tendo como data limite para solicitar a renovação o dia {1:dd/MM/yyyy}.",
                            licenca.Validade,
                            dataLimiteRenovacao
                            );
                    }
                }
            }
        }

        protected void btnImprimirResumo_Click(object sender, EventArgs e)
        {
            GnProcessoCDL processo = GnProcesso;
            XtraReport report;
            DevExpress.XtraReports.Parameters.Parameter par;

            switch (GnProcesso.TipoProcesso.Id)
            {
                case 168:
                    report = new ResumoProcessoAuC();

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = GnProcesso.Id;

                    report.Parameters.Add(par);
                    break;

                case 224:
                    report = new ResumoProcessoTerraplanagem();

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = GnProcesso.Id;

                    report.Parameters.Add(par);
                    break;

                case 226:
                    report = new ResumoProcessoAverbacao();

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = GnProcesso.Id;

                    report.Parameters.Add(par);

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "tipoAverbacao";
                    par.Value = "reservaLegal";

                    report.Parameters.Add(par);
                    break;

                case 232:
                    report = new ResumoProcessoAverbacao();

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = GnProcesso.Id;

                    report.Parameters.Add(par);

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "tipoAverbacao";
                    par.Value = "areaVerde";

                    report.Parameters.Add(par);
                    break;

                case 353:
                    report = new ResumoProcessoReposicaoFlorestal();

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = GnProcesso.Id;

                    report.Parameters.Add(par);

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "tipo";
                    par.Value = "reposição";

                    report.Parameters.Add(par);
                    break;

                case 233:
                    report = new ResumoProcessoRestituicaoPgto();

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = GnProcesso.Id;

                    report.Parameters.Add(par);

                    break;

                case 234:
                    report = new ResumoProcessoRestituicaoPgto();

                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "idProcesso";
                    par.Value = GnProcesso.Id;

                    report.Parameters.Add(par);

                    break;

                default:
                    report = new ResumoPocesso();
                    par = new DevExpress.XtraReports.Parameters.Parameter();
                    par.Name = "GnProcesso";
                    par.Value = GnProcesso;
                    break;
            }

            report.Parameters.Add(par);

            MemoryStream streamRelatorio = new MemoryStream();
            report.CreateDocument();
            report.ExportToPdf(streamRelatorio);

            byte[] bytes = streamRelatorio.GetBuffer();

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "Resumo_do_processo"));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }

        protected void linkAlvaraLocalizacao_Click(object sender, EventArgs e)
        {
            CriaAlvaraLocalizacaoInstalacao();
        }

        private void CriaAlvaraLocalizacaoInstalacao()
        {
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(GnProcesso.Consulta);
            AlvaraLocalizacao report = new AlvaraLocalizacao();
            report.Consulta = consulta;
            report.Processo = GnProcesso;
            report.PessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            report.PessoaEstabelecida = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(consulta.Sefaz.IdRequerente);
            GnRetornoReginCDL rg = Singleton<GnRetornoReginBLL>.Instance.SelectByConsulta(consulta.Id);
            report.PessoaEstabelecida = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(rg.IdPessoaEstabelecida);

            MemoryStream streamRelatorio = new MemoryStream();
            report.CreateDocument();
            report.ExportToPdf(streamRelatorio);
            byte[] bytes = streamRelatorio.GetBuffer();

            Response.Buffer = true;
            Response.Clear();
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectProcessoByIdProcesso(GnProcesso.IdProcessoSiatu);
            Response.ContentType = "text/pdf";
            string proc = "Processo: " + processo.ToString();
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", proc));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();

        }

        protected void linkLicencaAmbiental_Click(object sender, EventArgs e)
        {
            LicencaAmbiental report = new LicencaAmbiental();

            DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
            par.Name = "idProcesso";
            par.Value = GnProcesso.Id;
            report.Parameters.Add(par);

            MemoryStream streamRelatorio = new MemoryStream();
            report.CreateDocument();
            report.ExportToPdf(streamRelatorio);

            byte[] bytes = streamRelatorio.GetBuffer();

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "Licenca_Ambiental"));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }

        protected void linkAlvaraFuncionamento_Click(object sender, EventArgs e)
        {
            CriaAlvaraLocalizacaoInstalacao();
        }

        protected void viewAlvaraInstalacaoLocalizacao_Activate(object sender, EventArgs e)
        {
            if (GnProcesso != null)
            {
                if (Singleton<GnLancamentoProcessoBLL>.Instance.getLancamentoAtivoAbertoGnProcesso(GnProcesso.Id) != null)
                {
                    // linkAlvaraLocalizacao.Enabled = false;
                    lblAlvLocalizacao.Text = "Existem lançamentos em aberto.";
                }
                else
                {
                    linkAlvaraLocalizacao.Enabled = true;
                    lblAlvLocalizacao.Text = "";
                }

            }
        }

        protected void viewAlvaraFuncionamento_Activate(object sender, EventArgs e)
        {
            if (GnProcesso != null)
            {
                if (Singleton<GnLancamentoProcessoBLL>.Instance.getLancamentoAtivoAbertoGnProcesso(GnProcesso.Id) != null)
                {
                    //     linkAlvaraFuncionamento.Enabled = false;
                    lblAlvaraFuncionamento.Text = "Existem lançamentos em aberto.";
                }
                else
                {
                    linkAlvaraFuncionamento.Enabled = true;
                    lblAlvaraFuncionamento.Text = "";
                }
            }
        }

        //protected void gridDocumentosFisicos_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        ASPxLabel lblDataRecebimento = (ASPxLabel)e.Row.FindControl("lblDataRecebimento");
        //        //DocumentoCDL doc = (DocumentoCDL)e.Row.DataItem;
        //        GnDocProcessoCDL doc = (GnDocProcessoCDL)e.Row.DataItem;

        //        //GnDocProcessoCDL docProcesso = Singleton<GnDocProcessoBLL>.Instance.SelectByProcessoDocumento(GnProcesso, doc);
        //        if (doc.DataRecebimento.HasValue)
        //        {
        //            string aux = "Não";
        //            if (doc.Deferido == 'S')
        //                aux = "Sim";
        //            lblDataRecebimento.Text = "Entregue em: " + doc.DataRecebimento + " Deferido: " + aux;
        //        }
        //        else
        //        {
        //            lblDataRecebimento.Text = " - Aguardando recebimento";
        //        }
        //    }
        //}

        protected void btImprimirLicenca_Click(object sender, EventArgs e)
        {
            try
            {
                Singleton<GnLicencaImovelBLL>.Instance.downloadLicenca(Response, (int)Session[ID_LICENCA]);
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageAviso(ex.Message);
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            GnLicencaImovelCDL licenca = Singleton<GnLicencaImovelBLL>.Instance.SelectByIdProcesso(GnProcesso.Id);
            int idProcessoRenovacao =
                Singleton<GnLicencaImovelBLL>.Instance.abrirProcessoRenovacao(
                    licenca,
                    Singleton<PessoaLogada>.Instance.GetPessoaLogada()
                    );

            Response.Redirect("~/Faema/dadosLicenca.aspx?idProcesso=" + idProcessoRenovacao);
        }

        protected void linkImprimirCapa_Click(object sender, EventArgs e)
        {
            CapaProcesso report = new CapaProcesso();

            DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
            par.Name = "idProcesso";
            par.Value = GnProcesso.Id;// Request.Params["idProcesso"].ToString();
            report.Parameters.Add(par);

            MemoryStream streamRelatorio = new MemoryStream();
            report.CreateDocument();
            report.ExportToPdf(streamRelatorio);

            byte[] bytes = streamRelatorio.GetBuffer();

            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "Capa do processo"));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }

        protected void gridProcessosDerivados_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                ASPxHyperLink link = (ASPxHyperLink)e.Row.FindControl("linkProcesso");
                GnProcessoDerivadoCDL processoDerivado = (GnProcessoDerivadoCDL)e.Row.DataItem;
                ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectProcessoByIdProcesso(processoDerivado.GnProcessoDerivado.IdProcessoSiatu);
                link.Text = processoDerivado.GnProcessoDerivado.TipoProcesso.AssuntoErp.Assunto + " " +
                    proc.Numero + "/" +
                    proc.Exercicio;
                string idProcesso = Singleton<ClassUCrypt>.Instance.Encrypt(processoDerivado.GnProcessoDerivado.Id.ToString());
                link.NavigateUrl = "~/Pages/Faema/dadosLicenca.aspx?idProcesso=" + idProcesso;
            }
        }

        protected void linkAbrirProcessoComplementar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Faema/AbrirProcessoComplementar.aspx?processoPai=" + Request.QueryString["idProcesso"]);
        }

        protected void gridPendencias_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                System.Web.UI.WebControls.Label lbl = (System.Web.UI.WebControls.Label)e.Row.FindControl("lblDocumento");
                GnParecerDocumentoCDL pd = (GnParecerDocumentoCDL)e.Row.DataItem;
                lbl.Text = pd.DocProcesso.Documento.Descricao;
                System.Web.UI.WebControls.Label lblDataEnvio = (System.Web.UI.WebControls.Label)e.Row.FindControl("lblDataEnvio");
                lblDataEnvio.Text = "Recebido em " + pd.DocProcesso.DataRecebimento.Value.ToString("dd/MM/yyyy") + ".";
            }
        }


        protected void btRequerimento_Click(object sender, EventArgs e)
        {
            GnProcessoCDL processo = GnProcesso;
            if (processo.TipoProcesso.Id == 227)
                imprimirRequerimentoAua(processo.Id);
            else if (processo.TipoProcesso.Id == 228 || processo.TipoProcesso.Id.Equals(553) || processo.TipoProcesso.Id.Equals(554) || processo.TipoProcesso.Id.Equals(624)|| processo.TipoProcesso.Id.Equals(625) ||processo.TipoProcesso.Id.Equals(224) || processo.TipoProcesso.Id.Equals(232) )
                imprimirRequerimentoIsencao(processo.Id);
            else if (processo.TipoProcesso.Id == 156 || processo.TipoProcesso.Id == 161 || processo.TipoProcesso.Id == 229 || processo.TipoProcesso.Id == 544)
                imprimirRequerimentoLpLiLo(processo.Id);
        }

        #region Imprimir Requerimento LP, LI e LO.
        private void imprimirRequerimentoLpLiLo(int idProcesso)
        {
            XtraReport report = new RequerimentoFAEMA();
            DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
            par.Name = "idProcesso";
            par.Value = idProcesso;
            report.Parameters.Add(par);

            MemoryStream streamRelatorio = new MemoryStream();
            report.CreateDocument();
            report.ExportToPdf(streamRelatorio);

            byte[] bytes = streamRelatorio.GetBuffer();

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "Requerimento"));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }
        #endregion

        #region Imprimir Requerimento Isenção.
        private void imprimirRequerimentoIsencao(int idProcesso)
        {
            XtraReport report = new RequerimentoFAEMAIsencao();
            DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
            par.Name = "idProcesso";
            par.Value = idProcesso;
            report.Parameters.Add(par);

            MemoryStream streamRelatorio = new MemoryStream();
            report.CreateDocument();
            report.ExportToPdf(streamRelatorio);

            byte[] bytes = streamRelatorio.GetBuffer();

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "Requerimento"));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }
        #endregion

        #region Imprimir Requerimento Aua.
        private void imprimirRequerimentoAua(int idProcesso)
        {
            XtraReport report = new RequerimentoFAEMAAua();
            DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
            par.Name = "idProcesso";
            par.Value = idProcesso;
            report.Parameters.Add(par);

            MemoryStream streamRelatorio = new MemoryStream();
            report.CreateDocument();
            report.ExportToPdf(streamRelatorio);

            byte[] bytes = streamRelatorio.GetBuffer();

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "Requerimento"));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }
        #endregion

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/FAEMA/SolicitaProrrogacaoPrazo.aspx?idProcesso=" + GnProcesso.Id);
        }

        protected void btnCancelarProcesso_Click(object sender, EventArgs e)
        {
            if (GnProcesso.StatusProcesso.Id == (int)TipoOcorrenciaProcesso.AguardandoUpload ||
                GnProcesso.StatusProcesso.Id == (int)TipoOcorrenciaProcesso.AguardandoPgto)
            {
                ITransaction trans = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    Singleton<GnProcessoBLL>.Instance.CancelarProcessoFAEMA(trans, GnProcesso.Id);
                    Page_Load(this, new EventArgs());
                    Master.MostrarAviso("O processo foi cancelado com sucesso!");
                }
                catch (Exception ex)
                {
                    if (trans.IsActive)
                    {
                        trans.Rollback();
                    }
                    trans.Rollback();
                    LogToken lt = Global.Log(ex);
                    Master.MostrarAviso("Ocorreu um erro ao tentar cancelar o processo!<br /><br /> Código do erro: " + lt.Token);
                }
            }
            else
            {
                Master.MostrarAviso("O processo não pode ser cancelado pelo portal do cidadão,<br />se mesmo assim deseja cancelar o processo, por favor<br />entre em contato com a FAEMA.");
            }


        }

        protected void btnRecorrer_click(object sender, EventArgs e)
        {
            int idProcesso = int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString()));

            ITransaction trans = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {

                string numeroExercicio = Singleton<ProcessoBLL>.Instance.GetNumeroExercicioFormattedByProcesso(idProcesso, '/', true);
                Singleton<GnProcessoBLL>.Instance.gerarNovaTarifaFaema(GnProcesso, trans);
            }
            catch (Exception ex)
            {

                trans.Rollback();
                LogToken lt = Global.Log(ex);
                Master.MostrarAviso("Ocorreu um erro ao tentar abrir o processo.<br /> Por favor tente novamente.<br /> Código do erro: " + lt.Token);
               
            }
            Response.Redirect(Request.RawUrl);

        }

       
    }
}
