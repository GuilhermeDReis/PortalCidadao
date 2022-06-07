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
    
    public class MfMovimentacaoBancariaBLL : GenericBLL<MfMovimentacaoBancariaCDL> {
        public IList<MfMovimentacaoBancariaCDL> SelectByData(string Data) {
            ICriteria criteria = this.CreateCriteria();
            if (Data != "")
                criteria.Add(Expression.Eq("Data", DateTime.Parse(Data)));
            criteria.AddOrder(Order.Asc("Data"));
            return criteria.List<MfMovimentacaoBancariaCDL>();
        }
    }
}
