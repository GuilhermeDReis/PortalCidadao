using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Linq;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class BaixaLicencaTransporte : DevExpress.XtraReports.UI.XtraReport
    {
        public LicencaTransporteCDL LicencaTransporteCDL { get; set; }

        public BaixaLicencaTransporte()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsBaixaLicencaTransporte.DataSource = LicencaTransporteCDL;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrLabelNrLicenca.Text = "Nrº " + LicencaTransporteCDL.Id;

            string msg = "Certifico para os devidos fins e efeitos legais, que em requerimento da parte de: {0}, com atividade(s) de: {1}, de propriedade de {2}, placa {3}, modelo {4}, referente ao processo Nº {5}/{6} - {7}/SC. Encontram-se quites com esse serviço de Fiscalização e que atende os requisitos da Lei Complementar N° 84/95 do Código de Saúde de Blumenau.";
            xrLabelMsg.Text = string.Format(msg, LicencaTransporteCDL.Pessoa.Nome, CriaParametrosListaAtos(), 
                LicencaTransporteCDL.NomeProprietario, LicencaTransporteCDL.Placa, LicencaTransporteCDL.Modelo, 
                LicencaTransporteCDL.Processo.Numero, LicencaTransporteCDL.Processo.Exercicio, LicencaTransporteCDL.Pessoa.Municipio);

            xrLabelDataEmissao.Text = LicencaTransporteCDL.Pessoa.Municipio + " " + LicencaTransporteCDL.DataEmissao.Value.ToString("dd 'de' MMMM 'de' yyyy");
        }

        private string CriaParametrosListaAtos()
        {
            var listAtos = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(LicencaTransporteCDL.Id);
            return string.Join(", ", listAtos.Select(item => item.Descricao).ToArray<string>());
        }

        private void qrCode_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            qrCode.Text = "www.blumenau.sc.gov.br/cidadao/Pages/Visa/Peticoes/ConfirmaProcesso/ConfirmaProcesso.aspx?codigo=" + Convert.ToString(LicencaTransporteCDL.Hash);
        }

    }
}