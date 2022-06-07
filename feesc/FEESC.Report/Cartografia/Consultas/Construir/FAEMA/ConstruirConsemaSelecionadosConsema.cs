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
    public partial class ConstruirConsemaSelecionadosConsema : DevExpress.XtraReports.UI.XtraReport
    {

        #region Propriedades de entrada

        private IList<CaConsultaConstruirAtivFaemaCDL> _consemas;

        public IList<CaConsultaConstruirAtivFaemaCDL> Consemas
        {
            get
            {
                if (_consemas == null)
                    _consemas = new List<CaConsultaConstruirAtivFaemaCDL>();
                return _consemas;
            }
            set { _consemas = value; }
        }

        private FmConsemaCDL _consemaMaiorPortePotencial;
        public FmConsemaCDL ConsemaMaiorPortePotencial
        {
            get { return _consemaMaiorPortePotencial; }
            set { _consemaMaiorPortePotencial = value; }
        }

        #endregion

        public ConstruirConsemaSelecionadosConsema()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bindingSource.DataSource = Consemas;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaConstruirAtivFaemaCDL ativ = (CaConsultaConstruirAtivFaemaCDL)this.GetCurrentRow();
            pp.Text = "";

            if (ativ.Consema != null)
            {
                foreach (var p in ativ.Consema.PotPoluidor)
                    pp.Text += p.PotencialPoluidor.Descricao + ", ";

                if (!String.IsNullOrEmpty(pp.Text))
                    pp.Text = pp.Text.Remove(pp.Text.LastIndexOf(","));
            }
            else
                e.Cancel = true;
        }

        private void lbCompetencia_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaConstruirAtivFaemaCDL ativ = (CaConsultaConstruirAtivFaemaCDL)this.GetCurrentRow();
            lbCompetencia.Text = ativ.ObjAdequacao.CompetenciaMunicipal ? "FAEMA" : "FATMA";
        }                

        private void xrLabel1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaConstruirAtivFaemaCDL ativ = (CaConsultaConstruirAtivFaemaCDL)this.GetCurrentRow();
            if (ativ.Consema.Id == _consemaMaiorPortePotencial.Id)
                xrLabel1.Text += " (CONSEMA maior porte/potencial)";
            else
                xrLabel1.Text = string.Empty;
        }

    }
}
