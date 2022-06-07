using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Report.FAEMA.Requerimento;

namespace FEESC.Web.App.Pages.FAEMA.ResumoProcesso
{
    public partial class ImpressaoResumoProcesso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Params["idProcesso"] != null)
            {
                DevExpress.XtraReports.Parameters.Parameter par = new DevExpress.XtraReports.Parameters.Parameter();
                par.Name = "GnProcesso";
                par.Value = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Request.Params["idProcesso"]));

                ResumoPocesso report = new ResumoPocesso();
                report.Parameters.Add(par);
                ReportViewer1.Report = report;
            }
        }
    }
}
