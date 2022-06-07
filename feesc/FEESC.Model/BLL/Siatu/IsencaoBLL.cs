using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework;

namespace FEESC.Model.BLL.Siatu {
    public class IsencaoBLL : GenericBLL<IsencaoCDL> {

        public IList<IsencaoCDL> SelectIsencoes(int IdImovel) {
            String sql = "SELECT * FROM SIATUBLU.ISENCAO WHERE ID_IMOVEL="+ IdImovel.ToString() +
                         " AND ID_ISENCAO_TIPO NOT IN (SELECT ID_ISENCAO_TIPO FROM SIATUBLU.IPTU_PARAM_CALCULO)";
            return CurrentSession.CreateSQLQuery(sql)
                .AddEntity(typeof(IsencaoCDL))
                .List<IsencaoCDL>();
        }

        public IList<IsencaoCDL> SelectIsencoesByIdPessoa(int IdPessoa)
        {
            String sql = "SELECT * FROM SIATUBLU.ISENCAO WHERE ID_PESSOA=" + IdPessoa.ToString() +
                         " AND ID_ISENCAO_TIPO NOT IN (SELECT ID_ISENCAO_TIPO FROM SIATUBLU.IPTU_PARAM_CALCULO)";
            return CurrentSession.CreateSQLQuery(sql)
                .AddEntity(typeof(IsencaoCDL))
                .List<IsencaoCDL>();
        }

        public IList<IsencaoCDL> SelectIsencoesAposentado(int IdImovel) {
            String sql = "SELECT * FROM SIATUBLU.ISENCAO WHERE ID_IMOVEL="+ IdImovel.ToString() +
                         " AND ID_ISENCAO_TIPO IN (SELECT ID_ISENCAO_TIPO FROM SIATUBLU.IPTU_PARAM_CALCULO)";
            return CurrentSession.CreateSQLQuery(sql)
                .AddEntity(typeof(IsencaoCDL))
                .List<IsencaoCDL>();
        }
    }
}
