using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Siatu
{
    public class AssinaturaDigitalCDL : FEESC.Framework.CDL.GenericCDL
    {
        public string AssinaturaDigital { get; set; }

        public int IdUsuarioRequerente { get; set; }

        public DateTime DataEmissao { get; set; }

        public string Observacao { get; set; }
    }
}
