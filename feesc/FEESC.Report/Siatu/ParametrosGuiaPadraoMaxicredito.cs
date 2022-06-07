using FEESC.Model.CDL.Iss;
using FEESC.Model.CDL.Siatu;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Report.Siatu
{
    /// <summary>
    /// Classe de parametros para SiatuDocumentos. Preenchimento obrigatorio: docArrecadação. Sempre preencher com o maximo de informações possiveis.
    /// </summary>
    public class ParametrosGuiaPadraoMaxicredito
    {
        //Outros objetos dentro do docArrecadacao são perdidos na serialização json, por isso passa-se repetidos
        public int IdTributo { get; set; }
        public int IdPessoa { get; set; }
        /// <summary>
        /// IPTU sempre preencher IdImovel.
        /// </summary>
        public int IdImovel { get; set; }
        public string CpfCnpj { get; set; }
        /// <summary>
        /// Obrigatorio com excessao de ISS
        /// </summary>
        public DocArrecadacaoCDL DocArrecadacao { get; set; }
        public List<ParcelaParametroMaxicredito> Parcelas { get; set; }
        public double CustasCartorio { get; set; }
        public double Honorarios { get; set; }
        public string Observacoes { get; set; }
        /// <summary>
        /// Emissão de procon grava docArrecadacao com valores em Ufir, parametro para converver na montagem do layout
        /// </summary>
        public bool ValorEstaEmUfir { get; set; }
        /// <summary>
        /// Obrigatorio apenas quando emissao de iss pelo portal. 
        /// </summary>
        public DocDfmsCDL DocDfms { get; set; }
        public string ListaIdsDocArrecadacao { get; set; }

    }

    //Informações genericas de parcelas para emissão de guias de recolhimento
    public class ParcelaParametroMaxicredito
    {
        public string NumeroParcela { get; set; }
        public DateTime Vencimento { get; set; }
        public double PrincipalAtualizado { get; set; }
        public double Juros { get; set; }
        public double Multa { get; set; }
        public double SubTotal { get; set; }
        public double Desconto { get; set; }
        public double Total { get; set; }
    }
}
