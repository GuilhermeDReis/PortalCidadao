using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class ResumoProcessoAtos : DevExpress.XtraReports.UI.XtraReport
    {

        private List<AtoCDL> _atos;

        public List<AtoCDL> Atos
        {
            get { return _atos; }
            set { _atos = value; }
        }

        public ResumoProcessoAtos()
        {
            InitializeComponent();
        }

        private void geraRelatorio()
        {
            bindingSource.DataSource = Atos;
        }

    }
}
