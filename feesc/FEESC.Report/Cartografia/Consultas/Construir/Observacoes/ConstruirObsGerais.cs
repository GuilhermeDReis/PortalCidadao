using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Relatorio;
using FEESC.Model.BLL.Cartografia.Relatorio;

namespace FEESC.Report.Cartografia.Consultas.Construir.Observacoes
{
    public partial class ConstruirObsGerais : DevExpress.XtraReports.UI.XtraReport
    {
        public ConstruirObsGerais()
        {
            InitializeComponent();
            
        }

        public void GeraRelatorio() {
            bsObservacaoGeral.DataSource = Singleton<CaRestricoesZoneamentoBLL>.Instance.RestricoesGeraisConstruir();
        }

    }
}
