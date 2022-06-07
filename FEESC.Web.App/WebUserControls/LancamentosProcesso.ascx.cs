using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Model.CDL.Siatu;
using System.Collections;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL;

namespace FEESC.Web.App.WebUserControls
{
    public partial class LancamentosProcesso : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gridLancamentos.DataSource = null;
            }
        }

        public void listaLancamentosProcesso(int idProcesso)
        {
            try
            {
                String SQLquery = @" select * from siatublu.vi_lancamento
                                    where id_lancamento in(
                                          select id_lancamento from gn_lancamento_processo
                                          where id_gn_processo = " + idProcesso + ")";

                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(LancamentoCDL));

                IList<LancamentoCDL> lancamentos = query.List<LancamentoCDL>();

                gridLancamentos.DataSource = lancamentos;
                gridLancamentos.DataBind();

                double total = 0;
                foreach (LancamentoCDL lanc in lancamentos)
                {
                    if ((lanc.LancamentoSituacao.Id == 2 && lanc.LancamentoSituacaoMotivo.Id == 2)
                        || (lanc.LancamentoSituacao.Id == 1 && lanc.LancamentoSituacaoMotivo.Id == 1))
                    {
                        total = total + lanc.ValorLancamento;
                    }
                }

                lblTaxas.Text = string.Format("{0:c}", total);
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        protected void gridLancamentos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LancamentoCDL lanc = (LancamentoCDL)e.Row.DataItem;
                Label lblDescricao = (Label)e.Row.FindControl("lblDescricao");

                lblDescricao.Text = string.Concat(lanc.Tributo.Sigla, " ");
            }
        }
    }
}
