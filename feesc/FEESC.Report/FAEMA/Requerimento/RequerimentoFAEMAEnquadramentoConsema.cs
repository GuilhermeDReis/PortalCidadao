using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using System.Collections.Generic;
using System.Linq;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class RequerimentoFAEMAEnquadramentoConsema : DevExpress.XtraReports.UI.XtraReport
    {
        public RequerimentoFAEMAEnquadramentoConsema()
        {
            InitializeComponent();
        }
        private IList<FmConsemaCDL> _campos;
        public IList<FmConsemaCDL> Campos
        {
            get { return _campos; }
            set { _campos = value; }
        }

        public void GerarRelatorio()
        {
            List<FmConsemaCDL> lista = new List<FmConsemaCDL>();

            //Procura os campos repetidos
            if (Campos != null)
            {
                foreach (FmConsemaCDL campo in Campos)
                {
                    if (campo.Id != null && lista.Count(x => x.Id.Equals(campo.Id)) > 0)
                    {
                        continue;
                    }
                    lista.Add(campo);
                }
            }
            bindingSource1.DataSource = lista;
        }

    }
}
