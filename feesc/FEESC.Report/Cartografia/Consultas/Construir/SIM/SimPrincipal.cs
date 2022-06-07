using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Sim;
using FEESC.Model.BLL.Sim;
using FEESC.Report.Cartografia.Consultas.Construir.VISA;

namespace FEESC.Report.Cartografia.Consultas.Construir.SIM
{
    public partial class SimPrincipal : DevExpress.XtraReports.UI.XtraReport
    {
        private CaConsultaConstruirCDL _consulta;

        public CaConsultaConstruirCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        private IList<SnAtoCDL> atos;

        public SimPrincipal()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            AvaliaNecessidadeEnvioSIM();

            CriaSubReportAtos();
            CriaSubReportOrientacoes();
            CriaSubReportExigencias();
        }

        private void CriaSubReportExigencias()
        {
            SimExigencias rel = new SimExigencias();
            rel.GeraRelatorio();
            xrSubExigencias.ReportSource = rel;
        }

        private void AvaliaNecessidadeEnvioSIM()
        {
            List<SnAtoCDL> atos = new List<SnAtoCDL>();
            foreach (var ato in Consulta.AtividadesSim)
                atos.Add(ato.SnAto);

            if (Singleton<SnAtoBLL>.Instance.verificaListaAtosRequerAnalise(atos))
                lblAnaliseProjeto.Text = "O projeto deve ser enviado para análise do serviço de inspeção municipal.";
            else
                lblAnaliseProjeto.Text = "O projeto não necessita ser enviado para análise do serviço de inspeção municipal.";
        }

        private void CriaSubReportAtos()
        {
            atos = Singleton<CaConsultaConstruirAtivSimBLL>.Instance.RetornaAtosSimConsulta(Consulta.Id);
            SimAtosSelecionados rel = new SimAtosSelecionados();
            rel.Atos = atos;
            rel.GeraRelatorio();
            xrSubAtos.ReportSource = rel;
        }

        private void CriaSubReportOrientacoes()
        {
            IList<CaObservacaoCDL> observacoes = new List<CaObservacaoCDL>();
            List<string> str = new List<string>();

            foreach (SnAtoCDL ato in atos)
            {
                IList<CaObservacaoCDL> list = Singleton<AtoBLL>.Instance.RetornaOrientacoes(ato.Id);

                if (list != null)
                    foreach (var o in list)
                        if (!str.Contains(o.Descricao))
                        {
                            observacoes.Add(o);
                            str.Add(o.Descricao);
                        }
            }

            SimAtosOrientacoes rel = new SimAtosOrientacoes();
            rel.Orientacoes = observacoes;
            rel.GeraRelatorio();
            xrSubOrientacoes.ReportSource = rel;
        }

        private void VisaPrincipal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Consulta.AtividadesSim.Count == 0)
                e.Cancel = true;
        }
    }
}
