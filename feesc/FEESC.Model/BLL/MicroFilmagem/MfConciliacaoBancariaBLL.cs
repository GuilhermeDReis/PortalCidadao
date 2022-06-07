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
    
    public class MfConciliacaoBancariaBLL : GenericBLL<MfConciliacaoBancariaCDL> {
        public IList<MfConciliacaoBancariaCDL> SelectByAno(string ano) {
            ICriteria criteria = this.CreateCriteria();
            if (ano != "")
                criteria.Add(Expression.Eq("Ano", int.Parse(ano)));
            criteria.AddOrder(Order.Asc("Ano"));
            return criteria.List<MfConciliacaoBancariaCDL>();

        }
    }
}
