using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using NHibernate.Mapping;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class ResumoProcessoDocumentos : DevExpress.XtraReports.UI.XtraReport
    {
        IList<DocumentoCDL> _docs;

        public IList<DocumentoCDL> Documentos
        {
            get { return _docs; }
            set { _docs = value; }
        }

        public ResumoProcessoDocumentos()
        {
            InitializeComponent();
        }

        private void ResumoProcessoDocumentos_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int n = 1;
            XRTable tblDocumentos = new XRTable();
            tblDocumentos.SizeF = new SizeF(625f, 25f);
            Detail.Controls.Add(tblDocumentos);
            foreach (DocumentoCDL docs in Documentos)
            {

                XRTableRow linha = new XRTableRow();
                XRTableCell num = new XRTableCell();
                XRTableCell doc = new XRTableCell();

                num.Text = (n++).ToString() + " - ";
                doc.Text = docs.Descricao;
                doc.Font = new Font("Bookman Old Style", 10f);

                num.WidthF = 25f;
                doc.WidthF = 600f;

                linha.Controls.Add(num);
                linha.Controls.Add(doc);

                tblDocumentos.Controls.Add(linha);
            }
            //bindingSource1.DataSource = Documentos;
        }

    }
}
