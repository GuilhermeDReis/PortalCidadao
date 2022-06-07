namespace FEESC.Model.BLL.Siatu
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using NHibernate;
    using System.Web;
    using NHibernate.Criterion;
    using FEESC.Framework;
    using FEESC.Model.CDL.Siatu;
    using FEESC.Framework.DAL;

    public class ViEnderecoBLL : GenericBLL<ViEnderecoCDL>
    {


        public ViEnderecoCDL GetEnderecoFisicoPorImovel(string idImovel)
        {
            string sql = " SELECT v.* FROM SIATUBLU.VI_ENDERECO v, siatublu.imovel i WHERE v.id_endereco = i.id_endereco_fisico and i.id_imovel = " + idImovel;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(ViEnderecoCDL));

            return query.UniqueResult<ViEnderecoCDL>();
        }
    }
}
