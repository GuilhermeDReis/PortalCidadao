using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Framework;
using System.Drawing;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System.Collections.Generic;
using FEESC.Model.BLL.ERP;
using FEESC.Model.BLL;
using FEESC.Framework.Web.Report;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Web.App;

namespace FEESC.Web.App.Pages.Siatu.Mobiliario
//namespace FEESC.Web.App.Pages.Visa.Taxas
{
    public partial class wfAlvaraISS : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Web.App.Reports.Siatu.XRCapaISS relCapaISS = new FEESC.Web.App.Reports.Siatu.XRCapaISS();
            rvCapaISS.Report = relCapaISS; 
        }
    }

}
