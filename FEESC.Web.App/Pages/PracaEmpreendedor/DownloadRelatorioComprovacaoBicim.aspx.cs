using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Report.BICIM;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor
{
    public partial class DownloadRelatorioComprovacaoBicim : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Params["id"] != null)
            {
                var idBoletim = Convert.ToInt32(Request.Params["id"]);

                var relatorioBicim = new RelatorioComprovacaoBicim();
                relatorioBicim.Carregar(idBoletim);
                relatorioBicim.CreateDocument();

                var mem = new MemoryStream();
                relatorioBicim.ExportToPdf(mem);
                byte[] rel = mem.ToArray();
                mem.Flush();
                mem.Close();

                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=BOLETIM_DE_INFORMACOES_PARA_" + boletim.RazaoSocial.Replace(" ", "_").ToUpper() + "_(" + boletim.CpfCnpjFormatado + ").pdf");
                Response.AddHeader("Content-Length", rel.Length.ToString());
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(rel);
                Response.End();
            }
        }
    }
}