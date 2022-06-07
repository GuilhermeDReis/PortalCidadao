using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.Visa.Receituario
{
    public partial class AutorizacaoTerceirosTipos : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<ReceitaTipoCDL> _listaReceitaTipo;

        public IList<ReceitaTipoCDL> ListaReceitaTipo
        {
            get { return _listaReceitaTipo; }
            set { _listaReceitaTipo = value; }
        }

        public AutorizacaoTerceirosTipos()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsReceitasTipo.DataSource = ListaReceitaTipo;
        }

    }
}
