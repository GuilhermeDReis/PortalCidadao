using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Classes.Siatu
{
    public class GeralLancamemtoProcon: IGeraLancamento
    {       

        string IGeraLancamento.GeraLancamento()
        {
            return "Gerei um Lancamento PROCON";
            
        }
    }
}
