using FEESC.Classes.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Classes.Siatu
{
    public class GeraMultaProcon: IGeraMulta
    {      
        string IGeraMulta.GeraMulta()
        {
            return "gerei uma multa procon";
        }
    }
}
