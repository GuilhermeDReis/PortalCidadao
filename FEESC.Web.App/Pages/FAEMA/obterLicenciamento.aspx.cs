using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Erp;
using FEESC.Model.BLL.Erp;
using NHibernate;
using FEESC.Model.BLL.Faema;
using NHibernate.Criterion;
using FEESC.Framework.CooliteTool.MessageFactory;
using UCrypt.vb.ClassUCrypt;


namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class Licenca : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
                Response.Redirect("~/Default.aspx");

            if (!IsPostBack)
            {
                IList<SwFiscGrupoProtocoloERPCDL> listaTipo = Singleton<SwFiscGrupoProtocoloERPBLL>.Instance.GetGrupoERP(50);
                SwFiscGrupoProtocoloERPCDL lista = new SwFiscGrupoProtocoloERPCDL();
                lista.Id = 0;
                lista.DescricaoGrupo = "SELECIONE";
                listaTipo.Insert(0, lista);
                DropDownListGrupoProtocolo.DataSource = listaTipo;
                DropDownListGrupoProtocolo.DataBind();
                DropDownListGrupoProtocolo.SelectedIndex = 1;
                IList<SwFiscGrupoAssuntoERPCDL> assunto = Singleton<SwFiscGrupoAssuntoERPBLL>.Instance.GetAssuntoByGrupo(int.Parse(DropDownListGrupoProtocolo.SelectedValue.ToString()));
                if (assunto != null)
                {
                    SwFiscGrupoAssuntoERPCDL lista1 = new SwFiscGrupoAssuntoERPCDL();
                    lista1.Id = 0;
                    lista1.NomeAssunto = "SELECIONE";
                    assunto.Insert(0, lista1);
                    DropDownListAssuntos.DataSource = assunto;
                    DropDownListAssuntos.DataBind();
                }

                if (Request.Params["TipoProcesso"] != null)
                {
                    SwFiscTipoProcessoCDL tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(int.Parse(Request.Params["TipoProcesso"].ToString()));

                    ListItem list = DropDownListAssuntos.Items.FindByValue(tipoProcesso.AssuntoErp.Id.ToString());
                    DropDownListAssuntos.SelectedIndex = DropDownListAssuntos.Items.IndexOf(list);
                    DropDownListAssuntos.Enabled = false;

                    mvConsulta.SetActiveView(viewConsultas);

                    if (Request.Params["idConsulta"] != null)
                    {
                        Session["Consulta"] = Request.Params["idConsulta"];
                        Session["TipoProcesso"] = Request.Params["TipoProcesso"];
                        buscaConsulta(int.Parse(Request.Params["idConsulta"].ToString()));
                        mvConsulta.SetActiveView(viewProcesso);
                    }
                    else
                    {
                        listaConsultasPessoa();
                    }
                }
            }
        }

        public void GetAssuntosERP(object sender, EventArgs e)
        {
            IList<SwFiscGrupoAssuntoERPCDL> assunto = Singleton<SwFiscGrupoAssuntoERPBLL>.Instance.GetAssuntoByGrupo(int.Parse(DropDownListGrupoProtocolo.SelectedValue.ToString()));
            if (assunto != null)
            {
                SwFiscGrupoAssuntoERPCDL lista = new SwFiscGrupoAssuntoERPCDL();
                lista.Id = 0;
                lista.DescricaoGrupo = "SELECIONE";
                assunto.Insert(0, lista);
                DropDownListAssuntos.DataSource = assunto;
                DropDownListAssuntos.DataBind();
            }
        }

        protected void DropDownListAssuntos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listaConsultasPessoa()
        {
            if (DropDownListAssuntos.SelectedIndex > 0)
            {
                SwFiscTipoProcessoCDL ProcessoMapeado = Singleton<SwFiscTipoProcessoBLL>.Instance.GetProcessoMapeado(50,
                    int.Parse(DropDownListAssuntos.SelectedValue.ToString()));

                Session["TipoProcesso"] = ProcessoMapeado.Id;

                //pnlOpcoes.Visible = true;
                Session.Remove("Consulta");
                pnlOpcoes.Visible = false;

                IList<CaConsultaCDL> listConsultas = Singleton<CaConsultaBLL>.Instance.SelectByIdPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);

                gridConsultas.DataSource = listConsultas;
                gridConsultas.DataBind();
            }
            else
            {
                pnlOpcoes.Visible = false;
                Session["TipoProcesso"] = null;
            }
        }

        protected void linkCriarProcessoLicenciamento_Click(object sender, EventArgs e)
        {
            int idProcesso = 0;
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey((Session["Consulta"] as CaConsultaCDL).Id);
            Singleton<GnProcessoBLL>.Instance.CurrentSession.Clear();
            ITransaction transc = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                idProcesso =
                        Singleton<GnProcessoBLL>.Instance.inserirProcesso(
                            consulta, GnProcessoTipo.LicencaAmbiental,
                            int.Parse(Session["TipoProcesso"].ToString()),
                            Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                            new GnClassificacaoCDL(),
                            new List<GnFinalidadeCDL>(),
                            "",
                            Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                            0,
                            null,
                            null,
                            null,
                            null,
                            ListaDocumentosRequeridos1.DocumentosProcesso,
                            transc
                            );

                pnlOpcoes.Visible = false;
                DropDownListAssuntos.Enabled = false;

                transc.Commit();
            }
            catch (Exception)
            {
                transc.Rollback();
                throw;
            }
            string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(idProcesso.ToString());

            Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript);
        }

        private void buscaConsulta(int idConsulta)
        {

            CaConsultaCDL list = Singleton<CaConsultaBLL>.Instance.SelectByKey(idConsulta);
            if (list != null)
            {

                CaConsultaCDL consulta = list;
                DetalhesProcesso1.preencherUsandoconsulta(consulta, consulta.Sefaz.IdRequerente);
                //Validar se já não existe processo do mesmo tipo aberto para a consulta
                ListItem listAssunto = DropDownListAssuntos.SelectedItem;
                ErpAssuntoCDL assuntoSelecionado = Singleton<ErpAssuntoBLL>.Instance.SelectByKey(int.Parse(listAssunto.Value));

                ICriteria criteria = Singleton<SwFiscTipoProcessoBLL>.Instance.CreateCriteria();
                criteria.Add(Expression.Eq("AssuntoErp", assuntoSelecionado));
                IList<SwFiscTipoProcessoCDL> listTipoProcesso = criteria.List<SwFiscTipoProcessoCDL>();

                IList<GnProcessoCDL> listProcesso = Singleton<GnProcessoBLL>.Instance.ProcessoByTipoProcAndConsulta(listTipoProcesso[0], consulta);

                if (listProcesso != null)
                {
                    if (listProcesso.Count > 0)
                    {
                        //já existe licenciamento para esta consulta
                        //lblErro.Text = "Já existe processo de licenciamento do tipo selecionado para esta consulta.\n";
                        //lblErro.Visible = true;
                        CooliteMsg.ShowMessageAviso("Já existe processo de licenciamento do tipo selecionado para esta consulta.");
                        linkCriarProcessoLicenciamento.Enabled = false;
                    }
                    else
                    {
                        //não existe
                        lblErro.Text = "";
                        lblErro.Visible = false;
                        linkCriarProcessoLicenciamento.Enabled = true;
                    }
                }
                else
                {
                    //não existe
                    lblErro.Text = "";
                    lblErro.Visible = false;
                    linkCriarProcessoLicenciamento.Enabled = true;
                    DetalhesProcesso1.TipoProcesso = "Abertura de processo: " + listTipoProcesso[0].AssuntoErp.Assunto;
                }
                Session.Add("Consulta", consulta);
                pnlOpcoes.Visible = true;
                mvConsulta.SetActiveView(viewProcesso);

                ListaDocumentosRequeridos1.Consemas.Clear();
                foreach (CaConsultaAtivFaemaCDL ativFaema in consulta.AtividadesFaema)
                    if (ativFaema.Consema != null)
                        ListaDocumentosRequeridos1.Consemas.Add(ativFaema.Consema);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(listTipoProcesso[0]);

                ListaDocumentosRequeridos1.Normas.Clear();
                //normas do consema
                foreach (CaConsultaAtivFaemaCDL ativFaema in consulta.AtividadesFaema)
                {
                    if (ativFaema.Consema != null)
                    {
                        IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(ativFaema.Consema);
                        if (normas != null)
                            foreach (GnNormaCDL norma in normas)
                                ListaDocumentosRequeridos1.Normas.Add(norma);
                    }
                }

                //normas do tipo do processo
                IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(listTipoProcesso[0]);
                if (normasTipoProcesso != null)
                    foreach (GnNormaCDL norma in normasTipoProcesso)
                        ListaDocumentosRequeridos1.Normas.Add(norma);

                ListaDocumentosRequeridos1.preencheTabelaDocumentos();

            }
            else
            {
                lblErro.Text = "A consulta informada não foi localizada.";
                lblErro.Visible = true;
            }
        }

        protected void gridConsultas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Consulta")
            {
                buscaConsulta(int.Parse(e.CommandArgument.ToString()));
            }
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            if (DropDownListAssuntos.SelectedIndex != 0)
            {
                listaConsultasPessoa();
                mvConsulta.SetActiveView(viewConsultas);
            }
        }
    }
}
