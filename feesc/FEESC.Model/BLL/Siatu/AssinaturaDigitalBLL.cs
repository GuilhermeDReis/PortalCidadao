using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Siatu
{
    public class AssinaturaDigitalBLL : GenericBLL<AssinaturaDigitalCDL>
    {
        public AssinaturaDigitalCDL RetornaAssinaturaPorAssinatura(string assinaturaDigital)
        {
            string sql = "select * from  SIATUBLU.ASSINATURA_DIGITAL d where d.assinatura = " + assinaturaDigital;
            return ExecutaSqlQuery(sql).FirstOrDefault();
        }

    }
}
