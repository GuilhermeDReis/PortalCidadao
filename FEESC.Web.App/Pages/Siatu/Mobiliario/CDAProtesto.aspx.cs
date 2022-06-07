using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;

namespace FEESC.Web.App.Pages.Siatu.Mobiliario
{
    public partial class CDAProtesto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           // int idUsuarioLogado = 0;
            if (Session["USUARIO_PRACA"] == null)
            {
                Response.Redirect("~/PageLogin.aspx");
            }
            else
            {
                int idGrupo = 0;
                if (Session["USUARIO_PRACA"] != null)
                {
                    //idUsuarioLogado = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());

                    IList<SisGrupoUsuarioCDL> listaGrupos = ((SisUsuarioCDL)Session["USUARIO_PRACA"]).Grupos;
                    foreach (var item in listaGrupos)
                    {//Distribuitor de Títulos, Administrador CDA
                        if ((item.Id == 57) || (item.Id == 58))
                        {
                            idGrupo = item.Id;
                            break;
                        }
                    }
                    if (idGrupo == 0)
                    {
                        Response.Redirect("~/PageLogin.aspx");
                    }
                    else if (idGrupo == 57)//Distribuitor de Títulos
                    {
                        Response.Redirect("~/Pages/Siatu/Mobiliario/CDAProtestoDistribuidor.aspx");
                    }
                    else//Administrador CDA
                    {
                        Response.Redirect("~/Pages/Siatu/Mobiliario/CDAProtestoADM.aspx");
                    }
                }
            }
        }
    }
}
