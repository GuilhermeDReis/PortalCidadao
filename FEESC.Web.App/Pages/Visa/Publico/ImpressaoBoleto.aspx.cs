using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace FEESC.Web.App.Pages.Visa.Taxas
{
    public partial class ImpressaoBoleto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Title = "Impresão de boletos on-line";
            if (Convert.ToBoolean(Session["__downloadPdf"]) == true)
            {
                if (Session["boleto"] != null)
                {
                    string base64 = (string)Session["boleto"];
                    this.Response.BinaryWrite(Convert.FromBase64String(base64));
                }

                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                if (Session["__imprimir_b0leto_arrecadacao"] != null && (Session["__imprimir_b0leto_arrecadacao"] is bool) &&
                    (bool)Session["__imprimir_b0leto_arrecadacao"])
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "ImpressaoBoletoArrecadacao", "window.print();", true);
                    Session.Remove("__imprimir_b0leto_arrecadacao");
                }
            }
            else
            {
                if (Session["boleto"] != null)
                {
                    this.Response.Write((string)Session["boleto"]);
                }
                if (Session["__imprimir_b0leto_arrecadacao"] != null && (Session["__imprimir_b0leto_arrecadacao"] is bool) &&
                    (bool)Session["__imprimir_b0leto_arrecadacao"])
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "ImpressaoBoletoArrecadacao", "window.print();", true);
                    Session.Remove("__imprimir_b0leto_arrecadacao");
                }
            }
        }
    }
}
