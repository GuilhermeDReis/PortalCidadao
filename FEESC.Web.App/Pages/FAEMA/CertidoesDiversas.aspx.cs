using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.Text;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using NHibernate.Criterion;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class CertidoesDiversas : System.Web.UI.Page
    {
        private const string ID_IMOVEL = "CertidoesDiversas_IdImovel";
        private const string ID_LOTE = "CertidoesDiversas_IdLote";
        private const string LOGRADOURO_RURAL = "CertidoesDiversas_Logradouro_Rural";
        private const string COMPLEMENTO_RURAL = "CertidoesDiversas_Complemento_Rural";
        private const string CLASSIFICACAO = "CertidoesDiversas_Classificacao";
        private const string DETALHES_PROCESSO = "CertidoesDiversas_DetalhesProcesso";
        private const string ZONA = "CertidoesDiversas_ZONA";
        private const string VALOR_TAXA = "CertidoesDiversas_ValorTaxa";
        private const string NUMERO_INCRA = "CertidoesDiversas_NumeroINCRA";
        private const string IMOVEL_PERTENCE_PESSOA_LOGADA = "CertidoesDiversas_ImovelPertencePessoaLogada";
        private const string TIPO_PROCESSO_SELECIONADO = "CertidoesDiversas_TipoProcessoSelecionado";

        private const int TIPO_PROCESSO_CERTIDOES_DIVERSAS = 234;
        private const int TIPO_PROCESSO_DECLARACOES_DIVERSAS = 235;
        private const int DOCUMENTO_AUTORIZACAO_PROPRIETARIO = 412;
        private const int CONTRATO_COMPRA_VENDA = 404;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LimparSessao();

                if (Request.QueryString["tipo"] != null)
                {
                    if (Request.QueryString["tipo"].ToString() == "certidao")
                    {
                        Session[TIPO_PROCESSO_SELECIONADO] = TIPO_PROCESSO_CERTIDOES_DIVERSAS;
                        lblTitulo.Text = "Certidões diversas";
                        lblTitulo2.Text = lblTitulo.Text;
                    }
                    else
                    {
                        Session[TIPO_PROCESSO_SELECIONADO] = TIPO_PROCESSO_DECLARACOES_DIVERSAS;
                        lblTitulo.Text = "Declarações diversas";
                        lblTitulo2.Text = lblTitulo.Text;
                    }
                }
                else
                {
                    Response.Redirect("CertidoesDiversas.aspx?tipo=certidao");
                }

                //listar os imóveis do usuário logado
                IList<ViImovelCDL> listImoveisUsuario =
                    Singleton<ViImovelBLL>.Instance.PesquisaImovel(
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id
                        );
                gridImoveisPessoaLogada.DataSource = listImoveisUsuario;
                gridImoveisPessoaLogada.DataBind();

                //preencher o combo de bairro
                ICriteria criteria = Singleton<BairroBLL>.Instance.CreateCriteria();
                criteria.AddOrder(Order.Asc("Descricao"));
                IList<BairroCDL> listBairros = criteria.List<BairroCDL>();

                comboBairro.Items.Add(new ListItem("", "0"));

                foreach (BairroCDL bairro in listBairros)
                {
                    comboBairro.Items.Add(new ListItem(bairro.Descricao.ToString(), bairro.Id.ToString()));
                }

                listaLogradourosBairroSelecionado();

                //valor fixo
                Session[VALOR_TAXA] = 68.27;
            }
            else
            {
                if (SolicitacaoIsencao1.requerenteSolicitouIsencao)
                {
                    btcriarProcesso.Enabled = SolicitacaoIsencao1.requerenteAceitouTermo;
                }
                else
                {
                    btcriarProcesso.Enabled = true;
                }
            }
        }

        private void LimparSessao()
        {
            Session.Remove(ID_IMOVEL);
            Session.Remove(ID_LOTE);
            Session.Remove(LOGRADOURO_RURAL);
            Session.Remove(COMPLEMENTO_RURAL);
            Session.Remove(CLASSIFICACAO);
            Session.Remove(DETALHES_PROCESSO);
            Session.Remove(ZONA);
            Session.Remove(VALOR_TAXA);
            Session.Remove(NUMERO_INCRA);
            Session.Remove(IMOVEL_PERTENCE_PESSOA_LOGADA);
        }

        protected void gridImoveisPessoaLogada_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Selecionar")
            {
                selecionarImovel(int.Parse(e.CommandArgument.ToString()));
                mvLocalizacaoImovel.SetActiveView(viewDetalhesImovel);
                listaClassificacoes(2);
                Session[ZONA] = "U";
                Session[ID_IMOVEL] = int.Parse(e.CommandArgument.ToString());

                //indica que o imovel pertence a pessoa logada
                Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = true;
            }
        }

        /// <summary>
        /// Lista as classificações para a zona informada como parâmetro, 
        /// e também as classificações que são comuns as duas zonas
        /// </summary>
        /// <param name="zona">Informe 1 para rural, e 2 para urbana</param>
        private void listaClassificacoes(int zona)
        {
            IList<GnClassificacaoCDL> list = Singleton<GnClassificacaoBLL>.Instance.listaClassificacaoesZonaTipoProcesso(zona, (int)Session[TIPO_PROCESSO_SELECIONADO]);
            gridClassificacao.DataSource = list;
            gridClassificacao.DataBind();
            pnlGridClassificacao.Visible = true;
        }

        private void selecionarImovel(int idImovel)
        {
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());
            lblEndereco.Text =
                imovel.LogradouroImovel +
                (String.IsNullOrEmpty(imovel.NumeroImovel) ? "" : ", " + imovel.NumeroImovel) +
                " - " + imovel.BairroImovel +
                " - " + imovel.CepImovel;

            return;

            lblEndereco.Text = String.Format(
                "{0}, {1} - Bairro {2} - CEP {3}",
                imovel.LogradouroImovel,
                imovel.NumeroImovel,
                imovel.BairroImovel,
                imovel.CepImovel
                );
        }

        protected void linkLocalizarImovel_Click(object sender, EventArgs e)
        {
            pcLocalizacao.ActiveTabIndex = 1;
        }

        protected void rbUrbana_CheckedChanged(object sender, EventArgs e)
        {
            if (rbUrbana.Checked)
            {
                listaClassificacoes(2);
                mvZonaImovel.SetActiveView(viewUrbano);
            }
        }

        protected void rbRural_CheckedChanged(object sender, EventArgs e)
        {
            if (rbRural.Checked)
            {
                listaClassificacoes(1);
                mvZonaImovel.SetActiveView(viewRural);
            }
        }

        protected void comboBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            listaLogradourosBairroSelecionado();
        }

        private void listaLogradourosBairroSelecionado()
        {
            string bairro = comboBairro.SelectedValue;

            String SQLquery = @" SELECT DISTINCT L.*
                                    FROM SIATUBLU.LOGRADOURO L
                                    INNER JOIN SIATUBLU.VI_CARTO_ENDERECO E
                                          ON E.ID_LOGRADOURO = L.ID_LOGRADOURO
                                    WHERE E.ID_BAIRRO = " + bairro +
                                    " ORDER BY DESCRICAO";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(LogradouroCDL));

            //lista logradouros do bairro selecionado
            IList<LogradouroCDL> listLogradouros = query.List<LogradouroCDL>();

            comboLogradouro.Items.Clear();
            comboLogradouro.Items.Add(new ListItem("", "0"));
            foreach (LogradouroCDL logradouro in listLogradouros)
            {
                comboLogradouro.Items.Add(new ListItem(logradouro.Descricao, logradouro.Id.ToString()));
            }

            comboLogradouro.Enabled = true;
        }

        protected void btPesquisar_Click(object sender, EventArgs e)
        {
            pesquisaImovel();
        }

        private void pesquisaImovel()
        {
            string where = "";

            string SQLquery = @"select * from siatublu.vi_imovel
                                where ativo = 'SIM' ";
            if (!String.IsNullOrEmpty(comboBairro.SelectedValue) && comboBairro.SelectedValue != "0")
                where += " and id_bairro_imovel = " + comboBairro.SelectedValue;

            if (!String.IsNullOrEmpty(comboLogradouro.SelectedValue) && comboLogradouro.SelectedValue != "0")
                where += " and id_logradouro_imovel = " + comboLogradouro.SelectedValue;

            if (!String.IsNullOrEmpty(txtNumero.Text))
                where += " and numero_imovel = " + txtNumero.Text;

            if (!String.IsNullOrEmpty(txtCEP.Text) && txtCEP.Text != "     -")
                where += " and cep_imovel = '" + txtCEP.Text.Replace("-", "") + "'";

            if (!String.IsNullOrEmpty(txtIC.Text))
                where += " and trdsiq = '" + txtIC.Text + "'";

            where += " order by to_number(numero_imovel) ";

            SQLquery += where;

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViImovelCDL));

            IList<ViImovelCDL> listImoveis = query.List<ViImovelCDL>();

            gridResultadoPesquisaImoveis.DataSource = listImoveis;
            gridResultadoPesquisaImoveis.DataBind();
            pnlResultadoPesquisaImoveis.Visible = true;
        }

        protected void gridResultadoPesquisaImoveis_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "selecionar")
            {
                selecionarImovel(int.Parse(e.CommandArgument.ToString()));
                mvLocalizacaoImovel.SetActiveView(viewDetalhesImovel);
                listaClassificacoes(2);
                Session[ZONA] = "U";
                Session[ID_IMOVEL] = int.Parse(e.CommandArgument.ToString());

                ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(
                       e.CommandArgument.ToString());
                ViLoteCDL lote;
                if (imovel.Unidade == "000")
                {
                    lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovel.Id);
                }
                else
                {
                    ViImovelCDL imovelLote = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(imovel.IdImovelLote.ToString());
                    lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovelLote.IdLote);
                }
                Session[ID_LOTE] = lote.Id;

                //indica que o imóvel não pertence a pessoa logada
                Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = false;
            }
        }

        protected void gridResultadoPesquisaImoveis_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                ViImovelCDL imovel = (e.Row.DataItem as ViImovelCDL);

                Label lbl = (Label)e.Row.FindControl("lblLogradouro");

                lbl.Text = imovel.LogradouroImovel + (!string.IsNullOrEmpty(imovel.NumeroImovel) ? ", " + imovel.NumeroImovel : "");

                //int idImovel = (e.Row.DataItem as ViImovelCDL).Id;

                //ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectByKey(idImovel);

                //Label lbl = (Label)e.Row.FindControl("lblLogradouro");

                //lbl.Text = imovel.LogradouroImovel + (!string.IsNullOrEmpty(imovel.NumeroImovel) ? ", " + imovel.NumeroImovel : "");
            }
        }

        protected void btImovelRural_OK_Click(object sender, EventArgs e)
        {
            //gravar na sessão o endereço informado
            if (txtImovelRural_Logradouro.Text != "")
            {
                Session[LOGRADOURO_RURAL] = txtImovelRural_Logradouro.Text;
            }
            else
            {
                CooliteMsg.ShowMessageAviso("Favor informar o logradouro.");
                txtImovelRural_Logradouro.Focus();
                return;
            }

            if (memoImovelRural_Complemento.Text != "")
            {
                Session[COMPLEMENTO_RURAL] = memoImovelRural_Complemento.Text;
            }
            else
            {
                CooliteMsg.ShowMessageAviso("Favor informar mais detalhes da localização no campo \"Complemento\"");
                memoImovelRural_Complemento.Focus();
                return;
            }

            if (txtImovelRural_NumeroINCRA.Text != "")
            {
                Session[NUMERO_INCRA] = txtImovelRural_NumeroINCRA.Text;
            }
            else
            {
                CooliteMsg.ShowMessageAviso("Favor informar o número do INCRA.");
                txtImovelRural_NumeroINCRA.Focus();
                return;
            }

            selecionarImovelRural();
            mvLocalizacaoImovel.SetActiveView(viewDetalhesImovel);
            listaClassificacoes(1);
            Session[ZONA] = "R";

            //indica que o imovel não pertence a pessoa logada
            Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = false;
        }

        private void selecionarImovelRural()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("INCRA: " + txtImovelRural_NumeroINCRA.Text);
            sb.AppendLine(txtImovelRural_Logradouro.Text);
            sb.Append(memoImovelRural_Complemento.Text);
            lblEndereco.Text = sb.ToString();
        }

        protected void rbSelecionar_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;
            if (rb.Checked)
            {
                foreach (GridViewRow row in gridClassificacao.Rows)
                {
                    string clientId = (row.FindControl("rbSelecionar") as RadioButton).ClientID;
                    //if (rb.ClientID == clientId)
                    //{
                    //    HiddenField hfId = (HiddenField)row.FindControl("hfId");
                    //    GnClassificacaoCDL classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(int.Parse(hfId.Value));
                    //    if (classificacao.TipoCalculo == 1 && classificacao.Unidade == "UN")
                    //    {
                    //        pnlQuantidadeArvore.Visible = true;
                    //    }
                    //    else
                    //    {
                    //        pnlQuantidadeArvore.Visible = false;
                    //    }

                    //    if (classificacao != null)
                    //    {
                    //        string unidade = classificacao.Unidade == "M2" ? "m²" : "unidades(s)";
                    //        lblAreaCorte.Text = "Área do corte (" + unidade + "):";
                    //    }
                    //}
                }
            }
        }

        protected void linkDownloadNorma_Click(object sender, EventArgs e)
        {
            Session[CLASSIFICACAO] = null;
            foreach (GridViewRow row in gridClassificacao.Rows)
            {
                RadioButton rb = (RadioButton)row.FindControl("rbSelecionar");
                if (rb != null)
                {
                    if (rb.Checked)
                    {
                        HiddenField hf = (HiddenField)row.FindControl("hfId");
                        if (hf != null)
                        {
                            int idClassificacao = int.Parse(hf.Value);
                            Session[CLASSIFICACAO] = idClassificacao;
                        }
                    }
                }
            }

            if (Session[CLASSIFICACAO] == null)
            {
                CooliteMsg.ShowMessageAviso("Deve-se primeiro selecionar uma classificação na listagem acima.");
                return;
            }
            else
            {
                GnClassificacaoCDL classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(int.Parse(Session[CLASSIFICACAO].ToString()));
                IList<GnNormaCDL> list = Singleton<GnNormaClassificacaoBLL>.Instance.normasClassificacaoProcesso(classificacao);
                if (list.Count > 0)
                {
                    GnNormaCDL norma = list[0];
                    Singleton<GnNormaBLL>.Instance.downloadNorma(norma, Response);
                }
                else
                {
                    CooliteMsg.ShowMessageAviso("Não existe nenhuma norma vinculada a classificação selecionada.");
                }
            }
        }

        protected void btProsseguir_Click(object sender, EventArgs e)
        {
            //salvar na session os valores informados
            //classificacao
            Session[CLASSIFICACAO] = null;
            foreach (GridViewRow row in gridClassificacao.Rows)
            {
                RadioButton rb = (RadioButton)row.FindControl("rbSelecionar");
                if (rb != null)
                {
                    if (rb.Checked)
                    {
                        HiddenField hf = (HiddenField)row.FindControl("hfId");
                        if (hf != null)
                        {
                            int idClassificacao = int.Parse(hf.Value);
                            Session[CLASSIFICACAO] = idClassificacao;
                        }
                    }
                }
            }
            if (Session[CLASSIFICACAO] == null)
            {
                CooliteMsg.ShowMessageAviso("Favor selecionar uma classificação para a certidão/declaração.");
                gridClassificacao.Focus();
                return;
            }

            //Tudo validado!
            mvAberturaDetalhes.SetActiveView(viewDetalhesProcesso2);
        }

        protected void btProsseguir2_Click(object sender, EventArgs e)
        {
            GnClassificacaoCDL classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(Session[CLASSIFICACAO]);

            lblResumo_Endereco.Text = lblEndereco.Text;
            lblResumo_Classificacao.Text = classificacao.Nome;

            Session[DETALHES_PROCESSO] = memoDetalhesProcesso.Text;
            lblResumo_DetalhesProcesso.Text = Session[DETALHES_PROCESSO].ToString();

            //double valorTaxa =
            //    Singleton<FmTabelaValorClassificacaoBLL>.Instance.getValorClassificacaoQuantidade(
            //        classificacao,
            //        quantidade
            //    );
            //Session[VALOR_TAXA] = valorTaxa;
            double valorTaxa = (double)Session[VALOR_TAXA];
            lblResumo_Taxa.Text = valorTaxa.ToString();

            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            lblRequerente_cpfcnpj.Text = pessoa.CpfCnpj;
            lblRequerente_email.Text = pessoa.Email;
            lblRequerente_Nome.Text = pessoa.Nome;
            lblRequerente_telefone.Text = pessoa.Telefone;
            lblRequerente_endereco.Text =
                pessoa.EnderecoFisico.Endereco +
                (String.IsNullOrEmpty(pessoa.EnderecoFisico.Numero) ? "" : ", " + pessoa.EnderecoFisico.Numero) +
                " - " + pessoa.EnderecoFisico.Bairro;

            if (Session[ID_LOTE] != null)
            {
                int idLote = int.Parse(Session[ID_LOTE].ToString());
                ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idLote.ToString());
                lblResumo_IC.Text = imovel.InscricaoCadastral;
                //ViLoteCDL lote = Singleton<ViLoteBLL>.Instance.SelectByKey(idLote);
                //lblResumo_Area.Text = lote.AreaTerreno + "m²";
            }
            else
            {
                pnlResumoImovel.Visible = false;
            }

            mvAberturaDetalhes.SetActiveView(viewResumoProcesso);
        }

        protected void btcriarProcesso_Click(object sender, EventArgs e)
        {
            ITransaction trans = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                int idProcesso =
                    Singleton<GnProcessoBLL>.Instance.inserirProcessoSemConsulta(
                        GnProcessoTipo.LicencaAmbiental,
                        (int)Session[TIPO_PROCESSO_SELECIONADO],
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                        Singleton<GnClassificacaoBLL>.Instance.SelectByKey(Session[CLASSIFICACAO]),
                        new List<GnFinalidadeCDL>(),
                        Session[DETALHES_PROCESSO].ToString(),
                        trans
                    );
                GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);

                //gravar os dados exclusivos de processos de corte de vegetação
                FmProcessoDeclaracaoDiversaCDL complementoProcesso = new FmProcessoDeclaracaoDiversaCDL();
                complementoProcesso.GnProcesso = processo;
                if (Session[ZONA].ToString() == "U")
                {
                    ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(Session[ID_IMOVEL].ToString());
                    ViLoteCDL lote;
                    if (imovel.Unidade == "000")
                    {
                        lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovel.Id);
                    }
                    else
                    {
                        ViImovelCDL imovelLote = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(imovel.IdImovelLote.ToString());
                        lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovelLote.IdLote);
                    }
                    processo.IdimovelSiatu = imovel.Id;
                }
                else
                {
                    complementoProcesso.LogradouroRural = Session[LOGRADOURO_RURAL].ToString();
                    complementoProcesso.ComplementoRural = Session[COMPLEMENTO_RURAL].ToString();
                    complementoProcesso.NumeroIncra = Session[NUMERO_INCRA].ToString();
                }
                Singleton<FmProcessoDeclaracaoDiversaBLL>.Instance.Insert(complementoProcesso);
                //gerar lançamento da taxa
                double valorLancamento = (double)Session[VALOR_TAXA];
                //Singleton<GnProcessoBLL>.Instance.gerarTaxaLicenciamentoGenericoSemConsulta(
                //    processo,
                //    valorLancamento,
                //    processo.TipoProcesso,
                //    "",
                //    trans
                //    );
                //verificar se o tipo do processo exige taxa diversa
                SwFiscParamTipoProcessoCDL param = Singleton<SwFiscParamTipoProcessoBLL>.Instance.ParamByTipoProcesso(processo.TipoProcesso);
                if (param == null)
                {
                    throw new Exception("Não existe parametrização para o tipo de processo.");
                }
                else
                {
                    if (param.EmiteTxExpediente)
                    {
                        Singleton<GnProcessoBLL>.Instance.gerarLancamentoTaxasDiversas(processo, trans);
                    }
                }
                //solicitar isenção
                if (SolicitacaoIsencao1.requerenteSolicitouIsencao)
                {
                    if (SolicitacaoIsencao1.requerenteAceitouTermo)
                        SolicitacaoIsencao1.solicitarIsencaoProcesso(processo, trans);
                }
                trans.Commit();
                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(idProcesso.ToString());

                Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript);
            }
            catch (Exception ex)
            {
                if (trans.IsActive)
                    trans.Rollback();
                CooliteMsg.ShowMessageAviso("Ocorreu um problema ao abrir o processo: " + ex.Message);
            }
        }

        protected void gridResultadoPesquisaImoveis_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            pesquisaImovel();
            gridResultadoPesquisaImoveis.PageIndex = e.NewPageIndex;
            gridResultadoPesquisaImoveis.DataBind();
        }
    }
}
