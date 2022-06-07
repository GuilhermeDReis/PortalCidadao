using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.Visa.Afe
{
    public partial class AutFunEquipe : DevExpress.XtraReports.UI.XtraReport
    {
        public IList<VsAutFuncEquipeCDL> Equipe { get; set; }

        public AutFunEquipe()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bindingSource1.DataSource = Equipe;
        }

    }
}
