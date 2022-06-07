using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;

namespace FEESC.Report.Cartografia.Consultas.Construir.Endereco
{
    public partial class ConstruirZonasInterferencia : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaConstruirCDL _consulta;

        public CaConsultaConstruirCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        private bool _passivelAnalise;

        public bool PassivelAnalise
        {
            get { return _passivelAnalise; }
            set { _passivelAnalise = value; }
        }

        private int _idImovelLote;

        public int IdImovelLote
        {
            get { return _idImovelLote; }
            set { _idImovelLote = value; }
        }

        public ConstruirZonasInterferencia()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            lblTipoZona.Text = PassivelAnalise ? "Pode sofrer interferência de:" : "Sofre interferência de:";

            ConstruirZonaInterferencia rel = new ConstruirZonaInterferencia();

            List<CaConsultaInterferenciasCDL> interferencias = new List<CaConsultaInterferenciasCDL>();
            foreach (var i in Consulta.ZonasInterferencia)
            {
                if (i.IdImovelLote.Value == IdImovelLote)
                {
                    if (PassivelAnalise && i.ZonaInterferencia.PassivoAnalise)
                    {
                        if (!interferencias.Contains(i))
                            interferencias.Add(i);
                    }
                    else if (!PassivelAnalise && !i.ZonaInterferencia.PassivoAnalise)
                    {
                        if (!interferencias.Contains(i))
                            interferencias.Add(i);
                    }
                }
            }

            rel.ListaInterferencias = interferencias;
            rel.GeraRelatorio();
            xrSubZonasInterferencia.ReportSource = rel;
        }

        private void ConstruirZonasInterferencia_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            List<CaConsultaInterferenciasCDL> interferencias = new List<CaConsultaInterferenciasCDL>();
            foreach (var i in Consulta.ZonasInterferencia)
            {
                if (i.IdImovelLote.Value == IdImovelLote)
                {
                    if (PassivelAnalise && i.ZonaInterferencia.PassivoAnalise)
                    {
                        if (!interferencias.Contains(i))
                            interferencias.Add(i);
                    }
                    else if (!PassivelAnalise && !i.ZonaInterferencia.PassivoAnalise)
                    {
                        if (!interferencias.Contains(i))
                            interferencias.Add(i);
                    }
                }
            }

            if (interferencias.Count == 0)
                e.Cancel = true;
        }
    }
}
