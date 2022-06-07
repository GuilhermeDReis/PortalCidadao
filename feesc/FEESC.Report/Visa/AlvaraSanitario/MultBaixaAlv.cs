using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class MultBaixaAlv : DevExpress.XtraReports.UI.XtraReport
    {

        IList<AlvaraSanitarioCDL> _listAlvaraBaixa = null;

        public IList<AlvaraSanitarioCDL> ListaAlvaraBaixa
        {
            get { return _listAlvaraBaixa; }
            set { _listAlvaraBaixa = value; }
        }

        public void GerarRelatorio()
        {
            bsBaixaAlvara.DataSource = ListaAlvaraBaixa;
        }

        public MultBaixaAlv()
        {
            InitializeComponent();
        }

        private void subMultBaixa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();

            BaixaDeAlvara alvara = new BaixaDeAlvara();
            if (alv != null)
            {
                alvara.AlvaraSanitarioCDL = alv;
                alvara.GerarRelatorio();
                subMultBaixa.ReportSource = alvara;
            }
        }

    }
}
