using System;
using System.Web;
using System.ComponentModel;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using NHibernate;

namespace FEESC.Classes.Siatu
{
    public class IncluiProcessoProcon : IIncluirProcesso
    {
        public string IncluirProcessos()
        {
            return "Inclui um processo PROCON";
        }

        public bool IncluirProcessos(string tipo,
            int grupo,
            int assunto,
            int inscricao,
            string observacao,
            string sintese,
            string dpto_origem,
            string dpto_destino,
            bool anonimo,
            int prazo,
            ITransaction transac,
            out string pError)
        {
            try
            {
                Singleton<ProcessoBLL>.Instance.CriaProcessoERPComTransacao(tipo, grupo, assunto, inscricao, observacao, sintese, dpto_origem, dpto_destino, anonimo, prazo, transac);
                pError = string.Empty;
                return true;
            }
            catch (Exception e)
            {
                pError = e.Message;
                return false;
            }
        }
        

        public bool IncluirProcesso(int grupo, int assunto, int inscricao, string observacao, string sintese, string dpto_origem, string dpto_destino, bool anonimo, int prazo, ITransaction transac, out string pError)
        {
            throw new NotImplementedException();
        }
    }
}
