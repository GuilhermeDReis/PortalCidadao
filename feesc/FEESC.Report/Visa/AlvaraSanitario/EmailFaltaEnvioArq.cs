using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class EmailFaltaEnvioArq : DevExpress.XtraReports.UI.XtraReport
    {
        public EmailFaltaEnvioArq()
        {
            InitializeComponent();
        }

        public ProcessoCDL ProcessoCDL { get; set; }

        public void GerarRelatorio()
        {
            bsProcesso.DataSource = ProcessoCDL;
        }

        private void lbNum_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            lbNum.Text = proc.ToString();
        }

        private void lbRequerente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            //lbRequerente.Text = Singleton<PessoaBLL>.Instance.SelectByKey(proc.IdPessoa).Nome;
        }

        private void lbAssunto_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            //lbAssunto.Text = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(proc.Numero, proc.Exercicio).Nome;
        }

    }
}
