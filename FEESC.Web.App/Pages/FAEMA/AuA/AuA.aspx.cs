using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using NHibernate;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA.AuA
{
    public partial class AuA : System.Web.UI.Page
    {
        const int TIPOASSUNTO_AUA = 227; //ORAFEESC = 162; ORABLU = 227;
        const string CONSULTA = "AuA_Consulta";
        const string CLASSIFICACAO = "Aua_Classificacao";

        const int CLASSIFICACAO_TRAVESSIA_TUBULACAO = 1;
        const int CLASSIFICACAO_RECUPERACAO_AREA_DEGRADADA = 2;
        const int CLASSIFICACAO_ATIVIDADES_EMPREENDIMENTO = 14;

        CaConsultaCDL ssConsultaLicenca = null;
        int ssIdRequerenteProjeto = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
                Response.Redirect("~/Default.aspx");

            mvAberturaDetalhes.SetActiveView(viewDetalhes);
            #region ...
                /*ssConsultaLicenca = (CaConsultaCDL)Session["ssConsultaLicenca"];
                Session[CLASSIFICACAO] = null;

                if (ssConsultaLicenca != null)
                {
                    //desabilita os links que não são empreendimento, pois é o único que requer consulta.
                    linkRecuperacoAreaDegradada.Enabled = false;
                    linkTravessiaTubulacao.Enabled = false;

                    if (Request.Params["Classificacao"] != null)
                    {
                        Session[CLASSIFICACAO] = Request.Params["Classificacao"];

                        //somente a classificação Empreendimento que pode ter consulta
                        if (int.Parse(Session[CLASSIFICACAO].ToString()) != CLASSIFICACAO_ATIVIDADES_EMPREENDIMENTO)
                            throw new Exception("Somente a classificação \"Atividades ou Empreendimento\" requer consulta.");

                        lblErro.Visible = false;

                        //valida se já existe um processo do tipo para a consulta selecionada
                        GnClassificacaoCDL classificacao1 = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(int.Parse(Session[CLASSIFICACAO].ToString()));
                        GnProcessoCDL processo;
                        processo = Singleton<GnProcessoBLL>.Instance.pesquisaProjetoConsulta(ssConsultaLicenca, classificacao1.TipoProcesso);

                        if (processo != null)
                        {
                            Session.Remove(CONSULTA);
                            DevExpressMessage.ShowMessage("Já existe um processo de autorização ambiental aberto para a consulta selecionada.");
                        }
                        else
                        {
                            carregaConsulta(ssConsultaLicenca.Id);
                            mvAberturaDetalhes.SetActiveView(viewDetalhes);

                            SelecionarFinalidades.Visible = false;
                            lblFinalidade.Visible = false;
                        }
                    }
                    else
                    {
                        mvAberturaDetalhes.SetActiveView(viewAbertura);
                        GnClassificacaoCDL classificacao;
                        //descrição da Travessia de tubulação
                       // classificacao =   Singleton<GnClassificacaoBLL>.Instance.SelectByKey(CLASSIFICACAO_TRAVESSIA_TUBULACAO);
                        //lblTravessiaTubulacao.Text = classificacao.Descricao;

                        //descrição da Recuperação de área degradada
                        //classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(CLASSIFICACAO_RECUPERACAO_AREA_DEGRADADA);
                        //lblREcuperacaoAreaDegradada.Text = classificacao.Descricao;

                        //descrição da Travessia de tubulação
                        classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(CLASSIFICACAO_ATIVIDADES_EMPREENDIMENTO);
                        lblAtividadeEmpreendimento.Text = classificacao.Descricao;

                        carregaConsulta(ssConsultaLicenca.Id);
                    }
                }
                else if (Request.Params["Classificacao"] != null)
                {
                    if (int.Parse(Request.Params["Classificacao"]) == CLASSIFICACAO_ATIVIDADES_EMPREENDIMENTO)
                    {
                        //mesmo de linkAtividadeEmpreendimento_Click()
                        Session[CLASSIFICACAO] = CLASSIFICACAO_ATIVIDADES_EMPREENDIMENTO;
                        mvImovel.SetActiveView(viewConsulta);

                        SelecionarFinalidades.Visible = false;
                        lblFinalidade.Visible = false;

                        listaConsultasUsuario();

                        lblClassificacao.Text = "Atividades ou empreendimento";
                        mvAberturaDetalhes.SetActiveView(viewAbertura);
                        mvClassificacoes.SetActiveView(viewClassificacaoEscolhida);
                    }
                    else
                    {
                        throw new NotImplementedException("Classificação ainda não suportada pelo sistema");
                    }
                }
                else
                {
                    mvAberturaDetalhes.SetActiveView(viewAbertura);

                    //descrição da Travessia de tubulação
                    GnClassificacaoCDL classificacao =
                        Singleton<GnClassificacaoBLL>.Instance.SelectByKey(CLASSIFICACAO_TRAVESSIA_TUBULACAO);
                    if(classificacao != null)
                        lblTravessiaTubulacao.Text = classificacao.Descricao;
                    else
                        lblTravessiaTubulacao.Text = "Sem descrição disponível";

                    //descrição da Recuperação de área degradada
                    classificacao =
                        Singleton<GnClassificacaoBLL>.Instance.SelectByKey(CLASSIFICACAO_RECUPERACAO_AREA_DEGRADADA);
                    if(classificacao != null)
                        lblREcuperacaoAreaDegradada.Text = classificacao.Descricao;
                    else
                        lblREcuperacaoAreaDegradada.Text = "Sem descrição disponível";

                    //descrição da Travessia de tubulação
                    classificacao =
                        Singleton<GnClassificacaoBLL>.Instance.SelectByKey(CLASSIFICACAO_ATIVIDADES_EMPREENDIMENTO);
                    if(classificacao != null)
                        lblAtividadeEmpreendimento.Text = classificacao.Descricao;
                    else
                        lblAtividadeEmpreendimento.Text = "Sem descrição disponível";
                }*/
                #endregion
        }

        protected void linkAtividadeEmpreendimento_Click(object sender, EventArgs e)
        {
            Session[CLASSIFICACAO] = CLASSIFICACAO_ATIVIDADES_EMPREENDIMENTO;

            //verifica se exibe a tela para seleção de consultas, ou manda direto para a abertura
            if (ssConsultaLicenca == null)
            {
                mvImovel.SetActiveView(viewConsulta);
                listaConsultasUsuario();
            }
            else
            {
                lblErro.Visible = false;

                //valida se já existe um processo do tipo para a consulta selecionada
                GnClassificacaoCDL classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(int.Parse(Session[CLASSIFICACAO].ToString()));
                GnProcessoCDL processo;
                processo = Singleton<GnProcessoBLL>.Instance.pesquisaProjetoConsulta(ssConsultaLicenca, classificacao.TipoProcesso);

                if (processo != null)
                {
                    Session.Remove(CONSULTA);
                    DevExpressMessage.ShowMessage("Já existe um processo de autorização ambiental aberto para a consulta selecionada.");
                }
                else
                {
                    carregaConsulta(ssConsultaLicenca.Id);
                }
            }

            SelecionarFinalidades.Visible = false;
            lblFinalidade.Visible = false;

            lblClassificacao.Text = "Atividades ou empreendimento";
            mvClassificacoes.SetActiveView(viewClassificacaoEscolhida);
        }

        private void listaConsultasUsuario()
        {
            SwFiscTipoProcessoCDL tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(TIPOASSUNTO_AUA);
            IList<CaConsultaCDL> listConsultas = Singleton<CaConsultaBLL>.Instance.SelectByTipoProcessoRequerido(
                Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                tipoProcesso);

            gridConsultas.DataSource = listConsultas;
            gridConsultas.DataBind();
        }

        protected void abrirProcesso(object sender, EventArgs e)
        {
            int idProcesso = 0;
            ITransaction transc = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                idProcesso =
                        Singleton<GnProcessoBLL>.Instance.inserirProcesso(
                            Singleton<CaConsultaBLL>.Instance.SelectByKey(ssConsultaLicenca),
                            GnProcessoTipo.LicencaAmbiental,
                            TIPOASSUNTO_AUA,
                            Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                            Singleton<GnClassificacaoBLL>.Instance.SelectByKey(14),//int.Parse(Session[CLASSIFICACAO].ToString())),
                            SelecionarFinalidades.ListaFinalidades,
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
            }
            catch (Exception)
            {
                transc.Rollback();
                throw;
            }
            string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(idProcesso.ToString());
            Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript);
        }

        protected void gridConsultas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "selecionar")
            {
                lblErro.Visible = false;
                //define a consulta sendo utilizada
                Session[CONSULTA] = e.CommandArgument.ToString();
                
                //valida se já existe um processo do tipo para a consulta selecionada
                GnClassificacaoCDL classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(int.Parse(Session[CLASSIFICACAO].ToString()));
                CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(int.Parse(Session[CONSULTA].ToString()));
                GnProcessoCDL processo;
                processo = Singleton<GnProcessoBLL>.Instance.pesquisaProjetoConsulta(consulta, classificacao.TipoProcesso);

                if (processo != null)
                {
                    Session.Remove(CONSULTA);
                    //lblErro.Text = "Já existe um processo de autorização ambiental aberto para a consulta selecionada.";
                    DevExpressMessage.ShowMessage("Já existe um processo de autorização ambiental aberto para a consulta selecionada.");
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

            //GnClassificacaoCDL classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(int.Parse(Session[CLASSIFICACAO].ToString()));

            if (consulta != null)
            {
                DetalhesProcesso1.preencherUsandoconsulta(consulta, consulta.Sefaz.IdRequerente);
                DetalhesProcesso1.TipoProcesso = "Autorização Ambiental";
            }
            else
            {
                DetalhesProcesso1.preencherSemConsulta((int)Session["ssIdImovelProjeto"], (int)Session["ssIdRequerenteProjeto"]);
            }

            ListaDocumentosRequeridos1.Consemas.Clear();

            if (consulta != null)
            {
                foreach (CaConsultaAtivFaemaCDL ativFaema in consulta.AtividadesFaema)
                    if (ativFaema.Consema != null)
                        ListaDocumentosRequeridos1.Consemas.Add(ativFaema.Consema);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["Aua"]);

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

            IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["Aua"]);
            if (normasTipoProcesso != null)
                foreach (GnNormaCDL norma in normasTipoProcesso)
                    ListaDocumentosRequeridos1.Normas.Add(norma);
            
            ListaDocumentosRequeridos1.preencheTabelaDocumentos();
        }

        protected void linkVoltarConsulta_Click(object sender, EventArgs e)
        {
            if (Session[CONSULTA] != null)
                Session.Remove(CONSULTA);

            //mvConsulta.SetActiveView(viewLocalizarConsulta);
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

                Label lbl = (Label)e.Row.FindControl("lblEndereco");
                lbl.Text = localizacao;
            }
        }

        protected void viewDetalhes_Activate(object sender, EventArgs e)
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            if (Session["ssConsultaLicenca"] == null)
            {
                DetalhesProcesso1.TipoProcesso = "Autorização Ambiental";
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
                //normas do tipo do processo
                IList<GnNormaCDL> normasTipoProcesso = Singleton<GnNormaTipoProcessoBLL>.Instance.normasTipoProcesso(confLicencas["Aua"]);
                if (normasTipoProcesso != null)
                    foreach (GnNormaCDL norma in normasTipoProcesso)
                        ListaDocumentosRequeridos1.Normas.Add(norma);

                ListaDocumentosRequeridos1.TiposProcesso.Clear();
                ListaDocumentosRequeridos1.TiposProcesso.Add(confLicencas["Aua"]);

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
