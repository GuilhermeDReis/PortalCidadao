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

    public class MfOrcamentoBLL : GenericBLL<MfOrcamentoCDL> {
        public IList<MfOrcamentoCDL> SelectOrcamento(string nome, string orgao, string ano, string unidade, string conta) {
            ICriteria criteria = this.CreateCriteria();
            if (nome != "")
                criteria.Add(Expression.Like("Nome", "%" + nome.ToUpper() + "%"));
            if (orgao != "")
                criteria.Add(Expression.Like("Orgao", "%" + orgao.ToUpper() + "%"));
            if (ano != "")
                criteria.Add(Expression.Eq("Ano", int.Parse(ano)));
            if (unidade != "")
                criteria.Add(Expression.Like("Unidade", "%" + unidade.ToUpper() + "%"));
            if (conta != "")
                criteria.Add(Expression.Like("Conta", "%" + conta.ToUpper() + "%"));
            criteria.AddOrder(Order.Asc("Nome"));
            criteria.AddOrder(Order.Asc("Ano"));
            criteria.AddOrder(Order.Asc("Orgao"));
            return criteria.List<MfOrcamentoCDL>();
        }
    }
}
