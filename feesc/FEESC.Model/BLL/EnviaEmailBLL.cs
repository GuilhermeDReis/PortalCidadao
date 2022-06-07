using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using FEESC.Framework.DAL;
using FEESC.Framework.BLL;
using FEESC.Framework;
using NHibernate;
using FEESC.Framework.List;
using System.Net.Mail;
using System.Net;
using FEESC.Model.CDL.Cartografia;
using FEESC.Framework.Util.Email;
using FEESC.Model.BLL.Cartografia;
using System.IO;
using System.Net.Mime;

namespace FEESC.Model
{
    public class EnviaEmailBLL
    {
        protected string FormatHeader(string var)
        {
            return "<tr bgcolor=red><td colspan=2 align=center><font color=white><strong>" + var + "</strong></font></td></tr>";
        }

        protected string FormatBody(string var)
        {
            return "<tr> <td colspan=2 align=center>" + var + "</td></tr>"; ;
        }

        public void EnviarEmail(string assunto, string mensagem, string email_destino, string email_copia)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            StringBuilder sb = new StringBuilder();
            sb.Append("<html><head><meta http-equiv=\"Content-Type\" content=\"text/html;charset=iso-8859-1\"><style>TABLE {font-size: 8pt; font-family: Arial, Verdana;}</style></head><body><table>");
            sb.Append(mensagem);
            sb.Append("</table></body></html>");

            try
            {
                if (transc != null)
                    transc.Enlist(command);

                command.CommandText = "SIATUBLU.ENVIA_EMAIL_HTML";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "PSENDER_EMAIL";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = "orablu@blumenau.sc.gov.br";
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PFROM";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = "orablu@blumenau.sc.gov.br";
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PTO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = email_destino;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PCC";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (email_copia == null)
                    param.Value = DBNull.Value;
                else
                    param.Value = email_copia;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PBODY";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = sb.ToString();
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PSUBJECT";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = assunto;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();
                transc.Commit();
            }
            catch (Exception e)
            {
                transc.Rollback();
                throw new Exception("Erro ao enviar e-mail: " + e.Message.ToString());
            }
        }
        
        public void EnviarEmail(string assunto, string mensagem, string email_destino)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            StringBuilder sb = new StringBuilder();
            sb.Append("<html><head><meta http-equiv=\"Content-Type\" content=\"text/html;charset=iso-8859-1\"><style>TABLE {font-size: 8pt; font-family: Arial, Verdana;}</style></head><body><table>");
            sb.Append(mensagem);
            sb.Append("</table></body></html>");

            try
            {
                if (transc != null)
                    transc.Enlist(command);

                command.CommandText = "SIATUBLU.ENVIA_EMAIL_HTML";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "PSENDER_EMAIL";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = "orablu@blumenau.sc.gov.br";
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PFROM";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = "orablu@blumenau.sc.gov.br";
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PTO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = email_destino;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PCC";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = "orablu@blumenau.sc.gov.br";
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PBODY";
                param.DbType = DbType.String;
                param.Size = 10000;
                param.Direction = ParameterDirection.Input;
                param.Value = sb.ToString();
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PSUBJECT";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = assunto;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();
                transc.Commit();
            }
            catch (Exception e)
            {
                transc.Rollback();
                throw new Exception("Erro ao enviar e-mail: " + e.Message.ToString());
            }
        }

        public void EnviarEmailPK_FEESC(string assunto, string mensagem, string email_destino)
        {
            ConnectionFactory.Instance().Session.GetCurrentSession().Clear();
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            ITransaction transc = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            StringBuilder sb = new StringBuilder();
            sb.Append("<html xmlns=\"http://www.w3.org/1999/xhtml\" lang=\"pt-br\" xml:lang=\"pt-br\">");
            sb.Append("<html><head><meta http-equiv=\"Content-Type\"content=\"text/html;charset=iso-8859-1\"><style>TABLE {font-size: 8pt; font-family: Arial, Verdana;}</style></head><body><table>");
            sb.Append(mensagem);
            sb.Append("</table></body></html>");

            try
            {
                if (transc != null)
                    transc.Enlist(command);

                command.CommandText = "pk_feesc.ENVIAR_EMAIL";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "PSENDER_EMAIL";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = "orablu@blumenau.sc.gov.br";
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PFROM";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = "orablu@blumenau.sc.gov.br";
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PTO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = email_destino;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PCC";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = "orablu@blumenau.sc.gov.br";
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PSUBJECT";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = assunto;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "PBODY";
                param.DbType = DbType.String;
                param.Size = 10000;
                param.Direction = ParameterDirection.Input;
                param.Value = sb.ToString();
                command.Parameters.Add(param);
                               
                command.ExecuteNonQuery();
                transc.Commit();
            }
            catch (Exception e)
            {
                transc.Rollback();
                throw new Exception("Erro ao enviar e-mail: " + e.Message.ToString());
            }
        }
        
        public void EmailFEESC(string assunto, string mensagem, string email_destino, string email_copia)
        {
            try
            {                
                StringBuilder sb = new StringBuilder();
                StringBuilder sbTxtErro = new StringBuilder();
                sb.Append("<html><style>TABLE {font-size: 8pt; font-family: Arial, Verdana;}</style><body><table>");
                sb.Append(mensagem);
                sb.Append("</table></body></html>");

                string from = "egoverno@blumenau.sc.gov.br";
                string password = "L@urindo2010";
                //cria objeto com dados do e-mail
                MailMessage objEmail = new MailMessage();
                //remetente do e-mail
                objEmail.From = new System.Net.Mail.MailAddress(from.ToString());               
                objEmail.To.Add(email_destino);
                objEmail.To.Add(email_copia);
                objEmail.Priority = System.Net.Mail.MailPriority.Normal;
                objEmail.IsBodyHtml = true;
                objEmail.Subject = assunto;
                objEmail.Body = sb.ToString();
                //Para evitar problemas de caracteres "estranhos", configuramos o charset para "ISO-8859-1"
                objEmail.SubjectEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");
                objEmail.BodyEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");
              
                SmtpClient objSmtp = new SmtpClient();
                objSmtp.Credentials = new BlockGSSAPINTLMCredential(from, password);                
                objSmtp.Host = "correio.blumenau.sc.gov.br";
                objSmtp.Port = 587;
                objSmtp.UseDefaultCredentials = false;
                //objSmtp.EnableSsl = true;                                
                objSmtp.Send(objEmail);
            }
            catch(Exception e)
            {
               
            }
        }

        public void SendEmail(string assunto, string msg, string emailDest) { SendEmail(assunto, msg, emailDest, string.Empty, null , null); }        

        public void SendEmail(string assunto, string msg, string emailDest, string emailCopy) { SendEmail(assunto, msg, emailDest, emailCopy, null, null); }

        public void SendEmail(string assunto, string msg, string emailDest, MemoryStream parPDF) { SendEmail(assunto, msg, emailDest, string.Empty, null, parPDF); }

        public void SendEmailFAEMA(string assunto, string msg, string emailDest, string emailCopy, string NomeArqPDF, MemoryStream parPDF) {

            StringBuilder corpo = new StringBuilder();
            corpo.AppendLine("<img src=\"http://www.blumenau.sc.gov.br/cidadao/IMAGES/FAEMA.PNG\" style=\"width:130px;height:85px\"/>");
            corpo.AppendLine("<BR>");
            corpo.AppendLine("<font face=\"Verdana\" size=\"2\" align=\"justify\">");
            corpo.AppendLine("<span><br><b>E-mail gerado automaticamente. Por favor, não responda.</b></span>");
            corpo.AppendLine("<br><br><BR>");
            corpo.AppendLine("FAEMA - FUNDAÇÃO MUNICIPAL DO MEIO AMBIENTE<br><br></span>");
            corpo.AppendLine("<br>");
            corpo.AppendLine(msg);
            corpo.AppendLine("<br><br><br>");
            corpo.AppendLine(@"<br>Para Maiores informações e esclarecimentos de possíveis dúvidas, entrar em contato com a FAEMA pelo telefone: 3381-6200 (dia de atendimento ao público: Terças-feiras)<br>
                               <br>Antes de imprimir pense em sua responsabilidade e 
                               <br>compromisso com o <b>MEIO AMBIENTE</b>.");
            corpo.AppendLine("</font>");

            SendEmail(assunto, corpo.ToString(), emailDest, emailCopy, NomeArqPDF, parPDF);
        }
        public void SendEmail( string assunto, string msg, string emailDest, string emailCopy, string NomeArqPDF ,MemoryStream parPDF)
        {
            try
            {
                MailMessage message = new MailMessage();

                string password = "L@urindo2010";
                string from = "egoverno@blumenau.sc.gov.br";
                //Configuração do email
                message.From = new MailAddress(from);
                message.To.Add(new MailAddress(emailDest));
                if (emailCopy != String.Empty)
                {
                    message.To.Add(new MailAddress(emailCopy));
                }
                message.Priority = MailPriority.Normal;
                message.Subject = assunto;
                message.Body = msg;
                message.IsBodyHtml = true;
                //Para evitar problemas de caracteres "estranhos", configuramos o charset para "ISO-8859-1"
                message.SubjectEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");
                message.BodyEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");
                if (parPDF != null)
                {
                    //Operacao Syntactic Sugar, verificar se NomeArqPdf é nulo se for, atribui "Arquivo";
                    NomeArqPDF = NomeArqPDF ?? "Arquivo";
                    parPDF.Seek(0, SeekOrigin.Begin);
                    Attachment anexo = new Attachment(parPDF, string.Concat(NomeArqPDF,".pdf"), "application/pdf");
                    message.Attachments.Add(anexo);
                }
                //Configurações de envio do email
                SmtpClient smtp = new SmtpClient("correio.blumenau.sc.gov.br", 587);
                smtp.Timeout = 10000;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                //smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential("egoverno", password);//from
                smtp.Send(message);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro: " + ex.Message + "\n\rInnerExcept: " + ex.InnerException.Message);
            }
        }

        #region Métodos de envio de e-mail pelo .NET

        /// <summary>
        /// Configura o envio de e-mail para a conta da cartografia.
        /// Descriptografa a senha
        /// </summary>
        /// <param name="email"></param>
        public static void ConfiguraEmailCartografia(ConfiguracaoEmail email)
        {
            CaParametroCDL parametroRemetente = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailRemetente);
            CaParametroCDL parametroHost = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailHost);
            CaParametroCDL parametroUsuario = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailUsuario);
            CaParametroCDL parametroSenha = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailSenha);

            email.Remetente = parametroRemetente.Valor;
            email.Host = parametroHost.Valor;
            email.Usuario = parametroUsuario.Valor;
            if (parametroSenha.Valor != string.Empty)
                email.Senha = Singleton<UserManager>.Instance.UnEncodePassword(parametroSenha.Valor);
        }

        #endregion

        //http://blogs.msdn.com/b/akashb/archive/2008/08/21/8885599.aspx
        //Problema 4.7.1 da PMB (Bloqueio)
        private class BlockGSSAPINTLMCredential : ICredentialsByHost
        {
            private NetworkCredential WrappedNetworkCredential;
            public BlockGSSAPINTLMCredential(string username, string password)
            {
                WrappedNetworkCredential = new NetworkCredential(username, password);
            }
            #region ICredentialsByHost Members
            public NetworkCredential GetCredential(string host, int port, string authenticationType)
            {
                if (authenticationType.ToLower() == "gssapi" || authenticationType.ToLower() == "ntlm")
                {
                    return null;
                }
                return WrappedNetworkCredential.GetCredential(host, port, authenticationType);
            }
            #endregion
        }
    }
}
