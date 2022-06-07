using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Cartografia.Consultas;
using Coolite.Ext.Web;
using NHibernate;
using FEESC.Framework.DynamicFactory.Mensagens;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class DispensaLicenciamentoNovo : System.Web.UI.Page
    {
        const int TIPOASSUNTO_DISPENSA = 228;
        const string CONSULTA = "AuA_Consulta";

        protected void Page_Load(object sender, EventArgs e)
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

        protected void btCancelar_Click(object sender, EventArgs e)
        {
            Session.RemoveAll();
            Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/TipoSolicitacao.aspx");
        }
    }
}
