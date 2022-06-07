using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Manual
{
    public partial class DownloadManualFAEMA : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Manual_Do_Usuario.pdf");
            //Response.AddHeader("Content-Length", arquivo.Length + "");
            Response.ContentType = "application/pdf";
            Response.WriteFile("~/Manual/ManualDoUsuario.pdf");
            Response.End();
        }
    }
}