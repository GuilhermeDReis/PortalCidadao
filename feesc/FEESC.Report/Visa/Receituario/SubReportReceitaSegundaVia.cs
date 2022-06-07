using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.Visa.Receituario
{
    public partial class SubReportReceitaSegundaVia : DevExpress.XtraReports.UI.XtraReport
    {
        IList<ReceitaLiberacaoTipoCDL> _listReceitaLiberacao = null;

        public IList<ReceitaLiberacaoTipoCDL> ListaReceitaLiberacao
        {
            get { return _listReceitaLiberacao; }
            set { _listReceitaLiberacao = value; }
        }

        public SubReportReceitaSegundaVia()
        {
            InitializeComponent();

        }

        public void CarregarDados()
        {
            bsRep.DataSource = ListaReceitaLiberacao;
        }

        private void lbTipoReceita_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var receitaLiberacao = (ReceitaLiberacaoTipoCDL)GetCurrentRow();
            lbTipoReceita.Text = receitaLiberacao.ReceitaTipo.Codigo == "A" ? receitaLiberacao.ReceitaTipo.Descricao + " - Receita já entregue pela VISA." : receitaLiberacao.ReceitaTipo.Descricao;
        }

        private void lbNumeroInicial_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var receitaLiberacao = (ReceitaLiberacaoTipoCDL)GetCurrentRow();
            lbNumeroInicial.Text = receitaLiberacao.ReceitaTipo.Codigo == "A" ? receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoRegiao + "." + receitaLiberacao.NumInicio.ToString() : receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoRegiao + "." + receitaLiberacao.NumInicio.ToString() + "." + receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoMunicipio;
        }

        private void lbNumeroFinal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var receitaLiberacao = (ReceitaLiberacaoTipoCDL)GetCurrentRow();
            lbNumeroFinal.Text = receitaLiberacao.ReceitaTipo.Codigo == "A" ? receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoRegiao + "." + receitaLiberacao.NumFinal.ToString() : receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoRegiao + "." + receitaLiberacao.NumFinal.ToString() + "." + receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoMunicipio;
        }
    }
}
