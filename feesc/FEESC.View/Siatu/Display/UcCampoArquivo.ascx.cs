using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using DevExpress.Web;

namespace FEESC.View.Siatu.Display
{
    public partial class UcCampoArquivo : System.Web.UI.UserControl
    {
        #region Propriedades

        public int IdArquivo
        {
            set
            {
                ViewState["uc_id_arquivo"] = value;
                atualizaLinkArquivo();
            }
            get
            {
                if (ViewState["uc_id_arquivo"] == null)
                    ViewState["uc_id_arquivo"] = 0;
                return int.Parse(ViewState["uc_id_arquivo"].ToString());
            }
        }

        #endregion

        #region Delegates


        private FEESC.View.Generico.Imagem.PopupEnvioArquivos.EnvioConcluido _delegateEnvioConcluido;

        public FEESC.View.Generico.Imagem.PopupEnvioArquivos.EnvioConcluido DelegateEnvioConcluido
        {
            set { 
                UcPopupEnvioArquivos.DelegateEnvioConcluido = value;
            }
        }

        #endregion

        #region Pagina

        protected void Page_Load(object sender, EventArgs e)
        {
            atualizaLinkArquivo();
        }

        #endregion

        private void atualizaLinkArquivo()
        {
            if (IdArquivo > 0)
            {
                ArquivoCDL arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(IdArquivo);
                if (arquivo != null)
                    linkArquivo.Text = arquivo.Descricao;
                else
                    linkArquivo.Text = "Clique aqui para enviar um arquivo";
            }
            else
                linkArquivo.Text = "Clique aqui para enviar um arquivo";
        }

        protected void linkArquivo_Click(object sender, EventArgs e)
        {
            if (IdArquivo > 0)
            {
                ArquivoCDL arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(IdArquivo);
                Response.Clear();
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("Content-Disposition", "attachment; filename=\"" + arquivo.Descricao + "\"");
                Response.AddHeader("Content-Length", arquivo.Arquivo.Length.ToString());
                Response.Flush();
                Response.BinaryWrite(arquivo.Arquivo);
            }
            else
            {
                UcPopupEnvioArquivos.Processamento();
            }
        }
    }
}