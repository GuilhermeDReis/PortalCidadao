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

    public class MfEditalBLL : GenericBLL<MfEditalCDL> {
        public IList<MfEditalCDL> SelectByNumeroEdital(string numero) {
            ICriteria criteria = this.CreateCriteria();
            if (numero != "")
                criteria.Add(Expression.Like("Numero", "%" + numero + "%"));
            criteria.AddOrder(Order.Asc("Numero"));
            return criteria.List<MfEditalCDL>();

        }
    }
}
