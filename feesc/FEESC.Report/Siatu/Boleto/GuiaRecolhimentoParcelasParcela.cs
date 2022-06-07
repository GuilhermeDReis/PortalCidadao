using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoParcelasParcela : DevExpress.XtraReports.UI.XtraReport
    {
        public GuiaRecolhimentoParcelasParcela()
        {

            InitializeComponent();

        }

        private int exercicio = 0;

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

        private double somaTotal = 0;

        public void GerarRelatorio()
        {
            bsParcela.DataSource = Parcelas;
        }

        //lblJuros
        private void xrLabel4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();
            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);
            lblJuros.Text = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(parcelaDocArrecadacao.JurosPre, exercicio).ToString("C");
        }

        private void lblMulta_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();
            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);
            lblMulta.Text = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(parcelaDocArrecadacao.MultaPre, exercicio).ToString("C");
        }

        private void lblValorParcela_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();
            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);
            lblValorParcela.Text = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                parcelaDocArrecadacao.VlrPrincipal + parcelaDocArrecadacao.CorrecaoPre, exercicio).ToString("C");
        }

        private void lblSubTotal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();

            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);

            lblSubTotal.Text = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                parcelaDocArrecadacao.VlrPrincipal + parcelaDocArrecadacao.JurosPre + parcelaDocArrecadacao.CorrecaoPre + parcelaDocArrecadacao.MultaPre,
                exercicio).ToString("C");

        }

        private void lblTotal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();

            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);

            lblTotal.Text = Singleton<UfirBLL>.Instance.ConverteUfirParaReal((parcelaDocArrecadacao.VlrPrincipal + parcelaDocArrecadacao.JurosPre + 
                parcelaDocArrecadacao.CorrecaoPre + parcelaDocArrecadacao.MultaPre) - parcelaDocArrecadacao.Desconto, exercicio).ToString("C");
        }

        private void xrLabel1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)bsParcela.Current;
            //xrLabel1.Text = parcelaDocArrecadacao.Parcela.NroParcela.ToString();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

        private void GuiaRecolhimentoParcelasParcela_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }
    }
}
