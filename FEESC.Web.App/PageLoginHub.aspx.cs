using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App
{
    public partial class PageLoginHub : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request.Params["loginAlvara"]))
            {
                Response.Redirect("~/PageLogin.aspx?loginAlvara=1");
            }
            if (string.IsNullOrEmpty(Request.Params["login"]))
            {
                Response.Redirect("~/PageLogin.aspx");
            }
            else if (Request.Params["login"] == "novo")
            {
                Response.Redirect("~/PageLoginNovo.aspx");
            }
        }

    }
}
