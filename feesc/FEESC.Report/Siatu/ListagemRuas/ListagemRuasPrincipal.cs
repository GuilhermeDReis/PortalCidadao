using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;

namespace FEESC.Report.Siatu.ListagemRuas
{
    public partial class ListagemRuasPrincipal : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<LogradouroCDL> _listaLogradouro;
        public IList<LogradouroCDL> ListaLogradouro
        {
            get { return _listaLogradouro; }
            set { _listaLogradouro = value; }
        }

        public ListagemRuasPrincipal()
        {
            InitializeComponent();
        }

        public void GeraRelatorio() {
            if (_listaLogradouro != null)
                bsLogradouro.DataSource = _listaLogradouro;
        }

    }
}
