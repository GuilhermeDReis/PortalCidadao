using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Classes.Siatu
{
    public class ConsultaLancamentoProcon : IConsultaLancamento
    {      
        string IConsultaLancamento.ConsultarLancamento()
        {
            return "Consultei um lancamento PROCON";
        }
    }
}
