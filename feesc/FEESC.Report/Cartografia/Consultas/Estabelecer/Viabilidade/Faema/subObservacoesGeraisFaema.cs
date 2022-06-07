using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Faema
{
    public partial class subObservacoesGeraisFaema : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaObservacaoCDL> _listaObservacao;

        public IList<CaObservacaoCDL> ListaObservacao
        {
            get { return _listaObservacao; }
            set { _listaObservacao = value; }
        }

        public subObservacoesGeraisFaema()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            bsObservacoesGerais.DataSource = _listaObservacao;
        }

        private void lbObsSomenteEstritorio_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            /*
            if (!string.IsNullOrEmpty(pObsSomenteEscritorio.Value.ToString()))
            {
                lbObsSomenteEstritorio.Text = pObsSomenteEscritorio.Value.ToString();
            }
            else
                lbObsSomenteEstritorio.Text = string.Empty;*/
        }

    }
}
