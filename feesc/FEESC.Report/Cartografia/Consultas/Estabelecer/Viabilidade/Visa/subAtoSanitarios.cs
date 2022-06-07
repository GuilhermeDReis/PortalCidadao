using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Visa
{
    public partial class subAtoSanitarios : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subAtoSanitarios()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                IList<AtoCDL> listaAtos = new List<AtoCDL>();
                foreach (CaConsultaAtivVisaCDL visa in _consultaViabilidade.AtividadesVisa)
                {
                    if (visa.Ato != null)
                        listaAtos.Add(visa.Ato);                                        
                }

                bsAtosSanitarios.DataSource = listaAtos;
            }
            catch (Exception ex)
            {
                throw new Exception(" ato sanitários " +  ex.Message);
            }
        }

        private void txtAnalise_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            AtoCDL ato = (AtoCDL)this.GetCurrentRow();
            if (ato != null)
            {
                if (ato.RequerAnalise)
                    txtAnalise.Text = "Requer análise de projeto";
                else
                    txtAnalise.Text = "Não requer análise de projeto";
            }
        }
    }
}
