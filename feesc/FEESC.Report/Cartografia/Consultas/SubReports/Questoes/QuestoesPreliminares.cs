using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using System.Collections.Generic;
using FEESC.Model.BLL;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Report.Cartografia.Consultas.Construir.VISA;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Report.Cartografia.Consultas.SubReports.Questoes
{
    public partial class QuestoesPreliminares : DevExpress.XtraReports.UI.XtraReport
    {

        private ConsultaCDL _consulta;

        public ConsultaCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        private IList<CaConsultaQuestionarioCDL> questoes = new List<CaConsultaQuestionarioCDL>();

        public QuestoesPreliminares()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            questoes = Singleton<CaConsultaQuestionarioBLL>.Instance.RecuperaQuestoesConsulta(Consulta.Id);            
            bindingSourceQuestoes.DataSource = questoes;
        }

        private void QuestoesPreliminaresConstruir_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (questoes.Count == 0)
                e.Cancel = true;
        }

        #region Controle da visibilidade dos componentes

        private void xrLabel7_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrLabel7.Visible = ExisteAtoVisa();
        }
       
        private void lbAtoVisaResposta_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ExisteAtoVisa())
                lbAtoVisaResposta.Text = RecuperaAtoVisa();
            else
                lbAtoVisaResposta.Visible = false;
        }

        private void xrLabel8_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrLabel8.Visible = ExisteAtoVisa();
        }

        private void xrLabel9_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrLabel9.Visible = ExisteAtoVisa();
        }

        #endregion

        #region Questões VISA

        private bool ExisteAtoVisa()
        {
            CaConsultaQuestionarioCDL quest = (CaConsultaQuestionarioCDL)this.GetCurrentRow();
            if (quest != null)
            {
                if (quest.QuestionarioResposta.AtoVisa.HasValue)
                    return true;
            }
            return false;
        }

        private String RecuperaAtoVisa()
        {
            if (ExisteAtoVisa())
            {
                CaConsultaQuestionarioCDL quest = (CaConsultaQuestionarioCDL)this.GetCurrentRow();
                AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(quest.QuestionarioResposta.AtoVisa.Value);
                return ato.Descricao;
            }
            return string.Empty;
        }

        private IList<CaObservacaoCDL> RecuperaOrientacoesAtoVisa()
        {
            IList<CaObservacaoCDL> observacoes = new List<CaObservacaoCDL>();
            List<String> str = new List<string>();

            if (ExisteAtoVisa())
            {
                CaConsultaQuestionarioCDL quest = (CaConsultaQuestionarioCDL)this.GetCurrentRow();
                IList<CaObservacaoCDL> obs = Singleton<AtoBLL>.Instance.RetornaOrientacoes(quest.QuestionarioResposta.AtoVisa.Value);
                foreach (var o in obs)
                {
                    if (!str.Contains(o.Descricao))
                    {
                        observacoes.Add(o);
                        str.Add(o.Descricao);
                    }
                }

                return observacoes;
            }
            else
                return null;
        }

        private IList<CaObservacaoCDL> RecuperaExigenciasAtoVisa()
        {
            IList<CaObservacaoCDL> exigencias = new List<CaObservacaoCDL>();
            List<String> str = new List<string>();

            if (ExisteAtoVisa())
            {
                CaConsultaQuestionarioCDL quest = (CaConsultaQuestionarioCDL)this.GetCurrentRow();
                IList<CaObservacaoCDL> obs = Singleton<AtoBLL>.Instance.RetornaExigencias(quest.QuestionarioResposta.AtoVisa.Value);
                foreach (var o in obs)
                {
                    if (!str.Contains(o.Descricao))
                    {
                        exigencias.Add(o);
                        str.Add(o.Descricao);
                    }
                }

                return exigencias;
            }
            else
                return null;
        }

        private void xrSubOrientacaoVisa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            VisaAtosOrientacoes rel = new VisaAtosOrientacoes();
            rel.Orientacoes = RecuperaOrientacoesAtoVisa();
            if (rel.Orientacoes != null)
            {
                e.Cancel = false;
                rel.GeraRelatorio();
                xrSubOrientacaoVisa.ReportSource = rel;
            }
            else
                e.Cancel = true;
        }
        private void xrSubExigenciasVisa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            VisaExigencias rel = new VisaExigencias();
            rel.ListaExigencias = RecuperaExigenciasAtoVisa();
            if (rel.ListaExigencias != null)
            {
                e.Cancel = false;
                rel.GeraRelatorio();
                xrSubExigenciasVisa.ReportSource = rel;
            }
            else
                e.Cancel = true;
        }

        #endregion

        
    }
}
