using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirFaemaIndustriaCampos : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaConsultaCampoCDL> _listaCampos;

        public IList<CaConsultaCampoCDL> ListaCampos
        {
            get { return _listaCampos; }
            set { _listaCampos = value; }
        }

        public ConstruirFaemaIndustriaCampos()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsCampos.DataSource = _listaCampos;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaCampoCDL campo = (CaConsultaCampoCDL)bsCampos[this.CurrentRowIndex];
            xrLabel3.Text = campo.Campo.Detalhamento;
            if (!string.IsNullOrEmpty(campo.Campo.UnidadeObjeto.Sigla))
            {
                if (!campo.Campo.UnidadeObjeto.Sigla.ToUpper().Contains("BOOL"))
                    xrLabel3.Text += " (" + campo.Campo.UnidadeObjeto.Sigla + ")";
            }

            if (campo.Campo.UnidadeObjeto.TipoDado.Id == (int)CartografiaConstantes.TipoDadosCaTipoDado.Booleano)
                xrLabel4.Text = (campo.Valor == "1") ? "Sim" : "Não";
            else
                xrLabel4.Text = campo.Valor;
        }

    }
}
