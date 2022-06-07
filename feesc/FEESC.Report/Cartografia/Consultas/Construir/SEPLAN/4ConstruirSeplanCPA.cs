using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia;
using System.Text;

namespace FEESC.Report.Cartografia.Consultas.Construir.SEPLAN
{
    public partial class _4ConstruirSeplanCPA : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<CaCriterioPorteAtividadeCDL> _listaCPA;

        private int _idUsoSeplan;
        public int IdUsoSeplan
        {
            get { return _idUsoSeplan; }
            set { _idUsoSeplan = value; }
        }

        private CaZonaCDL _zona;

        public CaZonaCDL Zona
        {
            get { return _zona; }
            set { _zona = value; }
        }

        public IList<CaCriterioPorteAtividadeCDL> ListaCPA
        {
            get { return _listaCPA; }
            set { _listaCPA = value; }
        }

        public _4ConstruirSeplanCPA()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsCPA.DataSource = _listaCPA;
        }

        private void lbAdequacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaCriterioPorteAtividadeCDL cpa = (CaCriterioPorteAtividadeCDL)this.GetCurrentRow();
            CaAdequacaoAtivZonaCDL adequacao = new CaAdequacaoAtivZonaCDL();
            if (cpa != null)
            {
                adequacao = Singleton<CaAdequacaoAtivZonaBLL>.Instance.RetornaAdequacao(_zona.Id, cpa.Atividade, cpa.Porte.Id);
                lbAdequacao.Text = TrataStringAdequacao(adequacao);
            }
            else
            {
                if (_idUsoSeplan > 0)
                {
                    adequacao = Singleton<CaAdequacaoAtivZonaBLL>.Instance.RetornaAdequacaoSemCriterio(_zona.Id, _idUsoSeplan);
                    lbAdequacao.Text = TrataStringAdequacao(adequacao);
                }
            }
        }

        private string TrataStringAdequacao(CaAdequacaoAtivZonaCDL adequacao) {
            if (adequacao.Situacao == "A")
                return "Adequado";
            else
                return "Inadequado";
        }

        private void lbObsAdequacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaCriterioPorteAtividadeCDL cpa = (CaCriterioPorteAtividadeCDL)this.GetCurrentRow();
            if (cpa != null){
                CaAdequacaoAtivZonaCDL adequacao = Singleton<CaAdequacaoAtivZonaBLL>.Instance.RetornaAdequacao(_zona.Id, cpa.Atividade, cpa.Porte.Id);
                EscreveObsAdequacao(adequacao);
            }
            else{
                CaAdequacaoAtivZonaCDL adequacao = Singleton<CaAdequacaoAtivZonaBLL>.Instance.RetornaAdequacaoSemCriterio(_zona.Id, _idUsoSeplan);
                EscreveObsAdequacao(adequacao);
            }
        }

        private void EscreveObsAdequacao(CaAdequacaoAtivZonaCDL adequacao) {
            string obs = Singleton<CaObservacaoBLL>.Instance.RetornaObservacoesAdequacao(adequacao.Id, CartografiaConstantes.ConsultaConstruir);
            if (!string.IsNullOrEmpty(obs))
                lbObsAdequacao.Text = obs;
            else
                lbObsAdequacao.Visible = false;
        }

        private void lbObsCpa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaCriterioPorteAtividadeCDL cpa = (CaCriterioPorteAtividadeCDL)this.GetCurrentRow();
            if (cpa != null)
            {
                IList<CaObservacaoCDL> lista = Singleton<CaObservacaoBLL>.Instance.ObservacoesPorCpa(cpa.Id, CartografiaConstantes.ConsultaConstruir);
                StringBuilder sb = new StringBuilder();
                foreach (var obs in lista)
                    sb.AppendLine(obs.Descricao);

                if (!string.IsNullOrEmpty(sb.ToString()))
                    lbObsCpa.Text = sb.ToString();
                else
                    lbObsCpa.Visible = false;
            }else
                lbObsCpa.Visible = false;
        }

    }
}
