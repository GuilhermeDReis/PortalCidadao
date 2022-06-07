using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Construir.PatrimonioCultural
{
    public partial class FotosPatrimonio : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<ArquivoCDL> _arquivos;

        public IList<ArquivoCDL> Arquivos
        {
            get { return _arquivos; }
            set { _arquivos = value; }
        }

        public FotosPatrimonio()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsFotos.DataSource = _arquivos;
        }

    }
}
