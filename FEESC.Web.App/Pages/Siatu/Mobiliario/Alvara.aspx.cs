using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

namespace FEESC.Web.App.Pages.Siatu.Mobiliario
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Title = "Impressão de boletos on-line II";

            if (Session["boleto"] != null)
            {
                try
                {
                    ASPxHCapaIptu.Enabled = Session["NomeTributo"].ToString() == "IPTU";
                    ASPxHCapaISS.Enabled = Session["NomeTributo"].ToString() == "ISS/TLL";
                }
                catch
                {
                    ASPxHCapaIptu.Enabled = false;
                    ASPxHCapaISS.Enabled = false;
                }
              
              this.Response.Write((string)Session["boleto"]);
            }
        }

    }
}
