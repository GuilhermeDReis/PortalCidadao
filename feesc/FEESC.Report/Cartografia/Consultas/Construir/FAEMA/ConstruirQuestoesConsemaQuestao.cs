using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class ConstruirQuestoesConsemaQuestao : DevExpress.XtraReports.UI.XtraReport
    {

        #region Propriedades

        private IList<CaCampoCDL> _campos;

        public IList<CaCampoCDL> Campos
        {
            get { return _campos; }
            set { _campos = value; }
        }

        private CaConsultaConstruirCDL _consulta;

        public CaConsultaConstruirCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        #endregion

        public ConstruirQuestoesConsemaQuestao()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bindingSourceQuestao.DataSource = Campos;
        }

        private void preencheResposta(int idCampo)
        {
            CaConsultaCampoCDL campo = Singleton<CaConsultaCampoBLL>.Instance.retornaCampoConsultaSecretaria(Consulta.Id, 5, idCampo);
            if (campo != null)
            {
                lblResposta.Text = campo.Valor;
            }
            else
                lblResposta.Text = "Sem resposta";
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaCampoCDL campo = (CaCampoCDL)bindingSourceQuestao[this.CurrentRowIndex];

            lblDetalhamento.Text = campo.Detalhamento;
            if (!string.IsNullOrEmpty(campo.UnidadeObjeto.Sigla))
                lblDetalhamento.Text += " (" + campo.UnidadeObjeto.Sigla + ")";

            if (bindingSourceQuestao.Count > 0)
                preencheResposta((bindingSourceQuestao.Current as CaCampoCDL).Id);
        }

    }
}
