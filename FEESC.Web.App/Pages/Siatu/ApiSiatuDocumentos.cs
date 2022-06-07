using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Siatu;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

namespace FEESC.Web.App.Pages.Siatu
{
    public class ApiSiatuDocumentos
    {
        private string linkRequest
        {
            get
            {
                if (System.Configuration.ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString.Contains("ORABLU"))
                {
                    return System.Configuration.ConfigurationManager.ConnectionStrings["SiatuDocumentosOrablu"].ConnectionString;
                }
                else if (System.Configuration.ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString.Contains("ORAQA"))
                {
                    return System.Configuration.ConfigurationManager.ConnectionStrings["SiatuDocumentosOraqa"].ConnectionString;
                }
                else
                    return System.Configuration.ConfigurationManager.ConnectionStrings["SiatuDocumentosOradev"].ConnectionString;
                    
                    //return "http://apliweb:8090/wssiatudocumentoshomologacao/api/";
                //Link local
                //return "http://localhost:62623/api/BoletoMaxicred";
            }
        }

        private static ApiSiatuDocumentos _instance { get; set; }

        public static ApiSiatuDocumentos Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new ApiSiatuDocumentos();
                return _instance;
            }
        }

        public enum EnumMetodosApiSiatuDocumentos
        {
            /// <summary>
            /// Irá gerar uma guia de recolhimento padrão. Lista de parcelas é obrigatorio.
            /// </summary>
            GerarGuiaPadrao,
            /// <summary>
            /// Irá gerar uma imagem do boleo. DocArrecadacao obrigatorio.
            /// </summary>
            RetornaImagemBoleto,
            /// <summary>
            /// Irá gerar um PDF do boleto. DocArrecadacao obrigatorio.
            /// </summary>
            RetornaPdfBoleto,
            /// <summary>
            /// Apenas para ISS Online Portal. Retorna relatorio com as informações dos pretadores quando imposto retenção.
            /// Lista de parcelas obrigatorio sendo o numeroParcela como CNPJ do prestador.
            /// </summary>
            RetornaInformacoesPrestadoresIss,
            /// <summary>
            /// Relatorio 2° via carne iptu. Antigo carneweb.d
            /// </summary>
            RetornaCarneIPTU,
            /// <summary>
            /// Relatorio IssTll (ALVARA) pessoa fisica
            /// </summary>
            RetornaIssTlf,
            /// <summary>
            /// Retorna relatorio de comproção de incrição e siatuação cadastral, CMC ou CNPJ obrigatorio
            /// </summary>
            RetornaComprovanteInscricaoSituacao,
            /// <summary>
            /// Retorna uma guia padrão mas com varios boletos juntos. Usar o parametro ListaIdsDocArrecadacao
            /// </summary>
            GerarGuiaPadraoVariosBoletos,
            /// <summary>
            /// PDF com varias guias de recolhimento. Usado no renovar 2021
            /// </summary>
            GerarGuiasRecolhimento
        }

        /// <summary>
        /// Metodo responsavel por fazer a comunicação com a API para gerar o relatorio
        /// </summary>
        /// <param name="parametros">Classe de parametros para converter em json</param>
        /// <param name="nomeMetodo">Lista contento o nome do metodo para gerar o relatorio. Usar os metodos do EnumMetodosApiSiatuDocumentos</param>
        /// <returns>Retorna vetor de byte do relatorio</returns>
        public byte[] RetornaRelatorio(ParametrosGuiaPadraoMaxicredito parametros, EnumMetodosApiSiatuDocumentos nomeMetodo)
        {
            JsonSerializerSettings config = new JsonSerializerSettings()
            {
                NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore,
                ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore,
            };
            string json = JsonConvert.SerializeObject(parametros, Formatting.None, config);
            byte[] byteJson = System.Text.Encoding.UTF8.GetBytes(json);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(linkRequest + "BoletoMaxicred/" + Enum.GetName(typeof(EnumMetodosApiSiatuDocumentos), nomeMetodo));
            request.Timeout = 240000;
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = byteJson.Length;

            Stream dataStream = request.GetRequestStream();
            dataStream.Write(byteJson, 0, byteJson.Length);
            dataStream.Flush();
            dataStream.Close();
            byte[] bytes;

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            using (Stream stream = response.GetResponseStream())
            {
                byte[] byteArray = new byte[70 * 1024];
                using (MemoryStream mStream = new MemoryStream())
                {
                    int bit;
                    while ((bit = stream.Read(byteArray, 0, byteArray.Length)) > 0)
                    {
                        mStream.Write(byteArray, 0, bit);
                    }
                    bytes = mStream.ToArray();

                }

            }

            string base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
            base64Decoded = base64Decoded.Replace("\"", "");
            return Convert.FromBase64String(base64Decoded);
        }

        /// <summary>
        /// Metodo responsavel por fazer a comunicação com a API para gerar varios relatorios
        /// </summary>
        /// <param name="parametros">Classe de parametros para converter em json</param>
        /// <param name="nomeMetodo">Lista contento o nome do metodo para gerar o relatorio. Usar os metodos do EnumMetodosApiSiatuDocumentos</param>
        /// <returns>Retorna vetor de byte do relatorio</returns>
        public byte[] RetornaRelatorios(List<ParametrosGuiaPadraoMaxicredito> parametros, EnumMetodosApiSiatuDocumentos nomeMetodo)
        {
            JsonSerializerSettings config = new JsonSerializerSettings()
            {
                NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore,
                ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore,
            };
            string json = JsonConvert.SerializeObject(parametros, Formatting.None, config);
            byte[] byteJson = System.Text.Encoding.UTF8.GetBytes(json);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(linkRequest + "BoletoMaxicred/" + Enum.GetName(typeof(EnumMetodosApiSiatuDocumentos), nomeMetodo));
            request.Timeout = 240000;
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = byteJson.Length;

            Stream dataStream = request.GetRequestStream();
            dataStream.Write(byteJson, 0, byteJson.Length);
            dataStream.Flush();
            dataStream.Close();
            byte[] bytes;

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            using (Stream stream = response.GetResponseStream())
            {
                byte[] byteArray = new byte[70 * 1024];
                using (MemoryStream mStream = new MemoryStream())
                {
                    int bit;
                    while ((bit = stream.Read(byteArray, 0, byteArray.Length)) > 0)
                    {
                        mStream.Write(byteArray, 0, bit);
                    }
                    bytes = mStream.ToArray();

                }

            }

            string base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
            base64Decoded = base64Decoded.Replace("\"", "");
            return Convert.FromBase64String(base64Decoded);
        }

        public enum EnumRelatoriosApiSiatuDocumentos
        {
            /// <summary>
            /// Retorna declaração de quitação do itbi = parametros: idItbi
            /// </summary>
            DeclaracaoQuitacaoGuia
        }
        /// <summary>
        /// Metodo que irá retornar relatorios do controller RelatoriosController
        /// </summary>
        /// <param name="parametrosUrl">string contendo parametros get para o realtorio ex: idItbi=1</param>
        /// <returns></returns>
        public byte[] RetornaRelatorio(EnumRelatoriosApiSiatuDocumentos nomeMetodo, string parametrosUrl)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(linkRequest + "Relatorios/" + Enum.GetName(typeof(EnumRelatoriosApiSiatuDocumentos), nomeMetodo) + "?" + parametrosUrl);
            request.Timeout = 240000;
            request.Method = "GET";

            byte[] bytes;

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            using (Stream stream = response.GetResponseStream())
            {
                byte[] byteArray = new byte[70 * 1024];
                using (MemoryStream mStream = new MemoryStream())
                {
                    int bit;
                    while ((bit = stream.Read(byteArray, 0, byteArray.Length)) > 0)
                    {
                        mStream.Write(byteArray, 0, bit);
                    }
                    bytes = mStream.ToArray();

                }

            }

            string base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
            base64Decoded = base64Decoded.Replace("\"", "");
            return Convert.FromBase64String(base64Decoded);
        }
    }

}