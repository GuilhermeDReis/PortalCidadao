using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class MultItemImpressao : DevExpress.XtraReports.UI.XtraReport
    {
        IList<AlvaraSanitarioCDL> _listAlvara = null;

        public IList<AlvaraSanitarioCDL> ListaAlvara
        {
            get { return _listAlvara; }
            set { _listAlvara = value; }
        }

        IList<VsAlvsanRespTecBaixaCDL> _listBaixaRt = null;

        public IList<VsAlvsanRespTecBaixaCDL> ListaBaixaRt
        {
            get { return _listBaixaRt; }
            set { _listBaixaRt = value; }
        }

        IList<AlvaraSanitarioCDL> _listAlvaraIncRt = null;

        public IList<AlvaraSanitarioCDL> ListaAlvaraIncRt
        {
            get { return _listAlvaraIncRt; }
            set { _listAlvaraIncRt = value; }
        }

        IList<LicencaTransporteCDL> _listLicen = null;

        public IList<LicencaTransporteCDL> ListaLicen
        {
            get { return _listLicen; }
            set { _listLicen = value; }
        }

        IList<AlvaraSanitarioCDL> _listAlvaraBaixa = null;

        public IList<AlvaraSanitarioCDL> ListaAlvaraBaixa
        {
            get { return _listAlvaraBaixa; }
            set { _listAlvaraBaixa = value; }
        }

        IList<AlvaraSanitarioCDL> _listAlvaraBaixaRtAntiga = null;

        public IList<AlvaraSanitarioCDL> ListaAlvaraBaixaRtAntiga
        {
            get { return _listAlvaraBaixaRtAntiga; }
            set { _listAlvaraBaixaRtAntiga = value; }
        }

        public MultItemImpressao()
        {
            InitializeComponent();
        }

        private void subMultAlv_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            MultAlvaras alvara = new MultAlvaras();
            if (ListaAlvara.Count > 0)
            {
                alvara.ListaAlvara = ListaAlvara;
                alvara.CarregarDados();
                subMultAlv.ReportSource = alvara;
            }
        }

        private void subMultLic_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var licen = (LicencaTransporteCDL)GetCurrentRow();

            MultLicencas licenca = new MultLicencas();
            if (ListaLicen.Count > 0)
            {
                licenca.ListaLicen = ListaLicen;
                licenca.CarregarDados();
                subMultLic.ReportSource = licenca;
            }
        }

        private void subMultIncRt_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            MultAlvaras alvara = new MultAlvaras();
            if (ListaAlvaraIncRt.Count > 0)
            {
                alvara.ListaAlvara = ListaAlvaraIncRt;
                alvara.CarregarDados();
                subMultIncRt.ReportSource = alvara;
            }
        }

        private void subMultBaixaRt_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            MultBaixaRt alvara = new MultBaixaRt();
            if (ListaBaixaRt.Count > 0)
            {
                alvara.ListaBaixaRt = ListaBaixaRt;
                alvara.CarregarDados();
                subMultBaixaRt.ReportSource = alvara;
            }
        }

        private void subMultAlvBaixa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            MultBaixaAlv alvara = new MultBaixaAlv();
            if (ListaAlvaraBaixa.Count > 0)
            {
                alvara.ListaAlvaraBaixa = ListaAlvaraBaixa;
                alvara.GerarRelatorio();
                subMultAlvBaixa.ReportSource = alvara;
            }
        }

        private void subMultBaixaRtAntiga_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            MultBaixaRtAntiga alvara = new MultBaixaRtAntiga();
            if (ListaAlvaraBaixa.Count > 0)
            {
                alvara.ListaBaixaRtAntiga = ListaAlvaraBaixaRtAntiga;
                alvara.CarregarDados();
                subMultBaixaRtAntiga.ReportSource = alvara;
            }
        }

    }
}
