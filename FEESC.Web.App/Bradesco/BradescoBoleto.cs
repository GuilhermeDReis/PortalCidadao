using FEESC.Framework;
using FEESC.Framework.DAL;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using Newtonsoft.Json;
using NHibernate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Timers;
using System.Web;
using System.Xml;

namespace FEESC.Web.App.Bradesco
{
    public class BradescoBoleto
    {
        public string nuCPFCNPJ { get; set; }
        public string filialCPFCNPJ { get; set; }
        public string ctrlCPFCNPJ { get; set; }
        public string cdTipoAcesso { get; set; }
        public string clubBanco { get; set; }
        public string cdTipoContrato { get; set; }
        public string nuSequenciaContrato { get; set; }
        public string idProduto { get; set; }
        public string nuNegociacao { get; set; }
        public string cdBanco { get; set; }
        public string eNuSequenciaContrato { get; set; }
        public string tpRegistro { get; set; }
        public string cdProduto { get; set; }
        public string nuTitulo { get; set; }
        public string nuCliente { get; set; }
        public string dtEmissaoTitulo { get; set; }
        public string dtVencimentoTitulo { get; set; }
        public string tpVencimento { get; set; }
        public string vlNominalTitulo { get; set; }
        public string cdEspecieTitulo { get; set; }
        public string tpProtestoAutomaticoNegativacao { get; set; }
        public string prazoProtestoAutomaticoNegativacao { get; set; }
        public string controleParticipante { get; set; }
        public string cdPagamentoParcial { get; set; }
        public string qtdePagamentoParcial { get; set; }
        public string percentualJuros { get; set; }
        public string vlJuros { get; set; }
        public string qtdeDiasJuros { get; set; }
        public string percentualMulta { get; set; }
        public string vlMulta { get; set; }
        public string qtdeDiasMulta { get; set; }
        public string percentualDesconto1 { get; set; }
        public string vlDesconto1 { get; set; }
        public string dataLimiteDesconto1 { get; set; }
        public string percentualDesconto2 { get; set; }
        public string vlDesconto2 { get; set; }
        public string dataLimiteDesconto2 { get; set; }
        public string percentualDesconto3 { get; set; }
        public string vlDesconto3 { get; set; }
        public string dataLimiteDesconto3 { get; set; }
        public string prazoBonificacao { get; set; }
        public string percentualBonificacao { get; set; }
        public string vlBonificacao { get; set; }
        public string dtLimiteBonificacao { get; set; }
        public string vlAbatimento { get; set; }
        public string vlIOF { get; set; }
        public string nomePagador { get; set; }
        public string logradouroPagador { get; set; }
        public string nuLogradouroPagador { get; set; }
        public string complementoLogradouroPagador { get; set; }
        public string cepPagador { get; set; }
        public string complementoCepPagador { get; set; }
        public string bairroPagador { get; set; }
        public string municipioPagador { get; set; }
        public string ufPagador { get; set; }
        public string cdIndCpfcnpjPagador { get; set; }
        public string nuCpfcnpjPagador { get; set; }
        public string endEletronicoPagador { get; set; }
        public string nomeSacadorAvalista { get; set; }
        public string logradouroSacadorAvalista { get; set; }
        public string nuLogradouroSacadorAvalista { get; set; }
        public string complementoLogradouroSacadorvalista { get; set; }
        public string cepSacadorAvalista { get; set; }
        public string complementoCepSacadorAvalista { get; set; }
        public string bairroSacadorAvalista { get; set; }
        public string municipioSacadorAvalista { get; set; }
        public string ufSacadorAvalista { get; set; }
        public string cdIndCpfcnpjSacadorAvalista { get; set; }
        public string nuCpfcnpjSacadorAvalista { get; set; }
        public string endEletronicoSacadorAvalista { get; set; }

        private List<BradescoBoleto> boletosBradesco = new List<BradescoBoleto>();

        private Timer _timer;

        private static BradescoBoleto _instance;
        private object _lock = new object();

        private BradescoBoleto()
        { }

        public static BradescoBoleto Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new BradescoBoleto();
                return _instance;
            }
        }

        public void Iniciar()
        {
            if (_timer != null)
                return;

            _timer = new Timer(1000 * 60 * 5);
            _timer.Elapsed += new ElapsedEventHandler(_timer_Elapsed);
            _timer.Start();
        }

        void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            lock (_lock)
            {
                GravaLogTempo();
                GetBoletos();
            }
        }

        private string VerificaNumeroBoleto(string numeroControle, string numeroDocumentoBoleto)
        {
            return Singleton<ViRegistroBradescoBLL>.Instance.RetornaNumeroValido(numeroControle, numeroDocumentoBoleto);
        }

        private void GetBoletos()
        {
            IList<doc_arrecadacao_remessaCDL> docs = Singleton<DocArrecadacaoBLL>.Instance.RetornaDocumentosNaoEnviados();

            foreach (doc_arrecadacao_remessaCDL doc in docs)
            {
                BradescoBoleto boleto = new BradescoBoleto();

                ViRegistroBradescoCDL dados = Singleton<ViRegistroBradescoBLL>.Instance.RetornaDadosPessoa(doc.Id_pessoa);

                boleto.cdTipoAcesso = "2";
                boleto.clubBanco = "2372269651";
                boleto.cdTipoContrato = "48";
                boleto.nuSequenciaContrato = "1";
                boleto.idProduto = "09";

                // Condição para o Procon
                if (doc.Id_tributo == 170 || doc.Id_tributo == 171)
                {
                    boleto.nuCPFCNPJ = "017259363";  
                    boleto.filialCPFCNPJ = "0001";
                    boleto.ctrlCPFCNPJ = "49";
                    boleto.nuNegociacao = Singleton<ViRegistroBradescoBLL>.Instance.RetornaNuContrato(doc.Id_tributo);
                }
                else if (doc.Id_tributo == 89 || doc.Id_tributo == 247)//visa
                {
                    boleto.nuCPFCNPJ = "007821223"; 
                    boleto.filialCPFCNPJ = "0001";
                    boleto.ctrlCPFCNPJ = "69";
                    boleto.nuNegociacao = Singleton<ViRegistroBradescoBLL>.Instance.RetornaNuContrato(doc.Id_tributo);
                }
                else
                {
                    boleto.nuCPFCNPJ = "083108357"; 
                    boleto.filialCPFCNPJ = "0001";
                    boleto.ctrlCPFCNPJ = "15";
                    boleto.nuNegociacao = "121100000000005400";
                }

                boleto.cdBanco = "237";
                boleto.eNuSequenciaContrato = "123";


                if (doc.Reenvio == "S")
                {
                    boleto.tpRegistro = "031";
                }
                else
                {
                    boleto.tpRegistro = "001";
                }


                boleto.cdProduto = "1".PadLeft(8, '0');
                boleto.tpVencimento = "0";
                boleto.cdEspecieTitulo = "99";

                boleto.nuCliente = "5400".PadLeft(10, ' ').Substring(0, 10);

                boleto.nuTitulo = VerificaNumeroBoleto(doc.Numero_controle, doc.Numero_documento_boleto);

                boleto.dtEmissaoTitulo = doc.Data_emissao.ToString().PadLeft(10, ' ').Substring(0, 10).Substring(0, 10);
                boleto.dtVencimentoTitulo = doc.Data_vencimento.ToString().PadLeft(10, ' ').Substring(0, 10);
                boleto.tpVencimento = "0";

                boleto.vlNominalTitulo = doc.Valor_titulo_reais.ToString().PadLeft(17, '0').Substring(0, 17);

                boleto.tpProtestoAutomaticoNegativacao = "0";
                boleto.prazoProtestoAutomaticoNegativacao = "0";
                boleto.controleParticipante = "".PadLeft(25, ' ').Substring(0, 25);
                boleto.cdPagamentoParcial = "N";
                boleto.qtdePagamentoParcial = "0".PadLeft(3, '0').Substring(0, 3);
                boleto.percentualJuros = "".PadLeft(8, '0').Substring(0, 8);
                boleto.vlJuros = "0".PadLeft(17, '0').Substring(0, 17);
                boleto.qtdeDiasJuros = "0".PadLeft(2, '0').Substring(0, 2);
                boleto.percentualMulta = "0".PadLeft(8, '0').Substring(0, 8);
                boleto.vlMulta = "0".PadLeft(17, '0').Substring(0, 17);
                boleto.qtdeDiasMulta = "0".PadLeft(3, '0').Substring(0, 3);
                boleto.percentualDesconto1 = "0".PadLeft(8, '0').Substring(0, 8);
                boleto.vlDesconto1 = "0".PadLeft(17, '0').Substring(0, 17);
                boleto.dataLimiteDesconto1 = " ".PadLeft(10, ' ').Substring(0, 10);
                boleto.percentualDesconto2 = "0".PadLeft(8, '0').Substring(0, 8);
                boleto.vlDesconto2 = "0".PadLeft(17, '0').Substring(0, 17);
                boleto.dataLimiteDesconto2 = " ".PadLeft(10, ' ').Substring(0, 10);
                boleto.percentualDesconto3 = "0".PadLeft(8, '0').Substring(0, 8);
                boleto.vlDesconto3 = "0".PadLeft(17, '0').Substring(0, 17);
                boleto.dataLimiteDesconto3 = " ".PadLeft(10, ' ').Substring(0, 10);
                boleto.prazoBonificacao = "1";
                boleto.percentualBonificacao = "0".PadLeft(8, '0').Substring(0, 8);
                boleto.vlBonificacao = "0".PadLeft(17, '0').Substring(0, 17);
                boleto.dtLimiteBonificacao = "".PadLeft(10, ' ').Substring(0, 10);
                boleto.vlAbatimento = "0".PadLeft(17, '0').Substring(0, 17);
                boleto.vlIOF = "0".PadLeft(17, '0').Substring(0, 17);
                boleto.nomePagador = dados.Nome.PadLeft(70, ' ').Substring(0, 70);

                if (dados.Logradouro == null || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.logradouroPagador = "Av. Castelo Branco".PadLeft(40, ' ').Substring(0, 40);
                }
                else
                {
                    boleto.logradouroPagador = dados.Logradouro.PadLeft(40, ' ').Substring(0, 40);
                }

                if (dados.Num_logradouro == null || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.nuLogradouroPagador = "02".PadLeft(10, ' ').Substring(0, 10);
                }
                else
                {
                    boleto.nuLogradouroPagador = dados.Num_logradouro.PadLeft(10, ' ').Substring(0, 10);
                }

                if (dados.Complemento_log == null)
                    dados.Complemento_log = " ";

                if (dados.Complemento_log == null)
                    dados.Complemento_log = "";

                if (dados.Complemento_log == null)
                {
                    boleto.complementoLogradouroPagador = "".PadLeft(15, ' ').Substring(0, 15);
                }
                else
                {
                    boleto.complementoLogradouroPagador = dados.Complemento_log.PadLeft(15, ' ').Substring(0, 15);
                }

                if (dados.Cep == null || dados.Cep.Trim() == "" || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.cepPagador = "89010";
                    boleto.complementoCepPagador = "904";
                }
                else
                {
                    boleto.cepPagador = dados.Cep.PadLeft(5, '0').Substring(0, 5);
                    boleto.complementoCepPagador = dados.Cep.PadLeft(3, '0').Substring(5, 3);
                }

                if (dados.Bairro == null)
                    dados.Bairro = "";

                boleto.bairroPagador = dados.Bairro.PadLeft(40, ' ').Substring(0, 40);

                if (dados.Municipio == null || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.municipioPagador = "Blumenau".PadLeft(30, ' ').Substring(0, 30);
                }
                else
                {
                    boleto.municipioPagador = dados.Municipio.PadLeft(30, ' ').Substring(0, 30);
                }

                if (dados.Sigla == null || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.ufPagador = "SC";
                }
                else
                {
                    boleto.ufPagador = dados.Sigla.PadLeft(2, ' ').Substring(0, 2);
                }

                if (dados.Cpf_cnpj.Length == 14)
                {
                    boleto.nuCpfcnpjPagador = dados.Cpf_cnpj.PadLeft(14, ' ');
                    boleto.cdIndCpfcnpjPagador = "2";
                }

                else
                {
                    boleto.nuCpfcnpjPagador = dados.Cpf_cnpj.PadLeft(14, '0');
                    boleto.cdIndCpfcnpjPagador = "1";
                }

                boleto.endEletronicoPagador = "".PadLeft(70, ' ').Substring(0, 70);

                boleto.nomeSacadorAvalista = dados.Nome.PadLeft(40, ' ').Substring(0, 40);

                if (dados.Logradouro == null || dados.Logradouro.Trim() == "" || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.logradouroSacadorAvalista = "PRACA VICTOR KONDER".PadLeft(40, ' ').Substring(0, 40);
                }
                else
                {
                    boleto.logradouroSacadorAvalista = dados.Logradouro.PadLeft(40, ' ').Substring(0, 40);
                }

                if (dados.Num_logradouro == null || dados.Num_logradouro.Trim() == "" || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.nuLogradouroSacadorAvalista = "2".PadLeft(10, ' ').Substring(0, 10);
                }
                else
                {
                    boleto.nuLogradouroSacadorAvalista = dados.Num_logradouro.PadLeft(10, ' ').Substring(0, 10);
                }


                if (dados.Complemento_log == null || dados.Complemento_log.Trim() == "" || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.complementoLogradouroSacadorvalista = "PRACA VICTOR KONDER".PadLeft(15, ' ').Substring(0, 15);
                }
                else
                {
                    boleto.complementoLogradouroSacadorvalista = dados.Complemento_log.PadLeft(15, ' ').Substring(0, 15);
                }


                if (dados.Cep == null || dados.Cep.Trim() == "" || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.cepSacadorAvalista = "89010";
                    boleto.complementoCepSacadorAvalista = "904";
                }
                else
                {
                    boleto.cepSacadorAvalista = dados.Cep.PadLeft(5, '0').Substring(0, 5);
                    boleto.complementoCepSacadorAvalista = dados.Cep.PadLeft(3, '0').Substring(5, 3);
                }

                if (dados.Bairro == null || dados.Bairro.Trim() == "" || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.bairroSacadorAvalista = "CENTRO".PadLeft(40, ' ').Substring(0, 40);
                }
                else
                {
                    boleto.bairroSacadorAvalista = dados.Bairro.PadLeft(40, ' ').Substring(0, 40);
                }

                if (dados.Municipio == null || dados.Municipio.Trim() == "" || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.municipioSacadorAvalista = "BLUMENAU".PadLeft(40, ' ').Substring(0, 40);
                }
                else
                {
                    boleto.municipioSacadorAvalista = dados.Municipio.PadLeft(40, ' ').Substring(0, 40);
                }

                if (dados.Sigla == null || dados.Sigla.Trim() == "" || (dados.Tipo_endereco == 1 && dados.Logradouro.ToUpper().Contains("INOMINADA")))
                {
                    boleto.ufSacadorAvalista = "SC".PadLeft(2, ' ').Substring(0, 2);
                }
                else
                {
                    boleto.ufSacadorAvalista = dados.Sigla.PadLeft(2, ' ').Substring(0, 2);
                }

                if (dados.Cpf_cnpj.Length == 14)
                {
                    boleto.nuCpfcnpjSacadorAvalista = dados.Cpf_cnpj.PadLeft(14, '0').Substring(0, 14);
                    boleto.cdIndCpfcnpjSacadorAvalista = "2";
                }

                else
                {
                    boleto.nuCpfcnpjSacadorAvalista = dados.Cpf_cnpj.PadLeft(14, '0');
                    boleto.cdIndCpfcnpjSacadorAvalista = "1";
                }

                boleto.endEletronicoSacadorAvalista = "".PadLeft(70, ' ').Substring(0, 70);

                EnviaBoleto(boleto, doc.Id_pessoa, boleto.nuTitulo, doc.Data_emissao, doc.Valor_titulo_reais, doc.Data_vencimento, doc.Id_doc_origem);
                AtualizaDocParaEnviado(doc.Id);
            }
        }

        private void AtualizaDocParaEnviado(int idDoc)
        {

            using (var session = ConnectionFactory.Instance().Session.OpenSession())
            {
                ITransaction transa = session.BeginTransaction();

                doc_remessaCDL doc = session.Get<doc_remessaCDL>(idDoc);
                doc.Enviado = "S";

                try
                {
                    session.SaveOrUpdate(doc);
                    transa.Commit();
                }
                catch (Exception e)
                {
                    transa.Rollback();
                }
            }
        }

        private void EnviaBoleto(BradescoBoleto pBoleto, int pIdPessoa, string pNumeroControle, DateTime pDataEmissao, double pValor,
            DateTime pDataVencimento, int pIdDocOrigem)
        {

            if (File.Exists(Singleton<Bradesco_param_servicoBLL>.Instance.GetCaminhoCertificado()))
            {

                string caminho = Singleton<Bradesco_param_servicoBLL>.Instance.GetCaminhoCertificado();

                X509Certificate2 cert = new X509Certificate2(caminho, "certblu@2017.site");

                //string url = "https://cobranca.bradesconetempresa.b.br/ibpjregistrotitulows/registrotitulohomologacao";
                string url = "https://cobranca.bradesconetempresa.b.br/ibpjregistrotitulows/registrotitulo";

                var json = JsonConvert.SerializeObject(pBoleto);

                var fileContent = new System.Text.UTF8Encoding().GetBytes(json);

                ContentInfo content = new ContentInfo(fileContent);
                SignedCms signedCms = new SignedCms(content, false);
                CmsSigner signer = new CmsSigner(SubjectIdentifierType.IssuerAndSerialNumber, cert);
                signedCms.ComputeSignature(signer);

                byte[] signEnv = signedCms.Encode();
                var string64 = Convert.ToBase64String(signEnv);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Timeout = 1000 * 60;
                request.Credentials = CredentialCache.DefaultNetworkCredentials;

                request.Method = "POST";

                request.ContentType = "text/xml";

                var bytes = Encoding.UTF8.GetBytes(string64);
                request.ContentLength = bytes.Length;
                using (var stream = request.GetRequestStream())
                {
                    // Write pkcs#7 into the stream
                    stream.Write(bytes, 0, bytes.Length);
                }

                try
                {
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                    string result = "";

                    using (Stream strm = response.GetResponseStream())
                    {
                        result = new StreamReader(strm).ReadToEnd();

                        int codErro = GetCodigoRetorno(result);

                        GravaLog(codErro, "", pIdPessoa, pNumeroControle, pDataEmissao, pValor,
                                              pDataVencimento, pIdDocOrigem);
                    }

                }
                catch (WebException ex)
                {
                    using (WebResponse response = ex.Response)
                    {
                        var httpResponse = (HttpWebResponse)response;

                        using (Stream stream = response.GetResponseStream())
                        {
                            StreamReader sr = new StreamReader(stream);
                            string result = sr.ReadToEnd();
                        }
                    }
                }
            }
        }

        private string RetornaJsonFromXml(string xml)
        {
            int posicaoInical = xml.IndexOf('{');
            int posicalFinal = xml.IndexOf("</return>");
            int diferenca = posicalFinal - posicaoInical;

            string json = xml.Substring(posicaoInical, diferenca);

            return json;
        }

        private int GetCodigoRetorno(string pMensagem)
        {
            var json = RetornoRegistroBradesco.FromJson(RetornaJsonFromXml(pMensagem));
            return Convert.ToInt32(json.CdErro);
        }

        private void GravaLogTempo()
        {
            using (var session = ConnectionFactory.Instance().Session.OpenSession())
            {
                ITransaction transa = session.BeginTransaction();

                try
                {
                    LogTempoBradescoCDL logT = new LogTempoBradescoCDL();

                    logT.Data = DateTime.Now;

                    session.SaveOrUpdate(logT);

                    transa.Commit();
                }
                catch (Exception ex)
                {
                    transa.Rollback();
                    throw ex;
                }
            }
        }

        private void GravaLog(int pCodErro, string pRetornoErro, int pIdPessoa, string pNumeroControle, DateTime pDataEmissao, double pValor,
            DateTime pDataVencimento, int pIdDocOrigem)
        {
            using (var session = ConnectionFactory.Instance().Session.OpenSession())
            {
                ITransaction transa = session.BeginTransaction();

                try
                {
                    logRegistroRemessaCDL log = new logRegistroRemessaCDL();

                    log.Codigo_erro = pCodErro;
                    log.Retorno_erro = pRetornoErro;
                    log.Id_pessoa = pIdPessoa;
                    log.Numero_controle = pNumeroControle;
                    log.Data_emissao = pDataEmissao;
                    log.Valor = pValor;
                    log.Data_vecimento = pDataVencimento;
                    log.Fonte = 2; // 1 = via siatu / 2 = via web
                    log.Id_doc_origem = pIdDocOrigem;
                    log.Data_envio = DateTime.Now;

                    session.SaveOrUpdate(log);

                    transa.Commit();
                }
                catch (Exception ex)
                {
                    transa.Rollback();
                    throw ex;
                }
            }
        }
    }
}