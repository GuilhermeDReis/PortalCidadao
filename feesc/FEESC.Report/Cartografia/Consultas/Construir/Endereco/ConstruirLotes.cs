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
using FEESC.Model.CDL.Cartografia.Consultas.Geral;

namespace FEESC.Report.Cartografia.Consultas.Construir.Endereco
{
    public partial class ConstruirLotes : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaConsultaLoteCDL> _listaLotes;
        private IList<CaConsultaInterferenciasCDL> _interferencias;

        public IList<CaConsultaLoteCDL> ListaLotes
        {
            get { return _listaLotes; }
            set { _listaLotes = value; }
        }

        CaConsultaConstruirCDL _consultaConstruir = null;

        public CaConsultaConstruirCDL ConsultaConstruir
        {
            get { return _consultaConstruir; }
            set { _consultaConstruir = value; } 
        }

        public ConstruirLotes()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsLotes.DataSource = _listaLotes;
        }

        private void xrSubImoveis_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaLoteCDL lote = (CaConsultaLoteCDL)this.GetCurrentRow();
            ConstruirImovel relImovel = new ConstruirImovel();
            if (lote != null)
            {
                relImovel.ListaImovel = Singleton<ViImovelBLL>.Instance.RecuperaImoveisDoLote(lote.Lote);
                relImovel.GeraRelatorio();
                xrSubImoveis.ReportSource = relImovel;
            }
        }

        private void CriaSubReportInterferenciasPassivel()
        {
            ConstruirZonasInterferencia rel = new ConstruirZonasInterferencia();
            rel.Consulta = ConsultaConstruir;
            rel.IdImovelLote = (this.GetCurrentRow() as CaConsultaLoteCDL).Imovel;
            rel.PassivelAnalise = true;
            rel.GeraRelatorio();
            xrSubreportZonasPassivel.ReportSource = rel;

        }

        private void CriaSubReportInterferenciasNaoPassivel()
        {
            ConstruirZonasInterferencia rel2 = new ConstruirZonasInterferencia();
            rel2.Consulta = ConsultaConstruir;
            rel2.IdImovelLote = (this.GetCurrentRow() as CaConsultaLoteCDL).Imovel;
            rel2.PassivelAnalise = false;
            rel2.GeraRelatorio();
            xrSubreportZonasNaoPassivel.ReportSource = rel2;
        }

        private void xrSubreportZonasPassivel_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CriaSubReportInterferenciasPassivel();
        }

        private void xrSubreportZonasNaoPassivel_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CriaSubReportInterferenciasNaoPassivel();
        }
    }
}
