using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor
{
    public partial class DownloadRelatorioConsulta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var relatorio = new WSServicoRelatorioConsulta.ServicoRelatorioConsulta().EmitirRelatorioPorNumeroDaConsulta(Request.Params["numConsulta"]);

            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Relatório_consulta.pdf");
            Response.AddHeader("Content-Length", relatorio.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(relatorio);
            Response.End();
        }
    }
}