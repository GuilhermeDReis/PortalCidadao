using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Siatu
{
    public class ParametroRenovarBLL : GenericBLL<ParametroRenovarCDL>
    {
        /// <summary>
        /// Retorna os parametros renovar para o exercicio, parametros para pagamento a vista. Porcentagem dos valores, datas, etc.
        /// </summary>
        /// <param name="exercicio"></param>
        /// <returns></returns>
        public ParametroRenovarCDL RetornaParametroAVistaExecicio(int exercicio)
        {
            string sql = "select * from siatublu.PARAMETRO_RENOVAR r where r.exercicio = " + exercicio + " and r.tipo = 'A'";
            return ExecutaSqlQuery(sql).FirstOrDefault();
        }

        /// <summary>
        /// Retorna os parametros renovar para o exercicio, parametros para pagamento parcelado. Porcentagem dos valores, datas, etc.
        /// </summary>
        /// <param name="exercicio"></param>
        /// <returns></returns>
        public ParametroRenovarCDL RetornaParametroParceladoExecicio(int exercicio)
        {
            string sql = "select * from siatublu.PARAMETRO_RENOVAR r where r.exercicio = " + exercicio + " and r.tipo = 'P'";
            return ExecutaSqlQuery(sql).FirstOrDefault();
        }

        public DateTime RetornaUltimoDiaUtilVencimentoRenovar(int exercicio)
        {
            string sql = "select dia.ultimo_dia_util from siatublu.DIA_BANCARIO dia where dia.exercicio = " + exercicio;
            var lista = ExecutaSqlQueryAsHashtable(sql);
            if (lista.Count > 0)
                return Convert.ToDateTime(lista.First()["ULTIMO_DIA_UTIL"].ToString());
            else
                throw new Exception("Não foi configurado ultimo dia util do renovar.siatublu.DIA_BANCARIO ");
        }
    }
}
