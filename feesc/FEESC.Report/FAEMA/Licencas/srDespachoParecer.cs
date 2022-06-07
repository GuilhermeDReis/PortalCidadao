using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;

namespace FEESC.Report.FAEMA.Licencas
{
    public partial class srDespachoParecer : DevExpress.XtraReports.UI.XtraReport
    {
        public srDespachoParecer()
        {
            InitializeComponent();
        }

        public void CarregarDespachoParecer(FmParecerDespachoCDL despacho)
        {
            if (despacho != null)
            {
                rtTextoDespacho.Text = despacho.Texto;
            }
        }

    }
}
