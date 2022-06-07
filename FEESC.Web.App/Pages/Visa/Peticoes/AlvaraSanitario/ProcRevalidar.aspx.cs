using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class ProcRevalidar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            var alvaraRevalidacao = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraRevalidacao(Master.AlvaraSanitario);

            Response.Redirect("Imovel.aspx?id=" + Master.GetIdCriptografado(alvaraRevalidacao) + "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_alvara_revalidacao.ToString()));
        }
    }
}
