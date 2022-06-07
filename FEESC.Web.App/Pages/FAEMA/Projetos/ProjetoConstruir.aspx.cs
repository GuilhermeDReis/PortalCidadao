using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Fluxo;
using FEESC.Framework;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Framework.DAL;
using NHibernate.Criterion;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.Text;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using DevExpress.Web;
using System.Data;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA.Projetos
{
    public partial class ProjetoConstruir : System.Web.UI.Page
    {
        public object GetValue(object obj)
        {
            if (obj == null)
                return 0;
            else
                return obj;
        }

        private const string ASSUNTO_SELECIONADO = "ProjetoConstruir_Assunto";
        private const string IMOVEL_PERTENCE_PESSOA_LOGADA = "ProjetoConstruir_ImovelPertencePessoaLogada";
        private const string ZONA = "ProjetoConstruir_Zona";
        private const string ID_LOTE = "ProjetoConstruir_Imovel";
        private const string LOGRADOURO_RURAL = "ProjetoConstruir_LogradouroRural";
        private const string COMPLEMENTO_RURAL = "ProjetoConstruir_ComplementoRural";
        private const string NUMERO_INCRA = "ProjetoConstruir_NumeroIncra";


        private IList<ViImovelCDL> ListaImovelConsulta
        {
            get { return Session["listaImovelConsulta"] == null ? null : (IList<ViImovelCDL>)Session["listaImovelConsulta"]; }
            set { Session["listaImovelConsulta"] = value; }
        }

        private CaConsultaConstruirCDL Consulta
        {
            get { return Session["consulta"] == null ? null : (CaConsultaConstruirCDL)Session["consulta"]; }
            set { Session["consulta"] = value; }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            int aparam = 0;// = 639;
            if (!IsPostBack)
            {
                if (aparam > 0)// this.Request.Params["ID_CONSULTA"] != null)
                {
                    Consulta = Singleton<CaConsultaConstruirBLL>.Instance.SelectByKey(aparam);//int.Parse(this.Request.Params["ID_CONSULTA"].ToString()));                    
                    MostraAssuntos();
                }
                else
                {
                    mvAberturaDetalhes.SetActiveView(viewConsultasAprovadas);
                    MostraAssuntos();
                    //listar os imóveis do usuário logado
                    GetEndereco();
                }
            }
        }

        private void GetEndereco()
        {
            IList<ViImovelCDL> listImoveisUsuario =
                Singleton<ViImovelBLL>.Instance.PesquisaImovel(
                    Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id
                    );

            gridImoveisPessoaLogada.DataSource = listImoveisUsuario;
            gridImoveisPessoaLogada.DataBind();
            gridImoveisPessoaLogada.Enabled = true;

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

        private void MostraAssuntos()
        {
            IList<SwFiscTipoProcessoCDL> listAssunto = Singleton<SwFiscTipoProcessoBLL>.Instance.GetTipoProcessosGrupo(241);
            if (listAssunto != null)
            {
                gridAssuntos1.DataSource = listAssunto;
                gridAssuntos1.DataBind();
            }
        }

        private void listaConsultas()
        {
            mvAberturaDetalhes.SetActiveView(viewConsultasAprovadas);
            IList<CaConsultaCDL> listConsultas = null;
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() != null)
            {
                listConsultas = Singleton<CaConsultaBLL>.Instance.GetCaConsultaConstruirPessoa(
                    Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            }

            gridConsultas1.DataSource = listConsultas;
            gridConsultas1.DataBind();
        }

        private void LimparSessao()
        {
            Session.Remove(ID_LOTE);
            Session.Remove(LOGRADOURO_RURAL);
            Session.Remove(COMPLEMENTO_RURAL);
            Session.Remove(ZONA);
            Session.Remove(IMOVEL_PERTENCE_PESSOA_LOGADA);
            Session.Remove(NUMERO_INCRA);
            Session.Remove(ASSUNTO_SELECIONADO);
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

        protected void gridTipoProjeto_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton linkAssunto = (LinkButton)e.Row.FindControl("linkAssunto");
                SwFiscTipoProcessoCDL assunto = (SwFiscTipoProcessoCDL)e.Row.DataItem;
                linkAssunto.Text = assunto.AssuntoErp.Assunto;
            }
        }

        protected void gridTipoProjeto_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["idConsulta"] != null)
                Consulta = Singleton<CaConsultaConstruirBLL>.Instance.SelectByKey(int.Parse(Session["idConsulta"].ToString()));
            Session[ASSUNTO_SELECIONADO] = int.Parse(e.CommandArgument.ToString());
            mvLocalizacaoImovel.SetActiveView(viewLocalizacaoImovel);
        }

        protected void gridClassificacoes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton link = (LinkButton)e.Row.FindControl("linkClassificacao");
                GnClassificacaoCDL classificacao = (GnClassificacaoCDL)e.Row.DataItem;
                link.Text = classificacao.Nome;
            }
        }

        protected void gridImoveisPessoaLogada_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Selecionar")
            {
                selecionarImovel(int.Parse(e.CommandArgument.ToString()));
                mvAberturaDetalhes.SetActiveView(viewResumoProcesso);

                //indica que o imovel pertence a pessoa logada
                Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = true;
                mostrarResumoProcesso();
            }
        }

        private void selecionarImovel(int idImovel)
        {
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());

            Session[ZONA] = "U";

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

            Session[ID_LOTE] = lote.Id;

            //lblEndereco.Text = String.Format(
            //    "{0}, {1} - Bairro {2} - CEP {3}",
            //    imovel.LogradouroImovel,
            //    imovel.NumeroImovel,
            //    imovel.BairroImovel,
            //    imovel.CepImovel
            //    );
        }

        protected void rbUrbana_CheckedChanged(object sender, EventArgs e)
        {
            if (rbUrbana.Checked)
            {
                mvZonaImovel.SetActiveView(viewUrbano);
            }
        }

        protected void rbRural_CheckedChanged(object sender, EventArgs e)
        {
            if (rbRural.Checked)
            {
                mvZonaImovel.SetActiveView(viewRural);
            }
        }

        protected void comboBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            listaLogradourosBairroSelecionado();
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

        protected void gridResultadoPesquisaImoveis_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            pesquisaImovel();
            gridResultadoPesquisaImoveis.PageIndex = e.NewPageIndex;
            gridResultadoPesquisaImoveis.DataBind();
        }

        protected void gridResultadoPesquisaImoveis_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "selecionar")
            {
                selecionarImovel(int.Parse(e.CommandArgument.ToString()));
                mvAberturaDetalhes.SetActiveView(viewResponsaveis);
                //                mvLocalizacaoImovel.SetActiveView(viewResumoProcesso);
                Session[ZONA] = "U";
                Session[ID_LOTE] = int.Parse(e.CommandArgument.ToString());

                //indica que o imóvel não pertence a pessoa logada
                Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = false;
                mostrarResumoProcesso();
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
            mvAberturaDetalhes.SetActiveView(viewResponsaveis);
            Session[ZONA] = "R";

            //indica que o imovel não pertence a pessoa logada
            Session[IMOVEL_PERTENCE_PESSOA_LOGADA] = false;
            mostrarResumoProcesso();
        }

        private void selecionarImovelRural()
        {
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
            //lblEndereco.Text = sb.ToString();
            //}
        }

        protected void linkLocalizarImovel_Click(object sender, EventArgs e)
        {
            pcLocalizacao.ActiveTabIndex = 1;
        }

        private void mostrarResumoProcesso()
        {
            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            lblRequerente_cpfcnpj.Text = pessoa.CpfCnpj;
            lblRequerente_email.Text = pessoa.Email;
            lblRequerente_Nome.Text = pessoa.Nome;
            lblRequerente_telefone.Text = pessoa.Telefone;
            if (pessoa.EnderecoFisico != null)
                lblRequerente_endereco.Text = pessoa.EnderecoFisico.Endereco + ", " + pessoa.EnderecoFisico.Numero + " - " + pessoa.EnderecoFisico.Bairro;
            else
                lblRequerente_endereco.Text = pessoa.EnderecoCorrespondencia.Endereco + ", " + pessoa.EnderecoCorrespondencia.Numero + " - " + pessoa.EnderecoCorrespondencia.Bairro;
            if (Consulta != null)
            {
                IList<ViImovelCDL> cl = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaImoveisConsulta(Consulta.Id);
                StringBuilder s = new StringBuilder();
                if (cl != null)
                {
                    string espaco = ", ";
                    foreach (ViImovelCDL v in cl)
                    {
                        lblResumo_Endereco.Visible = true;
                        lblResumo_IC.Visible = true;
                        lblResumo_Endereco.Visible = true;
                        lblResumo_Endereco.Text = string.Concat(v.LogradouroImovel, (v.NumeroImovel == null ? null : espaco), (v.NumeroImovel == null ? null : v.NumeroImovel), ", ", v.BairroImovel);
                        lblResumo_IC.Text = v.InscricaoCadastral;
                        lblResumo_Area.Text = string.Concat(v.AreaTerreno, "m²");                        
                        //s.Append(string.Concat(v.InscricaoCadastral, " - ", v.LogradouroImovel, ", ", (v.NumeroImovel == null ? null : v.NumeroImovel), ", ", v.AreaTerreno, "m²"));
                    }
                }
                else
                {
                    s.Append("Consulta com problema no endereço.");
                    lblResumo_Area.Text = s.ToString();
                    lblResumo_Endereco.Visible = false;
                    lblResumo_IC.Visible = false;
                    lblRequerente_endereco.Visible = false;
                }
            }
            else
            {
                lblResumo_Endereco.Visible = true;
                lblResumo_IC.Visible = true;

                if (Session[ID_LOTE] != null)
                {
                    int idLote = int.Parse(Session[ID_LOTE].ToString());
                    ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idLote.ToString());
                    lblResumo_IC.Text = imovel.InscricaoCadastral;
                    ViLoteCDL lote = Singleton<ViLoteBLL>.Instance.SelectByKey(idLote);
                    lblResumo_Area.Text = lote.AreaTerreno + "m²";
                }
                if (Session[ZONA].ToString() == "U")
                {
                    ViImovelCDL imovelProjeto = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(Session[ID_LOTE].ToString());
                    lblResumo_Endereco.Text = String.Format(
                        "{0}, {1} - Bairro {2} - CEP {3}",
                        imovelProjeto.LogradouroImovel,
                        imovelProjeto.NumeroImovel,
                        imovelProjeto.BairroImovel,
                        imovelProjeto.CepImovel
                        );
                    pnlResumoImovel.Visible = true;
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("INCRA: " + txtImovelRural_NumeroINCRA.Text);
                    sb.AppendLine(txtImovelRural_Logradouro.Text);
                    sb.Append(memoImovelRural_Complemento.Text);
                    lblResumo_Endereco.Text = sb.ToString();
                    pnlResumoImovel.Visible = false;
                }
            }
            SwFiscTipoProcessoCDL tipoProcesso =
                Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(
                    int.Parse(Session[ASSUNTO_SELECIONADO].ToString())
                );

            lblAssunto.Text = tipoProcesso.AssuntoErp.Assunto;
            IList<SwFiscDocTipoProcessoCDL> docs = Singleton<SwFiscDocTipoProcessoBLL>.Instance.GetDocumentoProcessoMapeado(tipoProcesso.Id);
            if (docs != null)
            {
                gridDocumentos.DataSource = docs;
                gridDocumentos.DataBind();
            }
        }

        protected void btcriarProcesso_Click(object sender, EventArgs e)
        {
            Singleton<GnProcessoBLL>.Instance.CurrentSession.Clear();
            ITransaction trans = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                GnProcessoCDL processo;
                int idProcesso;
                if (Consulta != null)
                {
                    idProcesso = Singleton<GnProcessoBLL>.Instance.inserirProcesso(
                        Singleton<CaConsultaBLL>.Instance.SelectByKey(Consulta.Id),
                        GnProcessoTipo.Normal,
                        int.Parse(Session[ASSUNTO_SELECIONADO].ToString()),
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                        new GnClassificacaoCDL(),
                        new List<GnFinalidadeCDL>(),
                        "PROJETO PARA CONSTRUIR COM CONSULTA PRÉVIA",
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                        0,
                        null,
                        null,
                        null,
                        null,
                        null,
                        trans);
                    processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);
                    IList<ViImovelCDL> cl = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaImoveisConsulta(Consulta.Id);
                    foreach (ViImovelCDL v in cl)
                    {
                        GnProcessoImovelCDL gi = new GnProcessoImovelCDL();
                        gi.GnProcesso = processo;
                        gi.IdImovel = v.IdImovel;
                    }
                }
                else
                {
                    idProcesso =
                        Singleton<GnProcessoBLL>.Instance.inserirProcessoSemConsulta(
                            GnProcessoTipo.Normal,
                            int.Parse(Session[ASSUNTO_SELECIONADO].ToString()),
                            Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                            new GnClassificacaoCDL(),
                            new List<GnFinalidadeCDL>(),
                            "",
                            trans
                        );
                    processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);
                    if (Session[ZONA].ToString() == "U")
                    {
                        ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(Session[ID_LOTE].ToString());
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
                        Singleton<GnProcessoBLL>.Instance.Update(processo);
                    }
                    else
                    {
                        //gravar os dados exclusivos de processos de corte de vegetação
                        GnProcessoConstruirCDL complementoProcesso = new GnProcessoConstruirCDL();
                        complementoProcesso.GnProcesso = processo;

                        complementoProcesso.LogradouroRural = Session[LOGRADOURO_RURAL].ToString();
                        complementoProcesso.ComplementoRural = Session[COMPLEMENTO_RURAL].ToString();
                        complementoProcesso.NumeroIncra = Session[NUMERO_INCRA].ToString();
                        Singleton<GnProcessoConstruirBLL>.Instance.Insert(complementoProcesso);
                    }
                }
                //preenche os responsáveis pelo projeto                    
                ProcessoCDL processoSiatu = Singleton<ProcessoBLL>.Instance.SelectProcessoByIdProcesso(processo.IdProcessoSiatu);
                processoSiatu.IdPessoaProprietImov = ProprietarioImovel.Pessoa.Id;
                processoSiatu.IdPessoaResponExecObra = ResponsavelTecnico.Pessoa.Id;
                processoSiatu.IdPessoa = GerenteProjeto.Pessoa.Id;
                Singleton<ProcessoBLL>.Instance.Update(processoSiatu);
                corrigirDocumentacaoConstruir(processo.Id);

                //gerar lançamento da taxa
                //double valorLancamento = (double)Session[VALOR_TAXA];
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

        private void corrigirDocumentacaoConstruir(int idProcesso)
        {
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);

            IList<SwFiscDocTipoProcessoCDL> docs = Singleton<SwFiscDocTipoProcessoBLL>.Instance.GetDocumentoProcessoMapeado(processo.TipoProcesso.Id);
            if (docs != null)
            {
                foreach (SwFiscDocTipoProcessoCDL doc in docs)
                {
                    if (doc.Fase != '0')
                    {
                        GnDocProcessoCDL docProcesso =
                            Singleton<GnDocProcessoBLL>.Instance.SelectByProcessoDocumento(processo, doc.Documento);
                        if (docProcesso != null)
                        {
                            Singleton<GnDocProcessoBLL>.Instance.Delete(docProcesso);
                        }
                    }
                }
            }
        }

        protected void btProsseguir2_Click(object sender, EventArgs e)
        {
            if (Consulta != null)
            {
                mostrarResumoProcesso();
                LicencasRequeridasProjeto1.Consulta = Consulta.Id;
                LicencasRequeridasProjeto1.ListarLPLILO = false;
                LicencasRequeridasProjeto1.listaLicencasRequeridas();
            }
            mvAberturaDetalhes.SetActiveView(viewResumoProcesso);
        }

        protected void viewLocalizacaoImovel_Activate(object sender, EventArgs e)
        {
            if (Consulta != null)
            {
                IList<ViImovelCDL> ListaImovelConsulta = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaImoveisConsulta(Consulta.Id);
                Singleton<ViImovelBLL>.Instance.PesquisaImovel(
                    Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                mvAberturaDetalhes.SetActiveView(viewResponsaveis);
            }
            else
            {
                pnlResultadoPesquisaImoveis.Visible = true;
                pnlImovelUrbano.Visible = true;
            }
        }

        protected void viewResponsaveis_Activate(object sender, EventArgs e)
        {
            if (Consulta != null)
            {
                ProprietarioImovel.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(Consulta.IdPessoa);
                ResponsavelTecnico.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(Consulta.IdPessoaContador);
                GerenteProjeto.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(Consulta.IdPessoa);
            }
        }

        protected void gridConsultas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "select")
                {
                    Session["idConsulta"] = e.CommandArgument.ToString();
                    mvLocalizacaoImovel.SetActiveView(viewTipoConstruir);
                }
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageAviso(ex.Message);
            }
        }

        protected void ASPxButton1_Click(object sender, EventArgs e)
        {
            mvAberturaDetalhes.SetActiveView(viewConsultasAprovadas);
        }

        protected void viewConsultasAprovadas_Activate(object sender, EventArgs e)
        {
            listaConsultas();
            MostraAssuntos();
            mvLocalizacaoImovel.SetActiveView(viewTipoConstruir);
        }

        /*        protected void gridAssuntos1_DetailRowExpandedChanged(object sender, DevExpress.Web.ASPxGridViewDetailRowEventArgs e)
                {
                    if (e.Expanded == true)
                    {
                        string x = gridAssuntos1.GetRowValues(e.VisibleIndex, "Id").ToString();
                        ASPxLabel labelDetail = (ASPxLabel)gridAssuntos1.FindDetailRowTemplateControl(e.VisibleIndex, "detalhesProcesso");
                        SwFiscTipoProcessoCDL tp = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(int.Parse(x));
                        if (tp != null)
                            labelDetail.Text = tp.OrientacaoPortal;
                        else labelDetail.Text = "Sem orientação cadastrada.";
                    }
                }
                */
        protected void gridAssuntos1_SelectionChanged(object sender, EventArgs e)
        {
            Session[ASSUNTO_SELECIONADO] = gridAssuntos1.GetSelectedFieldValues("Id")[0];
        }


        protected void btnProsseguir_Click(object sender, EventArgs e)
        {
            if (Session["idConsulta"] == null)
                CooliteMsg.ShowMessageAviso("Para prosseguir você deve selecionar uma consulta.");
            else
            {
                Consulta = Singleton<CaConsultaConstruirBLL>.Instance.SelectByKey(int.Parse(Session["idConsulta"].ToString()));
                if (Session[ASSUNTO_SELECIONADO] == null)
                    CooliteMsg.ShowMessageAviso("Favor selecionar o tipo do processo.");
                else
                    mvLocalizacaoImovel.SetActiveView(viewLocalizacaoImovel);
            }
        }

        protected void gridConsultas1_SelectionChanged(object sender, EventArgs e)
        {
            Session["idConsulta"] = gridConsultas1.GetSelectedFieldValues("Id")[0];
            mvLocalizacaoImovel.SetActiveView(viewTipoConstruir);
        }
    }
}
