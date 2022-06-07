using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using System.Collections.Generic;
using FEESC.Model.BLL;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Cartografia.Consultas.Construir.VISA;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Report.Cartografia.Consultas.SubReports.Questoes
{
    public partial class QuestoesAmbientais : DevExpress.XtraReports.UI.XtraReport
    {
        private ConsultaCDL _consulta;

        public ConsultaCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        private IList<CaConsultaQuestMeioAmbCDL> questoes;

        public QuestoesAmbientais()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            questoes = Singleton<CaConsultaQuestMeioAmbBLL>.Instance.RecuperaQuestoesAmbientaisConsulta(Consulta.Id);
            bindingSourceQuestoes.DataSource = questoes;
        }

        private void QuestoesAmbientaisConstruir_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (questoes.Count == 0)
                e.Cancel = true;
        }

        #region Controle da visibilidade dos componentes

        #endregion

        private void lbValorInterferencia_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaQuestMeioAmbCDL o = (CaConsultaQuestMeioAmbCDL)this.GetCurrentRow();
            if (o != null)
            {
                if (o.QuestionarioMeioAmbiente.ZonaInterferencia != null)
                {
                    lbValorInterferencia.Text = o.QuestionarioMeioAmbiente.ZonaInterferencia.Descricao;
                }
                else
                    lbValorInterferencia.Text = string.Empty;
            }
            else
                lbValorInterferencia.Text = string.Empty;
        }

        private void xrLabel7_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaQuestMeioAmbCDL o = (CaConsultaQuestMeioAmbCDL)this.GetCurrentRow();
            if (o != null)
            {
                if (o.QuestionarioMeioAmbiente.ZonaInterferencia == null)
                    xrLabel7.Text = string.Empty;
            }else
                xrLabel7.Text = string.Empty;
        }
    }
}