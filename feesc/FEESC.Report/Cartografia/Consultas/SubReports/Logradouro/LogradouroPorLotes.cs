using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using FEESC.Framework;
using System.Text;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;

namespace FEESC.Report.Cartografia.Consultas.SubReports.Logradouro
{
    public partial class LogradouroPorLotes : DevExpress.XtraReports.UI.XtraReport
    {
        
        private IList<CaConsultaLoteCDL> _lotes;

        public IList<CaConsultaLoteCDL> Lotes
        {
            get { return _lotes; }
            set { _lotes = value; }
        }

        public LogradouroPorLotes()
        {
            InitializeComponent();

        }

        public void GeraRelatorio()
        {
            bsLote.DataSource = _lotes;
        }

        private void VerificaRelatorio()
        {
            CaConsultaLoteCDL lote = (CaConsultaLoteCDL)GetCurrentRow();
            //bool ehGabaritoRua = Singleton<CaGabaritoRuaBLL>.Instance.VerificaGabaritoRua(lote.IdLogradouro);
            
            GabaritoRua rel = new GabaritoRua();
            rel.IdLogradouro = lote.IdLogradouro;
            rel.GeraRelatorio();
            xrSubGabarito.ReportSource = rel;
        }


        private void xrSubEixos_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            VerificaRelatorio();
        }

        private void xrSubGabarito_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            VerificaRelatorio();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaLoteCDL lote = (CaConsultaLoteCDL)bsLote.Current;
            StringBuilder sb = new StringBuilder();
            sb.Append(lote.LogradouroImovel);
            if (!String.IsNullOrEmpty(lote.NumeroImovel))
            {
                sb.Append(", ");
                sb.Append(lote.NumeroImovel);
            }

            if (!string.IsNullOrEmpty(lote.NumeroLote))
            {
                sb.Append(" - Lote ");
                sb.Append(lote.NumeroLote);
            }

            lblLogradouro.Text = sb.ToString();
        }

    }
}
