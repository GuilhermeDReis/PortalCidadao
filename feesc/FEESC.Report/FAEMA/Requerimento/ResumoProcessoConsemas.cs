using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using System.Collections.Generic;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class ResumoProcessoConsemas : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<FmConsemaCDL> _consemas;

        public IList<FmConsemaCDL> Consemas
        {
            get { return _consemas; }
            set { _consemas = value; }
        }

        public ResumoProcessoConsemas()
        {
            InitializeComponent();
        }

        public void gerarRelatorio()
        {
            bindingSource.DataSource = Consemas;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
        
        }

        private void ResumoProcessoConsemas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            gerarRelatorio();
        }

    }
}
