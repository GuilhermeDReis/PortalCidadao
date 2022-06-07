using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.IO;
using System.Drawing;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoFAEMA : DevExpress.XtraReports.UI.XtraReport
    {
        const string TITULO_DEFAULT = "GUIA DE RECOLHIMENTO - FAEMA";
        public GuiaRecolhimentoFAEMA()
        {
            InitializeComponent();
        }

        public List<byte[]> imagemBoleto { get; set; }

        private int _idTributo;

        public int IdTributo
        {
            get { return _idTributo; }
            set { _idTributo = value; }
        }

        private string _titulo;

        public string Titulo
        {
            get { return _titulo; }
            set { _titulo = value; }
        }

        private string boleto_Parcelas;

        public string Boleto_Parcelas
        {
            get { return boleto_Parcelas; }
            set { boleto_Parcelas = value; }
        }

        private string _boleto_CadastrosParcelamento;

        public string Boleto_CadastrosParcelamento
        {
            get { return _boleto_CadastrosParcelamento; }
            set { _boleto_CadastrosParcelamento = value; }
        }

        private DocArrecadacaoCDL _boleto_DocArrecadacao;

        public DocArrecadacaoCDL Boleto_DocArrecadacao
        {
            get { return _boleto_DocArrecadacao; }
            set { _boleto_DocArrecadacao = value; }
        }

        private byte[] _boleto_Imagem;

        public byte[] Boleto_Imagem
        {
            get { return _boleto_Imagem; }
            set { _boleto_Imagem = value; }
        }

        private LancamentoCDL _boleto_Lancamento;

        public LancamentoCDL Boleto_Lancamento
        {
            get { return _boleto_Lancamento; }
            set { _boleto_Lancamento = value; }
        }

        private ViLancamentoCarneCDL _carne;

        public ViLancamentoCarneCDL Carne
        {
            get { return _carne; }
            set { _carne = value; }
        }

        public IList<DaParcelamentoCDL.Lancamento> ListaLancamentos { get; set; }

        public void GerarRelatorio()
        {
            xrTitulo.Text = TITULO_DEFAULT;
            if (Titulo != null)
                xrTitulo.Text = Titulo;
            bsLancamentoCarne.DataSource = Carne;
        }

        private void srParcelas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasFAEMA report = new GuiaRecolhimentoParcelasFAEMA();
            report.IdTributo = IdTributo;
            report.NumeroExercicoProcesso = Boleto_Lancamento.Processo.Numero + "/" + Boleto_Lancamento.Processo.Exercicio;
            report.ListaLancamentos = ListaLancamentos;
            srParcelas.ReportSource = report;
        }

        //private void srBoleto_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        //{
        //    FEESC.Report.Siatu.Boleto.BoletoFAEMA Boleto = new FEESC.Report.Siatu.Boleto.BoletoFAEMA();
        //    Boleto.CadastrosParcelamento = Boleto_CadastrosParcelamento;
        //    Boleto.InformacoesParcelamento = null;
        //    Boleto.Imagem = Boleto_Imagem;
        //    Boleto.Parcelas = Boleto_Parcelas;
        //    Boleto.GeraBoleto(Singleton<TributoBLL>.Instance.SelectByKey(IdTributo), Boleto_Lancamento, Boleto_DocArrecadacao, false, null);

        //    srBoleto.ReportSource = Boleto;
        //}

        private void srContribuinte_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasContribuinte report = new GuiaRecolhimentoParcelasContribuinte();
            report.Carne = null;
            report.IdTributo = IdTributo;
            report.IDLancamento = Boleto_Lancamento.Id;
            srContribuinte.ReportSource = report;
        }

        private void srCadastro_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasCadastro report = new GuiaRecolhimentoParcelasCadastro();
            report.Parcelas = null;
            report.Boleto_DocArrecadacao = Boleto_DocArrecadacao;
            report.IDLancamento = Boleto_Lancamento.Id;
            srCadastro.ReportSource = report;

        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            MemoryStream ms = new MemoryStream(imagemBoleto[0], 0, imagemBoleto[0].Length);
            ms.Write(imagemBoleto[0], 0, imagemBoleto[0].Length);
            System.Drawing.Image newImage = Image.FromStream(ms, true);
            pictureboxBoleto.Image = newImage;
            pictureboxBoleto.Sizing = DevExpress.XtraPrinting.ImageSizeMode.AutoSize;
            pictureboxBoleto.Visible = true;
            ms.Dispose();
            ms.Close();
        }
    }
}
