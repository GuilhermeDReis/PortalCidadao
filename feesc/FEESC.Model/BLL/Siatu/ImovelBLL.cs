namespace FEESC.Model.BLL.Siatu
{
    using System.Linq;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL.Siatu;
    using NHibernate;
    using NHibernate.Criterion;
    using NHibernate.Engine;
    using System.Collections;
    using NHibernate.Transform;
    using FEESC.Framework.DAL;
    using FEESC.Framework;
    using System.Data;
    using System.Data.OracleClient;

    public class ImovelBLL : GenericBLL<ImovelCDL>
    {
        public ImovelCDL RetornaImovelPorNumeroCadastro(int numeroCadastro)
        {
            return ExecutaSqlQuery("select * from siatublu.imovel i where i.numero_cadastro = " + numeroCadastro).FirstOrDefault();
        }
    }
}

