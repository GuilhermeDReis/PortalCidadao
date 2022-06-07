using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Visa.Afe
{
    public partial class AutFunRespTec : DevExpress.XtraReports.UI.XtraReport
    {
        public IList<VsAutFuncRespTecCDL> ResponsaveisTecnicos { get; set; }

        public AutFunRespTec()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bindingSource1.DataSource = ResponsaveisTecnicos;
        }

    }
}
