using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Secretaria;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz
{
    public partial class subCnaesSecundarios : DevExpress.XtraReports.UI.XtraReport
    {
        IList<CaSefazCnaeSelecionadoCDL> _cnaeSecundarios = null;

        public IList<CaSefazCnaeSelecionadoCDL> CnaeSecundarios
        {
            get { return _cnaeSecundarios; }
            set { _cnaeSecundarios = value; }
        }

        public subCnaesSecundarios()
        {
            InitializeComponent();
        }

        public void CarregaDados()
        {
            try
            {
                bsCnaeSecundarios.DataSource = _cnaeSecundarios;
            }
            catch (Exception ex)
            {
                throw new Exception(" cnaes secundários " + ex.Message);
            }

        }

        private void txtAtividadeMei_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaSefazCnaeSelecionadoCDL ativ = (CaSefazCnaeSelecionadoCDL)this.GetCurrentRow();
            if (ativ != null)
            {
                if (ativ.Mei != null)
                {
                    lbAtividadeMei.Visible = true;
                    txtAtividadeMei.Text = ativ.Mei.Descricao;
                }
            }
            else
            {
                lbAtividadeMei.Visible = false;
                txtAtividadeMei.Text = string.Empty;
            }
        }

        private void lbAtividadeMei_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

        private void txtSomenteEscritorio_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaSefazCnaeSelecionadoCDL ativ = (CaSefazCnaeSelecionadoCDL)this.GetCurrentRow();
            if (ativ.CnaeSomenteEscritorio)
                txtSomenteEscritorio.Text = "Somente escritório";
            else
                txtSomenteEscritorio.Text = string.Empty;
        }
    }
}
