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
using DevExpress.Web;
using System.IO;

namespace FEESC.Web.App.Pages.Siatu
{
    public partial class TermoConfissaoRefis : System.Web.UI.Page
    {
        private IList<LancamentoComponenteCDL> SessionListaComp
        {
            get
            {
                if (Session["SessionListaComp"] == null)
                    Session["SessionListaComp"] = new List<LancamentoComponenteCDL>();
                return (IList<LancamentoComponenteCDL>)Session["SessionListaComp"];
            }

            set
            {
                Session["SessionListaComp"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SessionListaComp = (IList<LancamentoComponenteCDL>)Session["SessionListaComponente"];
            }
            if (Session["TermoBoleto"] != null)
            {
                TermoConfissaoDARefis2013 relTermo = new TermoConfissaoDARefis2013((ViParcRefisAbertoPessoaCDL)Session["TermoBoleto"],
                                                                                   Session["UsuarioEmissaoTermo"].ToString(),
                                                                                   SessionListaComp);
                //  rvTermo.Report = relTermo;


                MemoryStream mem = new MemoryStream();
                relTermo.ExportToPdf(mem);
                byte[] rel = mem.ToArray();
                mem.Flush();
                mem.Close();
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=Termo.pdf");
                Response.AddHeader("Content-Length", rel.Length.ToString());
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(rel);
                Response.End();


                //   MemoryStream streamRelatorio = new MemoryStream();
                //   rvTermo.Report.ExportToPdf(streamRelatorio);

            }
        }
    }
}
