using FEESC.Web.App.Pages.Renovar._2017;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages
{
    public partial class ViewPDF : System.Web.UI.Page
    {
        public const string ARQUIVO_BYTES = "-_b$te-aRquivO_";

        protected void Page_Load(object sender, EventArgs e)
        {
            string fileName = "ViewPDF";
            if (!string.IsNullOrWhiteSpace(Request.QueryString["name"]))
            {
                fileName = Request.QueryString["name"];
            }
            Page.Title = fileName;
            Response.Clear();
            Response.AddHeader("Content-Disposition", "inline;filename=" + fileName + ".pdf");
            Response.ContentType = "application/pdf";
            if (Session[ARQUIVO_BYTES] != null)
            {
                byte[] buff = Session[ARQUIVO_BYTES] as byte[];
                Response.AddHeader("Content-Length", buff.Length.ToString());
                Response.BinaryWrite(buff);
            }
            Response.Flush();
            Response.Close();
            Response.End();
        }
    }
}