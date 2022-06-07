using FEESC.Framework;
using FEESC.Model.BLL.Visa;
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
    public partial class LicencaTransporteSelecao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            var licencaInicial = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaInicial(pessoa);
            Response.Redirect("Atos.aspx?id=" + Master.GetIdCriptografado(licencaInicial) + "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_licenca_transporte_inicial.ToString()));
        }
    }
}