using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Text;
using System.IO;
using FEESC.Model.CDL.Cartografia.Consultas.Lotear;
using FEESC.Model.BLL.Cartografia.Consultas.Lotear;
using FEESC.Report.Cartografia.Consultas.SubReports.ObservacaoGeral;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Report.Cartografia.Consultas.SubReports.Lote;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using System.Collections.Generic;
using FEESC.Report.Cartografia.Consultas.SubReports.ImagemMapa;

using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Fluxo;

using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Cartografia;
using FEESC.Report.Cartografia.Consultas.SubReports.Logradouro;
using FEESC.Report.Cartografia.Consultas.SubReports.Requerente;
using FEESC.Report.Cartografia.Consultas.SubReports.FAEMA;
using FEESC.Model.BLL.Cartografia.ClasseBase;
using FEESC.Report.Cartografia.Consultas.SubReports.Questoes;

namespace FEESC.Report.Cartografia.Consultas.Lotear
{
    public partial class LotearPrincipal : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaLotearCDL _consultaLotear = null;

        public CaConsultaLotearCDL ConsultaLotear
        {
            get { return _consultaLotear; }
            set { _consultaLotear = value; }
        }

        public LotearPrincipal()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            Singleton<CaConsultaLotearBLL>.Instance.CurrentSession.Refresh(ConsultaLotear);                                                            
            CriaSubImagemMapa();                                                                                                       
        }        

        #region Métodos BeforePrint        

        private void xrSubreportRequerente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            SubDadosRequerente rel = new SubDadosRequerente();
            rel.Consulta = _consultaLotear;
            rel.geraRelatorio();
            xrSubreportRequerente.ReportSource = rel;
        }

        private void xrSubTrechosLog_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            PrincipalLogradouro rel = new PrincipalLogradouro();
            rel.Consulta = _consultaLotear;
            xrSubTrechosLog.ReportSource = rel;
        }        

        private void CriaSubImagemMapa()
        {
            SubImagemMapa relImagem = new SubImagemMapa();
            if (ConsultaLotear.ImagemMapa != null)
                relImagem.Imagem = ConsultaLotear.ImagemMapa;
            else
            {
                string s = @"~\Images\lote_sem_mapa.png";
                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] a = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                relImagem.Imagem = a;
            }
            relImagem.GeraRelatorio();
            xrSubImagemMapa.ReportSource = relImagem;
        }

        private void xrSubObsGerais_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            SubObservacaoGeral relObsGerais = new SubObservacaoGeral();
            relObsGerais.Observacoes = Singleton<CaObservacaoBLL>.Instance.RetornaObservacoesGeraisLotear();
            relObsGerais.GeraRelatorio();
            xrSubObsGerais.ReportSource = relObsGerais;

        }

        private void xrSubLotes_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            SubLote relLote = new SubLote();
            relLote.ListaLotes = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaLotesConsulta(_consultaLotear.Id);
            relLote.GeraRelatorio();
            xrSubLotes.ReportSource = relLote;
        }

        private void lbData_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbData.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm");
        }

        private void lbHash_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbHash.Text = ConsultaLotear.Hash;
        }        

        #endregion        

        

        private void txtSituacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_consultaLotear.Finalizada)
                txtSituacao.Text = "Consulta oficial";
            else
            {
                if (_consultaLotear.Situacao != null)
                {
                    if (_consultaLotear.Situacao.Id == (int)CartografiaConstantes.SituacaoConsulta.Adequada)
                        txtSituacao.Text = "Consulta especulativa adequada";
                    else if (_consultaLotear.Situacao.Id == (int)CartografiaConstantes.SituacaoConsulta.Inadequada)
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
            if (_consultaLotear.Finalizada)
            {
                if (_consultaLotear.Lancamento != null)
                {
                    txtSituacaoLanc.Text = _consultaLotear.Lancamento.LancamentoSituacaoMotivo + "/" + _consultaLotear.Lancamento.LancamentoSituacao;
                }
                else
                    txtSituacaoLanc.Text = "Aguardando impressão do boleto. Será necessário efetuar o pagamento da taxa para dar entrada no processo para lotear.";
            }
            else
                txtSituacaoLanc.Text = "Não se aplica";
        }        

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaLotear.Finalizada)
            {
                if (ConsultaLotear.Situacao.Id != (int)CartografiaConstantes.SituacaoConsulta.Adequada)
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

        private void xrSubConsemas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            SubConsema rel = new SubConsema();
            rel.ListaConsultaConsema = Singleton<BaseConsultaAtivFaemaBLL>.Instance.retornaAtividadesConsulta(_consultaLotear.Id);
            rel.Consulta = _consultaLotear;
            rel.geraRelatorio();
            xrSubConsemas.ReportSource = rel;
        }

        private void xrSubQuestoes_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            QuestoesAmbientais rel = new QuestoesAmbientais();
            rel.Consulta = _consultaLotear;
            rel.GerarRelatorio();
            xrSubQuestoes.ReportSource = rel;            
        }                
    }
}
