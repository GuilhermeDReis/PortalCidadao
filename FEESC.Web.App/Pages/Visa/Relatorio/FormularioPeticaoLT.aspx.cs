using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Relatorio
{
    public partial class FormularioPeticaoLT : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Report.Visa.LicencaTransporte.FormularioPeticaoLT Relatorio =
            new FEESC.Report.Visa.LicencaTransporte.FormularioPeticaoLT();
            var a = Request.Params["ID"];

            Relatorio.LicencaTransporteCDL = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["ID"])));
            Relatorio.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=FormularioDePeticao.pdf");
            HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
            HttpContext.Current.Response.ContentType = "application/octet-stream";
            HttpContext.Current.Response.BinaryWrite(rel);
            HttpContext.Current.Response.End();
        }
    }
}