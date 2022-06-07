using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class ProcBaixarAlvara : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }


            var alvaraSanitBaixa = Singleton<AlvaraSanitarioBLL>.Instance.BaixarAlvara(Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["id"]))), null, Singleton<TipoProcessoBLL>.Instance.SelectByKey(7));

            Response.Redirect("AlvaraFinalizacao.aspx?id=" + Master.GetIdCriptografado(alvaraSanitBaixa) + "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_alvara_baixa.ToString()));
        }
    }
}