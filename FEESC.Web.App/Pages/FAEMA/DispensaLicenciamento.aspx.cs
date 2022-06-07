using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using NHibernate;
using Coolite.Ext.Web;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class DispensaLicenciamento : System.Web.UI.Page
    {

        const int TIPOASSUNTO_DISPENSA = 228;
        const string CONSULTA = "AuA_Consulta";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MultiView1.SetActiveView(viewAbertura);
                
                //MultiView1.SetActiveView(viewConsulta);
                //listaConsultasUsuario();
            }
        }

        protected void gridConsultas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField id = (HiddenField)e.Row.FindControl("hfIdConsulta");
                CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(id.Value));
                ViImovelCDL Imovel = consulta.Localizacao.ImoveisUnidade[0].ImovelUnidade.Imovel;

                string localizacao =
                Imovel.LogradouroImovel + ", " +
                Imovel.NumeroImovel + ", " +
                "Bairro " + Imovel.BairroImovel;

                System.Web.UI.WebControls.Label lbl = (System.Web.UI.WebControls.Label)e.Row.FindControl("lblEndereco");
                lbl.Text = localizacao;
            }
        }

        protected void gridConsultas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "selecionar")
            {
                //define a consulta sendo utilizada
                Session[CONSULTA] = e.CommandArgument.ToString();

                //valida se já existe um processo do tipo para a consulta selecionada
                CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Session[CONSULTA].ToString()));
                GnProcessoCDL processo;
                SwFiscTipoProcessoCDL tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(TIPOASSUNTO_DISPENSA);
                processo = Singleton<GnProcessoBLL>.Instance.pesquisaProjetoConsulta(consulta, tipoProcesso);

                if (processo != null)
                {
                    Session.Remove(CONSULTA);
                    //lblErro.Text = "Já existe um processo de autorização ambiental aberto para a consulta selecionada.";
                    CooliteMsg.ShowMessageErro("Já existe um processo de dispensa de licenciamento aberto para a consulta selecionada.");
                    //lblErro.Visible = true;
                }
                else
                {
                    carregaConsulta(int.Parse(e.CommandArgument.ToString()));
                }
            }
        }

        private void carregaConsulta(int idConsulta)
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(idConsulta);

            if (consulta != null)
            {
                DetalhesProcesso1.preencherUsandoconsulta(consulta, consulta.Sefaz.IdRequerente);
                DetalhesProcesso1.TipoProcesso = "Declaração de dispensa de licenciamento";
            }
            else
            {
                DetalhesProcesso1.preencherSemConsulta((int)Session["ssIdImovelProjeto"], (int)Session["ssIdRequerenteProjeto"]);
            }
            DetalhesProcesso1.preencherTabelaDetalhes();

            if (consulta != null)
            {
                ListaDocumentosRequeridos1.Consemas.Clear();
                foreach (CaConsultaAtivFaemaCDL ativFaema in consulta.AtividadesFaema)
                    if (ativFaema.Consema != null)
                        ListaDocumentosRequeridos1.Consemas.Add(ativFaema.Consema);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["Disp"]);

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
            }

            //normas do tipo do processo
            IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["Disp"]);
            if (normasTipoProcesso != null)
                foreach (GnNormaCDL norma in normasTipoProcesso)
                    ListaDocumentosRequeridos1.Normas.Add(norma);

            ListaDocumentosRequeridos1.preencheTabelaDocumentos();
        }

        private void listaConsultasUsuario()
        {
            SwFiscTipoProcessoCDL tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(TIPOASSUNTO_DISPENSA);
            IList<CaConsultaCDL> listConsultas = Singleton<CaConsultaBLL>.Instance.SelectByTipoProcessoRequerido(
                Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                tipoProcesso);

            gridConsultas.DataSource = listConsultas;
            gridConsultas.DataBind();
        }

        protected void btAbrirProcesso_Click(object sender, EventArgs e)
        {
            if (memoDescricao.Text == "")
            {
                DevExpressMessage.ShowMessage("É necessário que seja informado detalhes para a abertura do processo.");
                return;
            }

            int idProcesso = 0;
            ITransaction transc = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                idProcesso =
                        Singleton<GnProcessoBLL>.Instance.inserirProcesso(
                            Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Session[CONSULTA].ToString())),
                            GnProcessoTipo.LicencaAmbiental,
                            TIPOASSUNTO_DISPENSA,
                            Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                            new GnClassificacaoCDL(),
                            new List<GnFinalidadeCDL>(),
                            memoDescricao.Text,
                            Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                            0,
                            null,
                            null,
                            null,
                            null,
                            ListaDocumentosRequeridos1.DocumentosProcesso,
                            transc
                        );

                transc.Commit();
                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(idProcesso.ToString());

                Ext.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript);
            }
            catch (Exception)
            {
                if (transc.IsActive)
                    transc.Rollback();
                throw;
            }
        }

        protected void viewAbertura_Activate(object sender, EventArgs e)
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            if (Session["ssConsultaLicenca"] == null)
            {
                DetalhesProcesso1.TipoProcesso = "Dispensa de licenciamento";
                DetalhesProcesso1.preencherTabelaDetalhes();
                
                ListaDocumentosRequeridos1.Consemas.Clear();
                ListaDocumentosRequeridos1.Normas.Clear();

                if (Session["ssIdsConsemas"] != null)
                {
                    IList<FmConsemaCDL> con = Singleton<FmConsemaBLL>.Instance.SelectConsemas((string)Session["ssIdsConsemas"]);
                    foreach (FmConsemaCDL c in con)
                    {
                        ListaDocumentosRequeridos1.Consemas.Add(c);
                        IList<GnNormaCDL> normas = Singleton<FmNormaConsemaBLL>.Instance.normasConsema(c);
                        foreach (GnNormaCDL norma in normas)
                            if (!normas.Contains(norma))
                                normas.Add(norma);
                    }
                }
                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["Disp"]);

                //normas do tipo do processo
                IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["Disp"]);
                if (normasTipoProcesso != null)
                    foreach (GnNormaCDL norma in normasTipoProcesso)
                        ListaDocumentosRequeridos1.Normas.Add(norma);

                ListaDocumentosRequeridos1.preencheTabelaDocumentos();

                carregaConsulta(0);
            }
            else
            {
                carregaConsulta(((CaConsultaCDL)Session["ssConsultaLicenca"]).Id);
            }
        }
    }
}
