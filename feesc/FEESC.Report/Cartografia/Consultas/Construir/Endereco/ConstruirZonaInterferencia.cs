using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Report.Cartografia.Consultas.Construir.Endereco
{
    public partial class ConstruirZonaInterferencia : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaConsultaInterferenciasCDL> _listaInterferencias;

        public IList<CaConsultaInterferenciasCDL> ListaInterferencias
        {
            get { return _listaInterferencias; }
            set { _listaInterferencias = value; }
        }

        public ConstruirZonaInterferencia()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsZonaInter.DataSource = _listaInterferencias;
        }

        private void lbObs_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaInterferenciasCDL obj = (CaConsultaInterferenciasCDL)this.GetCurrentRow();
            if (obj != null)
            {
                Singleton<CaConsultaInterferenciasBLL>.Instance.CurrentSession.Refresh(obj);
                lbObs.Text = Singleton<CaZonaInterferenciaObsBLL>.Instance.RetornaObservacoesInterferencia(obj.ZonaInterferencia.Id);
            }
        }

        private void ConstruirZonaInterferencia_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ListaInterferencias.Count == 0)
                e.Cancel = true;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaInterferenciasCDL interferencia = (CaConsultaInterferenciasCDL)this.GetCurrentRow();
            if (interferencia.SituacaoInterferencia != null)
            {
                if (interferencia.SituacaoInterferencia.Id == (int)CartografiaConstantes.SituacaoConsulta.Adequada
                    || interferencia.SituacaoInterferencia.Id == (int)CartografiaConstantes.SituacaoConsulta.Inadequada)
                {
                    CaConsultaInterParecerCDL parecer = Singleton<CaConsultaInterParecerBLL>.Instance.retornaParecerPorConsultaInterferencia(interferencia.Id);
                    if (parecer != null)
                    {
                        lbRotuloSituacao.Text = "Situação:";
                        lbSituacao.Text = interferencia.SituacaoInterferencia.Descricao;

                        lbRotuloParecer.Text = "Parecer:";
                        lbParecer.Text = parecer.Parecer;
                    }
                    else
                    {
                        lbRotuloSituacao.Text = String.Empty;
                        lbSituacao.Text = String.Empty;

                        lbRotuloParecer.Text = String.Empty;
                        lbParecer.Text = String.Empty;
                    }
                }
                else
                {
                    lbRotuloSituacao.Text = String.Empty;
                    lbSituacao.Text = String.Empty;

                    lbRotuloParecer.Text = String.Empty;
                    lbParecer.Text = String.Empty;
                }

                lblDocumentosParecer.Visible = Singleton<CaParecerArquivoBLL>.Instance.InterferenciaPossuiArquivos(interferencia.Id);
            }
        }
    }
}
