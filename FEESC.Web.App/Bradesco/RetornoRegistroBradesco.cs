using System;
using System.Collections.Generic;
using System.Net;

using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace FEESC.Web.App.Bradesco
{
    public partial class RetornoRegistroBradesco
    {
        [JsonProperty("cdErro")]
        public string CdErro { get; set; }

        [JsonProperty("msgErro")]
        public string MsgErro { get; set; }

        [JsonProperty("idProduto")]
        public string IdProduto { get; set; }

        [JsonProperty("negociacao")]
        public string Negociacao { get; set; }

        [JsonProperty("clubBanco")]
        public string ClubBanco { get; set; }

        [JsonProperty("tpContrato")]
        public string TpContrato { get; set; }

        [JsonProperty("nuSequenciaContrato")]
        public string NuSequenciaContrato { get; set; }

        [JsonProperty("cdProduto")]
        public string CdProduto { get; set; }

        [JsonProperty("nuTituloGerado")]
        public string NuTituloGerado { get; set; }

        [JsonProperty("agenciaCreditoBeneficiario")]
        public string AgenciaCreditoBeneficiario { get; set; }

        [JsonProperty("contaCreditoBeneficiario")]
        public string ContaCreditoBeneficiario { get; set; }

        [JsonProperty("digCreditoBeneficiario")]
        public string DigCreditoBeneficiario { get; set; }

        [JsonProperty("cdCipTitulo")]
        public string CdCipTitulo { get; set; }

        [JsonProperty("statusTitulo")]
        public string StatusTitulo { get; set; }

        [JsonProperty("descStatusTitulo")]
        public string DescStatusTitulo { get; set; }

        [JsonProperty("nomeBeneficiario")]
        public string NomeBeneficiario { get; set; }

        [JsonProperty("logradouroBeneficiario")]
        public string LogradouroBeneficiario { get; set; }

        [JsonProperty("nuLogradouroBeneficiario")]
        public string NuLogradouroBeneficiario { get; set; }

        [JsonProperty("complementoLogradouroBeneficiario")]
        public string ComplementoLogradouroBeneficiario { get; set; }

        [JsonProperty("bairroBeneficiario")]
        public string BairroBeneficiario { get; set; }

        [JsonProperty("cepBeneficiario")]
        public string CepBeneficiario { get; set; }

        [JsonProperty("cepComplementoBeneficiario")]
        public string CepComplementoBeneficiario { get; set; }

        [JsonProperty("municipioBeneficiario")]
        public string MunicipioBeneficiario { get; set; }

        [JsonProperty("ufBeneficiario")]
        public string UfBeneficiario { get; set; }

        [JsonProperty("razaoContaBeneficiario")]
        public string RazaoContaBeneficiario { get; set; }

        [JsonProperty("nomePagador")]
        public string NomePagador { get; set; }

        [JsonProperty("cpfcnpjPagador")]
        public string CpfcnpjPagador { get; set; }

        [JsonProperty("enderecoPagador")]
        public string EnderecoPagador { get; set; }

        [JsonProperty("bairroPagador")]
        public string BairroPagador { get; set; }

        [JsonProperty("municipioPagador")]
        public string MunicipioPagador { get; set; }

        [JsonProperty("ufPagador")]
        public string UfPagador { get; set; }

        [JsonProperty("cepPagador")]
        public string CepPagador { get; set; }

        [JsonProperty("cepComplementoPagador")]
        public string CepComplementoPagador { get; set; }

        [JsonProperty("endEletronicoPagador")]
        public string EndEletronicoPagador { get; set; }

        [JsonProperty("nomeSacadorAvalista")]
        public string NomeSacadorAvalista { get; set; }

        [JsonProperty("cpfcnpjSacadorAvalista")]
        public string CpfcnpjSacadorAvalista { get; set; }

        [JsonProperty("enderecoSacadorAvalista")]
        public string EnderecoSacadorAvalista { get; set; }

        [JsonProperty("municipioSacadorAvalista")]
        public string MunicipioSacadorAvalista { get; set; }

        [JsonProperty("ufSacadorAvalista")]
        public string UfSacadorAvalista { get; set; }

        [JsonProperty("cepSacadorAvalista")]
        public string CepSacadorAvalista { get; set; }

        [JsonProperty("cepComplementoSacadorAvalista")]
        public string CepComplementoSacadorAvalista { get; set; }

        [JsonProperty("numeroTitulo")]
        public string NumeroTitulo { get; set; }

        [JsonProperty("dtRegistro")]
        public string DtRegistro { get; set; }

        [JsonProperty("especieDocumentoTitulo")]
        public string EspecieDocumentoTitulo { get; set; }

        [JsonProperty("descEspecie")]
        public string DescEspecie { get; set; }

        [JsonProperty("vlIOF")]
        public string VlIof { get; set; }

        [JsonProperty("dtEmissao")]
        public string DtEmissao { get; set; }

        [JsonProperty("dtVencimento")]
        public string DtVencimento { get; set; }

        [JsonProperty("vlTitulo")]
        public string VlTitulo { get; set; }

        [JsonProperty("vlAbatimento")]
        public string VlAbatimento { get; set; }

        [JsonProperty("dtInstrucaoProtestoNegativacao")]
        public string DtInstrucaoProtestoNegativacao { get; set; }

        [JsonProperty("diasInstrucaoProtestoNegativacao")]
        public string DiasInstrucaoProtestoNegativacao { get; set; }

        [JsonProperty("dtMulta")]
        public string DtMulta { get; set; }

        [JsonProperty("vlMulta")]
        public string VlMulta { get; set; }

        [JsonProperty("qtdeCasasDecimaisMulta")]
        public string QtdeCasasDecimaisMulta { get; set; }

        [JsonProperty("cdValorMulta")]
        public string CdValorMulta { get; set; }

        [JsonProperty("descCdMulta")]
        public string DescCdMulta { get; set; }

        [JsonProperty("dtJuros")]
        public string DtJuros { get; set; }

        [JsonProperty("vlJurosAoDia")]
        public string VlJurosAoDia { get; set; }

        [JsonProperty("dtDesconto1Bonificacao")]
        public string DtDesconto1Bonificacao { get; set; }

        [JsonProperty("vlDesconto1Bonificacao")]
        public string VlDesconto1Bonificacao { get; set; }

        [JsonProperty("qtdeCasasDecimaisDesconto1Bonificacao")]
        public string QtdeCasasDecimaisDesconto1Bonificacao { get; set; }

        [JsonProperty("cdValorDesconto1Bonificacao")]
        public string CdValorDesconto1Bonificacao { get; set; }

        [JsonProperty("descCdDesconto1Bonificacao")]
        public string DescCdDesconto1Bonificacao { get; set; }

        [JsonProperty("dtDesconto2")]
        public string DtDesconto2 { get; set; }

        [JsonProperty("vlDesconto2")]
        public string VlDesconto2 { get; set; }

        [JsonProperty("qtdeCasasDecimaisDesconto2")]
        public string QtdeCasasDecimaisDesconto2 { get; set; }

        [JsonProperty("cdValorDesconto2")]
        public string CdValorDesconto2 { get; set; }

        [JsonProperty("descCdDesconto2")]
        public string DescCdDesconto2 { get; set; }

        [JsonProperty("dtDesconto3")]
        public string DtDesconto3 { get; set; }

        [JsonProperty("vlDesconto3")]
        public string VlDesconto3 { get; set; }

        [JsonProperty("qtdeCasasDecimaisDesconto3")]
        public string QtdeCasasDecimaisDesconto3 { get; set; }

        [JsonProperty("cdValorDesconto3")]
        public string CdValorDesconto3 { get; set; }

        [JsonProperty("descCdDesconto3")]
        public string DescCdDesconto3 { get; set; }

        [JsonProperty("diasDispensaMulta")]
        public string DiasDispensaMulta { get; set; }

        [JsonProperty("diasDispensaJuros")]
        public string DiasDispensaJuros { get; set; }

        [JsonProperty("cdBarras")]
        public string CdBarras { get; set; }

        [JsonProperty("linhaDigitavel")]
        public string LinhaDigitavel { get; set; }

        [JsonProperty("cdAcessorioEscrituralEmpresa")]
        public string CdAcessorioEscrituralEmpresa { get; set; }

        [JsonProperty("tpVencimento")]
        public string TpVencimento { get; set; }

        [JsonProperty("indInstrucaoProtesto")]
        public string IndInstrucaoProtesto { get; set; }

        [JsonProperty("tipoAbatimentoTitulo")]
        public string TipoAbatimentoTitulo { get; set; }

        [JsonProperty("cdValorJuros")]
        public string CdValorJuros { get; set; }

        [JsonProperty("tpDesconto1")]
        public string TpDesconto1 { get; set; }

        [JsonProperty("tpDesconto2")]
        public string TpDesconto2 { get; set; }

        [JsonProperty("tpDesconto3")]
        public string TpDesconto3 { get; set; }

        [JsonProperty("nuControleParticipante")]
        public string NuControleParticipante { get; set; }

        [JsonProperty("diasJuros")]
        public string DiasJuros { get; set; }

        [JsonProperty("cdJuros")]
        public string CdJuros { get; set; }

        [JsonProperty("vlJuros")]
        public string VlJuros { get; set; }

        [JsonProperty("cpfcnpjBeneficiario")]
        public string CpfcnpjBeneficiario { get; set; }

        [JsonProperty("vlTituloEmitidoBoleto")]
        public string VlTituloEmitidoBoleto { get; set; }

        [JsonProperty("dtVencimentoBoleto")]
        public string DtVencimentoBoleto { get; set; }

        [JsonProperty("indTituloPertenceBaseTitulos")]
        public string IndTituloPertenceBaseTitulos { get; set; }

        [JsonProperty("dtLimitePagamentoBoleto")]
        public string DtLimitePagamentoBoleto { get; set; }

        [JsonProperty("cdIdentificacaoTituloDDACIP")]
        public string CdIdentificacaoTituloDdacip { get; set; }

        [JsonProperty("indPagamentoParcial")]
        public string IndPagamentoParcial { get; set; }

        [JsonProperty("qtdePagamentoParciais")]
        public string QtdePagamentoParciais { get; set; }
    }

    public partial class RetornoRegistroBradesco
    {
        public static RetornoRegistroBradesco FromJson(string json)
        {
            return JsonConvert.DeserializeObject<RetornoRegistroBradesco>(json);
        }
    }
}