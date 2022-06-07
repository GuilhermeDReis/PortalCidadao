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

    
    public class MfLaudosTransitoBLL : GenericBLL<MfLaudosTransitoCDL> {
        public IList<MfLaudosTransitoCDL> SelectByReferencia(string referencia) {
            ICriteria criteria = this.CreateCriteria();
            if (referencia != "")
                criteria.Add(Expression.Eq("Referencia",int.Parse(referencia)));
            criteria.AddOrder(Order.Asc("Referencia"));
            return criteria.List<MfLaudosTransitoCDL>();
        }
    }
}
