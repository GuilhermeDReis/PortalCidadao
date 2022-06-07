using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class MultBaixaRt : DevExpress.XtraReports.UI.XtraReport
    {
        IList<VsAlvsanRespTecBaixaCDL> _listBaixaRt = null;

        public IList<VsAlvsanRespTecBaixaCDL> ListaBaixaRt
        {
            get { return _listBaixaRt; }
            set { _listBaixaRt = value; }
        }

        public MultBaixaRt()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            bsMultBaixaRt.DataSource = ListaBaixaRt;
        }

        private void subMultBaixaRt_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvsanRespTecBaixaCDL)GetCurrentRow();

            BaixaRt alvara = new BaixaRt();
            if (alv != null)
            {
                alvara.AlvaraSanitarioBaixaRt = alv;
                alvara.CarregarDados();
                subMultBaixaRt.ReportSource = alvara;
            }
        }

    }
}
