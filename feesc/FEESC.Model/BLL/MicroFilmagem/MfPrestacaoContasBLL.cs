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
    
    
    public class MfPrestacaoContasBLL : GenericBLL<MfPrestacaoContasCDL> {
        public IList<MfPrestacaoContasCDL> SelectPrestacaoContas(string ano, string descricao) {
            ICriteria criteria = this.CreateCriteria();
            if (ano != "")
                criteria.Add(Expression.Eq("Ano", int.Parse(ano)));
            if (descricao != "")
                criteria.Add(Expression.Like("Descricao", "%" + descricao.ToUpper() + "%"));
            criteria.AddOrder(Order.Asc("Ano"));
            criteria.AddOrder(Order.Asc("Descricao"));
            return criteria.List<MfPrestacaoContasCDL>();
        }
    }
}
