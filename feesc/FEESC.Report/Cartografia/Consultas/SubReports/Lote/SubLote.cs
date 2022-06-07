using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Report.Cartografia.Consultas.SubReports.Interferencia;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Report.Cartografia.Consultas.SubReports.SEPLAN.CategoriaLote;

namespace FEESC.Report.Cartografia.Consultas.SubReports.Lote
{
    public partial class SubLote : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaConsultaLoteCDL> _listaLotes;        
        public IList<CaConsultaLoteCDL> ListaLotes
        {
            get { return _listaLotes; }
            set { _listaLotes = value; }
        }

        public SubLote()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsLotes.DataSource = _listaLotes;
        }

        private void xrSubreportInterferencia_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaLoteCDL inter = (CaConsultaLoteCDL)this.GetCurrentRow();
            SubConsultaInterferencia subInter = new SubConsultaInterferencia();
            subInter.ListaInterferencias = Singleton<CaConsultaInterferenciasBLL>.Instance.RetornaInterferenciasConsultaLote(inter.Consulta.Id, inter.Imovel);
            subInter.GeraRelatorio();
            xrSubreportInterferencia.ReportSource = subInter;
        }

        private void xrSubreportCategoriaLote_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaLoteCDL lote = (CaConsultaLoteCDL)this.GetCurrentRow();
            SubCategoriaLote rel = new SubCategoriaLote();
            rel.Zonas = lote.Zonas;
            rel.geraRelatorio();
            xrSubreportCategoriaLote.ReportSource = rel;
        }                        
    }
}
