using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Framework.BLL.SisAcesso;
using FEESC.Framework.BLL.SisAcesso.Service;
using FEESC.Framework.BLL;
using FEESC.Framework;

namespace FEESC.Web.App
{
    public partial class AlterarSenhaNovo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Contador_Acesso"] as SisAcesso == null)
            {
                Response.Redirect("~/PageLoginHub.aspx");
                return;
            }
            tbxSenhaAtual.Focus();
        }

        protected void btCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");
        }

        protected void btAlterarSenha_Click(object sender, EventArgs e)
        {
            var senhaAtual = tbxSenhaAtual.Text.Trim();
            var novaSenha = tbxNovaSenha.Text.Trim();
            var confNovaSenha = tbxConfNovaSenha.Text.Trim();

            if (string.IsNullOrEmpty(senhaAtual) || string.IsNullOrEmpty(novaSenha) || string.IsNullOrEmpty(confNovaSenha))
            {
                MostrarMsg("Todos os campos devem ser preenchidos!");
                return;
            }

            if (string.Compare(novaSenha, confNovaSenha) != 0)
            {
                MostrarMsg("A nova senha deve coincidir com a confirmação de nova senha!");
                return;
            }

            if (novaSenha.Length < 8)
            {
                MostrarMsg("A nova senha deve possuir no mínimo 8 carecteres!");
                return;
            }

            if (string.Compare(senhaAtual, novaSenha, true) == 0)
            {
                MostrarMsg("A nova senha não pode ser igual a senha atual!");
                return;
            }

            if (senhaAtual.Contains(novaSenha))
            {
                MostrarMsg("A nova senha não pode conter parte da senha atual!");
                return;
            }

            try
            {
                var acesso = Session["Contador_Acesso"] as SisAcesso;
                SisAcessoLoginService.Instance.AlterarSenha(acesso.Login, senhaAtual, novaSenha, SisTipoAcesso.SIGLA_PREFEITURA_MUNICIPAL_BLUMENAU);

                DevExpressMessage.ShowMessageOld(this, "Senha alterada com sucesso!", 400, 70);
                MostrarMsg(null);
            }
            catch (Exception ex)
            {
                var msg = SisAcessoUtil.RetornaMensagemException(ex);
                DevExpressMessage.ShowMessage(msg);
            }            
        }

        private void MostrarMsg(string msg)
        {
            lbMsg.Text = msg;
            lbMsg.Visible = !string.IsNullOrEmpty(msg);
        }
    }
}
