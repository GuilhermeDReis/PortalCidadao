using System;
using System.Web;
using System.ComponentModel;

namespace FEESC.Classes.Siatu
{
    public class InativaProcessoFaema: IInativarProcesso
    {
        public string InativarProcessos()
        {
            return "Agora inativei um processo procon";
        }

        public string InativaProcessosFaema()
        {
            throw new System.NotImplementedException();
        }

        string IInativarProcesso.InativarProcessos()
        {
            throw new NotImplementedException();
        }

        public string InativaProcessosProcon()
        {
            throw new NotImplementedException();
        }
    }
}
