using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Visa
{
    public partial class subObservacoes : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subObservacoes()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                subObservacaoExigencias subExigencias = new subObservacaoExigencias();
                subExigencias.ConsultaViabilidade = _consultaViabilidade;
                subExigencias.CarregarDados();
                srExigencias.ReportSource = subExigencias;

                subObservacoesOrientacoes subOrientacoes = new subObservacoesOrientacoes();
                subOrientacoes.ConsultaViabilidade = _consultaViabilidade;
                subOrientacoes.CarregarDados();
                srRestricoes.ReportSource = subOrientacoes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
