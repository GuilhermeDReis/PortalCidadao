using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Construir.VISA
{
    public partial class VisaAtosSelecionados : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<AtoCDL> _atos;

        public IList<AtoCDL> Atos
        {
            get { return _atos; }
            set { _atos = value; }
        }

        public void GeraRelatorio()
        {
            bindingSourceAtos.DataSource = Atos;
        }

        public VisaAtosSelecionados()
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
