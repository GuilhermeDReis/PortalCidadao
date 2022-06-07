using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirFaemaIndustriaAdequacao : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<CaConsultaFaemaAdequacaoCDL> _listaAdequacao;

        public IList<CaConsultaFaemaAdequacaoCDL> ListaAdequacao
        {
            get { return _listaAdequacao; }
            set { _listaAdequacao = value; }
        }

        public ConstruirFaemaIndustriaAdequacao()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsAdequacao.DataSource = CaZonaBLL.RetornaAdequacaoComRegraZoneamento(_listaAdequacao);
        }

        private void txtAdequacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaFaemaAdequacaoCDL adequacao = (CaConsultaFaemaAdequacaoCDL)this.GetCurrentRow();
            if (adequacao != null)
            {
                if (adequacao.Adequacao != null)
                    if (adequacao.Adequacao.Situacao == "A")
                        txtAdequacao.Text = "Adequado";
                    else
                        txtAdequacao.Text = "Inadequado";
            }
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaFaemaAdequacaoCDL consultaAdequacao = (CaConsultaFaemaAdequacaoCDL)this.GetCurrentRow();
            if (consultaAdequacao.Adequacao != null)
                AdequacaoAtivIndustria(true);
            else
                AdequacaoAtivIndustria(false);            
        }

        

        private void AdequacaoAtivIndustria(bool abilita)
        {
            lbPorte.Visible = abilita;
            lbZoneamento.Visible = abilita;
            lbSituacao.Visible = abilita;
            txtAdequacao.Visible = abilita;
            txtPorte.Visible = abilita;
            txtZoneamento.Visible = abilita;
        }
                
    }
}
