using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.BLL;
using NHibernate;
using FEESC.Model.BLL.ERP;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;

namespace FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte
{
    public partial class ConclusaoLicenca : System.Web.UI.Page
    {
        private static string prevPage = String.Empty;

        TipoProcessoCDL _tipoProcesso;
        TipoProcessoCDL TipoProcesso
        {
            get
            {
                return _tipoProcesso ?? (_tipoProcesso = RetornarTipoProcessoASerAberto());
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.LicencaTrans == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                prevPage = Request.UrlReferrer.ToString();
            }

            IList<LicencaTransporteAtoCDL> atos;

            CarregarTipoProcesso();
            atos = CarregaAtosDaLicenca();
            //CarregarAtos(out atos);
            CarregarDocumentos(atos);
            CalcularValorTotalAtos(atos);
            CriarTextoIsencao();
        }

        TipoProcessoCDL RetornarTipoProcessoASerAberto()
        {
            return Master.GetTipoProcesso() != null ? Master.GetTipoProcesso() : Master.LicencaTrans.TipoProcesso;
        }

        private void CarregarTipoProcesso()
        {
            lbTipoProcesso.Text = "Tipo do processo: " + TipoProcesso.Nome;
            if (Master.LicencaTrans.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa)
            {
                ASPxLabelInfoFinal.Text = "Ao clicar em Concluir o sistema irá realizar a baixa do alvará sanitário com os seguintes dados:";
            }
            else if (Master.LicencaTrans.TipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_inclusao)
            {
                ASPxLabelInfoFinal.Text = "Ao clicar em Concluir o sistema irá incluir o(s) responsável(is) técnico(s) no alvará com os seguintes dados:";
            }
        }

        public bool SegundaVia()
        {
            return Request.Params["SegundaVia"] != null;
        }

        private IList<LicencaTransporteAtoCDL> CarregaAtosDaLicenca()
        {
            IList<LicencaTransporteAtoCDL> atosAlvara = Singleton<LicencaTransporteAtoBLL>.Instance.SelectLicencaTransporteAtos(Master.LicencaTrans.Id);
            gvAtividades.DataSource = atosAlvara;
            gvAtividades.DataBind();
            return atosAlvara ?? new List<LicencaTransporteAtoCDL>();
        }

        private void CarregarAtos(out IList<LicencaTransporteAtoCDL> atos)
        {
            var atosAlvara = Singleton<LicencaTransporteAtoBLL>.Instance.SelectLicencaTransporteAtos(Master.LicencaTrans.Id);
            gvAtividades.DataSource = atosAlvara;
            gvAtividades.DataBind();

            atos = atosAlvara;
        }

        private void CarregarDocumentos(IList<LicencaTransporteAtoCDL> atos)
        {
            IList<DocumentoCDL> docsTpProc = Singleton<DocumentoBLL>.Instance.RetornaDocsPorTipoProcessoVisa(TipoProcesso.Id);
            if (!TipoProcesso.Id.Equals(TipoProcessoCDL.proc_licenca_transporte_baixa) && !TipoProcesso.Id.Equals(TipoProcessoCDL.proc_alvara_baixa))
            {
                docsTpProc = Singleton<DocumentoBLL>.Instance.GetDocumentos(docsTpProc, atos.Select(item => item.Ato).ToList());
            }

            if (docsTpProc == null || !docsTpProc.Any())
            {
                docsTpProc.Clear();
                docsTpProc.Add(new DocumentoCDL { Descricao = "Nenhum documento requerido." });
            }

            gvDocumentos.DataSource = docsTpProc;
            gvDocumentos.DataBind();
        }

        private void CalcularValorTotalAtos(IList<LicencaTransporteAtoCDL> licencaAtos)
        {
            List<TaxaLicencaTransporte> taxas = new List<TaxaLicencaTransporte>();
            var ufir = Singleton<UfirBLL>.Instance.GetUfirExercicio();

            double valorAtos = 0;
            double taxa = 0;

            if (Master.LicencaTrans.TipoProcesso.Id != 125)
                taxa = Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversaReais();


            if (SegundaVia())
            {
                ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();
                taxa = Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversaReais();
                valorAtos = Math.Round(ufir * config.ValorSegundaVia, 2);
            }
            else if (licencaAtos.Any(item => item.Ato.RequerQtdade))
            {
                foreach (var alvaraAto in licencaAtos)
                {
                    if (alvaraAto.Ato.RequerQtdade)
                        valorAtos += alvaraAto.Ato.Valor * 1;
                    else
                        valorAtos += alvaraAto.Ato.Valor;
                }
                valorAtos = Math.Round(ufir * valorAtos, 2);
            }
            else if (TipoProcesso.Id.Equals(TipoProcessoCDL.proc_licenca_transporte_baixa) || TipoProcesso.Id.Equals(TipoProcessoCDL.proc_alvara_baixa))
            {
                if (Master.LicencaTrans.DataValidade.HasValue && Master.LicencaTrans.DataValidade.Value.Date < DateTime.Now.Date)
                {
                    double totalValorAtos = licencaAtos != null && licencaAtos.Any() ? licencaAtos.Sum(item => item.Ato.Valor) : 0;
                    DateTime dataValidade = Master.LicencaTrans.DataValidade.Value;
                    valorAtos = Math.Round(ufir * (totalValorAtos * RetornarQuantidadeAnosLicencaVencida(dataValidade)), 2);
                }
            }
            else
            {
                valorAtos = Math.Round(ufir * licencaAtos.Sum(item => item.Ato.Valor), 2);
            }

            taxas.Add(new TaxaLicencaTransporte { Descricao = "* Valor", Valor = valorAtos });
            taxas.Add(new TaxaLicencaTransporte { Descricao = "Taxa", Valor = taxa });


            if (taxas.Count > 0)
            {
                gvTaxas.DataSource = taxas;
                gvTaxas.DataBind();
            }
        }

        int RetornarQuantidadeAnosLicencaVencida(DateTime dataValidade)
        {
            //foi aberto chamado-1502 reclamando que nao estavam sendo cobradas licencas vencidas. Mas nesta versão foi testado e está Ok.

            if (dataValidade.Date > DateTime.Now.Date) { return 0; }
            //Retorna a quantidade de anos vencidos a partir da data de validade, é arredondado sempre para baixo para que a contagem não fique 
            //errada apenas por mudar o exercício e sim deve contabilizar após a data de vencimento (dia/mes)
            int qntdeAnosVencidos = (int)Math.Floor(DateTime.Now.Date.Subtract(dataValidade.Date).TotalDays / 365);

            //Se retornar 0 é porque o vencimento foi no mesmo ano, então deve-se adicionar no mínimo 1 ano
            return qntdeAnosVencidos.Equals(0) ? 1 : qntdeAnosVencidos;

        }

        protected void gvAtividades_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.Name == "Ato")
            {
                var row = gvAtividades.GetRow(e.ListSourceRowIndex) as LicencaTransporteAtoCDL;
                if (row == null) return;

                e.Value = row.Ato.Descricao + " (" + row.Ato.Codigo + ")";
            }
        }

        private void CriarTextoIsencao()
        {
            TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcessoCDL.proc_isencao);
            int i = 1;
            string html = "";
            string html1 = "Documentação exigida:";
            if (tipoProc.Documentos != null)
            {
                foreach (DocumentoCDL doc in tipoProc.Documentos)
                {
                    html1 = string.Concat(html1, "<br>", i.ToString(), " - ", doc.Descricao);
                    i++;
                }
            }
            else
                html1 = "Nenhum documento requerido.";

            html = "<p> <strong>ACEITE</strong></p>" +
                       "<ul>" +
                            "<li> PARA A ISENÇÃO DE TAXA DA VIGILÂNCIA SANITÁRIA, O CONTRIBUINTE DEVERÁ OBSERVAR E PREENCHER OS REQUISITOS MENCIONADOS NO ART 8.º, ART 9º e ART 341, INCLUSIVE SEUS INCISOS, ALINEAS E PARÁGRAFOS DO CÓDIGO TRIBUTÁRIO MUNICIPAL, LEI COMPLEMENTAR Nº632 DE 30 DE MARÇO DE 2007.  ALÉM DE OBSERVAR OS ITENS ACIMA O REQUERENTE DEVERÁ APRESENTAR OS DOCUMENTOS COMPROBATÓRIOS. A INOBSERVÂNCIA DESTES QUESITOS IMPLICARÁ NA ANULAÇÃO DO BENEFÍCIO.</li>" +
                            "<li> <br> Legislação: </li>" +
                            "<li> Art. 339 Em decorrência do exercício do poder de polícia ou em razão da utilização, efetiva ou potencial, de serviço público específico e divisível, prestado ao contribuinte ou posto à sua disposição, serão cobrados pelo Município as seguintes taxas:</li>" +
                            "<li> ....  </li>" +
                            "<li> VII - Vigilância Sanitária; </li>" +
                            "<li><br> Art. 341 São isentos de taxas:</li>" +
                            "<li> I - a União e o Estado, bem como suas fundações e autarquias</li>" +
                            "<li> II - as fundações e autarquias municipais;</li>" +
                            "<li> III - as associações de pais e professores - APP dos estabelecimentos escolares devidamente autorizados pelo Conselho Estadual de Educação, as associações de moradores, as associações de bairro, as associações de classe, centros comunitários e associações de pais e funcionários - APF, sem fins lucrativos;</li>" +
                            "<li> IV - desde que reconhecidos de utilidade pública por lei municipal, os clubes de caça e tiro e as associações culturais, devidamente registradas no Departamento de Cultura do Município, as sociedades desportivas, recreativas e os clubes amadores;</li>" +
                            "<li> VI - as instituições de educação e as de assistência social, sem fins lucrativos. </li>" +
                            "<li> VII - as microempresas, no que se refere àquelas previstas nos incisos I e V do artigo 339. </li>" +
                            "<li> Parágrafo Único - Para usufruir da isenção prevista neste artigo, as pessoas jurídicas referidas nos incisos III, IV e VI deverão preencher os requisitos previstos no art. 9º. </li>" +
                            "<li> <br> Art. 9º O disposto na alínea c do inciso VI do art. 8º é subordinado à observância dos seguintes requisitos pelas entidades nele referidas: </li>" +
                            "<li> I - não distribuírem qualquer parcela de seu patrimônio ou de suas rendas, a qualquer título. </li>" +
                            "<li> II - aplicarem integralmente, no País, os seus recursos na manutenção dos seus objetivos institucionais; </li>" +
                            "<li> III - manterem escrituração de suas receitas e despesas em livros revestidos de formalidades capazes de assegurar sua exatidão.  </li>" +
                            "<li> Parágrafo Único - Na falta de cumprimento do disposto neste artigo, a autoridade competente pode suspender a aplicação do benefício. </li>" +
                            "<li> <br>Art. 8º Sem prejuízo de outras garantias asseguradas ao contribuinte, é vedado ao Município: </li>" +
                            "<li> VI - instituir impostos sobre: </li>" +
                            "<li> a) patrimônio e serviços, dos Municípios, dos Estados e da União; </li>" +
                            "<li> b) templos de qualquer culto; </li>" +
                            "<li> c) patrimônio e serviços dos partidos políticos, inclusive suas fundações, das entidades sindicais dos trabalhadores, das instituições de educação e de assistência social sem fins lucrativos, atendidos os requisitos da lei; </li>" +
                       "</ul>" + html1;

            lbIsencao.Text = html;
        }

        protected void btAnterior_Click(object sender, EventArgs e)
        {
            if (Master.LicencaTrans.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa)
            {
                prevPage = "LicencaTrans.aspx";
            }
            Response.Redirect(prevPage, false);
        }

        protected void btConcluir_Click(object sender, EventArgs e)
        {
            Singleton<LicencaTransporteBLL>.Instance.CurrentSession.Clear();

            if (Master.LicencaTrans.TipoProcesso.Id == 125)
                AtualizarAlvara();
            else
                ConcluirProcesso();
        }

        public void AtualizarAlvara()
        {
            //try
            //{
            //    TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcesso);
            //    List<AtoCDL> atos = SelecionaAtos1.GetAtosSelecionados();
            //    atos = SelecionaAtos1.removeAtosFiscalizadosPelaVisaSDR(atos);
            //    int idUnidade = 0;
            //    if (gridUnidade.SelectedValue != null)
            //    {
            //        idUnidade = (int)gridUnidade.SelectedValue;
            //    }
            //    else
            //    {
            //        if (Session["IdUnidade"] != null)
            //            idUnidade = (int)Session["IdUnidade"];
            //    }
            //    ViImovelUnidadeCDL unidadeImovel = null;
            //    if (idUnidade > 0)
            //        unidadeImovel = Singleton<ViImovelUnidadeBLL>.Instance.SelectByKey(idUnidade);

            //    LicencaTransCDL alvara = AlvaraSelecionado;//Singleton<LicencaTransBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            //    LicencaTransCDL ultimo = Singleton<LicencaTransBLL>.Instance.GetUltimoAlvaraSemLegado(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            //    InsertClasseProdutoProcesso(AlvaraSelecionado);

            //    Singleton<LicencaTransBLL>.Instance.AtualizaUltimoAlvara(alvara,
            //         Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
            //         tipoProc,
            //         atos,
            //         ListaTecnicos,
            //         unidadeImovel,
            //         ultimo,
            //         SelecionaAtos1.GetQtdadeAtos(),
            //         (cbAceite.Checked && cbIsencao.Checked),
            //         chkSolicitarUsoSaldo.Checked);

            //    blDocumentos.Items.Clear();

            //    //Limpando Cache dos técnicos
            //    if (CacheTecnicos != null)
            //    {
            //        Session.Remove("Tecnicos");
            //    }
            //    btConcluir.Enabled = false;
            //    btnDocAnterior.Enabled = false;

            //    lbConclusaoInfo.Visible = false;
            //    lbProcesso.Visible = false;
            //    Singleton<LicencaTransBLL>.Instance.CurrentSession.Clear();
            //    PilhaView.Push(ViewFinal);
            //    UltimoAlvara = Singleton<LicencaTransBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
            //    if (UltimoAlvara != null)
            //    {
            //        Session["UploadArquivosCMSDK_idProcesso"] = UltimoAlvara.Processo.Id;
            //        Session["Processo_ID"] = UltimoAlvara.Processo.Id;
            //    }
            //    MultiViewAlvara.SetActiveView(ViewGridAlvara);
            //    // Response.Redirect("~/Default.aspx");

            //    Session.Remove("IdUnidade");
            //}
            //catch (Exception ex)
            //{
            //    CooliteMsg.ShowMessageException("Processo não atualizado. ", ex);
            //}

        }

        public void ConcluirProcesso()
        {
            ITransaction trans = Singleton<LicencaTransporteBLL>.Instance.CurrentSession.BeginTransaction();
            SisUsuarioCDL usu = (SisUsuarioCDL)Session["USUARIO_PRACA"];

            try
            {
                //Master.LicencaTrans.EmailRequerente = tbxEmailRequerente.Text;
                //Master.LicencaTrans.EmailSolicitante = tbxEmailSolicitante.Text;
                //Singleton<LicencaTransporteBLL>.Instance.Update(Master.LicencaTrans);

                var processo = Master.Processo;

                if (SegundaVia())
                {
                    var licenca = Singleton<LicencaTransporteBLL>.Instance.CriaProcessoLicencaTransp(
                        Master.LicencaTrans.Pessoa,
                        Master.LicencaTrans,
                        Singleton<TipoProcessoBLL>.Instance.SelectByKey(102),
                        (List<AtoCDL>)Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(Master.LicencaTrans.Id),
                        Master.LicencaTrans.Placa,
                        Master.LicencaTrans.Renavam,
                        Master.LicencaTrans.Modelo,
                        Master.LicencaTrans.NomeProprietario,
                        cbRequererIsencao.Checked,
                        false,
                        trans,
                        usu);

                    Singleton<LicencaTransporteBLL>.Instance.InsertOrUpdate(licenca);

                    processo = licenca.Processo;
                }
                else if (Master.LicencaTrans.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao)
                {
                    LicencaTransporteCDL licenca = Master.LicencaTrans;
                    TipoProcessoCDL tpProc = Master.GetTipoProcesso() != null ? Master.GetTipoProcesso() : Master.LicencaTrans.TipoProcesso;

                    licenca.LicencaAtual = true;
                    licenca.LicencaAnterior.LicencaAtual = false;
                    licenca.DataValidade = licenca.LicencaAnterior.DataValidade;
                    licenca.Exercicio = DateTime.Now.Year;

                    Singleton<LicencaTransporteBLL>.Instance.Update(licenca);
                    Singleton<LicencaTransporteBLL>.Instance.Update(licenca.LicencaAnterior);
                    Singleton<LicencaTransporteBLL>.Instance.InsertOrUpdate(Singleton<LicencaTransporteBLL>.Instance.CriaProcessoLicencaTransp(
                    licenca.Pessoa,
                    licenca,
                    tpProc,
                    (List<AtoCDL>)Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(licenca.Id),
                    licenca.Placa,
                    licenca.Renavam,
                    licenca.Modelo,
                    licenca.NomeProprietario,
                    cbRequererIsencao.Checked,
                    false,
                    trans,
                    usu));
                }
                else
                {
                    var licenca = Singleton<LicencaTransporteBLL>.Instance.CriaProcessoLicencaTransp(
                            Master.LicencaTrans.Pessoa,
                            Master.LicencaTrans,
                            TipoProcesso,
                            (List<AtoCDL>)Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(Master.LicencaTrans.Id),
                            Master.LicencaTrans.Placa,
                            Master.LicencaTrans.Renavam,
                            Master.LicencaTrans.Modelo,
                            Master.LicencaTrans.NomeProprietario,
                            cbRequererIsencao.Checked,
                            false,
                            trans,
                            usu);

                    Singleton<LicencaTransporteBLL>.Instance.InsertOrUpdate(licenca);

                    processo = licenca.Processo;
                }

                Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(null, processo, "Processo aberto pelo PORTAL DO CIDADÃO", null);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var msg = ex.InnerException != null ? ex.InnerException.ToString() : ex.Message;
                DevExpressMessage.ShowMessage(string.Concat("Processo não concluído. ", msg), 400, 60);
            }

            Response.Redirect("Licenca.aspx");
        }

        //public void CriaProcessoSegundaVia(ITransaction transc)
        //{
        //    var atosLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectLicencaTransporteAtos(Master.LicencaTrans.Id);
        //    List<AtoCDL> listAtos = new List<AtoCDL>();
        //    foreach (var item in atosLicenca)
        //    {
        //        listAtos.Add(item.Ato);
        //    }
        //    var departamento = "1103";
        //    if (atosLicenca != null && atosLicenca.Count > 0)
        //        departamento = Singleton<AtoBLL>.Instance.GetDepartamentoAto(atosLicenca.Select(item => item.Ato).ToList());
        //    if (string.IsNullOrEmpty(departamento))
        //        departamento = "1103";

        //    string obs = "Processo aberto pelo PORTAL DO CIDADÃO";
        //    var user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
        //    if (user != null)
        //        obs += " - Aberto por " + user.Nome;

        //    //Cria processo ERP
        //    int idProcesso = Singleton<ProcessoErpBLL>.Instance.CriaProcessoVisa(
        //     Master.LicencaTrans.TipoProcesso.IdAssuntoErp,
        //     Master.LicencaTrans.TipoProcesso.IdGrupoErp,
        //     Master.LicencaTrans.Pessoa.ChaveErp, obs, departamento, departamento, transc);

        //    //int idProcesso = Singleton<ProcessoBLL>.Instance.retornaProcessoAleatorioNaoVinculadoAlvara().Id;

        //    //Cria item na tabela de vinculo de novo processo 
        //    //com processo original(processo do alvara que esta sendo peticionado a segunda via)
        //    VsSolicitacaoSegundaViaCDL segundaVia = new VsSolicitacaoSegundaViaCDL();
        //    var processo = Singleton<FEESC.Model.BLL.Siatu.ProcessoBLL>.Instance.SelectByKey(idProcesso);
        //    segundaVia.Processo = processo;
        //    segundaVia.ProcessoOriginal = Master.LicencaTrans.Processo;
        //    segundaVia.DataPeticao = DateTime.Now;
        //    Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Insert(segundaVia);

        //    #region Gera lançamento segunda via
        //    ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();
        //    DateTime pDataVenc = DocArrecadacaoBLL.NextDiaUtil(System.DateTime.Now.Date.AddDays(30).Date);

        //    var idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
        //        DateTime.Now.Date,
        //        DateTime.Now.Year,
        //        config.ValorSegundaVia,
        //        Master.LicencaTrans.Pessoa.Id,
        //        idProcesso,
        //        89,//tributo VIGILANCIA SANITÁRIA
        //        transc);

        //    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
        //        idLancamento,
        //        config.ValorSegundaVia,
        //        100,
        //        "Petição de segunda via de licença de transporte", //"Alteração de Responsável Técnico é cobrado como segunda via de alvará",
        //        GetClassificacaoContabilExercicio(89).ContaReceitaPrincipal.Id,
        //        transc);
        //    Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(
        //                                    Convert.ToString(idLancamento),
        //                                    DocArrecadacaoBLL.NextDiaUtil(pDataVenc),
        //                                    pDataVenc,
        //                                    Singleton<TipoProcessoBLL>.Instance.SelectByKey(102).Nome,
        //                                    0,
        //                                    0,
        //                                    config.ValorSegundaVia,
        //                                    0,
        //                                    0,
        //                                    0,
        //                                    0,
        //                                    config.ValorSegundaVia,
        //                                    0,
        //                                    idLancamento,
        //                                    transc);
        //    #endregion

        //    //Vincula lançamento ao novo processo
        //    VsProcessoLancamentoCDL procLan = new VsProcessoLancamentoCDL();
        //    procLan.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
        //    procLan.Processo = processo;
        //    Singleton<VsProcessoLancamentoBLL>.Instance.Insert(procLan);


        //}

        public static TributoClassContabilCDL GetClassificacaoContabilExercicio(int idTributo)
        {
            TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(idTributo);
            TributoClassContabilCDL classifContabil =
                  Singleton<TributoClassContabilBLL>.Instance.GetClassContabilTributo(DateTime.Now.Date.Year, tributo);
            if (classifContabil == null)
                throw new Exception("Tributo sem classificação contábil para o exercício.");
            return classifContabil;
        }
    }
}