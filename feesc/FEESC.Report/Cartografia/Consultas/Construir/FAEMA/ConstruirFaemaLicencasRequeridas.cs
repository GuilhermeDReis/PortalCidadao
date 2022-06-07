using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Fluxo;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirFaemaLicencasRequeridas : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<SwFiscTipoProcessoCDL> _licencas;

        public IList<SwFiscTipoProcessoCDL> Licencas
        {
            get { return _licencas; }
            set { _licencas = value; }
        }


        public ConstruirFaemaLicencasRequeridas()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            ConstruirFaemaLicencaRequeridaLicenca rel = new ConstruirFaemaLicencaRequeridaLicenca();
            rel.Licencas = Licencas;
            rel.GerarRelatorio();
            xrSubLicencasRequeridas.ReportSource = rel;
        }

        private void ConstruirFaemaLicencasRequeridas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Licencas.Count == 0)
                e.Cancel = true;
        }

    }
}
