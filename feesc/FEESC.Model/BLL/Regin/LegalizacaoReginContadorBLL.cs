
using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using NHibernate;
using System.Collections.Generic;
namespace FEESC.Model.CDL.Regin
{
    public class LegalizacaoReginContadorBLL : GenericBLL<LegalizacaoReginContadorCDL>
    {
        public LegalizacaoReginContadorCDL RetornarPorConsultadeViabilidade(string numeroConsulta)
        {
            //Alteração feita pelo motivo de estar duplicando registro no banco, alterado para pegar o primeiro de uma lista.
            var SQLquery = string.Format(@" SELECT c.*
                                      FROM legalizacao_regin_contador c
                                     inner join legalizacao_regin l
                                        on l.id = c.id_legalizacao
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
                  .AddEntity(typeof(LegalizacaoReginContadorCDL));

            IList<LegalizacaoReginContadorCDL> lista = query.List<LegalizacaoReginContadorCDL>();
            if (lista.Count > 0)
                return lista[0];
            else
                return null;
        }

        public LegalizacaoReginContadorCDL RetornarPorIdLegalizacao(int idLegalizacao)
        {
            //Alteração feita pelo motivo de estar duplicando registro no banco, alterado para pegar o primeiro de uma lista.
            var sql = string.Format(@" SELECT c.*
                                      FROM legalizacao_regin_contador c
                                     inner join legalizacao_regin l
                                        on l.id = c.id_legalizacao
                                     where l.id = '{0}'", idLegalizacao);

            IQuery query = ConnectionFactory.Instance().
             Session.
             GetCurrentSession().
             CreateSQLQuery(sql)
                 .AddEntity(typeof(LegalizacaoReginContadorCDL));

            IList<LegalizacaoReginContadorCDL> lista = query.List<LegalizacaoReginContadorCDL>();
            if (lista.Count > 0)
                return lista[0];
            else
                return null;
        }
    }
}