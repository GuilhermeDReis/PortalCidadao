using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FEESC.Model.CDL.PracaEmpreendedor
{
    public class EmailPracaEmpreendedor
    {
        private BcBoletimInformacaoCDL _boletim = null;
        private string _emailRemetente = "egoverno@blumenau.sc.gov.br";

        public EmailPracaEmpreendedor(BcBoletimInformacaoCDL boletim)
        {
            _boletim = boletim;
        }

        public bool VerificaDebug()
        {
            var debug = false;

#if DEBUG
            debug = true;
#else
            debug = false;
#endif

            return debug;
        }

        public RetornoEnvioEmail EnviarEmail(ParametroEnvioEmail par)
        {
            var debug = VerificaDebug();
            var publicadoEm = AmbientePublicacao.VerificaAmbientePublicacao();

            if (publicadoEm == Enums.AmbienteDePublicacao.Orablu)
            {
                return debug ? null : EmailService.Enviar(par);
            }
            else
            {
                return null;
            }
        }

        public RetornoEnvioEmail EnviaEmailAoGravarBoletim()
        {
            if (_boletim == null)
                return null;

            var cpfCnpjFormatado = "";

            if (_boletim.CpfCnpj.Length > 11)
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            else
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"000\.000\.000\-00");

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },

                Mensagem = @"
O Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado + @" foi cadastrado com sucesso. Para dar continuidade ao processo, acesse o Portal do Cidadão (<a href=""http://www.blumenau.sc.gov.br/cidadao"">www.blumenau.sc.gov.br/cidadao</a>), anexe a documentação exigida e em seguida clique em “Enviar documentos para análise”.
<br/>
<b>Atenção!</b> Os documentos somente serão apreciados após o envio da documentação exigida por meio do botão <i>“Enviar documentos para análise”</i>.
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor",

                Remetente = _emailRemetente,
            };

            var envia = EnviarEmail(par);

            return envia;
        }

        public RetornoEnvioEmail EnviaEmailAoSolicitarAnaliseDocumentacao()
        {
            if (_boletim == null)
                return null;

            var cpfCnpjFormatado = "";

            if (_boletim.CpfCnpj.Length > 11)
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            else
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"000\.000\.000\-00");

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },

                Mensagem = @"
Os documentos relativos ao empreendimento para (" + _boletim.RazaoSocial + " " + cpfCnpjFormatado + @") foram enviados para análise da documentação. Aguarde o retorno da Praça do Empreendedor.
<br/>
O andamento do processo pode ser acompanhado no Portal do Cidadão (<a href=""http://www.blumenau.sc.gov.br/cidadao"">www.blumenau.sc.gov.br/cidadao</a>). Caso exista alguma pendência com a documentação enviada será emitida notificação ao requerente no e-mail cadastrado no site do município.
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor",

                Remetente = _emailRemetente,
            };

            var envia = EnviarEmail(par);

            return envia;
        }

        public RetornoEnvioEmail EnviaEmailQuandoAnaliseIndeferida()
        {
            if (_boletim == null)
                return null;

            var cpfCnpjFormatado = "";

            if (_boletim.CpfCnpj.Length > 11)
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            else
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"000\.000\.000\-00");

            var analiseDocumentacao = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(_boletim.Id);

            var listBcBoletimDocUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.RetornaUltimoDocumentosUploadIndeferidorPorBcBoletimInformacao(_boletim.Id);

            string htmlDocumentos = RetornaStringDocumentosDeAnaliseParaEmail(listBcBoletimDocUpload);

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },

                Mensagem = @"
Existem pendências na documentação enviada junto ao Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado + @". Confira abaixo as pendências:
<br/><br/>
<div align=""center"">
	<div align=""left"" style=""background-color: rgb(225, 225, 225); width: 90%; border: 15px solid rgb(225, 225, 225);"">
		<i>" + analiseDocumentacao.Parecer + @"
        " + htmlDocumentos + @"
        </i>
	</div>
</div>
<br/><br/>
Para corrigir as pendências informadas acima acesse o Portal do Cidadão (<a href=""http://www.blumenau.sc.gov.br/cidadao"">www.blumenau.sc.gov.br/cidadao</a>), anexe a documentação necessária e em seguida clique em “Enviar documentos para análise”.
<br/><br/>
<b>Atenção!</b> Os documentos somente serão analisados depois que for solicitada análise da documentação através do botão <i>“Enviar documentos para análise”</i>.
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor",

                Remetente = _emailRemetente,
            };

            var envia = EnviarEmail(par);

            return envia;
        }

        /// <summary>
        /// Envia um e-mail para o contador com todos os anexos, e um e-mail para a pessoa do boletim somente com o alvará.
        /// </summary>
        /// <param name="listaAnexos">Lista de anexos para enviar no e-mail</param>
        /// <returns>Retorna dois RetornoEnvioEmail, o primeiro é o do contador, o segundo é o da pessoa do boletim</returns>
        public List<RetornoEnvioEmail> EnviaEmailQuandoAnaliseDeferida(List<AnexoAnaliseDeferida> listaAnexos)
        {
            var emailsEnviados = new List<RetornoEnvioEmail>();

            var assunto = "Boletim de Informações para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado;

            var mensagemEmail = "";
            var mensagemDosAnexos = "";

            #region E-mail para o contador

            mensagemEmail = @"
Toda a documentação do Boletim de Informações para <b>" + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado + @"</b> foi aprovada.<br/> O estabelecimento está inscrito na Prefeitura Municipal de Blumenau sob o <b>CMC " + _boletim.Cmc + @"</b>.
<br/><br/>";

            var anexos = new Anexo[listaAnexos.Count];

            if (anexos.Length > 0)
                mensagemDosAnexos = "Acompanha esta mensagem, em anexo:<br/>";

            for (int i = 0; i < listaAnexos.Count; i++)
            {
                anexos[i] = new Anexo() { Arquivo = listaAnexos[i].Arquivo, Nome = listaAnexos[i].NomeDoAnexo + "_" + _boletim.CpfCnpj.Trim() + ".pdf" };
                mensagemDosAnexos += " - " + listaAnexos[i].NomeDoAnexoParaMensagem + "<br/>";
            }

            mensagemEmail += mensagemDosAnexos;
            mensagemEmail += @"
<br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            var emailContador = new ParametroEnvioEmail
            {
                Assunto = assunto,
                Destinatarios = new string[] { _boletim.EmailContador },
                Anexos = anexos,
                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

#if !DEBUG
            emailsEnviados.Add(EmailService.Enviar(emailContador));
#endif
            #endregion E-mail para o contador

            #region E-mail para a pessoa do boletim

            mensagemEmail = @"
Toda a documentação do Boletim de Informações para <b>" + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado + @"</b> foi aprovada.<br/> O estabelecimento está inscrito na Prefeitura Municipal de Blumenau sob o <b>CMC " + _boletim.Cmc + @"</b>.
<br/><br/>";

            listaAnexos = listaAnexos.Where(item => item.TipoArquivo == EnumEmailBicimTipoArquivo.Alvara).ToList();

            anexos = new Anexo[listaAnexos.Count];

            if (anexos.Length > 0)
                mensagemDosAnexos = "Acompanha esta mensagem, em anexo:<br/>";

            for (int i = 0; i < listaAnexos.Count; i++)
            {
                anexos[i] = new Anexo() { Arquivo = listaAnexos[i].Arquivo, Nome = listaAnexos[i].NomeDoAnexo + "_" + _boletim.CpfCnpj.Trim() + ".pdf" };
                mensagemDosAnexos += " - " + listaAnexos[i].NomeDoAnexoParaMensagem + "<br/>";
            }

            mensagemEmail += mensagemDosAnexos;
            mensagemEmail += @"
<br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            var emailPessoa = new ParametroEnvioEmail
            {
                Assunto = assunto,
                Destinatarios = new string[] { _boletim.Email },
                Anexos = anexos,
                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

#if !DEBUG
            emailsEnviados.Add(EmailService.Enviar(emailPessoa));
#endif

            #endregion E-mail para a pessoa do boletim

            return emailsEnviados;
        }

        public List<RetornoEnvioEmail> EnviaEmailQuandoAlvaraEmOficioSemLancamento(List<AnexoAnaliseDeferida> listaAnexos)
        {
            var emailsEnviados = new List<RetornoEnvioEmail>();

            var assunto = "Boletim de Informações para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado;

            var mensagemEmail = string.Format(@"<p>A empresa CMC - {0} está Inscrita em Ofício, você deverá entrar em contato com a Praça do Empreendedor.</p>", _boletim.Cmc);
            mensagemEmail += @"<p>E-mail: pracadoempreendedor@blumenau.sc.gov.br
                                <br/>Telefone: (47) 3381-7981
                                <br/>Telefone secundário: (47) 3381-7982
                                <br/>Horário de atendimento: 10:00 as 17:00 horas
                                <br/>Endereço: Shopping Park Europeu Via Expressa Paul Fritz Kuehnrich, 1600 - sala 1006 - Itoupava Norte - CEP 89052-381 - Blumenau - SC";
            var mensagemDosAnexos = "";

            #region E-mail para o contador

            var anexos = new Anexo[listaAnexos.Count];

            if (anexos.Length > 0)
                mensagemDosAnexos = "Acompanha esta mensagem, em anexo:<br/>";

            for (int i = 0; i < listaAnexos.Count; i++)
            {
                anexos[i] = new Anexo() { Arquivo = listaAnexos[i].Arquivo, Nome = listaAnexos[i].NomeDoAnexo + "_" + _boletim.CpfCnpj.Trim() + ".pdf" };
                mensagemDosAnexos += " - " + listaAnexos[i].NomeDoAnexoParaMensagem + "<br/>";
            }

            mensagemEmail += mensagemDosAnexos;
            mensagemEmail += @"
<br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            var emailContador = new ParametroEnvioEmail
            {
                Assunto = assunto,
                Destinatarios = new string[] { _boletim.EmailContador },
                Anexos = anexos,
                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

#if !DEBUG
            emailsEnviados.Add(EmailService.Enviar(emailContador));
#endif
            #endregion E-mail para o contador

            #region E-mail para a pessoa do boletim

            listaAnexos = listaAnexos.Where(item => item.TipoArquivo == EnumEmailBicimTipoArquivo.Alvara).ToList();

            anexos = new Anexo[listaAnexos.Count];

            if (anexos.Length > 0)
                mensagemDosAnexos = "Acompanha esta mensagem, em anexo:<br/>";

            for (int i = 0; i < listaAnexos.Count; i++)
            {
                anexos[i] = new Anexo() { Arquivo = listaAnexos[i].Arquivo, Nome = listaAnexos[i].NomeDoAnexo + "_" + _boletim.CpfCnpj.Trim() + ".pdf" };
                mensagemDosAnexos += " - " + listaAnexos[i].NomeDoAnexoParaMensagem + "<br/>";
            }

            mensagemEmail += mensagemDosAnexos;
            mensagemEmail += @"
<br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            var emailPessoa = new ParametroEnvioEmail
            {
                Assunto = assunto,
                Destinatarios = new string[] { _boletim.Email },
                Anexos = anexos,
                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

#if !DEBUG
            emailsEnviados.Add(EmailService.Enviar(emailPessoa));
#endif

            #endregion E-mail para a pessoa do boletim

            return emailsEnviados;
        }


        private string RetornaStringDocumentosDeAnaliseParaEmail(List<BcBoletimDocumentoUploadCDL> listDocumentos)
        {
            var html = "";

            foreach (var documento in listDocumentos)
            {
                html += @"<br/><br/>
		                <b>Documento:</b> " + documento.BoletimDocumento.Documento.Descricao + @"
		                <br/><br/>
		                <b>Observação:</b> " + documento.Parecer;
            }

            return html;
        }
    }

    public class AnexoAnaliseDeferida
    {
        public byte[] Arquivo { get; set; }
        public EnumEmailBicimTipoArquivo TipoArquivo { get; set; }
        public string NomeDoAnexo
        {
            get
            {
                switch (TipoArquivo)
                {
                    case EnumEmailBicimTipoArquivo.Alvara: return "ALVARÁ_" + DateTime.Now.Year;
                    case EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv: return "BOLETO_ALVARÁ_ALTERAÇÃO_" + DateTime.Now.Year;
                    case EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao: return "BOLETO_ALVARÁ_INCLUSÃO_" + DateTime.Now.Year;
                    case EnumEmailBicimTipoArquivo.BoletoTaxaDiversa: return "BOLETO_TAXA_DIVERSA";
                }

                return "";
            }
        }

        public string NomeDoAnexoParaMensagem
        {
            get
            {
                switch (TipoArquivo)
                {
                    case EnumEmailBicimTipoArquivo.Alvara: return "Alvará de localização e funcionamento.";
                    case EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv: return "Boleto para pagamento do alvará com alteração.";
                    case EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao: return "Boleto para pagamento do alvará de inclusão.";
                    case EnumEmailBicimTipoArquivo.BoletoTaxaDiversa: return "Boleto para pagamento da taxa diversa.";
                }

                return "";
            }
        }
    }

    public enum EnumEmailBicimTipoArquivo
    {
        Alvara = 1,
        BoletoTaxaDiversa = 2,
        BoletoAlvaraAltEnderAtiv = 3,
        BoletoAlvaraInclusao = 4
    }
}