using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Classes.Siatu
{
    public class ConsultaMultaProcon: IConsultaMulta
    {
        string IConsultaMulta.ConsultaMulta()
        {
            return "Consultei uma multa procon";
        }
    }
}
