using System;
using System.Text;
namespace FEESC.Report.Siatu.CND
{
    public partial class WebCNDITBIRenovar : DevExpress.XtraReports.UI.XtraReport
    {
        public ReportData DadosRelatorio { get; set; }
        public WebCNDITBIRenovar(ReportData dadosRelatorio)
        {
            DadosRelatorio = dadosRelatorio;
            InitializeComponent();
        }
        private void WebCNDITBIRenovar_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (DadosRelatorio == null)
            {
                throw new ArgumentNullException("DadosRelatorio", "Não existem dados para preencher o relatório. \nVerifique o preenchimento do parâmetro.");
            }
            PreencherDadosCabecalho();
            rtTextoCND.Text = DadosRelatorio.TextoCND;
            PreencherDadosRodape();
        }

        private void PreencherDadosCabecalho()
        {
            lblCadastroImovel.Text = DadosRelatorio.NumeroCadastro;
            lblDoGuiaItbi.Text = DadosRelatorio.GuiaItbi;
            lblEndereco.Text = DadosRelatorio.Endereco;
        }

        private void PreencherDadosRodape()
        {
            lblNumeroCertidao.Text = DadosRelatorio.NumeroCertidao;
            lblAssinaturaDigital.Text = DadosRelatorio.AssinaturaDigital;
            lblDataHoraEmissao.Text = DadosRelatorio.DataHoraEmissao.ToString("dd/MM/yyyy HH:mm:ss");
            lblDataValidade.Text = DadosRelatorio.DataValidade.ToString("dd/MM/yyyy");
        }

        public class ReportData
        {
            public string NumeroCadastro { get; set; }
            public string GuiaItbi { get; set; }
            public string Endereco { get; set; }
            public string TextoCND { get; set; }

            public string NumeroCertidao { get; set; }
            public string AssinaturaDigital { get; set; }
            public DateTime DataHoraEmissao { get; set; }
            public DateTime DataValidade { get; set; }

            public ReportData()
            {

            }
            public ReportData(string docnumerocadastro, string guiaItbi, string endereco, string textocnd, string numerocertidao,
                string assinaturadigital, DateTime datahoraemissao, DateTime datavalidade)
            {
                NumeroCadastro = docnumerocadastro;
                GuiaItbi = guiaItbi;
                Endereco = endereco;
                TextoCND = textocnd;
                NumeroCertidao = numerocertidao;
                AssinaturaDigital = assinaturadigital;
                DataHoraEmissao = datahoraemissao;
                DataValidade = datavalidade;
            }
        }
    }
}