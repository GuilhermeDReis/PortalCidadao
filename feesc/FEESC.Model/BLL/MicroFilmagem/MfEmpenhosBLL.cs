using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework;
using FEESC.Model.CDL;
using System.Collections;
using FEESC.Model.CDL.MicroFilmagem;

namespace FEESC.Model.BLL.MicroFilmagem {

    public class MfEmpenhosBLL : GenericBLL<MfEmpenhosCDL> {

        public IList<MfEmpenhosCDL> SelectByFornecedor(string fornecedor) {
            ICriteria criteria = this.CreateCriteria();
            if (fornecedor != "")
                criteria.Add(Expression.Like("Fornecedor", "%" + fornecedor.ToUpper() + "%"));
            criteria.AddOrder(Order.Asc("Fornecedor"));
            return criteria.List<MfEmpenhosCDL>();
        }

    }
}
