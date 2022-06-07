using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor
{
    public partial class DownloadDocumentoAnexo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var param = Request.QueryString["idBcDocUpload"];

            if (param != null && !param.Equals(""))
            {
                var idBcDocUpload = Convert.ToInt32(param.ToString());

                var arquivo = Singleton<ArquivoBLL>.Instance.RetornaArquivoPorIdBoletimDocUpload(idBcDocUpload);

                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + arquivo.Descricao);
                Response.AddHeader("Content-Length", arquivo.Arquivo.Length.ToString());
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(arquivo.Arquivo);
                Response.End();
            }
        }
    }
}