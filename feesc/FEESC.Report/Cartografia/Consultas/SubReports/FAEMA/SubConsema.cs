using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using System.Collections.Generic;
using FEESC.Model.CDL.Faema;


namespace FEESC.Report.Cartografia.Consultas.SubReports.FAEMA
{
    public partial class SubConsema : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<BaseConsultaAtivFaemaCDL> _listaConsultaConsema;
        public IList<BaseConsultaAtivFaemaCDL> ListaConsultaConsema
        {
            get { return _listaConsultaConsema; }
            set { _listaConsultaConsema = value; }
        }

        private ConsultaCDL _consulta;
        public ConsultaCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        public SubConsema()
        {
            InitializeComponent();
        }

        public void geraRelatorio() {
            bsConsultaConsema.DataSource = _listaConsultaConsema;
        }

        private void txtPotencialPoluidor_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            BaseConsultaAtivFaemaCDL ativ = (BaseConsultaAtivFaemaCDL)this.GetCurrentRow();
            txtPotencialPoluidor.Text = "";

            if (ativ.Consema != null)
            {
                foreach (var p in ativ.Consema.PotPoluidor)
                    txtPotencialPoluidor.Text += p.PotencialPoluidor.Descricao + ", ";

                if (!String.IsNullOrEmpty(txtPotencialPoluidor.Text))
                    txtPotencialPoluidor.Text = txtPotencialPoluidor.Text.Remove(txtPotencialPoluidor.Text.LastIndexOf(","));
            }
            else
                e.Cancel = true;
        }

        private void lbCompetencia_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            BaseConsultaAtivFaemaCDL ativ = (BaseConsultaAtivFaemaCDL)this.GetCurrentRow();
            lbCompetencia.Text = ativ.ObjAdequacao.CompetenciaMunicipal ? "FAEMA" : "FATMA";
        }

        private void xrSubreportCampo_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            BaseConsultaAtivFaemaCDL ativ = (BaseConsultaAtivFaemaCDL)this.GetCurrentRow();
            SubFaemaQuestionarioLicenca rel = new SubFaemaQuestionarioLicenca();
            if (ativ.Consema != null)
            {
                rel.Consema = ativ.Consema;
                rel.Consulta = _consulta;
                rel.GerarRelatorio();
                xrSubreportCampo.ReportSource = rel;
            }
            else
                e.Cancel = true;            
        }        
    }
}
