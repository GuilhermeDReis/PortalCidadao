using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class ProcBaixarTecnico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            //var alvaraBaixa = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraBaixaResponsavelTecnico(Master.AlvaraSanitario);
            Response.Redirect("BaixaTecnico.aspx?id=" + Master.GetIdCriptografado() + "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_resp_tecnico_baixa.ToString()));
        }
    }
}