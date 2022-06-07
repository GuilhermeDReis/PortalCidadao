using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Siatu;
using System.IO;
using System.Windows.Forms;
using FEESC.Web.App.Reports.Alvara;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL;
using FEESC.Web.App.Pages.Licencas;
using FEESC.Model.CDL.Visa;
using NHibernate.Mapping;
using System.Data;
using DevExpress.Web;
using FEESC.Framework.CooliteTool.MessageFactory;
using DevExpress.XtraReports.UI;
using FEESC.Web.App.Pages.FAEMA.ResumoProcesso;
using FEESC.Model.CDL.Fluxo;
using System.Collections;
using FEESC.Model.BLL.Fluxo;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework.DAL;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Alvara;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        public GnProcessoCDL GnProcesso
        {
            set { Session["GnProcesso"] = value; }
            get { return (GnProcessoCDL)Session["GnProcesso"]; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {


        }
    }
}