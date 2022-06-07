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
    
    public class MfProcessoBLL : GenericBLL<MfProcessoCDL> {
        public IList<MfProcessoCDL> SelectProcesso(string nome, string endereco, string processo, string assunto) {
            ICriteria criteria = this.CreateCriteria();
            if (assunto != "")
                criteria.Add(Expression.Eq("Assunto", int.Parse(assunto)));
            if (processo != "")
                criteria.Add(Expression.Eq("Processo", int.Parse(processo)));
            if (nome != "")
                criteria.Add(Expression.Like("Nome", "%" + nome.ToUpper() + "%"));
            if (endereco != "")
                criteria.Add(Expression.Like("Endereco", "%" + endereco.ToUpper() + "%"));
            criteria.AddOrder(Order.Asc("Nome"));
            criteria.AddOrder(Order.Asc("Endereco"));
            criteria.AddOrder(Order.Asc("Assunto"));
            return criteria.List<MfProcessoCDL>();
        }
    }
}
