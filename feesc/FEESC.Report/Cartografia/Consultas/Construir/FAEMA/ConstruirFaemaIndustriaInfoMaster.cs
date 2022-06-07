using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirFaemaIndustriaInfoMaster : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaConsultaLoteCDL> _listaLotes;

        public IList<CaConsultaLoteCDL> ListaLotes
        {
            get { return _listaLotes; }
            set { _listaLotes = value; }
        }

        public ConstruirFaemaIndustriaInfoMaster()
        {
            InitializeComponent();
        }

        public void GeraRelatorio() {
            bsLote.DataSource = _listaLotes;
        }

        private void xrSubFaemaIndInfoZona_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ConstruirFaemaIndustriaInfoZona rel = new ConstruirFaemaIndustriaInfoZona();
            CaConsultaLoteCDL lote = (CaConsultaLoteCDL)GetCurrentRow();
            rel.ListaZonas = lote.Zonas;
            rel.GeraRelatorio();
            xrSubFaemaIndInfoZona.ReportSource = rel;
        }

        

    }
}
