using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.SIM
{
    public partial class subObservacoesSIM : DevExpress.XtraReports.UI.XtraReport
    {

        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }
        public subObservacoesSIM()
        {
            InitializeComponent();
        }

        public void CarregaDados()
        {

            subObsOrientacoesSIM ori = new subObsOrientacoesSIM();
            ori.ConsultaViabilidade = ConsultaViabilidade;
            ori.CarregarDados();
            srOrientacoes.ReportSource = ori;

            subObsExigenciasSIM exi = new subObsExigenciasSIM();
            exi.ConsultaViabilidade = ConsultaViabilidade;
            exi.CarregarDados();
            srExigencias.ReportSource = exi;


        }

    }
}
