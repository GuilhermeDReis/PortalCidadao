using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirFaemaIndustria : DevExpress.XtraReports.UI.XtraReport
    {
        private CaConsultaConstruirCDL _consulta;

        public CaConsultaConstruirCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        public ConstruirFaemaIndustria()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            GeraSubRelAdequacao();
            GeraSubRelCriterios();
        }

        private void GeraSubRelAdequacao() {
            ConstruirFaemaIndustriaAdequacao relAdequacao = new ConstruirFaemaIndustriaAdequacao();
            relAdequacao.ListaAdequacao = Singleton<CaConsultaFaemaAdequacaoBLL>.Instance.RetornaAdequacaoConstruirFaemaIndustria(_consulta);
            relAdequacao.GeraRelatorio();
            srAdequacao.ReportSource = relAdequacao;
        }

        private void GeraSubRelCriterios() {
            ConstruirFaemaIndustriaCampos relCampos = new ConstruirFaemaIndustriaCampos();
            relCampos.ListaCampos = Singleton<CaConsultaCampoBLL>.Instance.RecuperaCamposConsultaFaemaIndustria(_consulta.Id);
            relCampos.GeraRelatorio();
            srCampoIndustria.ReportSource = relCampos;
        }

        private void srPotSonoro_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ConstruirFaemaIndustriaPortePotSonoro relSonoro = new ConstruirFaemaIndustriaPortePotSonoro();
            relSonoro.ListaAdequacao = Singleton<CaConsultaFaemaAdequacaoBLL>.Instance.RetornaAdequacaoConstruirFaemaIndustria(_consulta);
            relSonoro.GeraRelatorio();
            srPotSonoro.ReportSource = relSonoro;
        }
    }
}
