using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.IO;
using DevExpress.XtraReports.UI;
using FEESC.Report.FAEMA.Requerimento;
using FEESC.Model;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Framework.DynamicFactory.Mensagens;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App
{
    public partial class Teste : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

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
                else if (gnProcesso.TipoProcesso.Id == 156 || gnProcesso.TipoProcesso.Id == 161 || gnProcesso.TipoProcesso.Id == 229)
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
                
                //if (streamRelatorio != null)
               // {
               //    relatorio = new byte[streamRelatorio.Length];
               //     streamRelatorio.Read(relatorio, 0, (int)streamRelatorio.Length);
                //}
                
                EnviaEmailBLL env = new EnviaEmailBLL();
                ProcessoCDL pro = Singleton<ProcessoBLL>.Instance.SelectProcessoByIdProcesso(gnProcesso.IdProcessoSiatu);
                IList<GnPermissaoVisualizacaoProcCDL> permissao = Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.RetornaPermissaoProcesso(gnProcesso);
                StringBuilder msgcorpo = new StringBuilder();
                StringBuilder corpo = new StringBuilder();
                foreach (GnPermissaoVisualizacaoProcCDL per in permissao)
                {
                    ViPessoaPfPjSiatuCDL pess = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectPessoaByIdPessoa(per.IdPessoaSiatu);
                    msgcorpo.AppendLine(string.Concat("Abertura de processo FAEMA: ", pro.ToString(), " - ", gnProcesso.TipoProcesso.DescricaoAssunto, "<br>",
                        "Envio do Requerimento de abertura de processo FAEMA. Em anexo", "<br> ",
                        " Situação: ", gnProcesso.StatusProcesso.Descricao));
                    msgcorpo.AppendLine("<br><br>");
                    string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(gnProcesso.Id.ToString());
                   
                    msgcorpo.AppendLine(string.Concat("Para acessar o processo clique aqui: ", "http://www.blumenau.sc.gov.br/faemateste/Pages/FAEMA/dadosLicenca.aspx?idprocesso=", idProcessoCript));
                                    
                    corpo.AppendLine(GnProcessoBLL.RetornaCabecalhoEmail());
                    corpo.AppendLine(msgcorpo.ToString());
                    corpo.AppendLine(GnProcessoBLL.RetornaRodapeAberturaProcesso());
                    
                    if (!string.IsNullOrEmpty(pess.Email))
                    {
                        ParametroEnvioEmail par = new ParametroEnvioEmail
                        {
                            Assunto = string.Concat("Abertura de processo FAEMA - ", pro.ToString(), " - ", gnProcesso.TipoProcesso.DescricaoAssunto),
                            Destinatarios = new string[] {"CARLOSLUCION@FEESC.ORG.BR"},
                            Mensagem = corpo.ToString(),
                            Remetente = "egoverno@blumenau.sc.gov.br",
                            Anexos = new Anexo[] { new Anexo { Arquivo = relatorio, Nome = string.Concat("Requerimento_", pro.Numero, "_", pro.Exercicio.ToString(),".pdf"), } }
                        };
                        RetornoEnvioEmail retorno = EmailService.Enviar(par);
                    }
                }

            }
            catch
            {
                //
            }
        }

        protected void ASPxButton1_Click(object sender, EventArgs e)
        {
            StringBuilder corpo = new StringBuilder();
            corpo.AppendLine("<img src=\"http://www.blumenau.sc.gov.br/cidadao/IMAGES/FAEMA.PNG\" style=\"width:130px;height:85px\"/>");
            corpo.AppendLine("<BR>");
            corpo.AppendLine("<font face=\"Verdana\" size=\"2\" align=\"justify\">");
            corpo.AppendLine("<span><br><b>E-mail gerado automaticamente. Por favor, não responda.</b></span>");
            corpo.AppendLine("<br><br><BR>");
            corpo.AppendLine("FAEMA - FUNDAÇÃO MUNICIPAL DO MEIO AMBIENTE<br><br></span>");
            corpo.AppendLine("<br>");
            corpo.AppendLine("Teste envio de email FAEMA - Este é o corpo do email ");
            corpo.AppendLine("<br><br><br>");
            corpo.AppendLine(@"<br>Para Maiores informações e esclarecimentos de possíveis dúvidas, entrar em contato com a FAEMA pelo telefone: 3381-6200 (dia de atendimento ao público: Terças-feiras)<br>
                               <br>Antes de imprimir pense em sua responsabilidade e 
                               <br>compromisso com o <b>MEIO AMBIENTE</b>.");
            corpo.AppendLine("</font>");
           EnviaEmailAberturaProcesso(Singleton<GnProcessoBLL>.Instance.SelectByKey(9729));          
            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Teste envio de email FAEMA",
                Destinatarios = new string[] { "carloslucion@feesc.org.br"},
                Mensagem = corpo.ToString(),
                Remetente = "egoverno@blumenau.sc.gov.br"

            };
            EmailService.Enviar(par);
            DevExpressMessage.ShowMessage("Email enviado com sucesso!");

        }
    }
}
