using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Report.Cartografia.Consultas.Construir.PatrimonioCultural
{
    public partial class Patrimonio : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<CaPatrimonioHistoricoCDL> _patrimonios;

        public IList<CaPatrimonioHistoricoCDL> Patrimonios
        {
            get { return _patrimonios; }
            set { _patrimonios = value; }
        }
        public Patrimonio()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsPatrimonios.DataSource = Patrimonios;
        }

        private void xrSubrFotosPatrimonio_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaPatrimonioHistoricoCDL patrimonio = (CaPatrimonioHistoricoCDL)this.GetCurrentRow();

            IList<ArquivoCDL> imagens =
                Singleton<CaPatrimonioHistoricoImagemBLL>.Instance.retornaImagensPatrimonio(
                    patrimonio.Id
                );

            FotosPatrimonio rel = new FotosPatrimonio();
            rel.Arquivos = imagens;
            rel.GerarRelatorio();
            xrSubrFotosPatrimonio.ReportSource = rel;
        }

    }
}
