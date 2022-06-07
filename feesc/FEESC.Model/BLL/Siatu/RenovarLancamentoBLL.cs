using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Siatu
{
    public class RenovarLancamentoBLL : GenericBLL<RenovarLancamentoCDL>
    {
        public bool ExisteLancamento(int idLancamento)
        {
            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(
                string.Format(@"SELECT COUNT(ID_RENOVAR_LANCAMENTO) FROM SIATUBLU.RENOVAR_LANCAMENTO WHERE ID_LANCAMENTO = {0}",
                idLancamento))) > 0;
        }

        public RenovarLancamentoCDL GetByLancamento(int idLancamento)
        {
            return ExecutaSqlQuery(
                string.Format(@"SELECT * FROM SIATUBLU.RENOVAR_LANCAMENTO WHERE ID_LANCAMENTO = {0}", idLancamento)).FirstOrDefault();
        }
    }
}
