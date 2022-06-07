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

    public class ViEmpresaEmissaoGuiaBLL : GenericBLL<ViEmpresaEmissaoGuiaCDL>
    {
        public IList<ViEmpresaEmissaoGuiaCDL> SelectNotasEmpresas(int tipo, int exercicioinicial, int mesinicial, int exerciciofinal, int mesfinal, bool usandofiltro, bool usandofiltroregistro, int qtdregistro, int tiponota)
        {
            string sql = @" SELECT rownum as id,x.* 
                             FROM (select *
                                     from (SELECT cmc,
                                                  cpf_cnpj,
                                                  nome,
                                                  ano,
                                                  mes,
                                                  max(total_issqn_gerado) total_issqn_gerado,
                                                  max(total_issqn_recolhido) total_issqn_recolhido,
                                                  max(total_issqn_pendente) total_issqn_pendente,
                                                  max(receita_bruta_servico) receita_bruta_servico,
                                                  sum(total_guia) total_guia,
                                                  cod_stat_guia_nfe,
                                                  status
                                             FROM notablu.vi_empresa_emissao_guia";
            if (usandofiltro)
            {
                sql = sql + " WHERE to_char(ano) between to_CHAR(" + exercicioinicial + ") and to_CHAR(" + exerciciofinal + ") AND TO_CHAR(mes) between TO_CHAR(" + mesinicial + ") and TO_CHAR(" + mesfinal + ")";
                if (tiponota > 0)
                    sql = sql + " and ";
            }
            else
                if (tiponota > 0)
                    sql = sql + " where ";

            if (tiponota == 1)
                sql = sql + " cod_stat_guia_nfe <> 1 ";//Notas válidas incluindo Simples Nacional  
            else if (tiponota == 2)
                sql = sql + " cod_stat_guia_nfe not in (1, 5) ";//Notas válidas sem Simples Nacional 
            else if (tiponota == 3)
                sql = sql + " cod_stat_guia_nfe = 1 ";//Notas Canceladas 
            else if (tiponota == 4)
                sql = sql + " cod_stat_guia_nfe = 5 ";//Notas Quitadas Simples Nacional

            sql = sql + "  group by cod_stat_guia_nfe, " +
                        "           status, " +
                        "           cmc, " +
                        "           cpf_cnpj, " +
                        "           nome, " +
                        "           ano, " +
                        "           mes)";
            if ((tipo == 0) && (tiponota == 0))
                sql = sql + "  ORDER BY Nome , ano DESC, mes desc";
            else if ((tipo == 0) && (tiponota > 0))
                sql = sql + "  ORDER BY total_guia DESC ";

            else if (tipo == 1)//Empresas que Mais Emitem Nota Blu
                sql = sql + "  ORDER BY total_guia DESC ";

            else if (tipo == 2)//Empresas Maiores em ISSQN gerado
                sql = sql + "  ORDER BY to_number(total_issqn_gerado) DESC ";

            else if (tipo == 3)//Empresas Maiores em ISSQN recolhido
                sql = sql + "  ORDER BY to_number(total_issqn_recolhido) DESC ";

            else if (tipo == 4)//Empresas Maiores em ISSQN Pendente
                sql = sql + "  ORDER BY to_number(total_issqn_pendente) DESC ";

            else if (tipo == 5)//Empresas com Maior Receita Bruta de Serviços
                sql = sql + "  ORDER BY to_number(receita_bruta_servico) DESC ";

            sql = sql + ")x";

            if (usandofiltroregistro)
                sql = sql + " WHERE ROWNUM <= " + qtdregistro;

            Singleton<ViEmpresaEmissaoGuiaBLL>.Instance.CurrentSession.Clear();

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViEmpresaEmissaoGuiaCDL));
            return query.List<ViEmpresaEmissaoGuiaCDL>();
        }
    }
}
