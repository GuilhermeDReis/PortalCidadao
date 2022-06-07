using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Administrativo
{
    public partial class CadUsuarioGrupoUsuario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbPanelPermissoesUsuario_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (e.Parameter.Contains("Adicionar"))
            {
                int idUsuario = Convert.ToInt32(hfId.Get("idUsuario"));
                int idGrupo = Convert.ToInt32(hfId.Get("idGrupo"));

                SisGrupoUsuarioCDL grupo = Singleton<SisGrupoUsuarioBLL>.Instance.SelectByKey(idGrupo);
                SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.SelectByKey(idUsuario);

                if (idUsuario != 0)
                {
                    if (!Singleton<SisGrupoUsuarioBLL>.Instance.VerificaUsuarioNoGrupo(usuario, idGrupo))
                    {
                        SisUsuarioGrupoUsuarioCDL usuarioGrupoUsuario = new SisUsuarioGrupoUsuarioCDL();
                        usuarioGrupoUsuario.GrupoUsuario = grupo;
                        usuarioGrupoUsuario.Usuario = usuario;
                        Singleton<SisUsuarioGrupoUsuarioBLL>.Instance.Insert(usuarioGrupoUsuario);
                    }
                }

            }
            else if (e.Parameter.Contains("Remover"))
            {
                //IdUsuarioGrupo

                int idGrupoUsuario = Convert.ToInt32(hfId.Get("IdUsuarioGrupo"));
                Singleton<SisUsuarioGrupoUsuarioBLL>.Instance.Delete(idGrupoUsuario);
                AtualizaGridPermissoesUsuario();

            }
            else
            {

                AtualizarGridTodasPermissoes();

                AtualizaGridPermissoesUsuario();

                gridGruposUsuario.ClientVisible = true;
                gridGruposDoUsuario.ClientVisible = true;

                labelUsuarioAtual.ClientVisible = true;
                labelUsuarioAtual.Text = Singleton<SisUsuarioBLL>.Instance.SelectByKey(Convert.ToInt32(hfId.Get("idUsuario"))).Nome;

            }

        }

        private void AtualizarGridTodasPermissoes()
        {
            IList<SisGrupoUsuarioCDL> listaTodosGrupos = Singleton<SisGrupoUsuarioBLL>.Instance.Select();

            gridGruposUsuario.DataSource = listaTodosGrupos;
            gridGruposUsuario.DataBind();
        }

        private void AtualizaGridPermissoesUsuario()
        {
            IList<SisUsuarioGrupoUsuarioCDL> listaGruposDoUsuario = Singleton<SisUsuarioGrupoUsuarioBLL>.Instance.RetornaGruposDoDesenvolvedor(Convert.ToInt32(hfId.Get("idUsuario")));
            gridGruposDoUsuario.DataSource = ConverterLista(listaGruposDoUsuario);
            gridGruposDoUsuario.DataBind();
        }

        private List<UsuarioGrupoUsuario> ConverterLista(IList<SisUsuarioGrupoUsuarioCDL> listaGrupos)
        {
            List<UsuarioGrupoUsuario> listaViewModel = new List<UsuarioGrupoUsuario>();
            foreach (SisUsuarioGrupoUsuarioCDL usuarioGrupoUsuario in listaGrupos)
            {
                listaViewModel.Add(new UsuarioGrupoUsuario() { IdUsuarioGrupo = usuarioGrupoUsuario.Id, IdGrupo = usuarioGrupoUsuario.GrupoUsuario.Id, Nome = usuarioGrupoUsuario.GrupoUsuario.Nome });
            }
            return listaViewModel;
        }

        private class UsuarioGrupoUsuario
        {
            public int IdUsuarioGrupo { get; set; }
            public int IdGrupo { get; set; }
            public string Nome { get; set; }
        }

        protected void gridGruposUsuario_PageIndexChanged(object sender, EventArgs e)
        {
            AtualizarGridTodasPermissoes();
        }

        protected void gridGruposDoUsuario_PageSizeChanged(object sender, EventArgs e)
        {
            AtualizaGridPermissoesUsuario();
        }


    }
}