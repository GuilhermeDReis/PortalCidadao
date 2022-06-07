using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Licencas
{
    public partial class Imprimir : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LicencaAmbiental report = new LicencaAmbiental();

            DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
            par.Name = "idProcesso";
            par.Value = Request.Params["idProcesso"].ToString();
            report.Parameters.Add(par);

            par = new DevExpress.XtraReports.Parameters.Parameter();
            par.Name = "idUsuario";
            par.Value = Request.Params["idUsuario"].ToString();
            report.Parameters.Add(par);

            ReportViewer.Report = report;

            
        }
    }
}
