using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasISSHomologadoDownload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["isshomolog_tipo_relatorio"] != null && Session["isshomolog_relatorio"] != null)
            {
                var bytes = (byte[])Session["isshomolog_relatorio"];
                var pdfName="";
                if (Session["isshomolog_tipo_relatorio"] == "termo")
                    pdfName = "TERMO DE CONFISSÃO DE DÍVIDA";
                else
                    pdfName = Session["isshomolog_tipo_relatorio"] == "boletos" ? "Parcelamento" : "Simulação de Parcelamento";

                Session["isshomolog_tipo_relatorio"] = null;
                Session["isshomolog_relatorio"] = null;

                Response.Buffer = true;
                Response.ContentType = "text/pdf";
                Response.AddHeader("Content-Disposition", String.Format("attachment;filename={0}.pdf", pdfName));
                Response.BinaryWrite(bytes);
                Response.End();
            }
        }
    }
}
