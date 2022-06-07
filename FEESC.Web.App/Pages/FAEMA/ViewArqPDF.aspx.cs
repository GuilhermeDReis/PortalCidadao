using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using System.Text;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class ViewArqPDF : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idArquivo"] == null)
            {
                Session["idArquivo"] = Request.QueryString["Arquivo"];
                Response.Redirect("ViewArqPDF.aspx");
            }
            else
            {
                ArquivoCDL arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(int.Parse(Session["idArquivo"].ToString()));
                string arquivoNaoEncontrado = "Ops! Parece que não foi possível gerar o PDF do arquivo, \nporque não encontramos o arquivo no nosso banco de dados!";
                byte[] bytes;
                if (arquivo == null)
                {
                    bytes = Encoding.Unicode.GetBytes(arquivoNaoEncontrado);
                }
                else
                {
                    Page.Title = arquivo.Descricao;
                    bytes = arquivo.Arquivo;

                }
                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", bytes.Length.ToString());
                Response.BinaryWrite(bytes);
                Session.Remove("idArquivo");
            }
        }
    }
}
