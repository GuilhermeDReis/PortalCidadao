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
using FEESC.Model.CDL.Siatu;

namespace FEESC.Web.App.Pages.Siatu.CND {
    public partial class PreImpressaoCND : System.Web.UI.Page {

        protected void Page_Load(object sender, EventArgs e) {
            if (Session["OBJ_CND"] == null)
                Response.Redirect("AutenticidadeCND.aspx");

            WebCNDCDL wcnd = (WebCNDCDL)Session["OBJ_CND"];
            
            if ((String)Session["Confirmacao"] == "S")
                lbCertidao.Text = "Dados da Certidão:";
            else
                lbCertidao.Text = "Certidão gerada com sucesso.";
                
            lbNumeroCND.Text = wcnd.NumeroCND;
            lbAssinaturaDigital.Text = wcnd.AssinaturaDigital.Substring(0,10);
            lbTipoWebCND.Text = wcnd.TipoWebCND.ToString();
        }

        protected void btnImprimir_Click(object sender, EventArgs e) {
            Response.Redirect("ConsultaCND.aspx");
        }
    }
}
