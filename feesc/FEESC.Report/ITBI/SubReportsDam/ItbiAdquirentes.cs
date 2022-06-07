using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.ITBI;
using System.Collections.Generic;

namespace FEESC.Report.ITBI.SubReportsDam
{
    public partial class ItbiAdquirentes : DevExpress.XtraReports.UI.XtraReport
    {
        public ItbiAdquirentes(List<ViItbiPessoaAdquirenteCDL> dataSource)
        {
            InitializeComponent();

            bindingSource1.DataSource = dataSource;
        }
    }
}
