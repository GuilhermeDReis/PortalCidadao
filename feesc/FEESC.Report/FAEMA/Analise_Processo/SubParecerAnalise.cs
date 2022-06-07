using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace FEESC.Report.FAEMA.Analise_Processo
{
    public partial class SubParecerAnalise : DevExpress.XtraReports.UI.XtraReport
    {
        public SubParecerAnalise()
        {
            InitializeComponent();
        }

        public void InserirParecer(string textoParecer)
        {
            rtParecer.Text = textoParecer;
        }

    }
}
