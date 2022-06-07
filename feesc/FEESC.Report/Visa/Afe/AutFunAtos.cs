using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Visa.Afe
{
    public partial class AutFunAtos : DevExpress.XtraReports.UI.XtraReport
    {
        public IList<VsAutFuncAtoCDL> Atos { get; set; }

        public AutFunAtos()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bindingSource1.DataSource = Atos;
        }

    }
}
