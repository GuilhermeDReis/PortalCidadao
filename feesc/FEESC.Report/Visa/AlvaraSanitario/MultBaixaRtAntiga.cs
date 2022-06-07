using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class MultBaixaRtAntiga : DevExpress.XtraReports.UI.XtraReport
    {
        public MultBaixaRtAntiga()
        {
            InitializeComponent();
        }

        IList<AlvaraSanitarioCDL> _listBaixaRtAntiga = null;

        public IList<AlvaraSanitarioCDL> ListaBaixaRtAntiga
        {
            get { return _listBaixaRtAntiga; }
            set { _listBaixaRtAntiga = value; }
        }

        public void CarregarDados()
        {
            bsMultBaixaRtAntiga.DataSource = ListaBaixaRtAntiga;
        }

        private void srBaixaRtAntiga_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();

            BaixaRtAntigo alvara = new BaixaRtAntigo();
            if (alv != null)
            {
                alvara.AlvaraSanitarioCDL = alv;
                alvara.CarregarDados();
                srBaixaRtAntiga.ReportSource = alvara;
            }
        }

    }
}
