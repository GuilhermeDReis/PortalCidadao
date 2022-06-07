using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class MultLicencas : DevExpress.XtraReports.UI.XtraReport
    {
        public MultLicencas()
        {
            InitializeComponent();
        }

        IList<LicencaTransporteCDL> _listLicen = null;

        public IList<LicencaTransporteCDL> ListaLicen
        {
            get { return _listLicen; }
            set { _listLicen = value; }
        }


        public void CarregarDados()
        {
            bsMultLicen.DataSource = ListaLicen;
        }

        private void xrSubreport1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var licen = (LicencaTransporteCDL)GetCurrentRow();

            FEESC.Report.Visa.LicencaTransporte.LicencaTransporte licenca = new FEESC.Report.Visa.LicencaTransporte.LicencaTransporte();
            if (licen != null)
            {
                licenca.LicencaTransporteCDL = licen;
                licenca.GerarRelatorio();
                xrSubreport1.ReportSource = licenca;
            }
        }
    }
}
