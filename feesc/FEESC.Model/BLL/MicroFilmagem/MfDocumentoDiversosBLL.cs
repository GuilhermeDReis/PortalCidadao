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

    public class MfDocumentoDiversosBLL : GenericBLL<MfDocumentoDiversosCDL> {
        public IList<MfDocumentoDiversosCDL> SelectByAssunto(string assunto) {
            ICriteria criteria = this.CreateCriteria();
            if (assunto != "")
                criteria.Add(Expression.Like("Assunto", "%" + assunto.ToUpper() + "%"));
            criteria.AddOrder(Order.Asc("Assunto"));
            return criteria.List<MfDocumentoDiversosCDL>();

        }
    }
}
