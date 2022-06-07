using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.BLL.Visa;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class ProcIncTecnico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            //var alvaraIncTecnico = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraInclusaoResponsalveTecnico(Master.AlvaraSanitario);
            Response.Redirect("InclusaoTecnico.aspx?id=" + Master.GetIdCriptografado() + "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_resp_tecnico_inclusao.ToString()));
        }
    }
}