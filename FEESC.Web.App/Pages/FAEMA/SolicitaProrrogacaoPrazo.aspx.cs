using System;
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
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using UCrypt.vb.ClassUCrypt;
using System.Text;
using FEESC.Framework.BLL.WSEmail;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class SolicitaProrrogacaoPrazo : System.Web.UI.Page
    {
        private const string ID_LICENCA = "dadosLicenca_idLicenca";

        private const int TIPO_PROCESSO_AUC = 168;
        private const int TIPO_PROCESSO_AVERB_AREA_VERDE = 232;
        private const int TIPO_PROCESSO_COMPENSACAO_FLORESTAL = 227;
        private const int TIPO_PROCESSO_REPOSICAO_FLORESTAL = 353;
        private const int TIPO_PROCESSO_TERRAPLANAGEM = 224;


        public UploadedFile arquivoEnviado
        {
            set { Session["UploadedFile"] = value; }
            get { return (UploadedFile)Session["UploadedFile"]; }
        }

        public GnProcessoCDL GnProcesso
        {
            set { Session["GnProcesso"] = value; }
            get { return (GnProcessoCDL)Session["GnProcesso"]; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                int i = Request.Files.Count;
                GnProcesso = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Request.Params["idProcesso"].ToString()));
                bool usuarioPodeVisualizarProcesso = false;

                if (Singleton<GnProcessoBLL>.Instance.processoPertenceUsuario(GnProcesso, Singleton<PessoaLogada>.Instance.GetPessoaLogada()))
                    usuarioPodeVisualizarProcesso = true;
                else if (Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.UsuarioTemPermissaoProcesso(Singleton<PessoaLogada>.Instance.GetPessoaLogada(), GnProcesso))
                    usuarioPodeVisualizarProcesso = true;
                else
                    usuarioPodeVisualizarProcesso = false;

                if (usuarioPodeVisualizarProcesso)
                {
                    //listaDocumentosProcesso1.Processo = GnProcesso.Id;

                    DetalhesProcesso1.preencherUsandoProcesso(GnProcesso);

                }
                else
                {

                }

            }
        }

        protected void btnEnviarProrrogacaoPrazo_Click(object sender, EventArgs e)
        {
            bool ok = true;
            ITransaction trans = Singleton<FmProrrogacaoPrazoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                FmProrrogacaoPrazoCDL prorrog =
                    Singleton<FmProrrogacaoPrazoBLL>.Instance.RetornaUltimaProrrogacaoGnProcesso(GnProcesso.Id);
                if (prorrog != null && prorrog.FmAnalise == null)
                {
                    DevExpressMessage.ShowMessage("Já existe uma solicitação de prorrogação de prazo em aberto para este processo!");
                    return;
                }
                string dataLimite = Singleton<FmAnaliseProcessoBLL>.Instance.RetornaDataLimiteEntregaDocUltimaAnalise(GnProcesso);
                if (DateTime.Parse(dataLimite).CompareTo(DateTime.Now.Date) < 0)
                {
                    DevExpressMessage.ShowMessage("O prazo para a solicitação de prorrogação de prazo para entrega de documentos expirou!");
                    return;
                }

                if (verificaCamposPreenchidos())
                {
                    FmProrrogacaoPrazoCDL prorrogacaoPrazo = new FmProrrogacaoPrazoCDL();
                    prorrogacaoPrazo.DataSolicitacao = DateTime.Now;
                    prorrogacaoPrazo.DsJustificativa = txtJustificativa.Text;
                    ViPessoaTodasCDL usuarioSistema = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                    prorrogacaoPrazo.IdUsuarioSolicitacao = usuarioSistema.Id;
                    prorrogacaoPrazo.NumDias = Convert.ToInt32(txtNumeroDias.Value.ToString());
                    prorrogacaoPrazo.GnProcesso = GnProcesso;

                    byte[] bytes = new byte[UploadEnviarArquivo.UploadedFiles[0].ContentLength];
                    if (bytes.Length > 0)
                    {
                        if (UploadEnviarArquivo.UploadedFiles[0].IsValid)
                        {
                            ArquivoCDL arquivo = new ArquivoCDL();
                            arquivo.Arquivo = UploadEnviarArquivo.UploadedFiles[0].FileBytes;
                            arquivo.DataInclusao = DateTime.Now;
                            arquivo.Descricao = UploadEnviarArquivo.UploadedFiles[0].FileName;
                            arquivo.Formato = Singleton<ArquivoBLL>.Instance.retornaExtensaoNomeArquivo(arquivo.Descricao);
                            Singleton<ArquivoBLL>.Instance.Insert(arquivo);
                            int idArquivo = arquivo.Id;
                            prorrogacaoPrazo.IdArquivo = idArquivo;
                        }
                        else
                        {
                            trans.Rollback();
                            ok = false;
                            DevExpressMessage.ShowMessage("Revise o tipo e o tamanho do arquivo e tente novamente");
                        }
                    }
                    if (ok)
                    {
                        Singleton<FmProrrogacaoPrazoBLL>.Instance.Insert(prorrogacaoPrazo);

                        Singleton<GnOcorrenciaProcessoBLL>.Instance.InseriOcorrenciaInterno(GnProcesso, TipoOcorrenciaProcesso.SolicitacaoProrrogacaoPrazo, usuarioSistema.Id, "Requerente solicitou prorrogação de prazo para " + prorrogacaoPrazo.NumDias + " dias", null, 5);
                        EnviarEmailAposSolicitacao(GnProcesso);
                        trans.Commit();
                        DevExpressMessage.ShowMessage("Prorrogação enviada com sucesso");
                        string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(Request.Params["idProcesso"].ToString());
                        Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript);
                    }
                }
            }
            catch (Exception ex)
            {
                trans.Rollback();
                Global.Log(ex);
                DevExpressMessage.ShowMessage("Ocorreu um problema ao salvar a prorrogação de prazo. " + ex.Message);

            }
        }

        void EnviarEmailAposSolicitacao(GnProcessoCDL processo)
        {
            try
            {
                if (processo == null)
                {
                    return;
                }
                string numeroExercicioProc =
                    Singleton<ProcessoBLL>.Instance.GetNumeroExercicioFormattedByGnProcesso(processo.Id, '/', true);
                StringBuilder msgcorpo = new StringBuilder();
                msgcorpo.AppendLine(GnProcessoBLL.RetornaCabecalhoEmail());

                msgcorpo.AppendLine("<br />");
                msgcorpo.AppendLine(
                    string.Format(@"Foi solicitado prorrogação de prazo para entrega de 
                                    documentos do processo {0} - {1}.", numeroExercicioProc,
                                                                               processo.TipoProcesso.DescricaoAssunto));
                msgcorpo.AppendLine("<br><br>");

                GnProcessoSetorCDL setorPrincipal = 
                    Singleton<GnProcessoSetorBLL>.Instance.SetorPrincipalByGnProcesso(processo.Id.ToString());
                GnResponsaveisProcessoCDL respProcesso = 
                    Singleton<GnResponsaveisProcessoBLL>.Instance.GetAtualResponsavelProcesso(processo.Id, setorPrincipal.Id);

                if (!string.IsNullOrEmpty(respProcesso.Usuario.Email))
                {
                    ParametroEnvioEmail par = new ParametroEnvioEmail
                    {
                        Assunto = string.Concat("Solicitação de prorrogação de prazo para o processo ", numeroExercicioProc, " - ", processo.TipoProcesso.DescricaoAssunto),
                        Destinatarios = new string[] { respProcesso.Usuario.Email },
                        Mensagem = msgcorpo.ToString(),
                        Remetente = "egoverno@blumenau.sc.gov.br"
                    };
                    RetornoEnvioEmail retorno = EmailService.Enviar(par);
                }

                /*fase de testes*/
                ParametroEnvioEmail par1 = new ParametroEnvioEmail
                {
                    Assunto = string.Concat("Solicitação de prorrogação de prazo para o processo ", numeroExercicioProc, " - ", processo.TipoProcesso.DescricaoAssunto),
                    Destinatarios = new string[] {"carloslucion@feesc.org.br" },
                    Mensagem = msgcorpo.ToString(),
                    Remetente = "egoverno@blumenau.sc.gov.br"
                };
                RetornoEnvioEmail retorno1 = EmailService.Enviar(par1);

                GnEmailProcessoCDL email = new GnEmailProcessoCDL();
                email.Assunto = par1.Assunto;
                email.DataHora = DateTime.Now;
                email.GnProcesso = processo;
                email.Destinatario = string.Join(",", par1.Destinatarios);
                email.Texto = par1.Mensagem;
                Singleton<GnEmailProcessoBLL>.Instance.Insert(email);
            }
            catch (Exception ex)
            {
                //TRATAMENTO DE ERRO OPCIONAL, SOMENTE COLOCADO CATCH PARA
                //NÃO PARAR O PROCESSO DE SOLICITAÇÃO, POIS O ENVIO DE E-MAIL É OPCIONAL
                Global.Log(ex);
            }
        }

        private void limpaCampos()
        {
            txtJustificativa.Text = String.Empty;
            txtNumeroDias.Value = String.Empty;
        }

        private bool verificaCamposPreenchidos()
        {
            if (txtJustificativa.Text.Length <= 0)
            {
                DevExpressMessage.ShowMessage("O campo Justificativa é obrigatório");
                return false;
            }

            if (txtNumeroDias.Value.ToString().Length <= 0)
            {
                DevExpressMessage.ShowMessage("O campo Quantidade de Dias é obrigatório");
                return false;
            }

            return true;
        }

        protected void UploadEnviarArquivo_FileUploadComplete(object sender, FileUploadCompleteEventArgs e)
        {
            if (e.IsValid)
            {
                //UploadedFile upload = new UploadedFile();
                //upload = e.UploadedFile;
                //arquivoEnviado = upload;
            }
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(Request.Params["idProcesso"].ToString());
            Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript);
        }
    }
}