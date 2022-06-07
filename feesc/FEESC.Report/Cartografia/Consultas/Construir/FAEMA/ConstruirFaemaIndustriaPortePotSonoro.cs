using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirFaemaIndustriaPortePotSonoro : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<CaConsultaFaemaAdequacaoCDL> _listaAdequacao;

        public IList<CaConsultaFaemaAdequacaoCDL> ListaAdequacao
        {
            get { return _listaAdequacao; }
            set { _listaAdequacao = value; }
        }

        public ConstruirFaemaIndustriaPortePotSonoro()
        {
            InitializeComponent();
        }

        public void GeraRelatorio() {
            bsAdequacao.DataSource = _listaAdequacao;
        }

        private void pnPotSonoro_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaFaemaAdequacaoCDL adequacao = (CaConsultaFaemaAdequacaoCDL)this.GetCurrentRow();
            if (adequacao.AdequacaoPotSonoro != null)
                pnPotSonoro.Visible = true;
            else
                pnPotSonoro.Visible = false;
        }
    }
}
