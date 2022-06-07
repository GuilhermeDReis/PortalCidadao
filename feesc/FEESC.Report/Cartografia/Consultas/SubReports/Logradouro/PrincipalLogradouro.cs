using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using System.Collections.Generic;
using FEESC.Model.BLL;
using System.Configuration;
using System.Data.OracleClient;
using FEESC.Model.BLL.Cartografia.Consultas.Construir.Relatorio;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using FEESC.Report.Cartografia.Consultas.SubReports.Logradouro;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Report.Cartografia.Consultas.SubReports.Logradouro
{
    public partial class PrincipalLogradouro : DevExpress.XtraReports.UI.XtraReport
    {
        private ConsultaCDL _consulta;

        public ConsultaCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        public PrincipalLogradouro()
        {
            InitializeComponent();
        }

        private void xrSubIndicesUrb_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            IndicesUrbanisticos relInd = new IndicesUrbanisticos();
            IList<int> listaIdsZona = new List<int>();

            if (Consulta != null)
            {
                IList<CaConsultaLoteCDL> lotes = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaLotesConsulta(Consulta.Id);

                if (lotes != null)
                {
                    foreach (var lote in lotes)
                    {
                        foreach (var zona in lote.Zonas)
                        {
                            if (!listaIdsZona.Contains(zona.Id))
                                listaIdsZona.Add(zona.Id);
                        }
                    }
                }
            }

            relInd.ListaZona = listaIdsZona;
            relInd.GeraRelatorio();
            xrSubIndicesUrb.ReportSource = relInd;
        }        

        private void xrSubLotes_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            LogradouroPorLotes relLotes = new LogradouroPorLotes();
            IList<CaConsultaLoteCDL> lotes = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaLotesConsulta(Consulta.Id);
            relLotes.Lotes = lotes;
            relLotes.GeraRelatorio();
            xrSubLotes.ReportSource = relLotes;
        }                
    }
}
