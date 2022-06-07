using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Faema
{
    public partial class subFaema : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subFaema()
        {
            InitializeComponent();
        }

        public void CarregaDados()
        {
            try
            {                                                
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void srTodosConsemas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            subConsemas consemas = new subConsemas();
            consemas.ConsultaViabilidade = _consultaViabilidade;
            consemas.CarregarDados();
            srTodosConsemas.ReportSource = consemas;
        }

        private void srCondicionantesAmbientais_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            subCondicionantesAmbientais condicionantes = new subCondicionantesAmbientais();
            condicionantes.ConsultaViabilidade = _consultaViabilidade;
            if (condicionantes.CarregarRelatorio())
            {
                e.Cancel = false;
                srCondicionantesAmbientais.ReportSource = condicionantes;
            }
            else
            {
                srCondicionantesAmbientais.Visible = false;
                e.Cancel = true;
            }
        }

        private void srCondicoesGerais_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

            IList<CaObservacaoCDL> obs = Singleton<CaObservacaoBLL>.Instance.RetornaRestricoesPorSecretaria(CartografiaConstantes.SecFaema, CartografiaConstantes.ConsultaEstabelecer);
            if (obs.Count > 0)
            {
                subObservacoesGeraisFaema observacoesGerais = new subObservacoesGeraisFaema();
                observacoesGerais.ListaObservacao = obs;
                observacoesGerais.CarregarDados();
                srCondicoesGerais.ReportSource = observacoesGerais;
                e.Cancel = false;
            }
            else
                e.Cancel = true;
        }

        private void srPorteSonoro_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            subPorteSonoro porteSonoro = new subPorteSonoro();
            porteSonoro.ConsultaViabilidade = _consultaViabilidade;
            if (porteSonoro.CarregouDados())
            {
                e.Cancel = false;
                srPorteSonoro.ReportSource = porteSonoro;
            }
            else
                e.Cancel = true;
        }

        private void srIndustria_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            subIndustria industria = new subIndustria();
            industria.ConsultaViabilidade = _consultaViabilidade;
            if (industria.CarregarDados())
            {
                srIndustria.ReportSource = industria;
                e.Cancel = false;
            }
            else
                e.Cancel = true;
        }

    }
}
