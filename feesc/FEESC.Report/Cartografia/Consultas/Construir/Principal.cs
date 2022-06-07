using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Report.Cartografia.Consultas.Construir.Observacoes;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Report.Cartografia.Consultas.Construir.Endereco;
using FEESC.Report.Cartografia.Consultas.Construir.SEPLAN;
using FEESC.Report.Cartografia.Consultas.Construir.TrechosLograouros;
using FEESC.Report.Cartografia.Consultas.Construir.Imagem;
using FEESC.Report.Cartografia.Consultas.Construir.FAEMA;
using FEESC.Model.CDL.Fluxo;
using System.Collections.Generic;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Report.Cartografia.Consultas.Construir.VISA;
using FEESC.Report.Cartografia.Consultas.Construir.SIM;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL;
using FEESC.Report.Cartografia.Consultas.Construir.Outros;
using FEESC.Model.CDL.Cartografia;
using System.Text;
using System.IO;
using FEESC.Report.Cartografia.Consultas.Construir.PatrimonioCultural;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;

namespace FEESC.Report.Cartografia.Consultas.Construir
{
    public partial class Principal : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaConstruirCDL _consultaConstruir = null;

        public CaConsultaConstruirCDL ConsultaConstruir
        {
            get { return _consultaConstruir; }
            set { _consultaConstruir = value; }
        }

        public Principal()
        {
            InitializeComponent();

        }

        public void GeraRelatorio()
        {
            Singleton<CaConsultaConstruirBLL>.Instance.CurrentSession.Refresh(ConsultaConstruir);
            CriaSubReportObsGerais();
            CriaSubReportEndereco();
            CriaSubReportSeplan();
            CriaSubTrechosLogradouro();
            CriaSubFaemaIndustria();
            CriaSubImagemMapa();
            CriaSubConsemas();
            CriaSubQuestoesAmbientais();
            CriaSubQuestoesFaemaLicenciamento();
            CriaSubFaemaLicencas();
            CriaSubCondicionantesAmbientais();
            CriaSubVisa();
            CriaSubSim();
            CriaSubQuestoesPreliminares();
            CriaSubPatrimonioHistorico();
        }

        #region Criação dos SubReports

        private void CriaSubReportObsGerais()
        {
            ConstruirObsGerais relObsGerais = new ConstruirObsGerais();
            xrSubObsGerais.ReportSource = relObsGerais;
            relObsGerais.GeraRelatorio();
        }

        private void CriaSubReportEndereco()
        {
            FEESC.Report.Cartografia.Consultas.Construir.Endereco.ConstruirLotes relEndereco = new FEESC.Report.Cartografia.Consultas.Construir.Endereco.ConstruirLotes();

            IList<CaConsultaLoteCDL> lotes = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaLotesConsulta(ConsultaConstruir.Id);
            relEndereco.ListaLotes = lotes;
            relEndereco.ConsultaConstruir = ConsultaConstruir;
            xrSubEndereco.ReportSource = relEndereco;
            relEndereco.GeraRelatorio();
        }



        private void CriaSubReportSeplan()
        {
            ConstruirUsosSelecionados rel = new ConstruirUsosSelecionados();
            IList<CaConsultaLoteCDL> lotes = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaLotesConsulta(ConsultaConstruir.Id);
            rel.ListaLotes = lotes;
            rel.GeraRelatorio();
            xrSubUsoSeplan.ReportSource = rel;
        }

        private void CriaSubTrechosLogradouro()
        {
            ConstruirTrechosLogradouros relTre = new ConstruirTrechosLogradouros();
            relTre.Consulta = ConsultaConstruir;
            //relTre.CriaTrechosLogradouro();
            xrSubTrechosLog.ReportSource = relTre;

        }

        private void CriaSubFaemaIndustria()
        {
            ConstruirFaemaIndustria relFaemaIndustria = new ConstruirFaemaIndustria();
            relFaemaIndustria.Consulta = this.ConsultaConstruir;
            relFaemaIndustria.GeraRelatorio();
            subFaemaIndustria.ReportSource = relFaemaIndustria;
        }

        private void CriaSubImagemMapa()
        {
            ConstruirFotoLote relImagem = new ConstruirFotoLote();
            if (ConsultaConstruir.ImagemMapa != null)
                relImagem.ImagemMapa = ConsultaConstruir.ImagemMapa;
            /*else
            {
                string s = @"\Images\lote_sem_mapa.png";
                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] a = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                relImagem.ImagemMapa = a;
            }*/
            relImagem.GeraRelatorio();
            xrSubImagemMapa.ReportSource = relImagem;
        }

        private void CriaSubQuestoesAmbientais()
        {
            QuestoesAmbientaisConstruir rel2 = new QuestoesAmbientaisConstruir();
            rel2.Consulta = ConsultaConstruir;
            rel2.GerarRelatorio();
            xrSubQuestoesAmbientais.ReportSource = rel2;
        }

        private void CriaSubConsemas()
        {
            ConstruirConsemasSelecionados rel = new ConstruirConsemasSelecionados();
            rel.AtividadesFaema = ConsultaConstruir.AtividadesFaema;
            rel.ConsemaMaiorPortePotencial = Singleton<FmConsemaBLL>.Instance.retornaConsemaMaiorPortePotencialConsulta(_consultaConstruir.Id);
            rel.GerarRelatorio();
            xrSubConsemas.ReportSource = rel;
        }

        private void CriaSubQuestoesFaemaLicenciamento()
        {
            ConstruirQuestoesConsema rel = new ConstruirQuestoesConsema();
            rel.ConsultaConstruir = ConsultaConstruir;
            rel.GerarRelatorio();
            xrSubQuestoes.ReportSource = rel;
        }

        private void CriaSubCondicionantesAmbientais()
        {
            CondicionantesAmbientais rel = new CondicionantesAmbientais();

            IList<CaObservacaoCDL> condicionantes = new List<CaObservacaoCDL>();
            List<string> s = new List<string>();

            IList<FmConsemaCDL> listaConsema = new List<FmConsemaCDL>();
            foreach (var consema in ConsultaConstruir.AtividadesFaema)
            {
                listaConsema.Add(consema.Consema);
            }

            condicionantes = Singleton<CaObservacaoBLL>.Instance.RetornaListaCondicionantes(listaConsema);

            if (condicionantes != null)
                foreach (var c in condicionantes)
                    s.Add(c.Descricao);
            else
                condicionantes = new List<CaObservacaoCDL>();

            IList<CaConsultaQuestMeioAmbCDL> questoes = Singleton<CaConsultaQuestMeioAmbBLL>.Instance.RecuperaQuestoesAmbientaisConsulta(ConsultaConstruir.Id);

            foreach (var q in questoes)
                if (!String.IsNullOrEmpty(q.QuestionarioMeioAmbiente.Observacao))
                {
                    s.Add(q.QuestionarioMeioAmbiente.Observacao);
                    CaObservacaoCDL o = new CaObservacaoCDL();
                    o.Descricao = q.QuestionarioMeioAmbiente.Observacao;
                    condicionantes.Add(o);
                }

            //rel.ListaConsema = listaConsema;
            rel.Observacoes = condicionantes;
            rel.GeraRelatorio();
            xrSubCondicionantes.ReportSource = rel;

        }

        private void CriaSubFaemaLicencas()
        {
            IList<SwFiscTipoProcessoCDL> lista = new List<SwFiscTipoProcessoCDL>();
            ConstruirFaemaLicencasRequeridas rel = new ConstruirFaemaLicencasRequeridas();

            foreach (var l in ConsultaConstruir.AtividadesFaema)
            {
                Singleton<CaConsultaConstruirBLL>.Instance.CurrentSession.Refresh(l);
                if (l.ObjAdequacao != null)
                {
                    foreach (var t in l.ObjAdequacao.TiposProcesso)
                    {
                        if (!lista.Contains(t))
                            lista.Add(t);
                    }
                }
            }

            IList<SwFiscTipoProcessoCDL> licencasQuestao = Singleton<CaConsultaQuestMeioAmbBLL>.Instance.RetornaLicencasRequeridasDoQuestionario(_consultaConstruir.Id);
            if (licencasQuestao.Count > 0)
                (lista as List<SwFiscTipoProcessoCDL>).AddRange(licencasQuestao);

            rel.Licencas = lista;
            rel.GerarRelatorio();
            xrSubLicencasFaema.ReportSource = rel;
        }


        private void CriaSubVisa()
        {
            VisaPrincipal rel = new VisaPrincipal();
            rel.Consulta = ConsultaConstruir;
            rel.GeraRelatorio();
            xrSubVisa.ReportSource = rel;
        }

        private void CriaSubSim()
        {
            SimPrincipal rel = new SimPrincipal();
            rel.Consulta = ConsultaConstruir;
            rel.GeraRelatorio();
            xrSubSim.ReportSource = rel;
        }

        private void CriaSubQuestoesPreliminares()
        {
            QuestoesPreliminaresConstruirPrincipal rel = new QuestoesPreliminaresConstruirPrincipal();
            rel.Consulta = ConsultaConstruir;
            rel.GeraRelatorio();
            xrSubQuestoesPreliminares.ReportSource = rel;
        }

        private void CriaSubPatrimonioHistorico()
        {
            CaZonaInterferenciaCDL zona = Singleton<CaZonaInterferenciaBLL>.Instance.RetornaInterferenciaPorNomeLayer(CartografiaConstantes.LayerBufferPatriHist);
            if (zona != null)
            {
                CaConsultaInterferenciasCDL interferencia = Singleton<CaConsultaInterferenciasBLL>.Instance.retornaInterferenciaConsulta(_consultaConstruir.Id, zona.Id);

                if (interferencia != null)
                {
                    IList<CaPatrimonioHistoricoCDL> listaPatrimonios = Singleton<CaPatrimonioHistoricoBLL>.Instance.retornaPatrimoniosConsulta(ConsultaConstruir.Id);

                    if (listaPatrimonios != null)
                    {
                        InterferenciaPatrimonioCultural rel = new InterferenciaPatrimonioCultural();
                        rel.Patrimonios = listaPatrimonios;
                        rel.Consulta = ConsultaConstruir;
                        rel.GerarRelatorio();
                        xrSubPatrimonioHistorico.ReportSource = rel;
                    }
                }
            }
        }

        #endregion

        #region Métodos BeforePrint

        private void xrSubFaemaindInfo_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaConstruir.TipoConsultaFaema == EnumTipoConsultaFAEMA.GalpaoIndustrial)
            {
                ConstruirFaemaIndustriaInfoMaster rel = new ConstruirFaemaIndustriaInfoMaster();
                rel.ListaLotes = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaLotesConsulta(ConsultaConstruir.Id);
                e.Cancel = false;
                rel.GeraRelatorio();
                xrSubFaemaindInfo.ReportSource = rel;
            }
            else
                e.Cancel = true;
        }

        private void lbData_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbData.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm");
        }

        private void lbHash_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbHash.Text = ConsultaConstruir.Hash;
        }

        private void lbNomePessoa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbNomePessoa.Text = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornNomePessoa(ConsultaConstruir.IdPessoa);
        }

        #endregion

        private void subFaemaIndustria_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            bool visivel = false;

            if (Singleton<CaConsultaConstruirAtivFaemaBLL>.Instance.ExisteAtividadeIndustria(ConsultaConstruir))
                if (_consultaConstruir.TipoConsultaFaema != EnumTipoConsultaFAEMA.GalpaoIndustrial)
                    visivel = true;


            subFaemaIndustria.Visible = visivel;
        }

        private void xrSubConsemas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            bool visivel = false;

            if (Singleton<CaConsultaConstruirUsoSeplanBLL>.Instance.PossuiAtividadeIndustria(_consultaConstruir.AtividadesSeplan))
            {
                if (_consultaConstruir.AtividadesFaema.Count > 1)
                {
                    if (_consultaConstruir.TipoConsultaFaema != EnumTipoConsultaFAEMA.NaoConheceAtividadeExecutadaNoLocal)
                        visivel = true;
                }
            }
            else
                if (_consultaConstruir.AtividadesFaema.Count > 0)
                    visivel = true;

            xrSubConsemas.Visible = visivel;
            xrSubQuestoes.Visible = visivel;
            xrSubLicencasFaema.Visible = visivel;
            xrSubCondicionantes.Visible = visivel;
        }

        private void txtSituacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_consultaConstruir.Finalizada)
                txtSituacao.Text = "Consulta oficial";
            else
            {
                if (_consultaConstruir.Situacao != null)
                {
                    if (_consultaConstruir.Situacao.Id == (int)CartografiaConstantes.SituacaoConsulta.Adequada)
                        txtSituacao.Text = "Consulta especulativa adequada";
                    else if (_consultaConstruir.Situacao.Id == (int)CartografiaConstantes.SituacaoConsulta.Inadequada)
                        txtSituacao.Text = "Consulta especulativa inadequada";
                    else
                        txtSituacao.Text = "Consulta em andamento";
                }
                else
                    txtSituacao.Text = "Consulta em andamento";

            }
        }

        private void txtSituacaoLanc_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_consultaConstruir.Finalizada)
            {
                if (_consultaConstruir.Lancamento != null)
                {
                    txtSituacaoLanc.Text = _consultaConstruir.Lancamento.LancamentoSituacaoMotivo + "/" + _consultaConstruir.Lancamento.LancamentoSituacao;
                }
                else
                    txtSituacaoLanc.Text = "Aguardando impressão do boleto. Será necessário efetuar o pagamento da taxa para dar entrada no processo para construir.";
            }
            else
                txtSituacaoLanc.Text = "Não se aplica";
        }

        private void xrLabel9_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            StringBuilder s = new StringBuilder();
            Singleton<CaConsultaConstruirBLL>.Instance.AvaliaZonaInterferencia(_consultaConstruir, ref s);
            xrLabel9.Text = s.ToString();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaConstruir.Finalizada)
            {
                if (ConsultaConstruir.Situacao.Id != (int)CartografiaConstantes.SituacaoConsulta.Adequada)
                {
                    lblMsgConsulta.Text = "A consulta se encontra em análise";
                }
                else
                    lblMsgConsulta.Text = string.Empty;
            }
            else
            {
                lblMsgConsulta.Text = "Esta consulta não foi oficializada, portanto não pode ser usada para construção";
            }
        }
    }
}
