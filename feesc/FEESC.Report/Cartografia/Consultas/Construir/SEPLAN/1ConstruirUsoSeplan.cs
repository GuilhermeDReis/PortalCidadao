using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;

namespace FEESC.Report.Cartografia.Consultas.Construir.SEPLAN
{
    public partial class ConstruirUsoSeplan : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaConsultaConstruirUsoSeplanCDL> _listaUsoSeplan;
        private CaZonaCDL _zona;

        public CaZonaCDL Zona
        {
            get { return _zona; }
            set { _zona = value; }
        }

        public IList<CaConsultaConstruirUsoSeplanCDL> ListaUsoSeplan
        {
            get { return _listaUsoSeplan; }
            set { _listaUsoSeplan = value; }
        }

        public ConstruirUsoSeplan()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsUsoSeplan.DataSource = _listaUsoSeplan;
        }

        private void xrSubCPA_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaConstruirUsoSeplanCDL uso = (CaConsultaConstruirUsoSeplanCDL)this.GetCurrentRow();
            _4ConstruirSeplanCPA relCPA = new _4ConstruirSeplanCPA();

            if (uso != null)
            {
                relCPA.ListaCPA = Singleton<CaCriterioPorteAtividadeBLL>.Instance.RetornaListCpaPorUsoSeplan(uso.AtividadeSeplan.Id);
                relCPA.Zona = Zona;
                relCPA.IdUsoSeplan = uso.AtividadeSeplan.Id;
                xrSubCPA.ReportSource = relCPA;
                relCPA.GeraRelatorio();
            }
        }

        private void lbObservacoes_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaConstruirUsoSeplanCDL uso = (CaConsultaConstruirUsoSeplanCDL)this.GetCurrentRow();
            String obs = Singleton<CaObservacaoBLL>.Instance.ObservacoesPorAtividadeSeplanConstruir(uso.AtividadeSeplan.Id);
            if (!string.IsNullOrEmpty(obs))
                lbObservacoes.Text = obs;
            else
                lbObservacoes.Visible = false;

        }
    }
}
