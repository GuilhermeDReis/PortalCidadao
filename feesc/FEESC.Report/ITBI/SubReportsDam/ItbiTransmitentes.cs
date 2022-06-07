using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.ITBI;

namespace FEESC.Report.ITBI.SubReportsDam
{
    public partial class ItbiTransmitentes : DevExpress.XtraReports.UI.XtraReport
    {
        public ItbiTransmitentes(List<ViItbiPessoaTransmitenteCDL> dataSource)
        {
            InitializeComponent();

            bindingSource1.DataSource = dataSource;
        }
    }
}
