using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using DevExpress.Web;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using NHibernate;
using FEESC.Framework.DynamicFactory.Mensagens;

namespace FEESC.Web.App.Pages.Visa.Cadastro
{
    public partial class EnvioArquivosSolicitacao : System.Web.UI.Page
    {
        private int idSolicitacao
        {
            set { ViewState["idSolicitacao"] = value; }
            get
            {
                if (ViewState["idSolicitacao"] == null)
                    ViewState["idSolicitacao"] = 0;
                return (int)ViewState["idSolicitacao"];
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            //carregar os documentos
            if (!IsPostBack)
            {
                if (Request.Params["id"] == null)
                    Response.Redirect("~/Default.aspx");
                else
                    idSolicitacao = Convert.ToInt32(Request.Params["id"]);

                //verifica se a solicitação é da pessoa logada
                //VsSolicitacaoCadastroMedicoCDL solicitacao = Singleton<VsSolicitacaoCadastroMedicoBLL>.Instance.SelectByKey(idSolicitacao);
                //if (solicitacao.Pessoa.Id != Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id)
                //    Response.Redirect("~/Default.aspx");
            }

            verificaSeExisteDocumentacaoPendente();
            atualizaListaDocumentos();
        }

        private void atualizaListaDocumentos()
        {
            IList<VsSolicitCadastroMedicoDocCDL> listaDocumentos =
                Singleton<VsSolicitCadastroMedicoDocBLL>.Instance.retornaDocumentosSolicitacao(idSolicitacao);
            gridDocumentos.DataSource = listaDocumentos;
            gridDocumentos.DataBind();
        }

        private void verificaSeExisteDocumentacaoPendente()
        {
            IList<VsSolicitCadastroMedicoDocCDL> list =
                Singleton<VsSolicitCadastroMedicoDocBLL>.Instance.retornaDocumentacaoPendenteDeEnvio(idSolicitacao);

            if (list == null)
            {
                btEnviar.Enabled = false;
                DevExpressMessage.ShowMessage("Toda a documentação necessária foi enviada. Aguarde retorno da Vigilância Sanitária.");
            }
        }

        protected void btEnviar_Click(object sender, EventArgs e)
        {
            ITransaction trans = Singleton<VsSolicitCadastroMedicoDocBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                foreach (GridViewRow r in gridDocumentos.Rows)
                {
                    HiddenField hf = (HiddenField)r.FindControl("hf");
                    int id = int.Parse(hf.Value);

                    ASPxUploadControl upload = (r.FindControl("uploadControl") as ASPxUploadControl);
                    if (upload.UploadedFiles[0].ContentLength > 0)
                    {
                        VsSolicitCadastroMedicoDocCDL doc = Singleton<VsSolicitCadastroMedicoDocBLL>.Instance.SelectByKey(id);

                        ArquivoCDL arquivo = new ArquivoCDL();
                        arquivo.Arquivo = upload.UploadedFiles[0].FileBytes;
                        arquivo.DataInclusao = DateTime.Now;
                        arquivo.Descricao = upload.UploadedFiles[0].FileName;
                        arquivo.Formato = Singleton<ArquivoBLL>.Instance.retornaExtensaoNomeArquivo(upload.UploadedFiles[0].FileName);
                        Singleton<ArquivoBLL>.Instance.Insert(arquivo);

                        doc.Arquivo = arquivo;
                        Singleton<VsSolicitCadastroMedicoDocBLL>.Instance.Insert(doc);
                    }
                }
                trans.Commit();
                atualizaListaDocumentos();
                verificaSeExisteDocumentacaoPendente();
            }
            catch
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um erro ao enviar os arquivos. Tente novamente em alguns instantes.");
                return;
            }
        }

        protected void gridDocumentos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                ASPxLabel lbl = (ASPxLabel)e.Row.FindControl("lblDataEnvio");
                HiddenField hf = (HiddenField)e.Row.FindControl("hf");
                int id = int.Parse(hf.Value);
                VsSolicitCadastroMedicoDocCDL doc = Singleton<VsSolicitCadastroMedicoDocBLL>.Instance.SelectByKey(id);
                if (doc.Arquivo != null)
                {
                    lbl.Text =
                        string.Format("Enviado em {0:dd/MM/yyyy hh:mm}", doc.Arquivo.DataInclusao);
                    lbl.Visible = true;
                    ASPxUploadControl upload = (e.Row.FindControl("uploadControl") as ASPxUploadControl);
                    upload.Visible = false;
                }
            }
        }
    }
}
