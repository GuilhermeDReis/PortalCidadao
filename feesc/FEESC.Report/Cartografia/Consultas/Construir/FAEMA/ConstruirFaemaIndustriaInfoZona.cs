using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirFaemaIndustriaInfoZona : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaZonaCDL> _listaZonas;

        public IList<CaZonaCDL> ListaZonas
        {
            get { return _listaZonas; }
            set { _listaZonas = value; }
        }

        public ConstruirFaemaIndustriaInfoZona()
        {
            InitializeComponent();
        }


        public void GeraRelatorio() {
            bsZona.DataSource = _listaZonas;
        }

        private void xrSubCriterio_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaZonaCDL zona = (CaZonaCDL)this.GetCurrentRow();
            if (zona != null)
            {
                CaPorteCDL maiorPorte = Singleton<CaPorteBLL>.Instance.RetornaPorteMaiorPesoParaZoneamentoFaemaIndustria(zona.Id);
                IList<CaCriterioCDL> criterios = Singleton<CaCriterioBLL>.Instance.RetornaCriteriosFaemaIndustria(maiorPorte.Id);

                ConstruirFaemaIndustriaInformativo rel = new ConstruirFaemaIndustriaInformativo();
                rel.ListaCriterio = criterios;
                rel.GerarRelatorio();
                xrSubCriterio.ReportSource = rel;
            }
            else
                e.Cancel = true;
        }
        
    }
}
