using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa
{
    public partial class DownloadEnvioEmailAnexo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var idEnvioEmailAnexo = Convert.ToInt32(new ClassUCrypt().Decrypt(Request.Params["id"]));
            var nomeArquivo = Convert.ToString(Request.Params["nome"]);

            var arquivo = Singleton<VsHistoricoEnvioEmailAnexoBLL>.Instance.RetornaArquivoDoAnexoPorIdAnexo(idEnvioEmailAnexo);

            Response.Clear();
            Response.AddHeader("Content-Disposition", "inline; filename=" + nomeArquivo + ".pdf");
            Response.AddHeader("Content-Length", arquivo.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(arquivo);
            Response.End();
        }
    }
}