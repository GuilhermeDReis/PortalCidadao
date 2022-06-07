using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia;
using System.Text;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;

namespace FEESC.Report.Cartografia.Consultas.Construir.SEPLAN
{
    public partial class ConstruirZoneamento : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaConsultaLoteZonaCDL> _listaZoneamento;

        public IList<CaConsultaLoteZonaCDL> ListaZoneamento
        {
            get { return _listaZoneamento; }
            set { _listaZoneamento = value; }
        }

        public ConstruirZoneamento()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsZoneamento.DataSource = CaZonaBLL.TrataRegraZoneamento(_listaZoneamento);
        }

        private void xrSubUsoSeplan_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaLoteZonaCDL obj = (CaConsultaLoteZonaCDL)this.GetCurrentRow();
            ConstruirUsoSeplan relUso = new ConstruirUsoSeplan();

            if (obj != null)
            {
                CaConsultaConstruirCDL consulta = Singleton<CaConsultaConstruirBLL>.Instance.SelectByKey(obj.ConsultaLote.Consulta.Id);
                relUso.ListaUsoSeplan = consulta.AtividadesSeplan;
                relUso.Zona = obj.Zona;
                relUso.GeraRelatorio();
                xrSubUsoSeplan.ReportSource = relUso;
            }
        }

        private void lbObsZoneamento_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaLoteZonaCDL obj = (CaConsultaLoteZonaCDL)this.GetCurrentRow();
            IList<CaObservacaoCDL> lista = Singleton<CaObservacaoBLL>.Instance.ObservacoesPorZonas(obj.Zona.Id, CartografiaConstantes.ConsultaConstruir);
            StringBuilder sb = new StringBuilder();
            foreach (var a in lista)
                sb.AppendLine(a.Descricao);

            if (!string.IsNullOrEmpty(sb.ToString()))
                lbObsZoneamento.Text = sb.ToString();
            else
                lbObsZoneamento.Visible = false;
        }

    }
}
