using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Report.Cartografia.Consultas.Construir.TrechosLograouros
{
    public partial class GabaritosRua : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<LogradouroCDL> _logradouros;

        public IList<LogradouroCDL> Logradouros
        {
            get { return _logradouros; }
            set { _logradouros = value; }
        }

        public GabaritosRua()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsLogradouros.DataSource = Logradouros;
        }

        private void xrSubGabarito_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            LogradouroCDL logradouro = (LogradouroCDL)this.GetCurrentRow();
            GabaritoRua rel = new GabaritoRua();
            rel.IdLogradouro = logradouro.Id;
            xrSubGabarito.ReportSource = rel;
            rel.GeraRelatorio();
        }
    }
}
