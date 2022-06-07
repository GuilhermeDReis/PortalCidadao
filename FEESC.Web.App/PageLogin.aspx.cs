using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Framework;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using System.Security.Cryptography;
using System.Text;

namespace FEESC.Web.App
{
    public partial class PageLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request.Params["loginAlvara"]))
            {
                popupAviso.ShowOnPageLoad = true;
            }
            else
            {
                popupAviso.ShowOnPageLoad = false;
            }

            Login.Focus();
        }

        protected void Login_LoggedIn(object sender, EventArgs e)
        {
            try
            {
                Session.Remove("EmpresasContador");
                Session["Contador"] = null;
                Session["USUARIO_PRACA"] = null;
                if (Singleton<UserManagerPortal>.Instance.VerificaPessoaContador(Login.UserName))
                {
                    Session["Contador"] = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                    Session["USUARIO_CIDADAO"] = null;
                    AddUsuariosOnline();
                }
                else
                {
                    if (Singleton<FEESC.Framework.BLL.UserManager>.Instance.ValidateUser(Login.UserName, Login.Password))
                    {
                        SisUsuarioCDL usu = Singleton<SisUsuarioBLL>.Instance.GetUsuario(Login.UserName);
                        if (usu != null)
                        {
                            Session["USUARIO_PRACA"] = usu;
                            Session["USUARIO_CIDADAO"] = null;
                            AddUsuariosOnline();
                        }
                    }
                }
                if (Session["USUARIO_CIDADAO"] != null)
                {
                    AddUsuariosOnline();
                }

                FormsAuthentication.RedirectFromLoginPage(Login.UserName, false);
            }
            catch (Exception ex)
            {
                string aUrl = Request.QueryString["ReturnUrl"];
                Response.Redirect(aUrl);
            }
        }

        void AddUsuariosOnline()
        {
            Application["UsuariosOnline"] = Application["UsuariosOnline"] != null ?
                Convert.ToInt32(Application["UsuariosOnline"]) + (1) : 1;
        }
             
    }
}
