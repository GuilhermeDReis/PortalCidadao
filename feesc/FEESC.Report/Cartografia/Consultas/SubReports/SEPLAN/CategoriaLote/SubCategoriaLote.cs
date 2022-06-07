using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.SubReports.SEPLAN.CategoriaLote
{
    public partial class SubCategoriaLote : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaZonaCDL> _zonas;
        public IList<CaZonaCDL> Zonas
        {
            get { return _zonas; }
            set { _zonas = value; }
        }        

        public SubCategoriaLote()
        {
            InitializeComponent();            
        }

        public void geraRelatorio() {
            if (_zonas != null) {
                bsCategoriaLote.DataSource = _zonas;
            }
        }

    }
}
