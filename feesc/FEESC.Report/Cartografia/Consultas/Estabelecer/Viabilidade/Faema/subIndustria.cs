using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Faema
{
    public partial class subIndustria : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }


        public subIndustria()
        {
            InitializeComponent();
        }

        public bool CarregarDados()
        {
            try
            {
                subCriteriosIndustriais criteriosIndustria = new subCriteriosIndustriais();
                criteriosIndustria.ConsultaViabilidade = _consultaViabilidade;
                if (criteriosIndustria.CarregaDados())
                    srCriteriosIndustriais.ReportSource = criteriosIndustria;
                else
                    return false;


                foreach (CaConsultaAtivFaemaCDL industria in _consultaViabilidade.AtividadesFaema)
                    if (industria.Consema == null)
                        if (industria.GruposPotenciaisSonoros != null)
                            bsAtividadesIndustriais.DataSource = Singleton<CaConsultaAtivFaemaBLL>.Instance.RetornaConsultaIndustria(_consultaViabilidade.Id);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void lblSituacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (this.lblSituacao.Text == "A")
                this.lblSituacao.Text = "Adequado";
            else
                this.lblSituacao.Text = "Inadequado";
        }
    }
}
