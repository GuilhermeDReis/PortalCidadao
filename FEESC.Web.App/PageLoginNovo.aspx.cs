using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Services.Protocols;
using FEESC.Framework.BLL.SisAcesso;
using System.ServiceModel;
using System.Web.Security;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;

namespace FEESC.Web.App
{
    public partial class PageLoginNovo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            tbxLogin.Focus();
        }

        private void GravarLogAcesso(ViPessoaTodasCDL pessoa)
        {
            var log = Singleton<LogPortalBLL>.Instance.VerificaLogin(0, pessoa.ChaveErp);
            var logacesso = new LogAcessoPortalCDL();
            logacesso.ID_LOG_USUARIO = log;
            logacesso.DataHora = DateTime.Now;
            HttpContext.Current.Session["LOG_PORTAL"] = log;

            Singleton<LogAcessoPortalBLL>.Instance.Insert(logacesso);
        }

        protected void btEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                var acesso = SisAcessoFactory.RetornarAcesso(tbxLogin.Text, tbxSenha.Text, SisTipoAcesso.PREFEITURA_MUNICIPAL_BLUMENAU);
                
                if (acesso == null)
                    return;

                var idPessoa = int.Parse(acesso.ChaveIntegracao);
                //var pessoa = Singleton<ViPessoaTodasBLL>.Instance.GetPessoaByInscricao(idPessoa); //797492   //75622
                var pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idPessoa);  //>>> NAO ALTERAR PARA METODO ACIMA, POIS TROCA TODOS OS LOGINS 

                Singleton<PessoaLogada>.Instance.SetPessoaLogada(pessoa);

                Session.Remove("EmpresasContador");
                Session["Contador"] = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                Session["Contador_Acesso"] = acesso;
                Session["USUARIO_CIDADAO"] = null;
                Session["USUARIO_PRACA"] = null;
                AddUsuariosOnline();

                GravarLogAcesso(pessoa);

                if (acesso.AlterarSenha)
                {
                    FormsAuthentication.SetAuthCookie(pessoa.ChaveErp.ToString(), false);
                    Response.Redirect("~/AlterarSenhaNovo.aspx");
                }
                else
                {
                    FormsAuthentication.RedirectFromLoginPage(pessoa.ChaveErp.ToString(), false);
                }
            }
            catch (Exception ex)
            {
                MostrarMsg(SisAcessoUtil.RetornaMensagemException(ex));
            }
        }

        private void MostrarMsg(string msg)
        {
            lbMsg.Text = msg;
            lbMsg.Visible = true;
        }

        void AddUsuariosOnline()
        {
            Application["UsuariosOnline"] = Application["UsuariosOnline"] != null ?
                Convert.ToInt32(Application["UsuariosOnline"]) + (1) : 1;
        }
    }
}
