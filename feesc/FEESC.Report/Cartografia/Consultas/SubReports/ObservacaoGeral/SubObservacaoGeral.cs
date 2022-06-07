using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Relatorio;
using FEESC.Model.BLL.Cartografia.Relatorio;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.SubReports.ObservacaoGeral
{
    public partial class SubObservacaoGeral : DevExpress.XtraReports.UI.XtraReport
    {

        public IList<CaObservacaoCDL> Observacoes { get; set; }

        public SubObservacaoGeral()
        {
            InitializeComponent();
            
        }

        public void GeraRelatorio() {
            bsObservacaoGeral.DataSource = Observacoes;
        }

    }
}
