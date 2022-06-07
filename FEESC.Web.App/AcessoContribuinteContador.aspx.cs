using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App
{
    public partial class AcessoContribuinteContador : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string url = HttpUtility.UrlDecode(Request.QueryString["ReturnUrl"]) ?? string.Empty;
                //Colocada esta regra para funcionar apenas quando for na página de dívidas tributárias.
                //Porém, pode ser implementado para outras pages, apenas modificando a regra
                if (!url.ToLower().Contains("pages/siatu/dividas/novo/dividastributarias.aspx"))
                {
                    Response.Redirect("~/Default.aspx");
                }

                //ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                //if (pessoaLogada != null)
                //{
                //    if (string.IsNullOrWhiteSpace(Request.QueryString["ReturnUrl"]))
                //    {
                //        Response.Redirect("~/Default.aspx");
                //    }
                //    else
                //    {
                //        Response.Redirect("~/" + HttpUtility.UrlDecode(Request.QueryString["ReturnUrl"]));
                //    }
                //}
            }
        }

        protected void cbpAcessarContribuinte_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (!cptCodigo.IsValid)
            {
                cptCodigo.ValidationSettings.ErrorText = "Código inválido";
                cptCodigo.ValidationSettings.SetFocusOnError = true;
                cptCodigo.ValidationSettings.ErrorDisplayMode = DevExpress.Web.ErrorDisplayMode.ImageWithText;
                return;
            }

            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(txtCpfCnpj.Text.Trim());
            if (pessoa == null)
            {
                txtCpfCnpj.ValidationSettings.ErrorText = "CPF/CNPJ inválido";
                txtCpfCnpj.ValidationSettings.SetFocusOnError = true;
                txtCpfCnpj.IsValid = false;
                txtCpfCnpj.Text = string.Empty;
                return;
            }

            Singleton<PessoaLogada>.Instance.SetPessoaLogada(pessoa);
            Master.MostrarAvisoCallback("Aguarde, você será redirecionado em poucos segundos...", cbpAcessarContribuinte);
            ASPxCallback.RedirectOnCallback(HttpUtility.UrlDecode(Request.QueryString["ReturnUrl"]));
        }
    }
}