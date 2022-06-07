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

    public class MfTpcetilBLL : GenericBLL<MfTpcetilCDL> {
        public IList<MfTpcetilCDL> SelectArquivo(string descricao) {
            ICriteria criteria = this.CreateCriteria();
            if (descricao != "")
                criteria.Add(Expression.Like("Conteudo", "%" + descricao.ToUpper() + "%"));
            criteria.AddOrder(Order.Asc("Arquivo"));
            return criteria.List<MfTpcetilCDL>();
        }
    }
}
