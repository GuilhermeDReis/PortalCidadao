using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia;
using System.Collections.Generic;
using FEESC.Model.BLL;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia;
using FEESC.Model.BLL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Seplan
{
    public partial class subGeologia : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subGeologia()
        {
            InitializeComponent();
        }

        private void lbObs_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaInterferenciasCDL obj = (CaConsultaInterferenciasCDL)this.GetCurrentRow();
            if (obj != null)
            {
                if (obj.Detalhes == CartografiaConstantes.GeologiaLiberada)
                    obj.Restricao = Singleton<CaParametroBLL>.Instance.SelectByKey(96).Valor;
                else
                {
                    Singleton<CaConsultaBLL>.Instance.CurrentSession.Refresh(obj);
                    lbObs.Text = Singleton<CaZonaInterferenciaObsBLL>.Instance.RetornaObservacoesInterferencia(obj.ZonaInterferencia.Id);
                }
            }
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
        }

        public void CarregaDados()
        {
            if (_consultaViabilidade.ZonasInterferencia != null)
                if (_consultaViabilidade.ZonasInterferencia != null)
                {
                    bsGeologia.DataSource = _consultaViabilidade.ZonasInterferencia;
                    this.Visible = true;
                }
                else
                    this.Visible = false;
            else
                this.Visible = false;
        }

        private void lbParecer_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbParecer.Visible = !string.IsNullOrEmpty(lbParecer.Text);
            lbRotuloParecer.Visible = !string.IsNullOrEmpty(lbParecer.Text);
        }

        private void xrLabel4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrLabel3.Visible = !string.IsNullOrEmpty(xrLabel4.Text);
        }

        private void lblDocumentosParecer_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lblDocumentosParecer.Visible = !string.IsNullOrEmpty(lbParecer.Text);
        }
    }
}
