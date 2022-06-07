using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.Util;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.SiatuWeb;
using FEESC.Framework.CooliteTool.MessageFactory;

namespace FEESC.Web.App.Pages.Siatu.Imobiliario.ConsultaImovel
{
    public partial class DadosImovel : System.Web.UI.Page
    {

        private ViImovelCDL SessionImovel
        {
            get { return Session["OBJ_IMOVEL"] == null ? null : (ViImovelCDL)Session["OBJ_IMOVEL"]; }
            //set { Session["OBJ_IMOVEL"] = value; }
        }

        private ViLoteCDL SessionLote
        {
            get { return Session["OBJ_LOTE"] == null ? null : (ViLoteCDL)Session["OBJ_LOTE"]; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (SessionImovel == null)
                    Response.Redirect("ConsultaImovel.aspx");

                TabContainerImovel.ActiveTabIndex = 0;
                PanelProprietarios.Visible = false;
                PanelIsencoes.Visible = false;
                PanelMsgProprietarios.Visible = false;
                PanelMsgIsencoes.Visible = false;
                if (Page.User.Identity.IsAuthenticated)
                {
                    // Libera visualizacao de Proprietarios e Isencoes somente para Proprietario do imovel
                    ViPessoaTodasCDL pes = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                    if (pes != null)
                    {
                        if (Singleton<ImovelProprietarioBLL>.Instance.EhProprietario(pes.Id, SessionImovel.Id))
                        {
                            PanelProprietarios.Visible = true;
                            PanelIsencoes.Visible = true;
                        }
                        else
                        {
                            PanelMsgProprietarios.Visible = true;
                            PanelMsgIsencoes.Visible = true;
                        }

                        // Libera alteracao do Nro registro do imovel somente para Registros de Imoveis (SW_PESSOA_REGISTRO_IMOVEL)
                        if (Singleton<FEESC.Model.BLL.SiatuWeb.SwPessoaRegistroImovelBLL>.Instance.PessoaRegistroImovelExiste(pes.Id))
                            btnAlterar.Visible = true;
                    }
                    else
                    {
                        PanelMsgProprietarios.Visible = true;
                        PanelMsgIsencoes.Visible = true;
                    }
                }

                tbNumeroCadastroTop.Text = SessionImovel.NumeroCadastro.ToString();

                // Dados Lote
                tbAreaTerreno.Text = SessionLote.AreaTerreno.ToString("#0.##");
                tbAreaTestadaPrinc.Text = SessionLote.TestadaPrincipal.ToString("#0.##");
                tbPercAreaUrbana.Text = SessionLote.PercentualAreaUrbana.ToString("#0.00");
                tbPercAreaRural.Text = SessionLote.PercentualAreaRural.ToString("#0.00");
                tbZonaFiscal.Text = SessionLote.ZonaFiscal.ToString();
                tbSetorFiscal.Text = SessionLote.Setor.ToString();
                tbTipoInsercao.Text = SessionLote.TipoInsercao;
                tbCalcadas.Text = SessionLote.LoteCalcada;
                tbOcupacao.Text = SessionLote.TipoOcupacao;
                tbLimites.Text = SessionLote.Limite;
                tbIrregularidades.Text = SessionLote.Irregularidade;

                if (SessionLote.LogradouroTestada1 != null)
                {
                    tbLogradouro1.Text = SessionLote.LogradouroTestada1.Descricao;
                    tbMedidaTestada1.Text = SessionLote.TestadaPrincipal.ToString();
                }
                if (SessionLote.LogradouroTestada2 != null)
                {
                    tbLogradouro2.Text = SessionLote.LogradouroTestada2.Descricao;
                    tbMedidaTestada2.Text = SessionLote.MedidaTestada2.ToString();
                }
                if (SessionLote.LogradouroTestada3 != null)
                {
                    tbLogradouro3.Text = SessionLote.LogradouroTestada3.Descricao;
                    tbMedidaTestada3.Text = SessionLote.MedidaTestada3.ToString();
                }
                if (SessionLote.LogradouroTestada4 != null)
                {
                    tbLogradouro4.Text = SessionLote.LogradouroTestada4.Descricao;
                    tbMedidaTestada4.Text = SessionLote.MedidaTestada4.ToString();
                }

                // Loteamento
                tbNumeroLoteamento.Text = SessionLote.CodigoLoteamento;
                tbLoteamNome.Text = SessionLote.Loteamento;
                tbLoteamQuadra.Text = SessionLote.LoteamentoQuadra.ToString();
                tbLoteamLote.Text = SessionLote.LoteamentoLote.ToString();

                // Desmembramento
                tbDesmembNumero.Text = SessionLote.NumDesmembramento;

                tbCaractSituacao.Text = SessionLote.Situacao;
                tbCaractPedologia.Text = SessionLote.Pedologia;
                tbCaractTopografia.Text = SessionLote.Topografia;
                tbCaractGeometria.Text = SessionLote.Geometria;
                tbCaractCotaInundacao.Text = SessionLote.QuotaInundacao;
                tbCaractCalcada.Text = SessionLote.Calcada;

                // Dados Imovel
                tbNumeroCadastro.Text = SessionImovel.NumeroCadastro.ToString();
                tbInscricaoCadastral.Text = SessionImovel.InscricaoCadastral;
                if (SessionImovel.DataCadastro == null)
                    tbDataCadastro.Text = "";
                else
                    tbDataCadastro.Text = ((DateTime)SessionImovel.DataCadastro).ToString("dd/MM/yyyy");
                tbPatrimonio.Text = SessionImovel.Patrimonio;

                // Dados Cartorio
                tbMatriculaRI.Text = SessionImovel.MatriculaCartorio;
                if (String.IsNullOrEmpty(SessionImovel.CpfCnpjCartorio))
                    tbCpfCnpjRI.Text = "";
                else
                    tbCpfCnpjRI.Text = FormatacaoUtil.FormataCpfCnpj(SessionImovel.CpfCnpjCartorio);
                tbNomeRI.Text = SessionImovel.Cartorio;

                // Imobiliaria
                tbNomeImobiliaria.Text = SessionImovel.Imobiliaria;
                if (String.IsNullOrEmpty(SessionImovel.CpfCnpjImobiliaria))
                    tbCpfCnpjImobiliaria.Text = "";
                else
                    tbCpfCnpjImobiliaria.Text = FormatacaoUtil.FormataCpfCnpj(SessionImovel.CpfCnpjImobiliaria);

                // Condominio
                tbCondomNome.Text = SessionImovel.NomeCondominio;
                tbCondomBlocos.Text = SessionImovel.NumeroBlocos.ToString();

                // Proprietario de Fato
                tbCpfCnpjPropFato.Text = FormatacaoUtil.FormataCpfCnpj(SessionImovel.CpfCnpjProprietarioFato);
                tbNomePropFato.Text = SessionImovel.ProprietarioFato;

                // Endereço Fisico
                tbLogradouro.Text = SessionImovel.LogradouroImovel;
                tbNumero.Text = SessionImovel.NumeroImovel;
                tbComplemento.Text = SessionImovel.ComplementoImovel;
                tbBairro.Text = SessionImovel.BairroImovel;
                tbCEP.Text = FormatacaoUtil.FormataCEP(SessionImovel.CepImovel);
                tbCaixaPostal.Text = SessionImovel.CaixaPostalImovel;
                tbMunicipio.Text = SessionImovel.CidadeImovel;
                tbUF.Text = SessionImovel.UfImovel;

                // Endereço Correspondencia
                tbLogradouroCor.Text = SessionImovel.LogradouroEntrega;
                tbNumeroCor.Text = SessionImovel.NumeroEntrega;
                tbComplementoCor.Text = SessionImovel.ComplementoEntrega;
                tbBairroCor.Text = SessionImovel.BairroEntrega;
                tbCEPCor.Text = FormatacaoUtil.FormataCEP(SessionImovel.CepEntrega);
                tbCaixaPostalCor.Text = SessionImovel.CaixaPostalEntrega;
                tbMunicipioCor.Text = SessionImovel.CidadeEntrega;
                tbUFCor.Text = SessionImovel.UfEntrega;

                HFIdImovel.Value = SessionImovel.Id.ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            MultiViewUnidades.ActiveViewIndex = 0;
        }

        protected void GridViewImovelUnidades_SelectedIndexChanged(object sender, EventArgs e)
        {
            ViImovelUnidadeCDL unid = Singleton<ViImovelUnidadeBLL>.Instance.SelectByKey(GridViewImovelUnidades.SelectedValue);

            tbUnidadeAvaliacao.Text = unid.UnidadeAvaliacao.ToString();

            tbAnoConstrucao.Text = unid.AnoConstrucao.ToString();
            tbAnoReforma.Text = unid.AnoUltimaReforma.ToString();
            tbNroProjeto.Text = unid.NumeroProjeto.ToString();

            tbTipologiaUnid.Text = unid.Tipologia;
            tbTipoUsoUnid.Text = unid.TipoUso;
            tbOcupacaoUnid.Text = unid.Ocupacao;

            tbRegimeUtilizacao.Text = unid.RegimeUtilizacao;
            tbLocalizacao.Text = unid.Localizacao;
            tbLocalizacaoUnidadeLote.Text = unid.LocalizacaoUnidadeLote;
            //tbCaracteristicasEdificacao.Text = unid.;
            tbDisposicao.Text = unid.Disposicao;
            tbEstadoConservacao.Text = unid.EstadoConservacao;
            tbSituacaoUnid.Text = unid.SituacaoAvaliacao;

            tbPavimNroTotal.Text = unid.PavNumeroTotal.ToString();
            tbPavimNroUnidade.Text = unid.PavNumeroUnidade.ToString();
            tbPavimLocalizacao.Text = unid.PavNumeroLocalizacaoUnid.ToString();

            tbNroHidrometroSAMAE.Text = unid.NumeroHidrometroSAMAE;
            tbNroContadorCELESC.Text = unid.NumeroContadorCELESC;

            tbAreaTributavel.Text = unid.AreaConstruida.ToString();
            tbAreaReal.Text = unid.AreaReal.ToString();
            tbFracaoIdeal.Text = unid.FracaoIdeal.ToString();

            tbPinturaExterna.Text = unid.PinturaExterna;
            tbCobertura.Text = unid.Cobertura;
            tbMaterialPredominante.Text = unid.MaterialPredominante;
            tbEstrutura.Text = unid.Estrutura;
            tbEsquadrias.Text = unid.Esquadrias;
            tbRevestimentoExterno.Text = unid.RevestimentoExterno;

            HFIdImovelUnidade.Value = GridViewImovelUnidades.SelectedValue.ToString();

            MultiViewUnidades.ActiveViewIndex = 1;
        }

        protected void TabContainerImovel_ActiveTabChanged(object sender, EventArgs e)
        {
            // Guias Proprietários e Isenções liberadas somente para o proprietário do imóvel
            if (TabContainerImovel.ActiveTabIndex == 4 || TabContainerImovel.ActiveTabIndex == 5)
            {
                if (!Page.User.Identity.IsAuthenticated)
                    Response.Redirect("~/PageLogin.aspx?ReturnUrl=" + Request.AppRelativeCurrentExecutionFilePath);
            }

            // Guia Mobiliário, coluna CNPJ liberada somente para o proprietário do imóvel
            GridPanelMobiliario.ColumnModel.Columns[2].Hidden = true;
            if (TabContainerImovel.ActiveTabIndex == 6 && Page.User.Identity.IsAuthenticated)
            {
                ViPessoaTodasCDL pes = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (Singleton<ImovelProprietarioBLL>.Instance.EhProprietario(pes.Id, SessionImovel.Id))
                    GridPanelMobiliario.ColumnModel.Columns[2].Hidden = false;
            }
        }

        protected void GridViewHabitese_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string vData = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DataHabitese"));
                vData = String.Format("{0:d}", Convert.ToDateTime(vData));
                e.Row.Cells[0].Text = vData;
            }
        }

        protected void btGoogleMaps_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "OpenConsultaCND", "gm = window.open('ShowGoogleMap.aspx','_blank','width=600, height=500')", true);
        }

        protected void btnRelImovel_Click(object sender, EventArgs e)
        {
            if (SessionImovel != null)
                Response.Redirect("~/Pages/Siatu/Imobiliario/ConsultaImovel/RelConsultaImovel.aspx?ID=" + SessionImovel.Id.ToString());
        }

        protected void btnAlterar_Click(object sender, EventArgs e)
        {
            ViPessoaTodasCDL pes = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            TabContainerImovel.ActiveTab = TabPanel1;
            tbMatriculaRI.Focus();
            tbMatriculaRI.ReadOnly = false;
            tbCpfCnpjRI.Text = pes.CpfCnpjFormatado;
            tbNomeRI.Text = pes.Nome;

            SalvarCancelarVisible(true);
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            ViPessoaTodasCDL pes = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (Singleton<SwPessoaRegistroImovelBLL>.Instance.PessoaRegistroImovelExiste(pes.Id))
            {
                try
                {
                    Singleton<SwPessoaRegistroImovelBLL>.Instance.UpdateMatriculaRegistroImovel(
                        SessionImovel.Id, pes.Id, tbMatriculaRI.Text);
                    SalvarCancelarVisible(false);
                    CooliteMsg.ShowMessageErro("Dados alterados com sucesso.");
                }
                catch
                {
                    CooliteMsg.ShowMessageErro("Ocorreu um problema ao alterar os dados.");
                }
            }
            else
                CooliteMsg.ShowMessageErro("Usuário não autorizado.");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            tbMatriculaRI.Text = SessionImovel.MatriculaCartorio;
            if (String.IsNullOrEmpty(SessionImovel.CpfCnpjCartorio))
                tbCpfCnpjRI.Text = "";
            else
                tbCpfCnpjRI.Text = FormatacaoUtil.FormataCpfCnpj(SessionImovel.CpfCnpjCartorio);
            tbNomeRI.Text = SessionImovel.Cartorio;
            tbMatriculaRI.ReadOnly = true;
            SalvarCancelarVisible(false);
        }

        private void SalvarCancelarVisible(Boolean value)
        {
            btnAlterar.Visible = !value;
            btnSalvar.Visible = value;
            btnCancelar.Visible = value;
        }
    }
}
