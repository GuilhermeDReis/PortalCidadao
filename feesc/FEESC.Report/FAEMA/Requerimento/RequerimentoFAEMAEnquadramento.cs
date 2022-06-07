using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Linq;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class RequerimentoFAEMAEnquadramento : DevExpress.XtraReports.UI.XtraReport
    {
        public RequerimentoFAEMAEnquadramento()
        {
            InitializeComponent();
        }

        private IList<CaConsultaAtivFaemaCDL> _consultaAtiv;

        public IList<CaConsultaAtivFaemaCDL> ConsultaAtiv
        {
            get { return _consultaAtiv; }
            set { _consultaAtiv = value; }
        }

        public void GerarRelatorio()
        {
            List<CaConsultaAtivFaemaCDL> lista = new List<CaConsultaAtivFaemaCDL>();

            //Procura os campos repetidos
            if (ConsultaAtiv != null)
            {
                foreach (CaConsultaAtivFaemaCDL campo in ConsultaAtiv)
                {
                    if (campo.Consema != null && lista.Count(x => x.Consema.Id.Equals(campo.Consema.Id)) > 0)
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