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
    
    public class MfRelatoriosDrhBLL : GenericBLL<MfRelatoriosDrhCDL> {
        public IList<MfRelatoriosDrhCDL> SelectRelatorioDRH(string referencia, string descricao) {
            ICriteria criteria = this.CreateCriteria();
            if (referencia != "")
                criteria.Add(Expression.Eq("Referencia", int.Parse(referencia)));
            if (descricao != "")
                criteria.Add(Expression.Eq("Descricao", "%" + descricao.ToUpper() + "%"));
            criteria.AddOrder(Order.Asc("Descricao"));
            criteria.AddOrder(Order.Asc("Referencia"));
            return criteria.List<MfRelatoriosDrhCDL>();
        }
    }
}
