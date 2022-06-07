using DevExpress.Web;
using DevExpress.Web.Data;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Administrativo
{
    public partial class CadUsuariosVisa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void gridUsuarios_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            e.Cancel = true; //  cancela update normal do datasource

            gridUsuarios.CancelEdit(); // fecha tela de edição

            var id = Convert.ToInt32(e.OldValues["IdUsuarioSiatu"]);

            //instancia usuario do banco
            var sisUsuario = Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(id);

            //Altera os dados modificados.            
            sisUsuario.Ativo = Convert.ToBoolean(e.NewValues["Ativo"]);

            sisUsuario.Nome = Convert.ToString(e.NewValues["Nome"]);

            sisUsuario.Email = Convert.ToString(e.NewValues["Email"]).Trim();

            sisUsuario.IdUsuarioSiatu = Convert.ToString(e.NewValues["IdUsuarioSiatu"]).Trim();

            sisUsuario.Login = Convert.ToString(e.NewValues["Login"]).Trim();

            var ususiatu = Singleton<UsuarioBLL>.Instance.SelectByKey(Convert.ToInt32(sisUsuario.IdUsuarioSiatu));

            var passSiatu = Singleton<UsuarioBLL>.Instance.DescriptgrafaSenha(ususiatu.Senha);

            UserManager userMan = new UserManager();
            sisUsuario.Senha = userMan.EncodePassword(passSiatu);

            //Transação
            ITransaction trans = Singleton<SisUsuarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                // update do usuario no banco
                Singleton<SisUsuarioBLL>.Instance.Update(sisUsuario);

                trans.Commit();

                //Aviso Sucesso
                (Master as Page).MostrarAvisoCallback("Usuário " + sisUsuario.Nome + " Editado com sucesso.", sender as ASPxWebControl);
            }
            catch (Exception ex)
            {
                trans.Rollback();

                var tk = Global.Log(ex);

                //AVISO ERRO     
                (Master as Page).MostrarAvisoCallback("Ocorreu algum erro inserir Usuário " + sisUsuario.Nome + " , Token: " + tk, sender as ASPxWebControl);
            }

        }

        protected void gridUsuarios_RowInserting(object sender, ASPxDataInsertingEventArgs e)
        {
            e.Cancel = true; //cancela update normal do datasource

            gridUsuarios.CancelEdit(); //fecha tela de edição

            //instancia usuario
            var sisUsuario = new SisUsuarioCDL();

            //Altera os dados modificados.

            var index = ((ASPxGridView)sender).FocusedRowIndex;

            sisUsuario.Ativo = Convert.ToBoolean(e.NewValues["Ativo"]);

            sisUsuario.Nome = Convert.ToString(e.NewValues["Nome"]);

            sisUsuario.Email = Convert.ToString(e.NewValues["Email"]).Trim();

            //sisUsuario.Senha = Base64Encode(Convert.ToString(e.NewValues["Senha"]));

            sisUsuario.IdUsuarioSiatu = Convert.ToString(e.NewValues["IdUsuarioSiatu"]).Trim();

            var ususiatu = Singleton<UsuarioBLL>.Instance.SelectByKey(Convert.ToInt32(sisUsuario.IdUsuarioSiatu));

            var passSiatu = Singleton<UsuarioBLL>.Instance.DescriptgrafaSenha(ususiatu.Senha);

            //sisUsuario.Login = Convert.ToString(e.NewValues["Login"]).Trim();
            sisUsuario.Login = ususiatu.Login;
            sisUsuario.Nome = ususiatu.Nome;

            UserManager userMan = new UserManager();

            //usuario.Senha = Base64Encode(senha);
            //sisUsuario.Senha = Base64Encode(Convert.ToString(e.NewValues["Senha"]));
            sisUsuario.Senha = userMan.EncodePassword(passSiatu);

            //Transação
            ITransaction trans = Singleton<SisUsuarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                // Insere do usuario.
                Singleton<SisUsuarioBLL>.Instance.Insert(sisUsuario);

                trans.Commit();

                //Aviso Sucesso
                (Master as Page).MostrarAvisoCallback("Usuário " + sisUsuario.Nome + "  cadastrado com sucesso.",  sender as ASPxWebControl);
            }
            catch (Exception ex)
            {
                trans.Rollback();

                var tk = Global.Log(ex);

                //AVISO ERRO     
                (Master as Page).MostrarAvisoCallback("Ocorreu algum erro ao cadastrar usuário " + sisUsuario.Nome + " , Token: " + tk, sender as ASPxWebControl);
            }

        }

        protected void gridUsuarios_RowDeleting(object sender, ASPxDataDeletingEventArgs e)
        {
            e.Cancel = true; //cancela update normal do datasource

            gridUsuarios.CancelEdit();

            //Transação
            ITransaction trans = Singleton<SisUsuarioBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var id = Convert.ToInt32(e.Values["Id"]);

                //Insere do usuario.
                Singleton<SisUsuarioBLL>.Instance.Delete(id);

                trans.Commit();

                //Aviso Sucesso
                (Master as Page).MostrarAvisoCallback("Usuário deletado com sucesso.",  sender as ASPxWebControl);
            }
            catch (Exception ex)
            {
                trans.Rollback();

                var tk = Global.Log(ex);

                //AVISO ERRO     
                (Master as Page).MostrarAvisoCallback("Ocorreu algum erro ao deletar Usuário, Token: " + tk, sender as ASPxWebControl);
            }
        }

        //protected void callbackAlterarSenha_Callback(object source, CallbackEventArgs e)
        //{
        //    if (hfIdUsuario.Contains("index"))
        //    {
        //        int visibleIndex = int.Parse(hfIdUsuario.Get("index").ToString());

        //        int idUsuario = int.Parse(gridUsuarios.GetRowValues(visibleIndex, "IdUsuarioSiatu").ToString());

        //        var usuario = Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(idUsuario);

        //        string senha = tbxSenha.Text;

        //        string confSenha = tbxConfirmarSenha.Text;

        //        var ret = ValidarSenha(senha, confSenha);

        //        if (!ret.SenhaValida)
        //        {
        //            e.Result = ret.Mensagem;
        //            return;
        //        }

        //        usuario.Senha = Base64Encode(senha);

        //        //Transação
        //        ITransaction trans = Singleton<SisUsuarioBLL>.Instance.CurrentSession.BeginTransaction();
        //        try
        //        {
        //            // update do usuario no banco
        //            Singleton<SisUsuarioBLL>.Instance.Update(usuario);

        //            trans.Commit();

        //            //Aviso Sucesso
        //            (Master as Page).MostrarAvisoCallback("Senha alterada com sucesso.", source as ASPxWebControl);
        //        }
        //        catch (Exception ex)
        //        {
        //            trans.Rollback();

        //            var tk = Global.Log(ex);

        //            //AVISO ERRO     
        //            (Master as Page).MostrarAvisoCallback("Ocorreu algum erro inserir Usuário " + usuario.Nome + " , Token: " + tk, source as ASPxWebControl);
        //        }

        //        Singleton<SisUsuarioBLL>.Instance.Update(usuario);

        //        e.Result = "atualizado";
        //    }
        //}

        private string Base64Encode(string password)
        {
            return Convert.ToBase64String(Encoding.Unicode.GetBytes(password));
        }

        private string Base64Decode(string password)
        {
            return Encoding.Unicode.GetString(Convert.FromBase64String(password));
        }

        private RetornoValidarSenha ValidarSenha(string senha, string confSenha)
        {
            var ret = new RetornoValidarSenha();

            if (senha.Length < 6)
                ret.Mensagem = "A senha deve possuir no mínimo 6 caracteres!";

            if (senha.Trim().Equals(""))
                ret.Mensagem = "A senha não pode conter somente espaços em branco!";

            if (!senha.Equals(confSenha))
                ret.Mensagem = "Confirmação de senha está diferente da senha!";

            ret.SenhaValida = string.IsNullOrEmpty(ret.Mensagem);

            return ret;
        }

        class RetornoValidarSenha
        {
            public bool SenhaValida { get; set; }
            public string Mensagem { get; set; }
        }

        protected void gridUsuarios_InitNewRow(object sender, ASPxDataInitNewRowEventArgs e)
        {
            var grid = sender as ASPxGridView;
            grid.Columns["Senha"].Visible = true;
        }

        protected void gridUsuarios_StartRowEditing(object sender, ASPxStartRowEditingEventArgs e)
        {
            var grid = sender as ASPxGridView;
            grid.Columns["Senha"].Visible = false;
        }

    }
}