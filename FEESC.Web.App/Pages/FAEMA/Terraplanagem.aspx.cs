using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.DAL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.Text;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using NHibernate.Criterion;
using FEESC.Model.CDL.Visa;
using System.Configuration;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class Terraplanagem : System.Web.UI.Page
    {
        private const string ID_IMOVEL = "CorteVegetacao_IdImovel";
        private const string ID_LOTE = "CorteVegetacao_IdLote";
        private const string LOGRADOURO_RURAL = "CorteVegetacao_Logradouro_Rural";
        private const string COMPLEMENTO_RURAL = "CorteVegetacao_Complemento_Rural";
        private const string AREA_TERRAPLANAGEM = "CorteVegetacao_AreaCorte";
        private const string AREA_IMOVEL_RURAL = "CorteVegetacao_AreaImovelRural";
        private const string FINALIDADES = "CorteVegetacao_Finalidades";
        private const string DESCRICAO_FINALIDADE_OUTROS = "CorteVegetacao_DescricaoFinalidadeOutro";
        private const string DETALHES_PROCESSO = "CorteVegetacao_DetalhesProcesso";
        private const string ZONA = "CorteVegetacao_ZONA";
        private const string VALOR_TAXA = "CorteVegetacao_ValorTaxa";
        private const string IMOVEL_PERTENCE_PESSOA_LOGADA = "CorteVegetacao_ImovelPertencePessoaLogada";
        private const string NUMERO_INCRA = "CorteVegetacao_NumeroINCRA";
        private const string PROCESSO_PAI = "CorteVegetacao_ProcessoPai";

        private const int FINALIDADE_OUTROS = 4;
        private const int TIPO_PROCESSO_TERRAPLANAGEM = 224;
        private const int CLASSIFICACAO_TERRAPLANAGEM = 8;

        private const int TIPO_PROCESSO_CORTE_VEGETACAO = 168;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LimparSessao();

                if (Request.QueryString["processoPai"] != null)
                {
                    int idProcessoPai = int.Parse(Request.QueryString["processoPai"].ToString());

                    Session[PROCESSO_PAI] = idProcessoPai;

                    GnProcessoCDL processoPai =
                        Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcessoPai);

                    if (Singleton<GnProcessoDerivadoBLL>.Instance.existeProjetoDerivado(idProcessoPai, (int)TIPO_PROCESSO_TERRAPLANAGEM))
                    {
                        mostrarMensagemErroProcessoDerivado();
                        return;
                    }

                    if (processoPai.IdimovelSiatu != null)
                    {
                        selecionarImovel(processoPai.IdimovelSiatu.Value);
                        mvLocalizacaoImovel.SetActiveView(viewDetalhesImovel);
                    }
                    else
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
                            pcLocalizacao.ShowTabs = false;
                            rbUrbana.Enabled = false;
                            rbRural.Checked = true;
                            rbRural.Enabled = false;
                            rbRural_CheckedChanged(rbRural, new EventArgs());
                        }
                    }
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
                Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(TIPO_PROCESSO_TERRAPLANAGEM);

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

            lblErroProcDerivado_tipo.Text = tipoProcessoDerivado.AssuntoErp.Assunto;

            mvAberturaDetalhes.SetActiveView(viewErro);
            pnlErroProcessoDerivadoJaExistente.Visible = true;
        }

        private void LimparSessao()
        {
            Session.Remove(ID_IMOVEL);
            Session.Remove(ID_LOTE);
            Session.Remove(LOGRADOURO_RURAL);
            Session.Remove(COMPLEMENTO_RURAL);
            Session.Remove(AREA_TERRAPLANAGEM);
            Session.Remove(AREA_IMOVEL_RURAL);
            Session.Remove(FINALIDADES);
            Session.Remove(DESCRICAO_FINALIDADE_OUTROS);
            Session.Remove(DETALHES_PROCESSO);
            Session.Remove(ZONA);
            Session.Remove(VALOR_TAXA);
            Session.Remove(IMOVEL_PERTENCE_PESSOA_LOGADA);
            Session.Remove(NUMERO_INCRA);
            Session.Remove(PROCESSO_PAI);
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

        protected void comboBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            listaLogradourosBairroSelecionado();
        }

        protected void gridResultadoPesquisaImoveis_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "selecionar")
            {
                selecionarImovel(int.Parse(e.CommandArgument.ToString()));
                mvLocalizacaoImovel.SetActiveView(viewDetalhesImovel);
                Session[ZONA] = "U";
                Session[ID_IMOVEL] = int.Parse(e.CommandArgument.ToString());

                //indica que o imóvel não pertence a pessoa logada
                Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = false;
            }
        }

        private void selecionarImovel(int idImovel)
        {
            pnlRural.Visible = false;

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

            pnlAreaLote.Visible = true;
            lblAreaLote.Text = lote.AreaTerreno.ToString() + "m²";
            Session[ID_LOTE] = lote.Id;

            //txtArea.Text = lote.AreaTerreno.ToString();

            lblEndereco.Text = String.Format(
                "{0}, {1} - Bairro {2} - CEP {3}",
                imovel.LogradouroImovel,
                imovel.NumeroImovel,
                imovel.BairroImovel,
                imovel.CepImovel
                );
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
            Session[ZONA] = "R";

            //indica que o imovel não pertence a pessoa logada
            Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = false;
        }

        private void selecionarImovelRural()
        {
            pnlRural.Visible = true;

            StringBuilder sb = new StringBuilder();

            Session[ZONA] = "R";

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
                    CooliteMsg.ShowMessageAviso("Favor informar a área do imóvel rural.");
                    txtArea.Focus();
                    return;
                }
            }

            //área da terraplanagem
            if (double.Parse(txtArea.Text) > 0)
            {
                Session[AREA_TERRAPLANAGEM] = double.Parse(txtArea.Text);
            }
            else
            {
                CooliteMsg.ShowMessageAviso("Favor informar a área de corte.");
                txtArea.Focus();
                return;
            }

            //finalidades
            if (SelecionarFinalidades1.ListaFinalidades != null && SelecionarFinalidades1.ListaFinalidades.Count > 0)
            {
                Session[FINALIDADES] = SelecionarFinalidades1.ListaFinalidades;
            }
            else
            {
                CooliteMsg.ShowMessageAviso("Favor selecionar ao menos uma finalidade.");
                SelecionarFinalidades1.Focus();
                return;
            }

            //a área de terraplanagem não pode ser maior que a área do lote
            double areaLote = 0;
            double areaTerraplanagem = double.Parse(txtArea.Text);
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

            if (areaLote < areaTerraplanagem)
            {
                CooliteMsg.ShowMessageAviso("A área de terraplanagem não pode ser maior do que a área do imóvel.");
                return;
            }

            //Tudo validado!
            foreach (GnFinalidadeCDL finalidade in SelecionarFinalidades1.ListaFinalidades)
            {
                if (finalidade.Id == FINALIDADE_OUTROS)
                    pnlDescricaoFinalidade.Visible = true;
            }

            mvAberturaDetalhes.SetActiveView(viewDetalhesProcesso2);
        }

        protected void btProsseguir2_Click(object sender, EventArgs e)
        {
            GnClassificacaoCDL classificacao = Singleton<GnClassificacaoBLL>.Instance.SelectByKey(CLASSIFICACAO_TERRAPLANAGEM);
            double quantidade = double.Parse(Session[AREA_TERRAPLANAGEM].ToString());
            lblResumo_AreaTerraplanagem.Text = quantidade.ToString() + "m²";

            lblResumo_Endereco.Text = lblEndereco.Text;

            Session[DESCRICAO_FINALIDADE_OUTROS] = memoDescricaoFinalidade.Text;
            IList<GnFinalidadeCDL> finalidades = (IList<GnFinalidadeCDL>)Session[FINALIDADES];
            bool possuiFinalidadeOutros = false;
            StringBuilder sb = new StringBuilder();
            foreach (GnFinalidadeCDL finalidade in finalidades)
            {
                if (finalidade.Id == FINALIDADE_OUTROS)
                    possuiFinalidadeOutros = true;
                else
                    sb.AppendLine(finalidade.Descricao);
            }

            if (possuiFinalidadeOutros)
            {
                sb.AppendLine("Outros: " + Session[DESCRICAO_FINALIDADE_OUTROS]);
            }
            lblResumo_Finalidades.Text = sb.ToString();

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
            lblRequerente_cpfcnpj.Text = pessoa.CpfCnpj;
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
                        TIPO_PROCESSO_TERRAPLANAGEM,
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                        Singleton<GnClassificacaoBLL>.Instance.SelectByKey(CLASSIFICACAO_TERRAPLANAGEM),
                        (List<GnFinalidadeCDL>)Session[FINALIDADES],
                        Session[DETALHES_PROCESSO].ToString(),
                        trans
                    );
                GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);

                //gravar registro de processo derivado
                if (Session[PROCESSO_PAI] != null)
                {
                    GnProcessoDerivadoCDL processoDerivado;
                    if (!Singleton<GnProcessoDerivadoBLL>.Instance.existeSolicitacaoProjetoDerivado((int)Session[PROCESSO_PAI], TIPO_PROCESSO_TERRAPLANAGEM))
                    {
                        processoDerivado = new GnProcessoDerivadoCDL();
                    }
                    else
                    {
                        processoDerivado =
                            Singleton<GnProcessoDerivadoBLL>.Instance.SelectByProcessoOrigemTipo(
                                (int)Session[PROCESSO_PAI],
                                TIPO_PROCESSO_TERRAPLANAGEM
                            );
                    }
                    processoDerivado.GnProcessoOrigem =
                        Singleton<GnProcessoBLL>.Instance.SelectByKey((int)Session[PROCESSO_PAI]);
                    processoDerivado.GnProcessoDerivado = processo;
                    Singleton<GnProcessoDerivadoBLL>.Instance.InsertOrUpdate(processoDerivado);
                }

                //gravar os dados exclusivos de processos de corte de vegetação
                FmProcessoTerraplanagemCDL complementoProcesso = new FmProcessoTerraplanagemCDL();
                complementoProcesso.GnProcesso = processo;
                if (Session[ZONA].ToString() == "U")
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
                    complementoProcesso.AreaLote = lote.AreaTerreno;
                }
                else
                {
                    complementoProcesso.AreaLote = double.Parse(Session[AREA_IMOVEL_RURAL].ToString());
                    complementoProcesso.LogradouroRural = Session[LOGRADOURO_RURAL].ToString();
                    complementoProcesso.ComplementoRural = Session[COMPLEMENTO_RURAL].ToString();
                    complementoProcesso.NumeroIncra = Session[NUMERO_INCRA].ToString();
                }

                complementoProcesso.AreaSolicitada = Double.Parse(Session[AREA_TERRAPLANAGEM].ToString());


                if (Session[DESCRICAO_FINALIDADE_OUTROS].ToString() != "")
                {
                    complementoProcesso.DescricaoFinalidadeOutros = Session[DESCRICAO_FINALIDADE_OUTROS].ToString();
                }
                Singleton<FmProcessoTerraplanagemBLL>.Instance.Insert(complementoProcesso);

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
                Singleton<GnProcessoBLL>.Instance.gerarTaxaLicenciamentoGenericoSemConsulta(
                    processo,
                    valorLancamento,
                    processo.TipoProcesso,
                    "",
                    trans
                    );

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

        protected void rbRural_CheckedChanged(object sender, EventArgs e)
        {
            if (rbRural.Checked)
            {
                mvZonaImovel.SetActiveView(viewRural);
            }
        }

        protected void rbUrbana_CheckedChanged(object sender, EventArgs e)
        {
            if (rbUrbana.Checked)
            {
                mvZonaImovel.SetActiveView(viewUrbano);
            }
        }

        protected void linkLocalizarImovel_Click(object sender, EventArgs e)
        {
            pcLocalizacao.ActiveTabIndex = 1;
        }

        protected void gridResultadoPesquisaImoveis_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            pesquisaImovel();
            gridResultadoPesquisaImoveis.PageIndex = e.NewPageIndex;
            gridResultadoPesquisaImoveis.DataBind();
        }
    }
}
