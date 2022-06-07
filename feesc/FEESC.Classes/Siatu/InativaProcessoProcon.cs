using System;
using System.Web;

using System.ComponentModel;

namespace FEESC.Classes.Siatu
{
    public class InativaProcessoProcon:IInativarProcesso
    {
        public string InativarProcessos()
        {
         return ("Inativei um processo do procon");
        }

        public string InativaProcessosProcon()
        {
            return ("Inativei um processo do procon 1");
        }


        public string InativaProcessosFaema()
        {
            return ("Inativei um processo do faema");
        }
    }
}
