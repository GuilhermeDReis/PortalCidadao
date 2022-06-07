using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Iss
{
    public class DocDfmsCDL : FEESC.Framework.CDL.GenericCDL
    {
        public int IdPessoa { get; set; }
        public DateTime DataEmissao { get; set; }
        public string AnoReferencia { get; set; }
        public string MesReferencia { get; set; }
        public int? IdUsuario { get; set; }
        public DateTime DataVencimento { get; set; }
        public double ValorDocumento { get; set; }
        public double ValorPago { get; set; }
        public DateTime DataPagamento { get; set; }
        public int NumDocumento { get; set; }
        public string CodigoDeBarras { get; set; }
        //Criar enum
        public char TipoBoleto { get; set; }
        public string LinhaDigitavel { get; set; }
        public char Status { get; set; }
        public DateTime DataDescarte { get; set; }
        public string UsuarioDescarte { get; set; }
        public string DescricaoDescarte { get; set; }
        public DateTime TimeStamp { get; set; }
        public string Chave { get; set; }
        public int? IdLancamento { get; set; }

    }
}
