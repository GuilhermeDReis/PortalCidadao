namespace FEESC.Model.BLL.NotaBlu
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using NHibernate;
    using System.Web;
    using NHibernate.Criterion;
    using FEESC.Framework;
    using FEESC.Model.CDL.Siatu;
    using FEESC.Model.CDL.NotaBlu;

    public class ViGrupoEmissaoGuiaBLL : GenericBLL<ViGrupoEmissaoGuiaCDL>
    {
        public IList<ViGrupoEmissaoGuiaCDL> SelectNotasGrupo(int exercicioinicial, int mesinicial, int exerciciofinal, int mesfinal, bool usandofiltro, int tiponota)
        {
            string sql = @" SELECT * from notablu.VI_NOTAS_EMITIDAS_GRUP_SERV";
            if (usandofiltro)
            {
                sql = sql + " WHERE to_char(ano) between to_CHAR(" + exercicioinicial + ") and to_CHAR(" + exerciciofinal + ") AND mes between " + mesinicial + "and " + mesfinal;
                if (tiponota > 0)
                    sql = sql + " and ";
            }
            else
                if (tiponota > 0)
                    sql = sql + " where ";

            if (tiponota == 1)
                sql = sql + " cod_status <> 1 ";//Notas válidas 
            else if (tiponota == 2)
                sql = sql + " cod_status = 1 ";//Notas válidas canceladas

            Singleton<ViGrupoEmissaoGuiaBLL>.Instance.CurrentSession.Clear();

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViGrupoEmissaoGuiaCDL));
            return query.List<ViGrupoEmissaoGuiaCDL>();
        }
    }
}
