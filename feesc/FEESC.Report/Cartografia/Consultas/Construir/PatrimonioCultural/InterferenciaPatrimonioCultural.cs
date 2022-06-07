using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.BLL.Cartografia;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;

namespace FEESC.Report.Cartografia.Consultas.Construir.PatrimonioCultural
{
    public partial class InterferenciaPatrimonioCultural : DevExpress.XtraReports.UI.XtraReport
    {
        private CaConsultaConstruirCDL _consulta;

        public CaConsultaConstruirCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        private IList<CaPatrimonioHistoricoCDL> _patrimonios;

        public IList<CaPatrimonioHistoricoCDL> Patrimonios
        {
            get { return _patrimonios; }
            set { _patrimonios = value; }
        }

        public InterferenciaPatrimonioCultural()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            Patrimonio rel = new Patrimonio();
            rel.Patrimonios = _patrimonios;
            rel.GerarRelatorio();
            xrSubPatrimonios.ReportSource = rel;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaPatrimonioHistoricoCDL p = (CaPatrimonioHistoricoCDL)this.GetCurrentRow();
            if (p != null) {
                if (p.IdImovel == 0) {
                    lbTextoPadrao.Text = Singleton<CaParametroBLL>.Instance.SelectByKey((int)CartografiaConstantes.ParametroRelatorioPatrimonioCulturalMsgPadrao).Valor;    
                }
            }

            bool possuiPatrimoniosMesmoLote = Singleton<CaInterferenciaPatrimonioBLL>.Instance.consultaPossuiPatrimoniosMesmoLote(Consulta.Id);
            bool possuiPatrimoniosLotesVizinhos = Singleton<CaInterferenciaPatrimonioBLL>.Instance.consultaPossuiPatrimoniosLotesVizinhos(Consulta.Id);

            if(possuiPatrimoniosMesmoLote && possuiPatrimoniosLotesVizinhos)
                lbTextoPadrao.Text = Singleton<CaParametroBLL>.Instance.SelectByKey((int)CartografiaConstantes.ParametroRelatorioPatrimonioCulturalMsgPadraoAmbosLotes).Valor;
            else if(possuiPatrimoniosMesmoLote && !possuiPatrimoniosLotesVizinhos)
                lbTextoPadrao.Text = Singleton<CaParametroBLL>.Instance.SelectByKey((int)CartografiaConstantes.ParametroRelatorioPatrimonioCulturalMsgPadraoMesmoLote).Valor;
            else if(possuiPatrimoniosLotesVizinhos && !possuiPatrimoniosMesmoLote)
                lbTextoPadrao.Text = Singleton<CaParametroBLL>.Instance.SelectByKey((int)CartografiaConstantes.ParametroRelatorioPatrimonioCulturalMsgPadrao).Valor;
        }

        private void InterferenciaPatrimonioCultural_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Patrimonios != null)
            {
                if (_patrimonios.Count == 0)
                    e.Cancel = true;
            }
            else
                e.Cancel = true;
        }
    }
}
