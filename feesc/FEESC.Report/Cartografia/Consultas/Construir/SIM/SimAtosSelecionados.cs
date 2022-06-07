using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using FEESC.Model.CDL.Sim;

namespace FEESC.Report.Cartografia.Consultas.Construir.SIM
{
    public partial class SimAtosSelecionados : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<SnAtoCDL> _atos;

        public IList<SnAtoCDL> Atos
        {
            get { return _atos; }
            set { _atos = value; }
        }

        public void GeraRelatorio()
        {
            bindingSourceAtos.DataSource = Atos;
        }

        public SimAtosSelecionados()
        {
            InitializeComponent();
        }

        private void AtosSelecionados_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Atos.Count == 0)
                e.Cancel = true;                
        }

    }
}
