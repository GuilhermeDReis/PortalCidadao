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
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL;

namespace FEESC.Report.Cartografia.Consultas.Construir.VISA
{
    public partial class VisaPrincipal : DevExpress.XtraReports.UI.XtraReport
    {
        private CaConsultaConstruirCDL _consulta;

        public CaConsultaConstruirCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        private IList<AtoCDL> atos;

        public VisaPrincipal()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            AvaliaNecessidadeEnvioVisa();
            CriaSubReportAtos();
            CriaSubReportOrientacoes();
            CriaSubReportExigencias();
        }

        private void CriaSubReportExigencias()
        {
            VisaExigencias rel = new VisaExigencias();

            IList<CaObservacaoCDL> exigencias = new List<CaObservacaoCDL>();
            List<String> str = new List<string>();

            foreach (AtoCDL ato in atos)
            {
                IList<CaObservacaoCDL> list = Singleton<AtoBLL>.Instance.RetornaExigencias(ato.Id);

                if (list != null)
                    foreach (var o in list)
                        if (!str.Contains(o.Descricao))
                        {
                            exigencias.Add(o);
                            str.Add(o.Descricao);
                        }
            }
            rel.ListaExigencias = exigencias;
            rel.GeraRelatorio();
            xrSubExigencias.ReportSource = rel;
        }

        private void AvaliaNecessidadeEnvioVisa()
        {
            List<AtoCDL> atos = new List<AtoCDL>();
            foreach (var ato in Consulta.AtividadesVisa)
                atos.Add(ato.Ato);

            if (Singleton<AtoBLL>.Instance.verificaListaAtosRequerAnalise(atos))
                lblAnaliseProjeto.Text = "O projeto deve ser enviado para análise da vigilância sanitária.";
            else
                lblAnaliseProjeto.Text = "O projeto não necessita ser enviado para análise da vigilância sanitária.";
        }

        private void CriaSubReportAtos()
        {
            atos = Singleton<CaConsultaConstruirAtivVisaBLL>.Instance.RetornaAtosVisaConsulta(Consulta.Id, false);
            VisaAtosSelecionados rel = new VisaAtosSelecionados();
            rel.Atos = atos;
            rel.GeraRelatorio();
            xrSubAtos.ReportSource = rel;
        }

        private void CriaSubReportOrientacoes()
        {
            IList<CaObservacaoCDL> observacoes = new List<CaObservacaoCDL>();
            List<String> str = new List<string>();

            foreach (AtoCDL ato in atos)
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

            IList<CaConsultaQuestionarioCDL> questionarios = Singleton<CaConsultaQuestionarioBLL>.Instance.retornaRespostasConsultaComAtoVisa(Consulta.Id);
            if (questionarios != null)
            {
                foreach (var q in questionarios)
                {
                    IList<CaObservacaoCDL> obs = Singleton<AtoBLL>.Instance.RetornaOrientacoes(q.QuestionarioResposta.AtoVisa.Value);
                    foreach (var o in obs)
                    {
                        if (!str.Contains(o.Descricao))
                        {
                            observacoes.Add(o);
                            str.Add(o.Descricao);
                        }
                    }
                }
            }

            VisaAtosOrientacoes rel = new VisaAtosOrientacoes();
            rel.Orientacoes = observacoes;
            rel.GeraRelatorio();
            xrSubOrientacoes.ReportSource = rel;
        }

        private void VisaPrincipal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Consulta.AtividadesVisa.Count == 0)
                e.Cancel = true;
        }        
    }
}
