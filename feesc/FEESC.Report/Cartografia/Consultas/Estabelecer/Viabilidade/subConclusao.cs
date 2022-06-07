using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Cartografia;
using System.Text;
using System.Collections.Generic;
using System.Linq;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade
{
    public partial class subConclusao : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subConclusao()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
        }

        private void lblSefaz_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaViabilidade.Finalizada)
                lblSefaz.Text = _consultaViabilidade.Sefaz.Situacao.Descricao;
            else
                lblSefaz.Text = "Não se aplica";
        }

        private void lblSeplan_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int idSituacao = Singleton<CaConsultaBLL>.Instance.AvaliaSEPLAN(_consultaViabilidade);
            if (idSituacao > 0)
                lblSeplan.Text = Singleton<CaSituacaoBLL>.Instance.SelectByKey(idSituacao).Descricao;
        }

        private void lblFaema_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            if (ConsultaViabilidade.AtividadesFaema.Count > 0)
            {
                int idSituacao = Singleton<CaConsultaBLL>.Instance.AvaliaFaema(_consultaViabilidade, ref sb);
                if (idSituacao > 0)
                    lblFaema.Text = Singleton<CaSituacaoBLL>.Instance.SelectByKey(idSituacao).Descricao;
            }
            else
            {
                lblFaema.Text = "Não se aplica";
            }
        }

        private void lblVisa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaViabilidade.AtividadesVisa.Count > 0)
            {
                lblVisa.Text = "Adequado";
            }
            else
            {
                lblVisa.Text = "Não se aplica";
            }
        }
        private void lblSim_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaViabilidade.AtividadesSim.Count > 0)
            {
                lblSim.Text = "Adequado";
            }
            else
            {
                lblSim.Text = "Não se aplica";
            }
        }

        private void lbInter_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            if (ConsultaViabilidade.Finalizada)
            {
                if (ConsultaViabilidade.ZonasInterferencia != null)
                {
                    if (ConsultaViabilidade.ZonasInterferencia.Count > 0)
                    {
                        int idSitInter = Singleton<CaConsultaBLL>.Instance.AvaliaZonaInterferencia(ConsultaViabilidade, ref sb);
                        CaSituacaoCDL sit = Singleton<CaSituacaoBLL>.Instance.SelectByKey(idSitInter);
                        if (sit != null)
                        {
                            lbInter.Text = sit.Descricao;
                        }
                    }
                    else
                        lbInter.Text = "Não se aplica";
                }
                else
                    lbInter.Text = "Não se aplica";
            }
            else
                lbInter.Text = "Não se aplica";
        }

        private void lbObservacoes_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            string visa = observacoesVisa();
            if (!string.IsNullOrEmpty(visa))
                sb.AppendLine(visa);
            lbObservacoes.Text = sb.ToString();
        }

        private string observacoesVisa()
        {
            if (_consultaViabilidade.AtividadesVisa != null)
            {
                bool nenhumAtoSeAplica = false;
                foreach (var v in _consultaViabilidade.AtividadesVisa)
                {
                    if ((v.Ato == null) && (v.NenhumAtoSeAplica))
                        nenhumAtoSeAplica = true;
                }
                if (nenhumAtoSeAplica)
                    return "Conforme requerente, nenhum dos Atos apresentadados (Vigilância Sanitária) se aplicaram à atividade que será executada no local da consulta.";
                else
                    return string.Empty;
            }
            else
                return string.Empty;
        }
    }
}
