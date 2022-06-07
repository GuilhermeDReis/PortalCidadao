using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class EnvioArquivoDownload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var id = int.Parse(Request["id"]);

            byte[] arquivo = null;

            var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(id);
            if (procFile.Arquivo != null)
                arquivo = procFile.Arquivo.Arquivo;

            if (arquivo == null)
                arquivo = Singleton<ArquivoBLL>.Instance.RetornaArquivoERP(procFile.Id_arquivoCmsdk);

            var filename = procFile.Arquivo != null && procFile.Arquivo.Descricao != null ? procFile.Arquivo.Descricao : "documento_" + procFile.Id;

            if (arquivo == null)
            {
                Response.Clear();
                Response.Write("<html><body><script>alert('Arquivo inexistente'); history.go(-1);</script></body></html>");
                Response.Flush();
                Response.End();
            }

            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + filename + ".pdf");
            Response.AddHeader("Content-Length", arquivo.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(arquivo);
            Response.End();
        }
    }
}
