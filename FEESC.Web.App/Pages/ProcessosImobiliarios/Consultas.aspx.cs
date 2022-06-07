using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Faema;
using NHibernate;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Faema;
using NHibernate.Criterion;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Fluxo;

namespace FEESC.Web.App.Pages.ProcessosImobiliarios
{
    public partial class Consultas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            IList<CaConsultaCDL> listConsultas = Singleton<CaConsultaBLL>.Instance.SelectByIdPessoa(13930);

            gridConsultas.DataSource = listConsultas;
            gridConsultas.DataBind();

            listaProcessosLicenciamento(listConsultas[0].Id);
        }

        private IList<GnProcessoCDL> listaProcessosLicenciamento(int idConsulta)
        {
            IList<GnProcessoCDL> list;

            //busca os assuntos que pertencem ao grupo 1
            IList<SwFiscTipoProcessoCDL> listTipoProcesso;
            ICriteria criteriaTipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.CreateCriteria();
            criteriaTipoProcesso.Add(Expression.Eq("IdGrupoProtErp", 1));
            listTipoProcesso = criteriaTipoProcesso.List<SwFiscTipoProcessoCDL>();

            //Lista os processos do tipo processo que pertencem ao grupo 1.
            ICriteria criteria = Singleton<GnProcessoBLL>.Instance.CreateCriteria();
            criteria.Add(Expression.InG("TipoProcesso", listTipoProcesso));
            list = criteria.List<GnProcessoCDL>();

            if (list.Count > 0)
                return list;
            else
                return null;
        }

        protected void gridConsultas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            IList<GnProcessoCDL> listaLicencas = listaProcessosLicenciamento(1);
            gridProcessos.DataSource = listaLicencas;
            gridProcessos.DataBind();

            Session["idConsulta"] = e.CommandArgument;

            linkObterLicenciamento.NavigateUrl = String.Concat("../FAEMA/LicencaAmbiental.aspx?idConsulta=", e.CommandArgument);

            pnlLicenciamentos.Visible = true;

        }

        protected void gridProcessos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //HyperLink link = (HyperLink)e.Row.FindControl("linkLicenca");
                //linkLicenciamento.NavigateUrl = String.Concat("~/Pages/Faema/LicencaAmbiental.aspx?idProcessoLicenca=", (e.Row.DataItem as GnProcessoCDL).Id);

                Label lblSituacao = (Label)e.Row.FindControl("lblSituacao");
                if ((e.Row.DataItem as GnProcessoCDL).DataConclusao.ToString() == string.Empty)
                {
                    lblSituacao.Text = "Pendente";
                    lblSituacao.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lblSituacao.Text = "Emitido";
                    lblSituacao.ForeColor = System.Drawing.Color.Green;
                }
            }
        }

        protected void linkAbrirProcesso_Click(object sender, EventArgs e)
        {
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Session["idConsulta"].ToString()));

            // TODO: Colocar o TipoProcesso da Consulta
            //TODO REMOVER PAGINA
            //int processo = 
            //    Singleton<GnProcessoBLL>.Instance.inserirProcesso(
            //        consulta, GnProcessoTipo.Normal, 
            //        148, 
            //        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
            //        new GnClassificacaoCDL(),
            //        new List<GnFinalidadeCDL>(),
            //        ""
            //        );
            Response.Redirect("~/Pages/ProcessosImobiliarios/TesteProcesso.aspx");
        }

        protected void gridProcessos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("Selecionar"))
            {
                GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(e.CommandArgument.ToString()));
                listarOcorrenciasProcesso(processo);
                linkLicenciamento.NavigateUrl = String.Concat("~/Pages/Faema/LicencaAmbiental.aspx?idProcessoLicenca=", e.CommandArgument.ToString());
            }
        }

        private void listarOcorrenciasProcesso(GnProcessoCDL processo)
        {
            IList<GnOcorrenciaProcessoCDL> list;

            ICriteria criteria = Singleton<GnOcorrenciaProcessoBLL>.Instance.CreateCriteria();
            criteria.Add(Expression.Eq("GnProcesso", processo));
            criteria.AddOrder(Order.Asc("DataHoraInicio"));
            list = criteria.List<GnOcorrenciaProcessoCDL>();

            if (list != null)
            {
                gridOcorrencias.DataSource = list;
                gridOcorrencias.DataBind();
            }
        }

        protected void gridConsultas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void gridProcessos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

