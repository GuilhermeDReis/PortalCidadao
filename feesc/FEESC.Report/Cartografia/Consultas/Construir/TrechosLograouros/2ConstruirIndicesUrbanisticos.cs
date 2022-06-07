using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Construir.TrechosLograouros
{
    public partial class ConstruirIndicesUrbanisticos : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<int> _listaZona;

        public IList<int> ListaZona
        {
            get { return _listaZona; }
            set { _listaZona = value; }
        }

        public ConstruirIndicesUrbanisticos()
        {
            InitializeComponent();
        }

        public void GeraRelatorio() {
            bsIndiceUrbanistico.DataSource = Singleton<CaIndiceUrbanisticoBLL>.Instance.RetornaIndicesUrbanisticos(_listaZona);
        }

    }
}
