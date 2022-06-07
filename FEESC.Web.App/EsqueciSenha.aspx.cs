using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Framework.BLL.SisAcesso.Service;
using FEESC.Framework.BLL.SisAcesso;

namespace FEESC.Web.App
{
    public partial class EsqueciSenha : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            tbxEmail.Focus();
        }

        protected void btEnviarSenha_Click(object sender, EventArgs e)
        {
            var email = tbxEmail.Text;

            if (string.IsNullOrEmpty(email))
            {
                MostrarMsg("Informe o E-mail!");
                return;
            }

            try
            {
                SisAcessoLoginService.Instance.ResetarSenha(email, SisTipoAcesso.SIGLA_PREFEITURA_MUNICIPAL_BLUMENAU);
                DevExpressMessage.ShowMessageOld(this, "Senha enviada para o E-mail!", 400, 70);
                MostrarMsg(null);
            }
            catch (Exception ex)
            {
                var msg = SisAcessoUtil.RetornaMensagemException(ex);
                MostrarMsg(msg);
            }            
        }

        private void MostrarMsg(string msg)
        {
            lbMsg.Text = msg;
            lbMsg.Visible = !string.IsNullOrEmpty(msg);
        }
    }
}
