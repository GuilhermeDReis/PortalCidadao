using System;
using System.Text;
namespace FEESC.Report.Siatu.CND
{
    public partial class WebCND : DevExpress.XtraReports.UI.XtraReport
    {
        public ReportData DadosRelatorio { get; set; }
        public WebCND(ReportData dadosRelatorio)
        {
            DadosRelatorio = dadosRelatorio;
            InitializeComponent();
        }
        private void WebCND_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (DadosRelatorio == null)
            {
                throw new ArgumentNullException("DadosRelatorio", "Não existem dados para preencher o relatório. \nVerifique o preenchimento do parâmetro.");
            }
            lblTipoCertidao.Text = DadosRelatorio.TipoCertidao;
            PreencherDadosCabecalho();
            rtTextoCND.Text = DadosRelatorio.TextoCND;
            PreencherDadosRodape();
        }

        private void PreencherDadosCabecalho()
        {
            AlterarTitulosConformeTipoRegistro(DadosRelatorio.TipoRegistro);

            lblNome.Text = DadosRelatorio.Nome;
            lblDocNumeroCadastro.Text = DadosRelatorio.DocNumeroCadastro;
            lblCmc.Text = DadosRelatorio.Cmc;
            lblEndereco.Text = DadosRelatorio.Endereco;
        }

        private void AlterarTitulosConformeTipoRegistro(TipoRegistroCND tipo)
        {
            if (tipo == TipoRegistroCND.Imovel)
            {
                lblNomeTitulo.Text = "Requerente:";
                lblDocNumeroCadastroTitulo.Text = "Nº Cadastro:";
                lblCmcTitulo.Text = "Insc. Municipal:";
            }
            else if (tipo == TipoRegistroCND.Pessoa)
            {
                lblNomeTitulo.Text = "Nome:";
                lblDocNumeroCadastroTitulo.Text = "CPF/CNPJ:";
                lblCmcTitulo.Text = "CMC:";
            }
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
            public TipoRegistroCND TipoRegistro { get; set; }
            public string TipoCertidao { get; set; }
            public string Nome { get; set; }
            public string DocNumeroCadastro { get; set; }
            public string Cmc { get; set; }
            public string Endereco { get; set; }
            public string TextoCND { get; set; }

            public string NumeroCertidao { get; set; }
            public string AssinaturaDigital { get; set; }
            public DateTime DataHoraEmissao { get; set; }
            public DateTime DataValidade { get; set; }

            public ReportData()
            {

            }
            public ReportData(TipoRegistroCND tiporegistro, string tipocertidao, string nome, string docnumerocadastro, string cmc, string endereco, string textocnd, string numerocertidao,
                string assinaturadigital, DateTime datahoraemissao, DateTime datavalidade)
            {
                TipoRegistro = tiporegistro;
                TipoCertidao = tipocertidao;
                Nome = nome;
                DocNumeroCadastro = docnumerocadastro;
                Cmc = cmc;
                Endereco = endereco;
                TextoCND = textocnd;
                NumeroCertidao = numerocertidao;
                AssinaturaDigital = assinaturadigital;
                DataHoraEmissao = datahoraemissao;
                DataValidade = datavalidade;
            }
        }
        public enum TipoRegistroCND
        {
            Imovel, Pessoa
        }
    }
}