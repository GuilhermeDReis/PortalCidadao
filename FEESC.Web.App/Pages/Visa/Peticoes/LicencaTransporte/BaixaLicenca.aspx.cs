using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte
{
    public partial class BaixaLicenca : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.LicencaTrans == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            Response.Redirect("ConclusaoLicenca.aspx?id=" + Master.GetIdCriptografado() + "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_licenca_transporte_baixa.ToString()));

        }
    }
}