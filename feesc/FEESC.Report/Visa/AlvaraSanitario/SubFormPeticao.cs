using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class SubFormPeticao : DevExpress.XtraReports.UI.XtraReport
    {
        IList<ResponsavelTecnicoCDL> _listRespTec = null;

        public IList<ResponsavelTecnicoCDL> ListaRespTec
        {
            get { return _listRespTec; }
            set { _listRespTec = value; }
        }

        public SubFormPeticao()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            bsSubForm.DataSource = ListaRespTec;
        }
    }
}
