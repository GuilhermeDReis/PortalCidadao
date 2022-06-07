using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class MultAlvaras : DevExpress.XtraReports.UI.XtraReport
    {
        IList<AlvaraSanitarioCDL> _listAlvara = null;

        public IList<AlvaraSanitarioCDL> ListaAlvara
        {
            get { return _listAlvara; }
            set { _listAlvara = value; }
        }

        public MultAlvaras()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            bsAlvaras.DataSource = ListaAlvara;
        }

        private void xrSubreport1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();

            AlvaraSanitario alvara = new AlvaraSanitario();
            if (alv != null)
            {
                alvara.AlvaraSanitarioCDL = alv;
                alvara.GerarRelatorio();
                xrSubreport1.ReportSource = alvara;
            }
        }

    }
}
