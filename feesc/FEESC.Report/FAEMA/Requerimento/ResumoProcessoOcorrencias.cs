using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using System.Collections.Generic;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class ResumoProcessoOcorrencias : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<GnOcorrenciaProcessoCDL> _ocorrencias;

        public IList<GnOcorrenciaProcessoCDL> Ocorrencias
        {
            get { return _ocorrencias; }
            set { _ocorrencias = value; }
        }

        public ResumoProcessoOcorrencias()
        {
            InitializeComponent();
        }

        private void gerarRelatorio()
        {
            bindingSource1.DataSource = Ocorrencias;
        }

        private void ResumoProcessoOcorrencias_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            gerarRelatorio();
        }

    }
}
