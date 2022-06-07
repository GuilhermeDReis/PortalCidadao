using System;
using System.Web;
using System.ComponentModel;
using NHibernate;

namespace FEESC.Classes.Siatu
{
    public class IncluiProcessoFaema : IIncluirProcesso
    {        

        public void IncluirProcessoFaema()
        {
            throw new System.NotImplementedException();
        }


        public string IncluirProcessos()
        {
            throw new NotImplementedException();
        }

        public bool IncluirProcessos(string tipo, int grupo, int assunto, int inscricao, string observacao, string sintese, string dpto_origem, string dpto_destino, bool anonimo, int prazo, ITransaction transac, out string pError)
        {
            throw new NotImplementedException();
        }
    }
}
