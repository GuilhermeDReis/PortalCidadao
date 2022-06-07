using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirQuestoesConsema : DevExpress.XtraReports.UI.XtraReport
    {

        #region Propriedades

        private CaConsultaConstruirCDL _consultaConstruir;

        public CaConsultaConstruirCDL ConsultaConstruir
        {
            get { return _consultaConstruir; }
            set { _consultaConstruir = value; }
        }

        private List<int> consemas = new List<int>();
        private IList<CaCampoCDL> campos;

        #endregion

        public ConstruirQuestoesConsema()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            ConstruirQuestoesConsemaQuestao rel = new ConstruirQuestoesConsemaQuestao();

            foreach (var c in ConsultaConstruir.AtividadesFaema)
            {
                if (c.Consema != null)
                    consemas.Add(c.Consema.Id);
            }

            campos = Singleton<CaCampoBLL>.Instance.RetornaCamposFaemaLicenciamentoPorConsema(consemas);

            rel.Campos = campos;
            rel.Consulta = ConsultaConstruir;
            rel.GerarRelatorio();
            xrSubQuestoes.ReportSource = rel;
        }

        private void ConstruirQuestoesConsema_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (consemas.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            if (campos == null)
            {
                e.Cancel = true;
                return;
            }
        }
    }
}
