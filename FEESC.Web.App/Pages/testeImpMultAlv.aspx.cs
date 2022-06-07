using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages
{
    public partial class testeImpMultAlv : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Report.Visa.AlvaraSanitario.MultAlvaras Relatorio =
            new FEESC.Report.Visa.AlvaraSanitario.MultAlvaras();

            List<AlvaraSanitarioCDL> ids = new List<AlvaraSanitarioCDL>();
            ids.Add(Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(45449));
            ids.Add(Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(45448));
            ids.Add(Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(45447));
            Relatorio.ListaAlvara = ids;
            Relatorio.CarregarDados();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=teste.pdf");
            HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
            HttpContext.Current.Response.ContentType = "application/octet-stream";
            HttpContext.Current.Response.BinaryWrite(rel);
            HttpContext.Current.Response.End();
        }
    }
}