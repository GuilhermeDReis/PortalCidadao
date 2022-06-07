using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.BLL;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Seplan
{
    public partial class subZonasInterferencias : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subZonasInterferencias()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            IList<CaZonaInterferenciaCDL> listaZonas = new List<CaZonaInterferenciaCDL>();

            foreach(CaConsultaInterferenciasCDL interferencia in _consultaViabilidade.ZonasInterferencia)
                listaZonas.Add(interferencia.ZonaInterferencia);

            bsZonaInterferencia.DataSource = listaZonas;
        }

    }

}
