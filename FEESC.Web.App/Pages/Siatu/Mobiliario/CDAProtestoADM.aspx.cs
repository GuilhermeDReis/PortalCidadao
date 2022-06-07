using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using System.IO;
using FEESC.Framework.DynamicFactory.Mensagens;
using DevExpress.Web;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;

namespace FEESC.Web.App.Pages.Siatu.Mobiliario
{
    public partial class CDAProtestoADM : System.Web.UI.Page
    {
        DirectoryInfo Dir;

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

            if (!IsPostBack)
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
                        {// Administrador CDA
                            if (item.Id == 58)
                            {
                                idGrupo = item.Id;
                                MultiView1.ActiveViewIndex = 0;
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
        }
        // private bool VerificaExtensao(string arquivo)
        //{
        //  bool valido = false;
        //string fileExtension = System.IO.Path.GetExtension(arquivo).ToLower();
        //foreach (string ext in new string[] { ".131" })
        // {
        //   if (fileExtension == ext)
        //     valido = true;
        //}
        //return valido;
        //}

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            Enviar();
        }

        private void Enviar()
        {
            string diretorio = Server.MapPath(@"~\CDA Arquivo sem Confirmação\");

            if (ASPxUploadControl1.UploadedFiles != null && ASPxUploadControl1.UploadedFiles.Length > 0)
            {
                for (int i = 0; i < ASPxUploadControl1.UploadedFiles.Length; i++)
                {
                    UploadedFile file = ASPxUploadControl1.UploadedFiles[i];
                    if (file.FileName != "")
                    {
                        //if (VerificaExtensao(file.FileName))
                        //{
                        if (Directory.Exists(diretorio) == false)
                        {
                            Directory.CreateDirectory(diretorio);
                        }
                        string filename = string.Format("{0}{1}", diretorio, file.FileName);
                        file.SaveAs(filename, true);

                    }
                    //else
                    //{
                    //  lbMensagemErro.Text = "Tipo de arquivo inválido. O arquivo deve conter a extensão *.131.";
                    // }
                    //}   
                }
            }
        }

        public IList<ProtestoProtestanteCDL> BuscaProtestante()
        {
            int idUsuario = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
            IList<ProtestoProtestanteCDL> listaProtestante = Singleton<ProtestoProtestanteBLL>.Instance.RetornarCodigoCartorioProtestante(idUsuario);

            return listaProtestante;
        }


        private void BuscaArquivos(string tipo)
        {

            IList<ListaItem> list_string = new List<ListaItem>();

            IList<ProtestoProtestanteCDL> listaProtestante = BuscaProtestante();

            Dir = null;
            //FileInfo[] Files = null;
            List<FileInfo> listaFiles = new List<FileInfo>();
            string codigoCartorio = "";

            foreach (var item in listaProtestante)
            {
                codigoCartorio = item.CodigoCartorio;

                // SearchOption.AllDirectories = Todos os sub-diretorios entram na busca
                // SearchOption.TopDirectoryOnly = Somente o diretorio atual entra na busca
                if (tipo == "C")
                {
                    Dir = new DirectoryInfo(Server.MapPath(@"~\CDA Arquivo Confirmação\"));
                    //Files = Dir.GetFiles(tipo + codigoCartorio + "*.*", SearchOption.TopDirectoryOnly);
                    listaFiles.AddRange(Dir.GetFiles(tipo + codigoCartorio + "*.*", SearchOption.TopDirectoryOnly));

                }
                else if (tipo == "R")
                {
                    Dir = new DirectoryInfo(Server.MapPath(@"~\CDA Arquivo Retorno\"));
                    //Files = Dir.GetFiles(tipo + codigoCartorio + "*.*", SearchOption.TopDirectoryOnly);
                    listaFiles.AddRange(Dir.GetFiles(tipo + codigoCartorio + "*.*", SearchOption.TopDirectoryOnly));
                }
            }

            int _codigo = 1;
            foreach (FileInfo File in listaFiles)
            {
                ListaItem it = new ListaItem();
                it.Arquivo = File.Name.ToString();
                it.Codigo = _codigo;
                list_string.Add(it);
                _codigo++;
            }

            if (tipo == "C")
            {
                gridArquivosConfirmacao.DataSource = list_string;
                gridArquivosConfirmacao.DataBind();
            }
            else if (tipo == "R")
            {
                gridArquivosRetorno.DataSource = list_string;
                gridArquivosRetorno.DataBind();
            }

        }

        private void Baixar(string descArquivo, string tipo)
        {
            string arquivo = "";
            if (tipo == "C")
            {
                arquivo = Server.MapPath(@"~\CDA Arquivo Confirmação\") + descArquivo;
            }
            else if (tipo == "R")
            {
                arquivo = Server.MapPath(@"~\CDA Arquivo Retorno\") + descArquivo;
            }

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
                    if (tipo == "C")
                    {
                        System.IO.File.Move(Server.MapPath(@"~\CDA Arquivo Confirmação\" + descArquivo), Server.MapPath(@"~\CDA Arquivo Confirmação Processada\" + descArquivo));
                    }
                    else if (tipo == "R")
                    {
                        System.IO.File.Move(Server.MapPath(@"~\CDA Arquivo Retorno\" + descArquivo), Server.MapPath(@"~\CDA Arquivo Retorno Processada\" + descArquivo));
                    }

                    info.Delete();
                }
            }
            /* else
             {
                 ScriptManager.RegisterClientScriptBlock(this, GetType(), "key", "alert('Este arquivo não está disponivel no momento.');", true);
             }*/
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
                BuscaArquivos("C");
            }
            else
            {
                MultiView1.ActiveViewIndex = 2;
                BuscaArquivos("R");
            }
        }

        protected void btnConfirmacao_Click(object sender, EventArgs e)
        {
            if (gridArquivosConfirmacao.GetSelectedFieldValues("Arquivo").Count > 0)
            {
                ArquivoSelecionado = (string)gridArquivosConfirmacao.GetSelectedFieldValues("Arquivo")[0];
                if (ArquivoSelecionado != "")
                {
                    Baixar(ArquivoSelecionado, "C");
                    BuscaArquivos("C");
                }
                ArquivoSelecionado = "";
            }
        }

        protected void btnRetorno_Click(object sender, EventArgs e)
        {
            if (gridArquivosRetorno.GetSelectedFieldValues("Arquivo").Count > 0)
            {
                ArquivoSelecionado = (string)gridArquivosRetorno.GetSelectedFieldValues("Arquivo")[0];
                if (ArquivoSelecionado != "")
                {
                    Baixar(ArquivoSelecionado, "R");
                    BuscaArquivos("R");
                }
                ArquivoSelecionado = "";
            }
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

        protected void gridArquivosConfirmacao_SelectionChanged(object sender, EventArgs e)
        {

        }

        protected void gridArquivosRetorno_SelectionChanged(object sender, EventArgs e)
        {
        }

        protected void ASPxUploadControl1_Load(object sender, EventArgs e)
        {

            lbMensagemErro.Text = "";
        }
    }
}
