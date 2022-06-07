using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class ViewArquivoPDF : System.Web.UI.Page
    {
        public static readonly string RELATORIO = "Relatorio";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Relatorio"] != null)
            {
                XtraReport relatorio = (XtraReport)Session["Relatorio"];
                MemoryStream stream = new MemoryStream();
                relatorio.CreateDocument();
                relatorio.ExportToPdf(stream);

                byte[] buffer = stream.GetBuffer();

                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", buffer.Length.ToString());
                Response.BinaryWrite(buffer);
            }
        }
    }
}