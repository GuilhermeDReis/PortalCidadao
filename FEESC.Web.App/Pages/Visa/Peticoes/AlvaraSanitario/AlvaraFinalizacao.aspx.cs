using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.DynamicFactory.Mensagens;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.BLL.ERP;
using NHibernate;
using FEESC.Framework.CDL;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class AlvaraFinalizacao : System.Web.UI.Page
    {
        private static string prevPage = String.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                prevPage = Request.UrlReferrer.ToString();


                if (Master.AlvaraSanitario.Pessoa.Tipo.Contains("PJ"))
                {
                    var cont = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(Master.AlvaraSanitario.Pessoa.Id);
                    if (cont != null)
                        if (cont.EhMei != null && cont.EhMei.ToUpper().Contains("S"))
                        {
                            lblIsencao.Visible = false;
                            cbRequererIsencao.Visible = false;
                        }

                }
                else
                {
                    var cont = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(Master.AlvaraSanitario.Pessoa.Id);
                    if (cont != null)
                        if (!String.IsNullOrEmpty(cont.EhMei) && cont.EhMei.ToUpper().Contains("S"))
                        {
                            lblIsencao.Visible = false;
                            cbRequererIsencao.Visible = false;
                        }
                }
            }

            IList<AtoCDL> atos;

            var procBaixaRt = RetornaBaixaRtDoParamUrl();

            var tipoProcesso = GetTipoProcesso();

            CarregarTipoProcessoLabels(procBaixaRt, tipoProcesso);

            CarregarAtos(out atos);

            //Correção do chamado 966, pegando processo da URL para gerar as taxas corretamente.
            //if (procBaixaRt != null || Master.AlvaraSanitario.TipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_baixa || Master.AlvaraSanitario.TipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_inclusao)
            if (procBaixaRt != null || tipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_baixa || tipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_inclusao)
            {
                CarregarTecnicosBaixaInclusao();
            }
            else if (!InclusaoAtividade())
            {
                CarregarTecnicos();
            }

            CarregarDocumentos(atos);

            if (InclusaoAtividade())
                CalcularValorTotalAtos(Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaUltInclusaoPorProcessoOriginal(Master.AlvaraSanitario.Processo.Id).Id));
            else
                CalcularValorTotalAtos(Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAtivosDoAlvara(Master.AlvaraSanitario.Id), procBaixaRt, tipoProcesso);

            CriarTextoIsencao();

            if (SegundaVia())
                gvDocumentos.ClientVisible = false;
        }

        public VsAlvaraSanitBaixaRtCDL RetornaBaixaRtDoParamUrl()
        {
            if (Request.Params["baixaTec"] == null)
                return null;

            var id = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["baixaTec"]);

            return Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.SelectByKey(Convert.ToInt32(id));
        }

        public bool InclusaoAtividade()
        {
            return Request.Params["idIncAtiv"] != null;
        }

        public bool SegundaVia()
        {
            return Request.Params["SegundaVia"] != null;
        }

        private void CarregarTipoProcessoLabels(VsAlvaraSanitBaixaRtCDL procBaixaRt, TipoProcessoCDL tipoProcesso)
        {
            lbTipoProcesso.Text = "Tipo do processo: " + tipoProcesso; //Master.AlvaraSanitario.TipoProcesso.Nome;

            if (procBaixaRt != null)
            {
                lbTipoProcesso.Text = "Tipo do processo: Baixa de responsável técnico";
            }
            else if (InclusaoAtividade())
            {
                lbTipoProcesso.Text = "Tipo do processo: Inclusão de atividade";
                ASPxLabelInfoFinal.Text = "Ao clicar em Concluir o sistema irá incluir a(s) atividade(es) no alvará com os seguintes dados:";
            }
            else if (tipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa)
            {
                ASPxLabelInfoFinal.Text = "Ao clicar em Concluir o sistema irá realizar a baixa do alvará sanitário com os seguintes dados:";
            }
            else if (tipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_inclusao)
            {
                ASPxLabelInfoFinal.Text = "Ao clicar em Concluir o sistema irá incluir o(s) responsável(is) técnico(s) no alvará com os seguintes dados:";
            }

        }

        //TODO: colocar este método numa classe separada pois pode ser utilizada em vrios lugares.
        public TipoProcessoCDL GetTipoProcesso()
        {
            int id = 0;
            if (Request.Params["tpproc"] != null)
            {
                if (!int.TryParse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["tpproc"]), out id))
                    return null;
            }

            return Singleton<TipoProcessoBLL>.Instance.SelectByKey(id);
        }

        private void CarregarAtos(out IList<AtoCDL> atos)
        {
            if (InclusaoAtividade())
            {
                var atosInc = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idIncAtiv"])));
                var list = new List<AtoCDL>();
                foreach (var item in atosInc)
                    list.Add(item.Ato);
                gvAtividades.DataSource = list;
                gvAtividades.DataBind();
                atos = list;
            }
            else
            {
                var atosAlvara = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAlvarasSanitariosAtos(Master.AlvaraSanitario.Id);
                var list = new List<AtoCDL>();
                foreach (var item in atosAlvara)
                    list.Add(item.Ato);
                gvAtividades.DataSource = list;
                gvAtividades.DataBind();
                atos = list;
            }
        }

        private void CarregarTecnicos()
        {
            var tecnicos = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RetornaTecnicosPorAlvara(Master.AlvaraSanitario.Id);
            var temTecnicos = tecnicos != null && tecnicos.Count > 0;
            gvTecnicos.Visible = temTecnicos;

            if (temTecnicos)
            {
                gvTecnicos.DataSource = tecnicos;
                gvTecnicos.DataBind();
            }
        }

        private void CarregarTecnicosBaixaInclusao()
        {
            if (Request["baixaTec"] != null)
            {
                var idBaixa = int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(Request["baixaTec"]));

                gvTecnicosBaixaInc.DataSource = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosBaixa(idBaixa);
                gvTecnicosBaixaInc.SettingsText.Title = "Técnicos para realizar baixa";
            }
            else
            {
                gvTecnicosBaixaInc.DataSource = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaResponsaveisTecnicosInclusaoPeticao(Master.AlvaraSanitario.Id);
                gvTecnicosBaixaInc.SettingsText.Title = "Técnicos para realizar inclusão";
            }

            gvTecnicosBaixaInc.DataBind();
            gvTecnicosBaixaInc.Visible = true;
        }

        private void CarregarDocumentos(IList<AtoCDL> atos)
        {
            List<DocumentoCDL> docs = new List<DocumentoCDL>();
            if (InclusaoAtividade())
            {
                var docsTpProc = Singleton<DocumentoBLL>.Instance.RetornaDocsPorTipoProcessoVisa(61);
                docs = (List<DocumentoCDL>)Singleton<DocumentoBLL>.Instance.GetDocumentos(docsTpProc, atos);
            }
            else
            {
                //Correção do chamado 966, pegando processo da URL para gerar as taxas corretamente.
                //var docsTpProc = Singleton<DocumentoBLL>.Instance.RetornaDocsPorTipoProcessoVisa(Master.AlvaraSanitario.TipoProcesso.Id);
                var docsTpProc = Singleton<DocumentoBLL>.Instance.RetornaDocsPorTipoProcessoVisa(GetTipoProcesso().Id);
                docs = (List<DocumentoCDL>)Singleton<DocumentoBLL>.Instance.GetDocumentos(docsTpProc, atos);
            }

            var temDoc = docs != null && docs.Count > 0;

            if (!temDoc)
            {
                docs = new List<DocumentoCDL>();
                docs.Add(new DocumentoCDL { Descricao = "Nenhum documento requerido." });
            }

            gvDocumentos.DataSource = docs;
            gvDocumentos.DataBind();
        }

        private void CalcularValorTotalAtos(IList<AlvaraSanitarioAtoCDL> alvarasAtos, VsAlvaraSanitBaixaRtCDL procBaixaRt, TipoProcessoCDL tipoProcesso)
        {
            //var tipoProcesso = procBaixaRt != null ?
            //    Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcessoCDL.proc_resp_tecnico_baixa) :
            //    Master.AlvaraSanitario.TipoProcesso;

            var taxas = Singleton<AlvaraSanitarioBLL>.Instance.CalculaValorTotalAtos(tipoProcesso, alvarasAtos, Master.AlvaraSanitario);
            if (SegundaVia())
            {
                taxas = Singleton<AlvaraSanitarioBLL>.Instance.CalculaValorTotalSegundaVia();
            }
            if (taxas.Count > 0)
            {
                gvTaxas.DataSource = taxas;
                gvTaxas.DataBind();
            }
        }

        private void CalcularValorTotalAtos(IList<VsAlvaraInclusaoAtoCDL> atosInclusao)
        {
            var taxas = Singleton<AlvaraSanitarioBLL>.Instance.CalculaValorTotalAtos(Singleton<TipoProcessoBLL>.Instance.SelectByKey(61), atosInclusao, Master.AlvaraSanitario);
            if (SegundaVia())
            {
                taxas = Singleton<AlvaraSanitarioBLL>.Instance.CalculaValorTotalSegundaVia();
            }
            if (taxas.Count > 0)
            {
                gvTaxas.DataSource = taxas;
                gvTaxas.DataBind();
            }
        }

        protected void gvAtividades_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.Name == "Ato")
            {
                var row = gvAtividades.GetRow(e.ListSourceRowIndex) as AtoCDL;
                if (row == null) return;

                e.Value = row.Descricao + " (" + row.Codigo + ")";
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
            if (Master.AlvaraSanitario.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa)
            {
                prevPage = "AlvaraSanitario.aspx";
            }
            Response.Redirect(prevPage, false);
        }

        protected void btConcluir_Click(object sender, EventArgs e)
        {
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            if (Master.AlvaraSanitario.TipoProcesso.Id == 125)
                AtualizarAlvara();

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

            //    AlvaraSanitarioCDL alvara = AlvaraSelecionado;//Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            //    AlvaraSanitarioCDL ultimo = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraSemLegado(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            //    InsertClasseProdutoProcesso(AlvaraSelecionado);

            //    Singleton<AlvaraSanitarioBLL>.Instance.AtualizaUltimoAlvara(alvara,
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
            //    Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            //    PilhaView.Push(ViewFinal);
            //    UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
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
            var transc = Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                //RETIRADA REGRA DE ACORDO COM O CHAMADO 873, VERIFICAR SE NAO PRECISA INCLUIR EM OUTRO LOCAL
                //if (Singleton<LancamentoBLL>.Instance.VerificaSeTemAlgumaMultaEmAbertoDaVisaPorIdPessoa(Master.AlvaraSanitario.Pessoa.Id))
                //    throw new Exception("Olá, você possui uma multa em aberto, favor entrar em contato com a Vigilância Sanitária para maiores detalhes. Telefone: (47) 3381-6230");

                var procBaixaRt = RetornaBaixaRtDoParamUrl();

                if (Master.AlvaraSanitario != null)
                {
                    Master.AlvaraSanitario.EmailRequerente = tbxEmailRequerente.Text;
                    Master.AlvaraSanitario.EmailSolicitante = tbxEmailSolicitante.Text;
                    Singleton<AlvaraSanitarioBLL>.Instance.Update(Master.AlvaraSanitario);
                }

                if (InclusaoAtividade())
                {
                    Singleton<AlvaraSanitarioBLL>.Instance.FinalizarProcessoInclusaoAtividade(Master.AlvaraSanitario, Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idIncAtiv"])), transc);
                }
                else if (procBaixaRt != null || GetTipoProcesso().Id == TipoProcessoCDL.proc_resp_tecnico_baixa)
                {
                    var idBaixa = int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(Request["baixaTec"]));
                    Singleton<AlvaraSanitarioBLL>.Instance.FinalizarProcessoBaixaRTAlvara(Master.AlvaraSanitario, idBaixa, transc);
                }
                else if (GetTipoProcesso().Id == TipoProcessoCDL.proc_resp_tecnico_inclusao)
                {
                    Singleton<AlvaraSanitarioBLL>.Instance.FinalizarProcessoInclusaoRTAlvara(Master.AlvaraSanitario, transc);
                }
                else if (SegundaVia())
                {
                    Singleton<AlvaraSanitarioBLL>.Instance.FinalizarProcessoSegundaVia(Master.AlvaraSanitario, transc);
                }
                else
                {
                    SisUsuarioCDL usu = (SisUsuarioCDL)Session["USUARIO_PRACA"];
                    Singleton<AlvaraSanitarioBLL>.Instance.CriarProcessoAlvara(Master.AlvaraSanitario, cbRequererIsencao.Checked, false, transc, usu);
                }

                if (Master.AlvaraSanitario.Pessoa.Tipo.Contains("PJ"))
                {
                    var cont = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(Master.AlvaraSanitario.Pessoa.Id);
                    if (cont != null)
                        if (cont.EhMei != null && cont.EhMei.ToUpper().Contains("S"))
                        {
                            Singleton<LancamentoBLL>.Instance.CancelaLancamentoMeiSIATU(Master.AlvaraSanitario.Processo.Id, DateTime.Now,
                        "Isenção sobe lei complementar 1.025/15 (MEI)", 481, null, transc);
                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog((SisUsuarioCDL)Session["USUARIO_PRACA"], Master.AlvaraSanitario.Processo,
                                "Isenção sobe lei complementar 1.025/15 (MEI)", "Isenção sobe lei complementar 1.025/15 (MEI)");
                        }

                }
                else
                {
                    var cont = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(Master.AlvaraSanitario.Pessoa.Id);
                    if (cont != null)
                        if (cont.EhMei != null && cont.EhMei.ToUpper().Contains("S"))
                        {
                            Singleton<LancamentoBLL>.Instance.CancelaLancamentoMeiSIATU(Master.AlvaraSanitario.Processo.Id, DateTime.Now,
                        "Isenção sobe lei complementar 1.025/15 (MEI)", 481, null, transc);
                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog((SisUsuarioCDL)Session["USUARIO_PRACA"], Master.AlvaraSanitario.Processo,
                                "Isenção sobe lei complementar 1.025/15 (MEI)", "Isenção sobe lei complementar 1.025/15 (MEI)");
                        }
                }

                //chamado-1086 processos estavam ficando sem data de emissao.
                //var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Master.AlvaraSanitario.Id);
                //alvaraSanitario.DataEmissao = null;
                //Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraSanitario);

                transc.Commit();

                Response.Redirect("AlvaraSanitario.aspx", false);
            }
            catch (Exception ex)
            {
                transc.Rollback();

                var tk = Global.Log(ex);

                var msg = ex.InnerException != null ? ex.InnerException.ToString() : ex.Message;

                Master.Master.FPopupMensagem1.ApresentarMensagemPostback("Processo não concluído. " + msg + " Token: " + tk.Token);
            }
        }
    }
}
