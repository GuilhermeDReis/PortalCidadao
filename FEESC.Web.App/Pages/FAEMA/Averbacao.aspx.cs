using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Faema;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using NHibernate;
using System.Text;
using FEESC.Framework.DAL;
using NHibernate.Criterion;
using FEESC.Model.CDL;
using FEESC.Model.BLL;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class Averbacao : System.Web.UI.Page
    {
        private const string ID_IMOVEL = "Averbacao_IdImovel";
        private const string ID_LOTE = "Averbacao_IdLote";
        private const string LOGRADOURO_RURAL = "Averbacao_Logradouro_Rural";
        private const string COMPLEMENTO_RURAL = "Averbacao_Complemento_Rural";
        private const string AREA_AVERBACAO = "Averbacao_AreaCorte";
        private const string AREA_IMOVEL_RURAL = "Averbacao_AreaImovelRural";
        private const string FINALIDADES = "Averbacao_Finalidades";
        private const string DESCRICAO_FINALIDADE_OUTROS = "Averbacao_DescricaoFinalidadeOutro";
        private const string DETALHES_PROCESSO = "Averbacao_DetalhesProcesso";
        private const string ZONA = "Averbacao_ZONA";
        private const string VALOR_TAXA = "Averbacao_ValorTaxa";
        private const string IMOVEL_PERTENCE_PESSOA_LOGADA = "Averbacao_ImovelPertencePessoaLogada";
        private const string NUMERO_INCRA = "Averbacao_NumeroINCRA";
        private const string PEQUENO_PRODUTOR = "Averbacao_PequenoProdutor";
        private const string PROCESSO_PAI = "Averbacao_ProcessoPai";

        private const int FINALIDADE_OUTROS = 4;
        private const int TIPO_PROCESSO_AVERB_AREA_VERDE = 232;
        private const int TIPO_PROCESSO_AVERB_RES_LEGAL = 226;
        private const int CLASSIFICACAO_AVERB_AREA_VERDE = 11;
        private const int CLASSIFICACAO_AVERB_RES_LEGAL = 12;

        private const int AVERBACAO_AREA_VERDE = 1;
        private const int AVERBACAO_RESERVA_LEGAL = 2;

        private const string TIPO_AVERBACAO = "Averbacao_TipoAverbacao";
        private const string CLASSIFICACAO = "Averbacao_Classificacao";

        private const int TIPO_PROCESSO_CORTE_VEGETACAO = 168;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LimparSessao();

                //verifica qual o tipo de averbação
                if (Request.QueryString["tipoAverbacao"] != null)
                {
                    int tipoAverbacao = int.Parse(Request.QueryString["tipoAverbacao"].ToString());
                    if (tipoAverbacao == TIPO_PROCESSO_AVERB_AREA_VERDE || tipoAverbacao == TIPO_PROCESSO_AVERB_RES_LEGAL)
                    {
                        Session[TIPO_AVERBACAO] = tipoAverbacao;
                    }

                    if ((int)Session[TIPO_AVERBACAO] == TIPO_PROCESSO_AVERB_AREA_VERDE) //somente áreas urbanas
                    {
                        mvZonaImovel.SetActiveView(viewUrbano);
                        lblTitulo.Text = "Averbação de Área Verde".ToUpper();
                        lblTitulo2.Text = lblTitulo.Text;
                        pnlPequenoProdutor.Visible = false;
                        Session[CLASSIFICACAO] = CLASSIFICACAO_AVERB_AREA_VERDE;
                        pnlIsencaoTaxa.Visible = true;

                        if (Request.QueryString["processoPai"] != null)
                        {
                            int idProcessoPai = int.Parse(Request.QueryString["processoPai"]);
                            GnProcessoCDL processoPai =
                                Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcessoPai);

                            if (processoPai.IdimovelSiatu != null)
                            {
                                selecionarImovel(processoPai.IdimovelSiatu.Value);
                                mvLocalizacaoImovel.SetActiveView(viewDetalhesImovel);
                            }
                            else
                            {
                                //mostrar mensagem de que o processo de origem deve possuir um imóvel
                                mostrarMensagemErroTipoProcessoDerivado(TIPO_PROCESSO_AVERB_AREA_VERDE);
                            }
                        }
                    }
                    else if ((int)Session[TIPO_AVERBACAO] == TIPO_PROCESSO_AVERB_RES_LEGAL)
                    {
                        mvZonaImovel.SetActiveView(viewRural);
                        lblTitulo.Text = "Averbação de Reserva Legal".ToUpper();
                        lblTitulo2.Text = lblTitulo.Text;
                        pnlPequenoProdutor.Visible = true;
                        Session[CLASSIFICACAO] = CLASSIFICACAO_AVERB_RES_LEGAL;
                        pnlIsencaoTaxa.Visible = false;

                        if (Request.QueryString["processoPai"] != null)
                        {
                            int idProcessoPai = int.Parse(Request.QueryString["processoPai"]);
                            GnProcessoCDL processoPai =
                                Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcessoPai);

                            if (processoPai.IdimovelSiatu== null)
                            {

                                string logradouro;
                                string complemento;
                                string numeroIncra;
                                bool possuiInformacoesImovelRural =
                                    Singleton<GnProcessoDerivadoBLL>.Instance.recuperaDadosAreaRuralProcesso(
                                        processoPai.Id,
                                        out logradouro,
                                        out complemento,
                                        out numeroIncra
                                        );

                                if (possuiInformacoesImovelRural)
                                {
                                    txtImovelRural_Logradouro.Text = logradouro;
                                    txtImovelRural_NumeroINCRA.Text = numeroIncra;
                                    memoImovelRural_Complemento.Text = complemento;
                                    btImovelRural_OK_Click(btImovelRural_OK, new EventArgs());
                                }
                                else
                                {
                                    mvZonaImovel.SetActiveView(viewRural);
                                }
                            }
                            else
                            {
                                //mostrar mensagem que o imóvel de origem NÃO pode ter imóvel.
                                //Isso porque um projeto de averbação de área verde é em área rural.
                                mostrarMensagemErroTipoProcessoDerivado(TIPO_PROCESSO_AVERB_RES_LEGAL);
                            }
                        }
                    }

                    if (Request.QueryString["processoPai"] != null)
                    {
                        int idProcessoPai = int.Parse(Request.QueryString["processoPai"]);
                        Session[PROCESSO_PAI] = idProcessoPai;

                        GnProcessoCDL processoPai =
                               Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcessoPai);

                        if (Singleton<GnProcessoDerivadoBLL>.Instance.existeProjetoDerivado(idProcessoPai, (int)Session[TIPO_AVERBACAO]))
                        {
                            mostrarMensagemErroProcessoDerivado();
                            return;
                        }

                        //if (processoPai.Imovel != null)
                        //    selecionarImovel(processoPai.Imovel.Id);
                        //else
                        //    selecionarImovelRural();

                        //mvLocalizacaoImovel.SetActiveView(viewDetalhesImovel);
                    }
                    else
                    {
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
                    }
                }
                else
                {
                    Response.Redirect("Averbacao.aspx?tipoAverbacao=" + TIPO_PROCESSO_AVERB_RES_LEGAL);
                }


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

        private void mostrarMensagemErroProcessoDerivado()
        {
            SwFiscTipoProcessoCDL tipoProcessoDerivado =
                Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(int.Parse(Session[TIPO_AVERBACAO].ToString()));

            GnProcessoCDL processoOrigem =
                Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Request.QueryString["processoPai"]));

            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectProcessoByIdProcesso(processoOrigem.IdProcessoSiatu);

            lblErroProcDerivado_numero.Text =
                string.Format("{0:000}/{1:0000}",
                    proc.Numero,
                    proc.Exercicio
                    );
            string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(processoOrigem.Id.ToString());
            linkErroProcDerivado_procOrigem.NavigateUrl = "~/Pages/Faema/dadosLicenca.aspx?idProcesso=" + idProcessoCript;

            mvAberturaDetalhes.SetActiveView(viewErro);
            pnlErroProcessoDerivadoJaExistente.Visible = true;
        }

        private void mostrarMensagemErroTipoProcessoDerivado(int idTipoProcessoDerivado)
        {
            pnlErroProcessoDerivadoTipo.Visible = true;

            if (idTipoProcessoDerivado == TIPO_PROCESSO_AVERB_RES_LEGAL)
            {
                lblErroProcessoDerivadoTipo.Text = "O processo de Averbação de Reserva Legal não pode ser aberto com base no processo de origem " +
                                                   "pois este se trata de um processo para área urbana. É esperado que o processo de origem seja " +
                                                   "um processo para um imóvel em área rural." + Environment.NewLine +
                                                   "Para averbar uma área em uma zona urbana, opte por abrir um processo de Averbação de Área Verde.";
            }
            else
            {
                lblErroProcessoDerivadoTipo.Text = "O processo de Averbação de Área Verde não pode ser aberto com base no processo de origem " +
                                                   "pois este se trata de um processo para área rural. É esperado que o processo de origem seja " +
                                                   "um processo para um imóvel em área urbana." + Environment.NewLine +
                                                   "Para averbar uma área em uma zona rural, opte por abrir um processo de Averbação de Reserva Legal.";
            }
            mvAberturaDetalhes.SetActiveView(viewErro);

        }

        private void LimparSessao()
        {
            Session.Remove(ID_IMOVEL);
            Session.Remove(ID_LOTE);
            Session.Remove(LOGRADOURO_RURAL);
            Session.Remove(COMPLEMENTO_RURAL);
            Session.Remove(AREA_AVERBACAO);
            Session.Remove(AREA_IMOVEL_RURAL);
            Session.Remove(FINALIDADES);
            Session.Remove(DESCRICAO_FINALIDADE_OUTROS);
            Session.Remove(DETALHES_PROCESSO);
            Session.Remove(ZONA);
            Session.Remove(VALOR_TAXA);
            Session.Remove(IMOVEL_PERTENCE_PESSOA_LOGADA);
            Session.Remove(NUMERO_INCRA);
            Session.Remove(PEQUENO_PRODUTOR);
            Session.Remove(TIPO_AVERBACAO);
            Session.Remove(CLASSIFICACAO);
        }

        protected void gridImoveisPessoaLogada_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Selecionar")
            {
                selecionarImovel(int.Parse(e.CommandArgument.ToString()));
                mvLocalizacaoImovel.SetActiveView(viewDetalhesImovel);

                //indica que o imovel pertence a pessoa logada
                Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = true;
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

            //indica que o imovel não pertence a pessoa logada
            Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = false;
        }

        protected void btProsseguir_Click(object sender, EventArgs e)
        {
            //salvar na session os valores informados
            //área do imóvel rural
            if (Session[ZONA].ToString() == "R")
            {
                if (double.Parse(txtAreaImovelRural.Text) > 0)
                {
                    Session[AREA_IMOVEL_RURAL] = double.Parse(txtAreaImovelRural.Text);
                }
                else
                {
                    CooliteMsg.ShowMessageAviso("Favor informar a área do imóvel.");
                    txtArea.Focus();
                    return;
                }
            }

            //área da terraplanagem
            if (double.Parse(txtArea.Text) > 0)
            {
                Session[AREA_AVERBACAO] = double.Parse(txtArea.Text);
            }
            else
            {
                CooliteMsg.ShowMessageAviso("Favor informar a área de corte.");
                txtArea.Focus();
                return;
            }

            Session[PEQUENO_PRODUTOR] = chkPequenoProdutor.Checked;

            //a área de averbação não pode ser maior que a área do lote
            double areaLote = 0;
            double areaAverbacao = double.Parse(txtArea.Text);
            if (Session[ZONA].ToString() == "U")
            { //urbana
                ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(Session[ID_IMOVEL].ToString());
                ViLoteCDL lote;
                if (imovel.Unidade == "000")
                    lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovel.Id);
                else
                    lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovel.IdLote);

                areaLote = lote.AreaTerreno;
            }
            else //rural
            {
                areaLote = double.Parse(txtAreaImovelRural.Text);
            }

            if (areaLote < areaAverbacao)
            {
                CooliteMsg.ShowMessageAviso("A área de averbação não pode ser maior do que a área do imóvel.");
                return;
            }

            mvAberturaDetalhes.SetActiveView(viewDetalhesProcesso2);
        }

        protected void btProsseguir2_Click(object sender, EventArgs e)
        {
            int idClassificacao = (int)Session[CLASSIFICACAO];

            GnClassificacaoCDL classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(idClassificacao);
            double quantidade = double.Parse(Session[AREA_AVERBACAO].ToString());
            lblResumo_AreaTerraplanagem.Text = quantidade.ToString() + "m²";

            lblResumo_Endereco.Text = lblEndereco.Text;

            Session[DESCRICAO_FINALIDADE_OUTROS] = memoDescricaoFinalidade.Text;
            IList<GnFinalidadeCDL> finalidades = (IList<GnFinalidadeCDL>)Session[FINALIDADES];
            bool possuiFinalidadeOutros = false;           

            Session[DETALHES_PROCESSO] = memoDetalhesProcesso.Text;
            lblResumo_DetalhesProcesso.Text = Session[DETALHES_PROCESSO].ToString();

            double valorTaxa =
                Singleton<FmTabelaValorClassificacaoBLL>.Instance.getValorClassificacaoQuantidade(
                    classificacao,
                    quantidade
                );
            Session[VALOR_TAXA] = valorTaxa;
            lblResumo_Taxa.Text = valorTaxa.ToString();

            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            lblRequerente_cpfcnpj.Text = pessoa.CpfCnpjFormatado;
            lblRequerente_email.Text = pessoa.Email;
            lblRequerente_Nome.Text = pessoa.Nome;
            lblRequerente_telefone.Text = pessoa.Telefone;
            lblRequerente_endereco.Text = pessoa.EnderecoFisico.Endereco + ", " + pessoa.EnderecoFisico.Numero + " - " + pessoa.EnderecoFisico.Bairro;

            if (Session[ID_LOTE] != null)
            {
                int idLote = int.Parse(Session[ID_LOTE].ToString());
                ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idLote.ToString());
                lblResumo_IC.Text = imovel.InscricaoCadastral;
                ViLoteCDL lote = Singleton<ViLoteBLL>.Instance.SelectByKey(idLote);
                lblResumo_Area.Text = lote.AreaTerreno + "m²";
            }
            else
            {
                pnlResumoImovel.Visible = false;
            }

            if (Session[ZONA].ToString() == "U")
                pnlResumoPequenoProdutor.Visible = false;
            else
            {
                bool pequenoProdutor = (bool)Session[PEQUENO_PRODUTOR];
                lblResumo_Area.Text = Session[AREA_IMOVEL_RURAL].ToString() + "m²";
                pnlResumoPequenoProdutor.Visible = true;
                lblResumo_PequenoProdutor.Text = pequenoProdutor ? "Sim" : "Não";
                pnlMsgIsencaoPequenoProdutor.Visible = pequenoProdutor;

            }


            mvAberturaDetalhes.SetActiveView(viewResumoProcesso);
        }

        protected void btcriarProcesso_Click(object sender, EventArgs e)
        {
            ITransaction trans = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                int tipoProcesso = (int)Session[TIPO_AVERBACAO];
                int idProcesso =
                    Singleton<GnProcessoBLL>.Instance.inserirProcessoSemConsulta(
                        GnProcessoTipo.LicencaAmbiental,
                        tipoProcesso,
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                        Singleton<GnClassificacaoBLL>.Instance.SelectByKey((int)Session[CLASSIFICACAO]),
                        new List<GnFinalidadeCDL>(),
                        Session[DETALHES_PROCESSO].ToString(),
                        trans
                    );
                GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);

                //gravar registro de processo derivado
                if (Session[PROCESSO_PAI] != null)
                {
                    GnProcessoDerivadoCDL processoDerivado;
                    if (!Singleton<GnProcessoDerivadoBLL>.Instance.existeSolicitacaoProjetoDerivado((int)Session[PROCESSO_PAI], (int)Session[TIPO_AVERBACAO]))
                    {
                        processoDerivado = new GnProcessoDerivadoCDL();
                    }
                    else
                    {
                        processoDerivado =
                            Singleton<GnProcessoDerivadoBLL>.Instance.SelectByProcessoOrigemTipo(
                                (int)Session[PROCESSO_PAI],
                                (int)Session[TIPO_AVERBACAO]
                            );
                    }
                    processoDerivado.GnProcessoOrigem =
                        Singleton<GnProcessoBLL>.Instance.SelectByKey((int)Session[PROCESSO_PAI]);
                    processoDerivado.GnProcessoDerivado = processo;
                    Singleton<GnProcessoDerivadoBLL>.Instance.InsertOrUpdate(processoDerivado);
                }

                //gravar os dados exclusivos de processos de corte de vegetação
                FmProcessoAverbacaoCDL complementoProcesso = new FmProcessoAverbacaoCDL();
                complementoProcesso.GnProcesso = processo;
                if (tipoProcesso == TIPO_PROCESSO_AVERB_AREA_VERDE)
                {
                    ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(Session[ID_IMOVEL].ToString());
                    ViImovelCDL imovelLote;
                    ViLoteCDL lote;
                    if (imovel.Unidade != "000")
                    {
                        imovelLote = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(imovel.IdImovelLote.ToString());
                        lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovelLote.IdLote);
                    }
                    else
                    {
                        lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovel.Id);
                    }
                    processo.IdimovelSiatu = imovel.Id;
                    complementoProcesso.AreaImovel = lote.AreaTerreno;
                }
                else
                {
                    complementoProcesso.AreaImovel = double.Parse(Session[AREA_IMOVEL_RURAL].ToString());
                    complementoProcesso.LogradouroRural = Session[LOGRADOURO_RURAL].ToString();
                    complementoProcesso.ComplementoRural = Session[COMPLEMENTO_RURAL].ToString();
                    complementoProcesso.NumeroIncra = Session[NUMERO_INCRA].ToString();
                    complementoProcesso.PequenoProdutor = (bool)Session[PEQUENO_PRODUTOR];
                }

                complementoProcesso.AreaSolicitada = Double.Parse(Session[AREA_AVERBACAO].ToString());


                if (Session[DESCRICAO_FINALIDADE_OUTROS].ToString() != "")
                {
                    complementoProcesso.DescricaoFinalidadeOutros = Session[DESCRICAO_FINALIDADE_OUTROS].ToString();
                }
                Singleton<FmProcessoAverbacaoBLL>.Instance.Insert(complementoProcesso);
                Singleton<GnProcessoBLL>.Instance.Update(processo);

                //Serpa - NÃO é necessário, pois já adicionar no GnProcessoBLL.InserirProcessoSemConsulta()
                //List<GnFinalidadeCDL> finalidades = (List<GnFinalidadeCDL>)Session[FINALIDADES];
                //if (finalidades != null)
                //{
                //    foreach (GnFinalidadeCDL finalidade in finalidades)
                //    {
                //        GnFinalidadeProcessoCDL finalidadeProcesso = new GnFinalidadeProcessoCDL();
                //        finalidadeProcesso.Finalidade = finalidade;
                //        finalidadeProcesso.Processo = processo;
                //        Singleton<GnFinalidadeProcessoBLL>.Instance.Insert(finalidadeProcesso);
                //    }
                //}

                //gerar lançamento da taxa do corte
                double valorLancamento = (double)Session[VALOR_TAXA];
                /*Singleton<GnProcessoBLL>.Instance.gerarTaxaLicenciamentoGenericoSemConsulta(
                    processo,
                    valorLancamento,
                    processo.TipoProcesso,
                    "",
                    trans
                    );*/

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
                        //Singleton<GnProcessoBLL>.Instance.gerarLancamentoTaxasDiversas(processo, trans);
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

        private void selecionarImovel(int idImovel)
        {
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());
            Session[ZONA] = "U";
            Session[ID_IMOVEL] = idImovel;

            ViImovelCDL imovelLote;
            ViLoteCDL lote;

            if (imovel.Unidade != "000")
            {
                imovelLote = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(imovel.IdImovelLote.ToString());
                lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovelLote.IdLote);
            }
            else
            {
                imovelLote = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(imovel.Id.ToString());
                lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovelLote.IdLote);
            }

            //txtArea.Text = lote.AreaTerreno.ToString();

            //txtArea.Text = lote.AreaTerreno.ToString();
            txtAreaImovelRural.Text = lote.AreaTerreno.ToString();
            txtAreaImovelRural.Enabled = false;
            Session[ID_LOTE] = lote.Id;

            lblEndereco.Text = String.Format(
                "{0}, {1} - Bairro {2} - CEP {3}",
                imovel.LogradouroImovel,
                imovel.NumeroImovel,
                imovel.BairroImovel,
                imovel.CepImovel
                );
        }

        private void selecionarImovelRural()
        {
            Session[ZONA] = "R";

            StringBuilder sb = new StringBuilder();

            //if (Session[PROCESSO_PAI] != null)
            //{
            //    FmProcessoCorteVegetacaoCDL complementoProcessoPai =
            //        Singleton<FmProcessoCorteVegetacaoBLL>.Instance.SelectByIdGnProcesso(int.Parse(Session[PROCESSO_PAI].ToString()));

            //    sb.AppendLine("INCRA: " + complementoProcessoPai.NumeroINCRA);
            //    sb.AppendLine(complementoProcessoPai.LogradouroRural);
            //    sb.Append(complementoProcessoPai.ComplementoRural);
            //    lblEndereco.Text = sb.ToString();

            //    Session[COMPLEMENTO_RURAL] = complementoProcessoPai.ComplementoRural;
            //    Session[LOGRADOURO_RURAL] = complementoProcessoPai.LogradouroRural;
            //    Session[NUMERO_INCRA] = complementoProcessoPai.NumeroINCRA;
            //}
            //else
            //{
            sb.AppendLine("INCRA: " + txtImovelRural_NumeroINCRA.Text);
            sb.AppendLine(txtImovelRural_Logradouro.Text);
            sb.Append(memoImovelRural_Complemento.Text);
            lblEndereco.Text = sb.ToString();
            //}
        }

        protected void linkLocalizarImovel_Click(object sender, EventArgs e)
        {
            pcImovelUrbano.ActiveTabIndex = 1;
        }

        protected void gridResultadoPesquisaImoveis_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            pesquisaImovel();
            gridResultadoPesquisaImoveis.PageIndex = e.NewPageIndex;
            gridResultadoPesquisaImoveis.DataBind();
        }
    }
}
