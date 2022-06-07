using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim
{
    public partial class VisualizarAtividadesEconomicas : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(BcBoletimInformacaoCDL boletim)
        {  
            var sql = string.Format(@"select DISTINCT bcim.id,
                                       atv.codigo,
                                       atv.descricao,
                                       bcimCn.Cnae_Principal principal,
                                       sefaz.cnae_somente_escritorio,
                                       sefaz.executa_atividade_local,
                                       (select codigo from siatublu.atividade_cnae_auxiliar
                                            where id_atividade_cnae_auxiliar = sefaz.id_cnae_auxiliar) atividade_auxiliar
                                  from bc_boletim_informacao             bcim,
                                       bc_boletim_informacao_cnae        bcimCn,
                                       ca_consulta                       con,
                                       ca_sefaz_cnae                     sefaz,
                                       siatublu.atividade_economica_cnae atv
                                 where bcimCn.Id_Boletim_Informacao = bcim.id
                                   and con.id(+) = bcim.id_consulta
                                   and sefaz.id_sefaz(+) = con.id_sefaz
                                   and atv.id_atividade_economica_cnae = bcimCn.id_cnae
                                   and bcim.id = {0} 
                                 order by atv.codigo", boletim.Id);

            fdsCnaeBCIM.SelectCommand = sql;
            gridAtividadesEconomicas.DataBind();
        }
    }
}