using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte
{
    public partial class RevalidarLicenca : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
             if (Master.LicencaTrans == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            var licencaRevalidacao = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaRevalidacao(Master.LicencaTrans);

            Response.Redirect("Atos.aspx?id=" + Master.GetIdCriptografado(licencaRevalidacao));
        }
        
    }
}