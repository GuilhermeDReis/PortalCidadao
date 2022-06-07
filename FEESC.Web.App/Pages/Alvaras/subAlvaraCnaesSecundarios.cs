using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;

namespace FEESC.Web.App.Pages.Alvaras
{
    public partial class subAlvaraCnaesSecundarios : DevExpress.XtraReports.UI.XtraReport
    {
        IList<AtividadeEconomicaCNAECDL> _listaCNAESecundario;

        public IList<AtividadeEconomicaCNAECDL> listaCNAESecundario
        {
            set
            {
                _listaCNAESecundario = value;
            }

            get
            {
                if (_listaCNAESecundario == null)
                    _listaCNAESecundario = new List<AtividadeEconomicaCNAECDL>();

                return _listaCNAESecundario;
            }
        }

        public subAlvaraCnaesSecundarios()
        {
            InitializeComponent();
        }

        private void geraRelatorio()
        {
            bindingSource1.DataSource = listaCNAESecundario;
        }

        private void subAlvaraCnaesSecundarios_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            geraRelatorio();
        }
    }
}
