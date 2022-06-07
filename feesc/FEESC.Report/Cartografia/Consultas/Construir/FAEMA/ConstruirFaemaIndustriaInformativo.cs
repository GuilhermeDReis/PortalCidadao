using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirFaemaIndustriaInformativo : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaCriterioCDL> _listaCrierio;

        public IList<CaCriterioCDL> ListaCriterio
        {
            get { return _listaCrierio; }
            set { _listaCrierio = value; }
        }

        

        public ConstruirFaemaIndustriaInformativo()
        {
            InitializeComponent();

        }

        public void GerarRelatorio() {
            bsCriterio.DataSource = _listaCrierio;
        }

    }
}
