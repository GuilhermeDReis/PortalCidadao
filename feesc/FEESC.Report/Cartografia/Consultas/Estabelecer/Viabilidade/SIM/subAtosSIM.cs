using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.SIM
{
    public partial class subAtosSIM : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subAtosSIM()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                bindingSource1.DataSource = ConsultaViabilidade.AtividadesSim;

            }
            catch (Exception ex)
            {
                throw new Exception(" ato sanitários " + ex.Message);
            }
        }

    }
}
