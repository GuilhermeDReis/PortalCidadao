using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Construir.Endereco
{
    public partial class ConstruirImovel : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<ViImovelCDL> _listaImovel;

        public IList<ViImovelCDL> ListaImovel
        {
            get { return _listaImovel; }
            set { _listaImovel = value; }
        }

        public ConstruirImovel()
        {
            InitializeComponent();
        }

        public void GeraRelatorio() {
            bsImovel.DataSource = _listaImovel;
        }

        private void ConstruirImovel_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_listaImovel.Count == 0)
                e.Cancel = true;
        }

    }
}
