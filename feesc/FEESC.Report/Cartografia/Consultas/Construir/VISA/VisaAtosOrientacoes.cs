using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Construir.VISA
{
    public partial class VisaAtosOrientacoes : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<CaObservacaoCDL> _orientacoes;

        public IList<CaObservacaoCDL> Orientacoes
        {
            get { return _orientacoes; }
            set { _orientacoes = value; }
        }
        public VisaAtosOrientacoes()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {            
            bindingSourceOrientacoes.DataSource = Orientacoes;
        }

        private void VisaAtosOrientacoes_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Orientacoes.Count == 0)
                e.Cancel = true;
        }
    }
}
