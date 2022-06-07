using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasDaDownload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["da_tipo_relatorio"] != null && Session["da_relatorio"] != null)
            {
                var bytes = (byte[])Session["da_relatorio"];
                var pdfName = "";
                if (Session["da_tipo_relatorio"] == "termo")
                    pdfName = "TERMO DE CONFISSÃO DE DÍVIDA";
                else if (Session["da_tipo_relatorio"] == "parcelamentoDA")
                    pdfName = "PARCELAMENTO DA";
                else if (Session["da_tipo_relatorio"] == "parcelamento")
                    pdfName = "PARCELAMENTO";
                else
                    pdfName = Session["da_tipo_relatorio"] == "boletos" ? "Guia de Recolhimento" : "Simulação de Parcelamento";

                Session["da_tipo_relatorio"] = null;
                Session["da_relatorio"] = null;

                Response.Buffer = true;
                Response.ContentType = "text/pdf";
                Response.AddHeader("Content-Disposition", String.Format("attachment;filename={0}.pdf", pdfName));
                Response.BinaryWrite(bytes);
                Response.End();
            }
        }
    }
}
