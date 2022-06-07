using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.SIM
{
    public partial class subSIM : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subSIM()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                subAtosSIM atos = new subAtosSIM();
                atos.ConsultaViabilidade = ConsultaViabilidade;
                atos.CarregarDados();
                stAtosSIM.ReportSource = atos;

                subObservacoesSIM obs = new subObservacoesSIM();
                obs.ConsultaViabilidade = ConsultaViabilidade;
                obs.CarregaDados();
                srObservacoes.ReportSource = obs;

            }
            catch (Exception ex)
            {
                throw new Exception (" erro SIM " +  ex.Message);
            }
        }

    }
}
