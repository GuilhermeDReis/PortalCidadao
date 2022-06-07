using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Visa
{
    public partial class subVisa : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subVisa()
        {
            InitializeComponent();
        }
        
        public void CarregarDados()
        {
            try
            {
                subAtoSanitarios atos = new subAtoSanitarios();
                atos.ConsultaViabilidade = _consultaViabilidade;
                atos.CarregarDados();
                srAtosVisa.ReportSource = atos;

                subObservacoes observacoes = new subObservacoes();
                observacoes.ConsultaViabilidade = _consultaViabilidade;
                observacoes.CarregarDados();
                srObservacoes.ReportSource = observacoes;                
            }
            catch (Exception ex)
            {
                throw new Exception(" visa " + ex.Message);
            }
        }
    }
}
