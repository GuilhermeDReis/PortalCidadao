using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Collections.Generic;
using FEESC.Framework;

namespace FEESC.Web.App.Reports.Siatu
{
    public partial class XRCapaIPTUSub : DevExpress.XtraReports.UI.XtraReport
    {
        ViCarneLinhaBCDL _consultaCarneLinhaB = null;

        public ViCarneLinhaBCDL ConsultaCarneLinhaB
        {
            get { return _consultaCarneLinhaB; }
            set { _consultaCarneLinhaB = value; }
        }

        public XRCapaIPTUSub()
        {
            InitializeComponent();
        }
        public void CarregarDados(int idImovel)
        {
            IList<ViCarneLinhaBCDL> listaCarneLinha = Singleton<ViCarneLinhaBBLL>.Instance.SelectCarneLinhaBporIDImovel(idImovel);
            bsUnidadeImoveis.DataSource = listaCarneLinha;                
            
        }

        private void bsUnidadeImoveis_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}
