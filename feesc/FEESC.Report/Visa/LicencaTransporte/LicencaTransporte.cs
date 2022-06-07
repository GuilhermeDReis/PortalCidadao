using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Globalization;

namespace FEESC.Report.Visa.LicencaTransporte
{
    public partial class LicencaTransporte : DevExpress.XtraReports.UI.XtraReport
    {
        public LicencaTransporteCDL LicencaTransporteCDL { get; set; }

        public LicencaTransporte()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsLicenca.DataSource = LicencaTransporteCDL;
        }

        private void xrLabel16_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var lt = (LicencaTransporteCDL)GetCurrentRow();
            if (lt.Pessoa != null)
                xrLabel16.Text = lt.Pessoa.Logradouro + " " + lt.Pessoa.Numero;
        }

        private void xrLabel45_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
             var lt = (LicencaTransporteCDL)GetCurrentRow();
             string month = new CultureInfo("pt-BR").DateTimeFormat.GetMonthName(lt.DataEmissao.Value.Month);
             string mesExtenso = char.ToUpper(month[0]) + month.Substring(1);
             xrLabel45.Text = "Blumenau, " + lt.DataEmissao.Value.Day + " de " + mesExtenso + " de " + lt.DataEmissao.Value.Year;
        }

        private void qrCode_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            qrCode.Text = "www.blumenau.sc.gov.br/cidadao/Pages/Visa/Peticoes/ConfirmaProcesso/ConfirmaProcesso.aspx?codigo=" + Convert.ToString(LicencaTransporteCDL.Hash);

        }

    }
}
