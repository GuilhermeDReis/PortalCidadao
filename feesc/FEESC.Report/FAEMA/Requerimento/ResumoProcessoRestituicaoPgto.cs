using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using System.Text;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class ResumoProcessoRestituicaoPgto : DevExpress.XtraReports.UI.XtraReport
    {
        public ResumoProcessoRestituicaoPgto()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int idProcesso = int.Parse(Parameters["idProcesso"].Value.ToString());
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);

            bindingSourceProcesso.DataSource = processo;

            string procNumero = Singleton<ProcessoBLL>.Instance.SelecaoPorAtributo(processo.IdProcessoSiatu, "Numero", ProcessoBLL.NomeClasse()).ToString();
            string procExercicio = Singleton<ProcessoBLL>.Instance.SelecaoPorAtributo(processo.IdProcessoSiatu, "Exercicio", ProcessoBLL.NomeClasse()).ToString();
            lblProcesso.Text = procNumero + "/" + procExercicio;

            StringBuilder sbDocumentos = new StringBuilder();
            IList<GnDocProcessoCDL> docs = Singleton<GnDocProcessoBLL>.Instance.GetDocumentoByProcesso(idProcesso);
            if (docs != null)
            {
                foreach (GnDocProcessoCDL doc in docs)
                {
                    sbDocumentos.AppendLine(doc.Documento.Descricao);
                }
            }

            if (sbDocumentos.Length > 0)
                lblDocumentos.Text = sbDocumentos.ToString();
            else
                lblDocumentos.Text = "Nenhuma documentação é requerida para este processo.";
        }
    }
}
