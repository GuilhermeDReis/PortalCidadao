using DevExpress.XtraReports.UI;
using FEESC.Report.ITBI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.ITBI
{
    public partial class Documentos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btDownloadItbiReqInicial_Click(object sender, EventArgs e)
        {
            DownloadRelatorio("REQUERIMENTO_DE_APURAÇÃO_-_DECLARAÇÃO_FATO_GERADOR_DO_ITBI_-_DECLARAÇÃO_COMPLEMENTAR_DE_IMÓVEIS", new ReqApuracaoDeclaracaoCompImoveis());
        }

        protected void btDownloadDeclaracaoUsoFuturo_Click(object sender, EventArgs e)
        {
            DownloadRelatorio("DECLARACAO_DE_USO_FUTURO", new DeclaracaoDeUsoFuturo());
        }

        protected void btDownloadDeclaracaoFatoGerador_Click(object sender, EventArgs e)
        {
            DownloadRelatorio("REQUERIMENTO_DE_APURAÇÃO_-_DECLARAÇÃO_FATO_GERADOR_DO_ITBI", new ReqApuracaoDeclaracaoFatoGerador());
        }

        protected void btDownloadRequerimentoDeReavaliacao_Click(object sender, EventArgs e)
        {
            DownloadRelatorio("REQUERIMENTO_DE_REAVALIAÇÃO_-_ITBI", new RequerimentoDeReavaliacao());
        }

        private void DownloadRelatorio(string nomeArquivo, XtraReport relatorio)
        {
            MemoryStream stream = new MemoryStream();

            Response.Clear();

            relatorio.ExportToPdf(stream);

            Response.ContentType = "application/pdf";
            Response.AddHeader("Accept-Header", stream.Length.ToString());
            Response.AddHeader("Content-Disposition", "Attachment; filename=" + nomeArquivo + ".pdf");
            Response.AddHeader("Content-Length", stream.Length.ToString());
            Response.ContentEncoding = System.Text.Encoding.Default;
            Response.BinaryWrite(stream.ToArray());
            Response.End();
        }
    }
}