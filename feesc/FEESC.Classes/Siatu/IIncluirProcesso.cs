using System;
using System.Web;
using System.ComponentModel;
using NHibernate;

namespace FEESC.Classes.Siatu
{
    public interface IIncluirProcesso
    {
        string IncluirProcessos();

        bool IncluirProcessos(string tipo, int grupo,
           int assunto,
           int inscricao,
           string observacao,
           string sintese,
           string dpto_origem,
           string dpto_destino,
           bool anonimo,
           int prazo,
           ITransaction transac,
           out string pError);
    }
}
