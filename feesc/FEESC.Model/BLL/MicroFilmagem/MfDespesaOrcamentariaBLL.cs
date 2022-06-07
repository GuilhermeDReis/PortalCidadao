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
    
    public class MfDespesaOrcamentariaBLL : GenericBLL<MfDespesaOrcamentariaCDL> {
        public IList<MfDespesaOrcamentariaCDL> SelectDespesasOrcam(string ano, string nome) {
            ICriteria criteria = this.CreateCriteria();
            if (ano != "")
                criteria.Add(Expression.Eq("Ano", int.Parse(ano)));
            if (nome != "")
                criteria.Add(Expression.Like("Nome", "%" + nome.ToUpper() + "%"));
            criteria.AddOrder(Order.Asc("Ano"));
            criteria.AddOrder(Order.Asc("Nome"));
            return criteria.List<MfDespesaOrcamentariaCDL>();
        }
    }
}
