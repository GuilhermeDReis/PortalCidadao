using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.CDL.Visa;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class ProcAlvaraInicial : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            var alvaraInicial = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraInicial(pessoa);
            Response.Redirect("Imovel.aspx?id=" + Master.GetIdCriptografado(alvaraInicial) + "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_alvara_inicial.ToString()));
        }
    }
}