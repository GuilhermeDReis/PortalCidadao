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
    public partial class SelecaoFinalidades : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("Seleção das finalidades", this));
                }
                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();

                if (Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.CorteVegetacao &&
                    Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.CompensacaoAmbiental &&  
                     Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.AvervacaoAreaVerde &&             
                    Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.CorteArvoresIsoladas &&
                    Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.CorteAvoresRisco &&
                     Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.CortePalmito &&
                    Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.SupressaoVegetacaoAreaUrbana &&
                    Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.RecuperacaoAreaDegradada &&
                    Master.AberturaProcesso.TipoProcesso.Id != (int)GnProcessoBLL.SwFiscTipoProcesso.AverbacaoAreaCompensacapoAmbiental)
          
                {
                    Master.AberturaProcesso.Finalidades = null;
                    Master.RetirarEtapa(this);
                    Response.Redirect("InformacoesAdicionais.aspx");
                }

                CarregarFinalidades();

            }
            else
            {
                Master.AtualizarEtapas();
            }


        }

        void CarregarFinalidades()
        {

            if (Master.AberturaProcesso.Finalidades != null &&
                Master.AberturaProcesso.Finalidades.Count > 0)
            {
                lstFinalidades.Items.Clear();
                foreach (GnFinalidadeCDL finalidade in Master.AberturaProcesso.Finalidades)
                {
                    lstFinalidades.Items.Add(finalidade.Descricao, finalidade.Id);
                }

                    //List<int> listaDefinitiva;

                    List<int> listaFinalidadesCorte = new List<int> { 1, 2, 3, 4 };
                    List<int> listaFinalidadesAverbacao = new List<int> { 5, 6 };

                    Dictionary<int, List<int>> dic = new Dictionary<int, List<int>>();
                    dic.Add(168, listaFinalidadesCorte);
                    dic.Add(232, listaFinalidadesAverbacao);
                

                


                //if (Master.AberturaProcesso.TipoProcesso.Id == (int)GnProcessoBLL.SwFiscTipoProcesso.CorteVegetacao)
                //    listaDefinitiva = listaFinalidadesCorte;


                hfIdsFinalidades.Set("idsFinalidades", string.Join(",", dic[Master.AberturaProcesso.TipoProcesso.Id]));
            }
        }

        protected void btnProximo_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstFinalidades.Items.Count == 0)
                {
                    Master.MostrarAviso("Você deve selecionar ao menos uma finalidade!");
                    return;
                }

                string[] idsFinalidades = null;
                if (hfIdsFinalidades.Contains("idsFinalidades"))
                {
                    idsFinalidades =
                        hfIdsFinalidades["idsFinalidades"].ToString().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                }
                else
                {
                    throw new Exception("Não foi encontrado ids finalidades no hiddenfield, verificar!");
                }

                if (Master.AberturaProcesso.Finalidades == null)
                {
                    Master.AberturaProcesso.Finalidades = new List<GnFinalidadeCDL>();
                }
                else
                {
                    Master.AberturaProcesso.Finalidades.Clear();
                }

                foreach (string idFinalidade in idsFinalidades)
                {
                    if (Master.AberturaProcesso.Finalidades.Count(fin => fin.Id == int.Parse(idFinalidade)) == 0)
                    {
                        GnFinalidadeCDL finalidade = Singleton<GnFinalidadeBLL>.Instance.SelectByKey(int.Parse(idFinalidade));
                        Master.AberturaProcesso.Finalidades.Add(finalidade);
                    }
                }

                Response.Redirect("InformacoesAdicionais.aspx");
            }
            catch (ThreadAbortException)
            {
                //Este catch foi criado pq o Response.Redirect lança a excessão ao parar de executar 
            }
            catch (Exception ex)
            {
                LogToken lt = Global.Log(ex);
                Master.MostrarAviso("Ocorreu um erro ao prosseguir com a abertura do processo.<br />Código do erro: " + lt.Token);
            }

        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }

        protected void odsFinalidades_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            //odsFinalidades.SelectParameters.Add("IdTipoProcesso", Master.AberturaProcesso.TipoProcesso.Id.ToString());
            e.InputParameters["IdTipoProcesso"] = Master.AberturaProcesso.TipoProcesso.Id;
            e.InputParameters["idClass"] = Master.AberturaProcesso.Classificacao.Id;
        }

    }
}