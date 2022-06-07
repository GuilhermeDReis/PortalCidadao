using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using System.Linq;

namespace FEESC.Report.FAEMA.Licencas
{
    public partial class srDocumentosProcesso : DevExpress.XtraReports.UI.XtraReport
    {
        public srDocumentosProcesso()
        {
            InitializeComponent();
        }

        XRTable tblDocumentosPocesso;
        public void CarregarDocumentosProcesso(int idGnProcesso)
        {
            IList<GnDocProcessoCDL> docsProcesso = Singleton<GnDocProcessoBLL>.Instance.GetDocumentacaoProcesso(idGnProcesso);
            docsProcesso = docsProcesso.Where(x => !x.SolicitadoNovaCopia).ToList();
            if (docsProcesso == null) { return; }
            CriarTabela();
            CriarLinha();

            docsProcesso = docsProcesso.OrderBy(x => x.DescricaoDocumento).ToList();
            foreach (GnDocProcessoCDL doc in docsProcesso)
            {
                XRTableRow linha = CriarLinha();

                XRTableCell documento = CriarCelula();
                documento.Text = doc.DescricaoDocumento;

                linha.Cells.Add(documento);
                tblDocumentosPocesso.Rows.Add(linha);

            }
            if (tblDocumentosPocesso.Rows.Count == 0)
            {
                XRTableRow linha = CriarLinha();
                XRTableCell cell = CriarCelula();
                cell.Text = "Não existem documentos para este processo";

                linha.Cells.Add(cell);
                tblDocumentosPocesso.Rows.Add(linha);
            }
            this.Detail.Controls.Add(tblDocumentosPocesso);
        }

        XRTableCell CriarCelula()
        {
            XRTableCell cell = new XRTableCell();
            cell.SizeF = tblDocumentosPocesso.SizeF;
            cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 0, 0, 0);
            cell.Font = tblDocumentosPocesso.Font;
            return cell;
        }

        void CriarTabela()
        {
            tblDocumentosPocesso = new XRTable();
            tblDocumentosPocesso.Borders = DevExpress.XtraPrinting.BorderSide.All;
            tblDocumentosPocesso.BorderWidth = 1f;
            tblDocumentosPocesso.BorderColor = Color.Black;
            tblDocumentosPocesso.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            tblDocumentosPocesso.Font = new Font("Bookman Old Style", 10f, FontStyle.Regular);
            tblDocumentosPocesso.LocationF = new PointF(0, 30);
            tblDocumentosPocesso.SizeF = new SizeF(750f, 25f);
            tblDocumentosPocesso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
        }

        XRTableRow CriarLinha()
        {
            XRTableRow linha = new XRTableRow();
            linha.SizeF = tblDocumentosPocesso.SizeF;
            return linha;
        }

    }
}
