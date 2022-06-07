using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Fluxo;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirFaemaLicencaRequeridaLicenca : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<SwFiscTipoProcessoCDL> _licencas;

        public IList<SwFiscTipoProcessoCDL> Licencas
        {
            get { return _licencas; }
            set { _licencas = value; }
        }

        public ConstruirFaemaLicencaRequeridaLicenca()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {            
            bindingSource.DataSource = Licencas;
        }

        private void AdicionaLicencasQuestionario() { 
            
        }
    }
}
