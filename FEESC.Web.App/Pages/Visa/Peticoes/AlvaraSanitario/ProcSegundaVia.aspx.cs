using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class ProcSegundaVia : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            Response.Redirect("AlvaraFinalizacao.aspx?id=" + Master.GetIdCriptografado() + "&SegundaVia=true" +
                "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_alvara_segunda_via.ToString()));
        }
    }
}