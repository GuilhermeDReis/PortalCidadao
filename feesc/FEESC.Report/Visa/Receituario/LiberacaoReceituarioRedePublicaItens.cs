using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.Visa.Receituario
{
    public partial class LiberacaoReceituarioRedePublicaItens : DevExpress.XtraReports.UI.XtraReport
    {
        private IList<ReceitaLiberacaoTipoCDL> _listaReceitaLiberacaoTipo;

        public IList<ReceitaLiberacaoTipoCDL> ListaReceitaLiberacaoTipo
        {
            get { return _listaReceitaLiberacaoTipo; }
            set { _listaReceitaLiberacaoTipo = value; }
        }

        public LiberacaoReceituarioRedePublicaItens()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsItens.DataSource = ListaReceitaLiberacaoTipo;
        }

    }
}
