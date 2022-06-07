using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using System.Linq;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class RequerimentoFAEMAParametroTecnico : DevExpress.XtraReports.UI.XtraReport
    {
        public RequerimentoFAEMAParametroTecnico()
        {
            InitializeComponent();
        }

        private IList<CaConsultaCampoCDL> _campos;

        public IList<CaConsultaCampoCDL> Campos
        {
            get { return _campos; }
            set { _campos = value; }
        }

        public void GerarRelatorio()
        {
            List<CaConsultaCampoCDL> lista = new List<CaConsultaCampoCDL>();

            //Procura os campos repetidos
            if (Campos != null)
            {
                foreach (CaConsultaCampoCDL campo in Campos)
                {
                    if (campo.Campo != null && lista.Count(x => x.Campo.Id.Equals(campo.Campo.Id)) > 0)
                    {
                        continue;
                    }
                    lista.Add(campo);
                }
            }
            bindingSource1.DataSource = lista;
        }

        private void xrLabel2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaCampoCDL consultaCampo = (CaConsultaCampoCDL)GetCurrentRow();
            if (consultaCampo != null)
            {

                int indentifica_campo = Singleton<CaCampoBLL>.Instance.RetornaIdentificaCampo(consultaCampo.Campo.Id);
                double valor;
                if (indentifica_campo == 2)
                {
                    valor = double.Parse(consultaCampo.Valor) * 0.0001;
                    xrLabel2.Text = valor.ToString() + " " + consultaCampo.Campo.UnidadeObjeto.Sigla;
                }
                else
                    xrLabel2.Text = consultaCampo.Valor + " " + consultaCampo.Campo.UnidadeObjeto.Sigla;
            }
        }
    }
}
