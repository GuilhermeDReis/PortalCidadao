using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz
{
    public partial class subCnaesAltoRisco : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;
        
        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subCnaesAltoRisco()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                IList<CaConsultaCnaeAltoRiscoCDL> listaAltoRisco = new List<CaConsultaCnaeAltoRiscoCDL>();
                int sec_anterior = 0;
                int id_cnae_anterior = 0;

                foreach (CaConsultaCnaeAltoRiscoCDL consultaCnaeRisco in _consultaViabilidade.CnaesAltoRisco)
                    if (sec_anterior != consultaCnaeRisco.Secretaria.Id && id_cnae_anterior != consultaCnaeRisco.Cnae.Id)
                    {
                        listaAltoRisco.Add(consultaCnaeRisco);
                        sec_anterior = consultaCnaeRisco.Secretaria.Id;
                        id_cnae_anterior = consultaCnaeRisco.Cnae.Id;
                    }

                bsCnaesAltoRisco.DataSource = listaAltoRisco;
            }
            catch (Exception ex)
            {
                throw new Exception(" Cnaes Alto Risco " + ex.Message);
            }
        }

    }
}
