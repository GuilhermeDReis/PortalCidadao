using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Model.BLL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.PracaEmpreendedor
{
    public class EmailPracaEmpreendedorBaixa
    {
        private BcBoletimInformacaoCDL _boletim = null;
        private string _emailRemetente = "egoverno@blumenau.sc.gov.br";
                
        public EmailPracaEmpreendedorBaixa(BcBoletimInformacaoCDL boletim)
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
            if (AmbientePublicacao.VerificaAmbientePublicacao() == Enums.AmbienteDePublicacao.Orablu)
            {
                return VerificaDebug()? null: EmailService.Enviar(par);
            }
            else
            {
                return null;
            }
        }

        
        public RetornoEnvioEmail EnviaEmailAoGravarBoletimBaixa()
        {

            if (_boletim == null)
                return null;

            var msgBaixaNormal = @"
O Boletim de baixa para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado + @" foi cadastrado com sucesso. Os dados foram enviados para análise. Aguarde o retorno da Praça do Empreendedor. 
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            var msgBaixaRetroativa = @"
O Boletim de Baixa para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado + @" foi cadastrado com sucesso. Para dar continuidade ao processo, acesse o Portal do Cidadão (<a href=""http://www.blumenau.sc.gov.br/cidadao"">www.blumenau.sc.gov.br/cidadao</a>), anexe a documentação exigida e em seguida clique em ""<i>Enviar documentos para análise</i>"". 
<br/><br/>
<b>Atenção!</b> Os documentos somente serão apreciados após o envio da documentação exigida por meio do botão ""<i>Enviar documentos para análise</i>"". 
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            var mensagemEmail = _boletim.TipoServico == BcBoletimTipoServico.BaixaNormal ? msgBaixaNormal : _boletim.TipoServico == BcBoletimTipoServico.BaixaRetroativa ? msgBaixaRetroativa : "";

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Baixa para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },

                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

            var envia = EnviarEmail(par);

            return envia;
        }

        public RetornoEnvioEmail EnviaEmailAoEnviarBoletimParaAnalise()
        {
            if (_boletim == null)
                return null;

            var mensagemEmail = @"
Os documentos relativos ao processo de baixa da empresa (" + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado + @") foram enviados para análise.<br/>
Aguarde o retorno da Praça do Empreendedor.<br/>
O andamento do processo pode ser acompanhado no Portal do Cidadão (<a href=""http://www.blumenau.sc.gov.br/cidadao"">www.blumenau.sc.gov.br/cidadao</a>). Caso exista alguma pendência com a documentação enviada será emitida notificação ao requerente no e-mail cadastrado no site do município.
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Baixa para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },

                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

            var envia = EnviarEmail(par);

            return envia;
        }

        public RetornoEnvioEmail EnviaEmailAoDeferirUmaAnalise(byte[] certidaoDeBaixaDeInscMunicipal)
        {
            if (_boletim == null)
                return null;

            var mensagemEmail = @"
Toda a documentação do Boletim de Baixa para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado + @" foi aprovada.<br/>
A Certidão de Baixa de Inscrição Municipal foi emitida pela Prefeitura Municipal de Blumenau.
<br/><br/>
Acompanha esta mensagem, em anexo:<br/>
- Boleto para pagamento da baixa.<br/>
- Certidão de baixa.
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Baixa para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },
                Anexos = new Anexo[] { new Anexo() { Arquivo = certidaoDeBaixaDeInscMunicipal, Nome = "CERTIDÃO_DE_BAIXA_DE_INSCRIÇÃO_MUNICIPAL_E_BOLETO_PARA_PAGAMENTO.pdf" } },
                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

            var envia = EnviarEmail(par);

            return envia;
        }

        public RetornoEnvioEmail EnviaEmailQuandoAnaliseIndeferida()
        {
            if (_boletim == null)
                return null;

            var analiseDocumentacao = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(_boletim.Id);

            var listBcBoletimDocUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.RetornaUltimoDocumentosUploadIndeferidorPorBcBoletimInformacao(_boletim.Id);

            string htmlDocumentos = "";

            if (listBcBoletimDocUpload.Count > 0)
                htmlDocumentos = RetornaStringDocumentosDeAnaliseParaEmail(listBcBoletimDocUpload, analiseDocumentacao.Parecer);

            var listDocsFaltaEnviar = Singleton<BcBoletimDocumentoBLL>.Instance.RetornaDocsAguardEnvioPorIdBoletim(_boletim.Id).ToList();

            string documentosFaltaEnviar = "";

            if (listDocsFaltaEnviar.Count > 0)
                documentosFaltaEnviar = RetornaStringDocumentosFaltaEnviar(listDocsFaltaEnviar);

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Baixa para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },

                Mensagem = @"
Existem pendências na documentação enviada junto ao Boletim de Baixa para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado + @". Confira abaixo as pendências:
<br/><br/>
" + htmlDocumentos + @"
" + documentosFaltaEnviar + @"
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

        private string RetornaStringDocumentosFaltaEnviar(List<BcBoletimDocumentoCDL> documentos)
        {
            var html = "Faltam enviar o(s) seguinte(s) documento(s):<br/>";

            foreach (var documento in documentos)
            {
                html += @"
<br/>
 - " + documento.Documento.Descricao + @"
<br/>";
            }

            return html + "<br/><br/>";
        }

        private string RetornaStringDocumentosDeAnaliseParaEmail(List<BcBoletimDocumentoUploadCDL> listDocumentos, string parecerAnalise)
        {
            var html = @"
<br/><br/>
<div align=""center"">
	<div align=""left"" style=""background-color: rgb(225, 225, 225); width: 90%; border: 15px solid rgb(225, 225, 225);"">
		<i>" + parecerAnalise + "</i>";

            foreach (var documento in listDocumentos)
            {
                html += @"<br/>
		                <b>Documento:</b> " + documento.BoletimDocumento.Documento.Descricao + @"
		                <br/><br/>
		                <b>Observação:</b> " + documento.Parecer + "<br/>";
            }

            return html + @"
	</div>
</div>
<br/><br/>";
        }
    }
}
