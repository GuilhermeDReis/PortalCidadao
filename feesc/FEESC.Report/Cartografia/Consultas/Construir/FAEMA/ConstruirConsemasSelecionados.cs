using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirConsemasSelecionados : DevExpress.XtraReports.UI.XtraReport
    {

        #region Propriedades de entrada

        private IList<CaConsultaConstruirAtivFaemaCDL> _atividadesFaema;
        public IList<CaConsultaConstruirAtivFaemaCDL> AtividadesFaema
        {
            get { return _atividadesFaema; }
            set { _atividadesFaema = value; }
        }

        private FmConsemaCDL _consemaMaiorPortePotencial;
        public FmConsemaCDL ConsemaMaiorPortePotencial
        {
            get { return _consemaMaiorPortePotencial; }
            set { _consemaMaiorPortePotencial = value; }
        }

        private List<FmConsemaCDL> Consemas = new List<FmConsemaCDL>();

        #endregion

        public ConstruirConsemasSelecionados()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            CriaSubReportConsema();
        }

        #region Criação dos SubReports

        public void CriaSubReportConsema()
        {
            ConstruirConsemaSelecionadosConsema rel = new ConstruirConsemaSelecionadosConsema();

            foreach (var ativ in AtividadesFaema)
            {
                if (ativ.Consema != null)
                    Consemas.Add(ativ.Consema);
            }

            rel.Consemas = AtividadesFaema;
            rel.ConsemaMaiorPortePotencial = _consemaMaiorPortePotencial;
            rel.GerarRelatorio();
            srConsemas.ReportSource = rel;
        }

        #endregion

        private void ConstruirConsemasSelecionados_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Consemas.Count == 0)
                e.Cancel = true;
        }

    }
}
