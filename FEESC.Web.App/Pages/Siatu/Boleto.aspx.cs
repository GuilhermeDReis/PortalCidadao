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
using FEESC.Framework;
using System.Drawing;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System.Collections.Generic;
using FEESC.Model.BLL.ERP;
using FEESC.Model.BLL;
using FEESC.Framework.Web.Report;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Report.Siatu.Boleto;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Web.App;
using System.IO;

namespace FEESC.Web.App.Pages.Siatu
{
    public partial class Boleto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["DocBoleto"] != null)
            {
                InformacoesBoleto relBoleto = new InformacoesBoleto((LancamentoCDL)Session["LancamentoBoleto"],
                                                                    (TributoCDL)Session["TributoBoleto"],
                                                                    (DocArrecadacaoCDL)Session["DocBoleto"],
                                                                    (ViParcRefisAbertoPessoaCDL)Session["ParcelamentoBoleto"],
                                                                    (ParcelaCDL)Session["ParcelaSelecionada"]);
                relBoleto.LogoBanco = (byte[])Session["ImagemBoleto"];
                //  rvBoleto.Report = relBoleto;

                MemoryStream mem = new MemoryStream();
                relBoleto.ExportToPdf(mem);
                byte[] rel = mem.ToArray();
                mem.Flush();
                mem.Close();
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
                Response.AddHeader("Content-Length", rel.Length.ToString());
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(rel);
                Response.End();
            }
        }
    }
}
