using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL;
using System.Linq;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoParcelas : DevExpress.XtraReports.UI.XtraReport
    {
        public GuiaRecolhimentoParcelas()
        {
            InitializeComponent();
        }

        private IList<ParcelaDocArrecadacaoCDL> _parcelas;

        public IList<ParcelaDocArrecadacaoCDL> Parcelas
        {
            get { return _parcelas; }
            set { _parcelas = value; }
        }

        private int _idTributo;

        public int IdTributo
        {
            get { return _idTributo; }
            set { _idTributo = value; }
        }

        private void srParcelas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasParcela report = new GuiaRecolhimentoParcelasParcela();
            report.Parcelas = Parcelas;
            report.IdTributo = IdTributo;
            report.GerarRelatorio();
            srParcelas.ReportSource = report;
        }

        private void lblSomaTotal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(Parcelas.First().Parcela.Id);
            double somaPrincipalAtualizado = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Parcelas.Sum(p => p.VlrPrincipal + p.CorrecaoPre), exercicio);
            double somaJuros = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Parcelas.Sum(p => p.JurosPre), exercicio);
            double somaMulta = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Parcelas.Sum(p => p.MultaPre), exercicio);
            double somaDesconto = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Parcelas.Sum(p => p.Desconto), exercicio);
            double somaSubTotal = somaPrincipalAtualizado + somaJuros + somaMulta;
            double somaTotal = somaSubTotal - somaDesconto;

            lblSomaPrincipalAtualizado.Text = somaPrincipalAtualizado.ToString("C");
            lblSomaJuros.Text = somaJuros.ToString("C");
            lblSomaMulta.Text = somaMulta.ToString("C");
            lblSomaSubTotal.Text = somaSubTotal.ToString("C");
            lblSomaDesconto.Text = somaDesconto.ToString("C");
            lblSomaTotal.Text = somaTotal.ToString("C");
        }
    }
}
