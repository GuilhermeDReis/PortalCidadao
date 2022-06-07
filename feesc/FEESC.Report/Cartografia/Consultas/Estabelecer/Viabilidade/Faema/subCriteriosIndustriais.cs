using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL;
using System.Data.OracleClient;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Faema
{
    public partial class subCriteriosIndustriais : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subCriteriosIndustriais()
        {
            InitializeComponent();
        }

        public bool CarregaDados()
        {
            try
            {
                IList<CaConsultaAtivFaemaCDL> _listaIndustria = new List<CaConsultaAtivFaemaCDL>();

                foreach (CaConsultaAtivFaemaCDL item in _consultaViabilidade.AtividadesFaema)
                    if (item.Consema == null && item.GruposPotenciaisSonoros.Count > 0)
                        _listaIndustria.Add(item);

                if (_listaIndustria.Count <= 0)
                    return false;

                IList<CaCriterioCDL> listaCriterios = Singleton<CaCriterioBLL>.Instance.RetornaCriteriosFaemaIndustria(_listaIndustria[0].Porte.Id);
                bsCriterios.DataSource = listaCriterios;

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void lblValor_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaCriterioCDL cri = (CaCriterioCDL)this.GetCurrentRow();
            if (cri != null)
            {
                CaConsultaCampoCDL coca = Singleton<CaConsultaCampoBLL>.Instance.RetornaValoreInformadoConsulta(_consultaViabilidade, 5, cri.Id, null);
                if (coca != null)
                    lblValor.Text = coca.Valor.ToString();
                else
                    lblValor.Text = string.Empty;
            }
        }


    }
}
