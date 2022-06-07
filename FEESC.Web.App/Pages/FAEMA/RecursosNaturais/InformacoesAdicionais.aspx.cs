using FEESC.Componentes.Log.Token;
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
    public partial class InformacoesAdicionais : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("Informações adicionais", this));
                }

                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();

                CarregarComponentes();
            }
            else
            {
                Master.AtualizarEtapas();
            }
        }

        private void CarregarComponentes()
        {
            memoInfoAdicional.Text = Master.AberturaProcesso.InformacaoAdicional;
            divInfoFinalidadeOutros.Style.Clear();
            divInfoFinalidadeOutros.Style.Add("display", "none");
            if (Master.AberturaProcesso.Finalidades != null)
            {
                foreach (GnFinalidadeCDL finalidade in Master.AberturaProcesso.Finalidades)
                {
                    if (finalidade.Id == (int)GnFinalidadeCDL.Finalidade.Outros)
                    {
                        divInfoFinalidadeOutros.Style["display"] = "block";
                        memoinfoFinalidadeOutros.Text = Master.AberturaProcesso.DescricaoFinalidadeOutros;
                        break;
                    }
                }
            }
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }

        protected void btnProximo_Click(object sender, EventArgs e)
        {
            try
            {
                Master.AberturaProcesso.InformacaoAdicional = memoInfoAdicional.Text.Trim();

                if (Master.AberturaProcesso.Finalidades != null)
                {
                    foreach (GnFinalidadeCDL finalidade in Master.AberturaProcesso.Finalidades)
                    {
                        if (finalidade.Id == (int)GnFinalidadeCDL.Finalidade.Outros)
                        {
                            if (string.IsNullOrEmpty(memoinfoFinalidadeOutros.Text.Trim()) ||
                                memoinfoFinalidadeOutros.Text.Trim().Length < 10)
                            {
                                Master.MostrarAviso("Você deve informar uma descrição para a <br />finalidades 'Outros' de no mínimo 10 caracteres!");
                                return;
                            }
                            Master.AberturaProcesso.DescricaoFinalidadeOutros = memoinfoFinalidadeOutros.Text;
                            break;
                        }
                    }
                }

                Response.Redirect("DetalhesProcesso.aspx");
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

    }
}