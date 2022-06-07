using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz
{
    public partial class subObservacoesCnaeSefaz : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<CaCnaeObservacaoCDL> _listaObsCnae;

        public IList<CaCnaeObservacaoCDL> ListaObsCnae
        {
            get { return _listaObsCnae; }
            set { _listaObsCnae = value; }
        }        

        public subObservacoesCnaeSefaz()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {                                
                bsDados.DataSource = _listaObsCnae;                
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
