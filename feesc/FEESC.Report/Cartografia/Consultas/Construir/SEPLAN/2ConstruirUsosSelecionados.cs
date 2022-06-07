using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;

namespace FEESC.Report.Cartografia.Consultas.Construir.SEPLAN
{
    public partial class ConstruirUsosSelecionados : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<CaConsultaLoteCDL> _listaLotes;

        public IList<CaConsultaLoteCDL> ListaLotes
        {
            get { return _listaLotes; }
            set { _listaLotes = value; }
        }


        public ConstruirUsosSelecionados()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsLote.DataSource = _listaLotes;
            CriaSubReportZonas();
        }

        #region Criação dos SubReports

        private void CriaSubReportZonas()
        {
            CaConsultaLoteCDL lote = (CaConsultaLoteCDL)this.GetCurrentRow();
            ConstruirZoneamento relZoneamento = new ConstruirZoneamento();

            if (lote != null)
            {
                relZoneamento.ListaZoneamento = Singleton<CaConsultaLoteZonaBLL>.Instance.RetornaLoteZona(lote.Id);
                relZoneamento.GeraRelatorio();
                xrSubZoneamento.ReportSource = relZoneamento;
            }
        }

        #endregion
    }
}
