using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Faema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.FAEMA.RecursosNaturais
{
    public partial class SelecaoClassificacao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("Seleção da classificação", this));
                }
                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();
                if (Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.CertidoesDiversas &&
                    Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.CorteVegetacao)
                {
                    IList<GnClassificacaoCDL> classificacoes =
                        Singleton<GnClassificacaoBLL>.Instance.listaClassificacaoesZonaTipoProcesso(
                        (int)Master.AberturaProcesso.TipoArea, Master.AberturaProcesso.TipoProcesso.Id);

                    if (classificacoes == null || classificacoes.Count == 0)
                    {
                        Master.MostrarAviso("Não foi encontrada a classificação "+
                            Master.AberturaProcesso.TipoProcesso.DescricaoAssunto+" para a área " + Master.AberturaProcesso.TipoArea.ToString()+"<br />Por favor contate a prefeitura.");
                        gdvClassificacao.ClientVisible = false;
                        btnProximo.ClientVisible = false;
                    }
                    else
                    {
                        Master.AberturaProcesso.Classificacao = classificacoes[0];
                        Master.RetirarEtapa(this);
                        Response.Redirect("AreaUtilizada.aspx");
                    }
                }

            }
            else
            {
                Master.AtualizarEtapas();
            }
        }

        protected void odsClassificacoes_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["zona"] = (int)Master.AberturaProcesso.TipoArea;
            e.InputParameters["idTipoProcesso"] = Master.AberturaProcesso.TipoProcesso.Id;
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }

        protected void gdvClassificacao_DataBound(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Master.AberturaProcesso.Classificacao != null)
                {
                    gdvClassificacao.Selection.SelectRowByKey(Master.AberturaProcesso.Classificacao.Id);
                }
            }
        }

        protected void btnProximo_Click(object sender, EventArgs e)
        {
            if (gdvClassificacao.Selection.Count == 0)
            {
                Master.MostrarAviso("Selecione uma classificação!");
                return;
            }

            try
            {
                Master.AberturaProcesso.Classificacao =
                    (GnClassificacaoCDL)gdvClassificacao.GetRow(
                    gdvClassificacao.FindVisibleIndexByKeyValue(
                    gdvClassificacao.GetSelectedFieldValues("Id")[0]));

                Response.Redirect("AreaUtilizada.aspx");
            }
            catch (ThreadAbortException)
            {
                //Este catch foi criado pq o Response.Redirect lança a excessão ao parar de executar 
            }
            catch (Exception ex)
            {
                LogToken lt = Global.Log(ex);
                Master.MostrarAviso("Ocorreu um erro ao tentar prosseguir com a abertura do processo. <br />Código do erro: " + lt.Token);
            }
        }
    }
}