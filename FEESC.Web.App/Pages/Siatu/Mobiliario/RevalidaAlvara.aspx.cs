using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using UCrypt.vb.ClassUCrypt;


namespace FEESC.Web.App.Mobiliario
{
    public partial class RevalidaAlvara : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoa != null)
                {
                    string chave = Singleton<ClassUCrypt>.Instance.Encrypt(pessoa.Id.ToString());
                    ifRevalidaAlvara.Attributes["src"] = "https://www.blumenau.sc.gov.br/cartografiawebteste/Pages/Publico/MinhasConsultas.aspx?IdPessoaLogada=" + chave;                    
                    if (Session["Contador"] == null)
                        ifRevalidaAlvara.Attributes["src"] = "https://www.blumenau.sc.gov.br/revalidaalvara/Pages/RenovacaoAlvaraPortal.aspx?IdPessoaLogada=" + pessoa.Id.ToString() + "&IdContador=0";
                    else
                        ifRevalidaAlvara.Attributes["src"] = "https://www.blumenau.sc.gov.br/revalidaalvara/Pages/RenovacaoAlvaraPortal.aspx?IdPessoaLogada=" + pessoa.Id.ToString() + "&IdContador=" + ((ViPessoaTodasCDL)Session["Contador"]).Id;
                }
                else
                    Response.Redirect("~/PageLogin.aspx");
            }
        }
    }
}
