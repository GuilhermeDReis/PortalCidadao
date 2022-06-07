using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using System.IO;
using DevExpress.Web;

namespace FEESC.Web.App.Pages.Siatu.Mobiliario
{

    public partial class CDAProtestoDistribuidor : System.Web.UI.Page
    {
        public string ArquivoSelecionado
        {
            set
            {
                ViewState["ArquivoSelecionado"] = value;
            }
            get
            {
                if (ViewState["ArquivoSelecionado"] == null)
                    ViewState["ArquivoSelecionado"] = "";
                return (string)ViewState["ArquivoSelecionado"];
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["USUARIO_PRACA"] == null)
            {
                Response.Redirect("~/PageLogin.aspx");
            }
            else
            {
                int idGrupo = 0;
                if (Session["USUARIO_PRACA"] != null)
                {
                    IList<SisGrupoUsuarioCDL> listaGrupos = ((SisUsuarioCDL)Session["USUARIO_PRACA"]).Grupos;
                    foreach (var item in listaGrupos)
                    {//Distribuitor de Títulos
                        if (item.Id == 57)
                        {
                            idGrupo = item.Id;
                            break;
                        }
                    }
                    if (idGrupo == 0)
                    {
                        Response.Redirect("~/PageLogin.aspx");
                    }
                }
            }
        }

        private void EnviarConfirmacao()
        {
            if (ASPxUploadControl1.UploadedFiles != null && ASPxUploadControl1.UploadedFiles.Length > 0)
            {
                for (int i = 0; i < ASPxUploadControl1.UploadedFiles.Length; i++)
                {
                    UploadedFile file = ASPxUploadControl1.UploadedFiles[i];
                    if (file.FileName != "")
                    {
                        string filename = string.Format("{0}{1}", Server.MapPath(@"~\CDA Arquivo Confirmação\"), file.FileName);
                        file.SaveAs(filename, true);
                    }
                }
            }
        }

        private void EnviarRetorno()
        {
            if (ASPxUploadControl2.UploadedFiles != null && ASPxUploadControl2.UploadedFiles.Length > 0)
            {
                for (int i = 0; i < ASPxUploadControl2.UploadedFiles.Length; i++)
                {
                    UploadedFile file = ASPxUploadControl2.UploadedFiles[i];
                    if (file.FileName != "")
                    {
                        string filename = string.Format("{0}{1}", Server.MapPath(@"~\CDA Arquivo Retorno\"), file.FileName);
                        file.SaveAs(filename, true);
                    }
                }
            }
        }

        protected void btnEnviarConfirmacao_Click(object sender, EventArgs e)
        {
            EnviarConfirmacao();
        }

        protected void btnEnviarRetorno_Click(object sender, EventArgs e)
        {
            EnviarRetorno();
        }

        protected void btnBaixarRemessa_Click(object sender, EventArgs e)
        {
            if (gridArquivosRemessa.GetSelectedFieldValues("Arquivo").Count > 0)
            {
                ArquivoSelecionado = (string)gridArquivosRemessa.GetSelectedFieldValues("Arquivo")[0];
                if (ArquivoSelecionado != "")
                {
                    Baixar(ArquivoSelecionado);
                    BuscaArquivos();
                }
            }
        }

        protected void ASPxRadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ASPxRadioButtonList1.Items[0].Selected)
            {
                MultiView1.ActiveViewIndex = 0;
            }
            else if (ASPxRadioButtonList1.Items[1].Selected)
            {
                MultiView1.ActiveViewIndex = 1;
            }
            else
            {
                MultiView1.ActiveViewIndex = 2;
                BuscaArquivos();
            }
        }

        private void BuscaArquivos()
        {
            IList<ListaItem> list_string = new List<ListaItem>();

            // SearchOption.AllDirectories = Todos os sub-diretorios entram na busca
            // SearchOption.TopDirectoryOnly = Somente o diretorio atual entra na busca
            DirectoryInfo Dir = null;
            FileInfo[] Files = null;

            Dir = new DirectoryInfo(Server.MapPath(@"~\CDA Arquivo sem Confirmação\"));
            Files = Dir.GetFiles("B991*.*", SearchOption.TopDirectoryOnly);

            int _codigo = 1;
            foreach (FileInfo File in Files)
            {
                ListaItem it = new ListaItem();
                it.Arquivo = File.Name.ToString();
                it.Codigo = _codigo;
                list_string.Add(it);
                _codigo++;
            }

            gridArquivosRemessa.DataSource = list_string;
            gridArquivosRemessa.DataBind();
        }


        private void Baixar(string descArquivo)
        {
            string arquivo = "";
            arquivo = Server.MapPath(@"~\CDA Arquivo sem Confirmação\") + descArquivo;

            FileInfo info = new FileInfo(arquivo);
            if (info.Exists)
            {
                try
                {
                    Response.Clear();
                    Response.Charset = "UTF-8";
                    Response.ContentEncoding = System.Text.Encoding.UTF8;
                    Response.AddHeader("Content-Disposition", "attachment; filename=\"" + info.Name + "\"");
                    Response.ContentType = "application/octet-stream";
                    Response.WriteFile(info.FullName);
                    Response.Flush();
                    Response.End();
                }
                finally
                {
                    System.IO.File.Move(Server.MapPath(@"~\CDA Arquivo sem Confirmação\" + descArquivo), Server.MapPath(@"~\CDA Arquivo Remessa Processada\" + descArquivo));
                    info.Delete();
                }
            }
            /* else
             {
                 ScriptManager.RegisterClientScriptBlock(this, GetType(), "key", "alert('Este arquivo não está disponivel no momento.');", true);
             }*/
        }

        public class ListaItem
        {
            private string _arquivo;

            public string Arquivo
            {
                get { return _arquivo; }
                set { _arquivo = value; }
            }

            private int _codigo;

            public int Codigo
            {
                get { return _codigo; }
                set { _codigo = value; }
            }
        }

    }
}
