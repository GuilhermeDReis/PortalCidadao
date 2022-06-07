using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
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
    public partial class VisualizarDoc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var idDoc = Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idDoc"]));
            if (idDoc == null || idDoc < 1)
                return;

            var arquivo = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(idDoc).Arquivo;
            Response.Clear();
            Response.AddHeader("Content-Disposition", "inline; filename=Documentos.pdf");
            Response.AddHeader("Content-Length", arquivo.Arquivo.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(arquivo.Arquivo);
            Response.End();
        }
    }
}