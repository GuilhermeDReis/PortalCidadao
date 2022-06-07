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

namespace FEESC.Web.App
{
    public partial class Erro : System.Web.UI.Page
    {
        private Exception AppError
        {
            get { return Session["app_error"] == null ? null : (Exception)Session["app_error"]; }
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (AppError != null)
            {
                Exception erro = AppError;

                while (erro != null) 
                {
                    lbErro.Text += erro.Message+"<br/>";
                    erro = erro.InnerException;
                }
                liStack.Text = AppError.StackTrace;
                liStack.Visible = true;
            }
            else
            {
                if (Request.Params["error"] == null)
                    lbErro.Text = "Nenhum erro encontrado.";
                else
                    lbErro.Text = Request.Params["error"];
            }
            Server.ClearError();
        }
    }
}
