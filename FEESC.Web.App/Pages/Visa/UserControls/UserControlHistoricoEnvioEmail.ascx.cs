using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.UserControls
{
    public partial class UserControlHistoricoEnvioEmail : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void callbackPanelHistoricoEnvioEmail_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            gridHistoricoEnvioEmail.DataSource = Singleton<VsHistoricoEnvioEmailBLL>.Instance.RetornaHistoricoEnvioEmailPorIdProcesso(Convert.ToInt32(e.Parameter));
            gridHistoricoEnvioEmail.DataBind();
        }

        protected void callbackPanelVisualizarEmail_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            var idEmail = Convert.ToInt32(e.Parameter);
            var email = Singleton<VsHistoricoEnvioEmailBLL>.Instance.SelectByKey(idEmail);

            lblAssunto.Text = email.Assunto;
            lblDataEnvio.Text = email.DataEnvio.ToString(@"dd/MM/yyyy");
            lblDestinatarios.Text = email.Destinatarios;

            if (!String.IsNullOrEmpty(email.DestinatariosCc))
                lblDestinatariosCc.Text = email.DestinatariosCc;
            else
            {
                lblDestinatariosCc.ClientVisible = false;
                lblDestinatariosCcTitulo.ClientVisible = false;
            }

            if (!String.IsNullOrEmpty(email.DestinatariosCco))
                lblDestinatariosCco.Text = email.DestinatariosCco;
            else
            {
                lblDestinatariosCco.ClientVisible = false;
                lblDestinatariosCcoTitulo.ClientVisible = false;
            }

            lblMensagem.Text = email.Mensagem;
            lblUsuarioQueEnviou.Text = email.IdUsuario.HasValue ? Singleton<SisUsuarioBLL>.Instance.SelectByKey(email.IdUsuario.Value).Nome : "";

            gridEnvioEmailAnexos.DataSource = Singleton<VsHistoricoEnvioEmailAnexoBLL>.Instance.RetornaAnexosPorIdHistEmail(idEmail);
            gridEnvioEmailAnexos.DataBind();
        }

        protected void btDownloadArquivo_Load(object sender, EventArgs e)
        {
            var btDownloadArquivo = sender as ASPxButton;
            var container = btDownloadArquivo.NamingContainer as GridViewDataItemTemplateContainer;
            var idEnvioEmailAnexo = Convert.ToString(gridEnvioEmailAnexos.GetRowValues(container.VisibleIndex, "Id"));
            var nomeAnexo = Convert.ToString(gridEnvioEmailAnexos.GetRowValues(container.VisibleIndex, "Nome"));

            var idEnvEmailCriptog = new ClassUCrypt().Encrypt(idEnvioEmailAnexo);

            btDownloadArquivo.ClientSideEvents.Click = @"
            function(s, e) {
                window.open('../../DownloadEnvioEmailAnexo.aspx?id=" + idEnvEmailCriptog + "&nome=" + nomeAnexo.Replace(" ", "_") + @"');
            }";
        }
    }
}