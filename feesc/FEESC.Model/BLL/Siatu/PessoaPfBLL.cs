using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using System.Linq;
using FEESC.Framework.DAL;

namespace FEESC.Model.BLL.Siatu
{
    public class PessoaPfBLL : GenericBLL<PessoaPfCDL>
    {
        public PessoaPfCDL RetornarPessoaPorCpf(string cpf)
        {
            var sql = @"
                    select  *
                    from    siatublu.pessoa_pf p
                    where   p.cpf_cnpj = '" + cpf + "'";
            var lista = ExecutaSqlQuery(sql);
            if (lista != null && lista.Any())
                return lista[0];
            return null;
        }

        public PessoaPfCDL RetornarPessoaSession(int idPessoa)
        {
            using (var session = ConnectionFactory.Instance().Session.OpenSession())
            {
                var sql = @"
                            select *
                            from siatublu.pessoa_pf p
                            where p.id_pessoa_pf = " + idPessoa;
                var pessoa = session.CreateSQLQuery(sql).AddEntity(typeof(PessoaPfCDL)).UniqueResult<PessoaPfCDL>();
                return pessoa;
            }
        }
    }
}
