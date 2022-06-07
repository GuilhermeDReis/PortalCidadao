using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Seplan
{
    public partial class subEstudos : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<CaConsultaEstudoCDL> _listaEstudos;

        public IList<CaConsultaEstudoCDL> ListaEstudos
        {
            get { return _listaEstudos; }
            set { _listaEstudos = value; }
        }

        public subEstudos()
        {
            InitializeComponent();
        }

        public void geraRelatorio() {
            bsEstudos.DataSource = _listaEstudos;
        }

    }
}
