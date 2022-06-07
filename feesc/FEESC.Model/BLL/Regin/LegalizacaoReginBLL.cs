using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using NHibernate;
using System.Collections.Generic;

namespace FEESC.Model.CDL.Regin
{
    public class LegalizacaoReginBLL : GenericBLL<LegalizacaoReginCDL>
    {
        public LegalizacaoReginCDL RetornarPorConsultadeViabilidade(string numeroConsulta)
        {
            //Alteração feita pelo motivo de estar duplicando registro no banco, alterado para pegar o primeiro de uma lista.

            var SQLquery = string.Format(@"SELECT l.*
                                      FROM legalizacao_regin l
                                     INNER JOIN protocolo_regin p
                                        on p.numero = l.numero_protocolo_viabilidade
                                     INNER JOIN pedido_viabilidade_regin r
                                        on r.id_protocolo_regin = p.id
                                     INNER JOIN ca_consulta consulta
                                        on consulta.id = r.id_consulta
                                     where consulta.numero_consulta = '{0}'", numeroConsulta);
            
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(LegalizacaoReginCDL));

            IList<LegalizacaoReginCDL> lista = query.List<LegalizacaoReginCDL>();
            if (lista.Count > 0)
                return lista[0];
            else
                return null;
        }

        public LegalizacaoReginCDL RetornarPorNumeroProtocolo(string numeroProtocolo)
        {
            //Alteração feita pelo motivo de estar duplicando registro no banco, alterado para pegar o primeiro de uma lista.
            var SQLquery = string.Format(@"SELECT l.*
                                      FROM legalizacao_regin l
                                     INNER JOIN protocolo_regin p
                                         on p.id = l.id_protocolo_regin
                                     where p.funcao = 3 
                                     and p.numero = '{0}'", numeroProtocolo);

            IQuery query = ConnectionFactory.Instance().
               Session.
               GetCurrentSession().
               CreateSQLQuery(SQLquery)
                   .AddEntity(typeof(LegalizacaoReginCDL));

            IList<LegalizacaoReginCDL> lista = query.List<LegalizacaoReginCDL>();
            if (lista.Count > 0)
                return lista[0];
            else
                return null;
        }
              
    }
}