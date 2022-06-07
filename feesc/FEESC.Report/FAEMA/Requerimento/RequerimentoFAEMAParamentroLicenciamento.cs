using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using System.Collections.Generic;
using System.Linq;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class RequerimentoFAEMAParamentroLicenciamento : DevExpress.XtraReports.UI.XtraReport
    {
        public RequerimentoFAEMAParamentroLicenciamento()
        {
            InitializeComponent();
        }
        private IList<FmCampoLicenciamentoCDL> _campos;
        public IList<FmCampoLicenciamentoCDL> Campos
        {
            get { return _campos; }
            set { _campos = value; }
        }

        public void GerarRelatorio()
        {
            List<FmCampoLicenciamentoCDL> lista = new List<FmCampoLicenciamentoCDL>();

            //Procura os campos repetidos
            if (Campos != null)
            {
                foreach (FmCampoLicenciamentoCDL campo in Campos)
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
            FmCampoLicenciamentoCDL consultaCampo = (FmCampoLicenciamentoCDL)GetCurrentRow();
            if (consultaCampo != null)
            {

                int indentifica_campo = Singleton<CaCampoBLL>.Instance.RetornaIdentificaCampo(consultaCampo.Campo.Id);
                double valor;
                if (indentifica_campo == 2)
                {
                    valor = double.Parse(consultaCampo.Valor) * 0.0001;
                    xrLabel2.Text = valor.ToString("0.0000000") + " " + consultaCampo.Campo.UnidadeObjeto.Sigla;
                }
                else
                    xrLabel2.Text = consultaCampo.Valor + " " + consultaCampo.Campo.UnidadeObjeto.Sigla;
            }
        }
    }
}
