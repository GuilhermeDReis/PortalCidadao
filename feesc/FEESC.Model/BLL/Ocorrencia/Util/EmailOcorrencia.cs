using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Ocorrencia;
using FEESC.Framework.Util.Email;
using System.Globalization;
using UCrypt.vb.ClassUCrypt;
using FEESC.Framework;
using System.Net.Mail;
using System.Net;

namespace FEESC.Model.BLL.Ocorrencia.Util
{
    public class EmailOcorrencia
    {
        private string _corpoEmailNovaOcorrencia = @"
<html>
	<head>
		<meta http-equiv=""Content-Type"" content=""text/html;charset=iso-8859-1"" >
		<style type=""text/css"">
			.title {{
				font-weight: bold;
				background: #eee;
				color: #444;
			}}
			.text {{
				background: #FAFAFA;
			}}
			a {{
				text-decoration: none;
			}}
			a:hover {{
				text-decoration: underline;
			}}
		</style>
	</head>
	<body>
		<p>{0}</p>
		<p>uma nova ocorrência foi aberta em seu nome.</p>
		<table>
			<tr>
				<td class=""title"">Nrº:</td>
				<td class=""text"">{1}</td>
			</tr>
			<tr>
				<td class=""title"" valign=""top"" >Solicitante:</td>
				<td class=""text"">{2}</td>
			</tr>
            <tr>
				<td class=""title"" valign=""top"" >Tipo:</td>
				<td class=""text"">{3}</td>
			</tr>
            <tr>
                <td width=""110"" valign=""top"" class=""title"">Funcionalidade:</td>
				<td class=""text"">{4}</td>
            </tr>
			<tr>
				<td class=""title"" valign=""top"">Ocorrência:</td>
				<td class=""text"">{5}</td>
			</tr>
			<tr>
				<td class=""title"" valign=""top"">Descrição:</td>
				<td class=""text"">{6}</td>
			</tr>
		</table>
		<p><a href=""{7}"">Acessar ocorrência</a></p>
	</body>
</html>";

        private string _corpoEmailEncerrarOcorrencia = @"
<html>
	<head>
		<meta http-equiv=""Content-Type"" content=""text/html;charset=iso-8859-1"" >
		<style type=""text/css"">
			.title {{
				font-weight: bold;
				background: #eee;
				color: #444;
			}}
			.text {{
				background: #FAFAFA;
			}}
			a {{
				text-decoration: none;
			}}
			a:hover {{
				text-decoration: underline;
			}}
		</style>
	</head>
	<body>
		<p>{0},</p>
		<p>a ocorrência ""{1}"" foi encerrada pelo solicitante.</p>
		<table>
			<tr>
				<td class=""title"">Nota:</td>
				<td class=""text"">{2}</td>
			</tr>
			<tr>
				<td class=""title"" style=""width: 130px"" valign=""top"">Comentário final:</td>
				<td class=""text"">{3}</td>
			</tr>
		</table>
		<p><a href=""{4}"">Acessar ocorrência</a></p>
	</body>
</html>";

        private string _corpoEmailNovoComentario = @"
<html>
	<head>
		<meta http-equiv=""Content-Type"" content=""text/html;charset=iso-8859-1"" >
		<style type=""text/css"">
			.title {{
				font-weight: bold;
				background: #eee;
				color: #444;
			}}
			.text {{
				background: #FAFAFA;
			}}
			a {{
				text-decoration: none;
			}}
			a:hover {{
				text-decoration: underline;
			}}
		</style>
	</head>
	<body>
		<p>{0},</p>
		<p>um novo comentário foi adicionado à ocorrência ""{1}"" por {2}:</p>
		<table>
			<tr>
				<td class=""title"" valign=""top"">Comentário:</td>
				<td class=""text"">{3}</td>
			</tr>
		</table>
		<p><a href=""{4}"">Acessar ocorrência</a></p>
	</body>
</html>";

        public void EnviarEmailNovaOcorrencia(OcOcorrenciaCDL ocorrencia)
        {
            try
            {
                var corpoEmail = string.Format(
                _corpoEmailNovaOcorrencia,
                CultureInfo.CurrentCulture.TextInfo.ToTitleCase(ocorrencia.Desenvolvedor.Nome.ToLower()),
                ocorrencia.Id,
                CultureInfo.CurrentCulture.TextInfo.ToTitleCase(ocorrencia.Solicitante.Nome.ToLower()),
                ocorrencia.Tipo.Tipo,
                ocorrencia.Estrutura.Modulo.Aplicacao.Descricao + " - " + ocorrencia.Estrutura.Modulo.Nome + " - " + ocorrencia.Estrutura.Titulo,
                ocorrencia.Nome,
                ocorrencia.Descricao.Replace("\r\n", "<br />"),
                "http://feesc-virtual1/ocorrencias/Ocorrencia/Ocorrencia.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(ocorrencia.Id.ToString()));

                var prioridade = ocorrencia.Tipo.Id == OcTipoOcorrenciaCDL.ERRO ? MailPriority.High : MailPriority.Normal;

                EnviarEmail("Nova ocorrência aberta - OC " + ocorrencia.Id, corpoEmail, ocorrencia.Desenvolvedor.Email, prioridade);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void EnviarEmailOcorrenciaEncerrada(OcOcorrenciaCDL ocorrencia, OcComentarioCDL ultimoComentario)
        {
            var corpoEmail = string.Format(
                _corpoEmailEncerrarOcorrencia,
                CultureInfo.CurrentCulture.TextInfo.ToTitleCase(ocorrencia.Desenvolvedor.Nome.ToLower()),
                ocorrencia.Nome,
                ocorrencia.NotaSolucao,
                ultimoComentario.Comentario.Replace("\r\n", "<br />"),
                "http://feesc-virtual1/ocorrencias/Ocorrencia/Ocorrencia.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(ocorrencia.Id.ToString()));

            EnviarEmail("Encerramento de ocorrência - OC" + ocorrencia.Id, corpoEmail, ocorrencia.Desenvolvedor.Email, MailPriority.Normal);
        }

        public void EnviarEmailNovoComentario(OcOcorrenciaCDL ocorrencia, OcComentarioCDL comentario)
        {
            if (ocorrencia.Desenvolvedor.Id != comentario.Usuario.Id)
            {
                var corpoEmail = string.Format(
                    _corpoEmailNovoComentario,
                    CultureInfo.CurrentCulture.TextInfo.ToTitleCase(ocorrencia.Desenvolvedor.Nome.ToLower()),
                    ocorrencia.Id + " - " + ocorrencia.Nome,
                    CultureInfo.CurrentCulture.TextInfo.ToTitleCase(comentario.Usuario.Nome.ToLower()),
                    comentario.Comentario,
                    "http://feesc-virtual1/ocorrencias/Ocorrencia/Ocorrencia.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(ocorrencia.Id.ToString()));
                EnviarEmail("Novo comentário - OC" + ocorrencia.Id, corpoEmail, ocorrencia.Desenvolvedor.Email, MailPriority.Normal);
            }
            if (ocorrencia.Solicitante.Id != comentario.Usuario.Id)
            {
                var corpoEmail = string.Format(
                    _corpoEmailNovoComentario,
                    CultureInfo.CurrentCulture.TextInfo.ToTitleCase(ocorrencia.Solicitante.Nome.ToLower()),
                    ocorrencia.Id + " - " + ocorrencia.Nome,
                    CultureInfo.CurrentCulture.TextInfo.ToTitleCase(comentario.Usuario.Nome.ToLower()),
                    comentario.Comentario,
                    "http://feesc-virtual1/ocorrencias/Ocorrencia/Ocorrencia.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(ocorrencia.Id.ToString()));
                EnviarEmail("Novo comentário - OC " + ocorrencia.Id, corpoEmail, ocorrencia.Solicitante.Email, MailPriority.Normal);
            }
        }

        private void EnviarEmail(string titulo, string corpoEmail, string email, MailPriority prioridade)
        {
            if (string.IsNullOrEmpty(email))
                return;

            var mailMessage = new MailMessage();
            mailMessage.From = new MailAddress("ocorrencias@feesc.org.br", "Sistema de Ocorrências FEESC");
            mailMessage.To.Add(email);

            mailMessage.Priority = prioridade;
            mailMessage.IsBodyHtml = true;
            mailMessage.Subject = titulo;
            mailMessage.Body = corpoEmail;
            mailMessage.SubjectEncoding = Encoding.GetEncoding("ISO-8859-1");
            mailMessage.BodyEncoding = Encoding.GetEncoding("ISO-8859-1");

            var smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.EnableSsl = true;
            smtp.UseDefaultCredentials = false;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential("ocorrencias@feesc.org.br", "feescf4m1l14");
            smtp.SendAsync(mailMessage, new object());
        }
    }
}
