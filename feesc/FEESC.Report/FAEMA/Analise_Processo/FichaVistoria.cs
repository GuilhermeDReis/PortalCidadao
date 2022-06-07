using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace FEESC.Report.FAEMA.Analise_Processo
{
    public partial class FichaVistoria : DevExpress.XtraReports.UI.XtraReport
    {
        public FichaVistoria()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            SubDadosPessoaFichaVistoria subDPFV = new SubDadosPessoaFichaVistoria();
            subDPFV.PreencheDadosPessoa(int.Parse(Parameters["idGnProcesso"].Value.ToString()));
            srDadosPessoaFichaVistoria.ReportSource = subDPFV;
        }

    }
}
