using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.BLL.Cartografia;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Report.Cartografia.Consultas.SubReports.Questoes
{
    public partial class QuestoesPreliminaresPrincipal : DevExpress.XtraReports.UI.XtraReport
    {
        private ConsultaCDL _consulta;
        public ConsultaCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        public QuestoesPreliminaresPrincipal()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            QuestoesPreliminares rel = new QuestoesPreliminares();
            rel.Consulta = Consulta;
            rel.GeraRelatorio();
            xrSubQuestoes.ReportSource = rel;

            bool ativNaoEnquadrada = false;
            bool ativNaoDefinida = false;

            if (Singleton<CaConsultaConfigSecBLL>.Instance.existeRegistroConsultaConfigAtividadeNaoDefinida(_consulta.Id)) {
                CaParametroCDL p1 = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ParametroAtividadeNaoDefinida);
                txtAtivNaoDefinida.Text = p1.Valor;
                ativNaoDefinida = true;
            }

            if (Singleton<CaConsultaConfigSecBLL>.Instance.existeRegistroConsultaConfigAtividadeNaoSeEnquadra(_consulta.Id))
            {
                CaParametroCDL p2 = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ParametroAtividadeNaoSeEnquadra);
                txtAtivNaoEnquadrada.Text = p2.Valor;
                ativNaoEnquadrada = true;
            }
            lbTituloOutrasObs.Visible = (ativNaoDefinida || ativNaoEnquadrada);
        }
    }
}
