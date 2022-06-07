using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using System.Drawing;
using FEESC.Framework.DAL;
using DevExpress.Web;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class AlvaraSanitarioSelecao : System.Web.UI.Page
    {
        private bool LoginContadorPraca()
        {
            if (Session["contador"] != null)
            {
                if (Session["contador"] == Session["PESSOA_LOGADA_PORTAL"])
                    return false;
            }
            if (Session["USUARIO_PRACA"] != null)
            {
                if (Session["PESSOA_LOGADA_PORTAL"] == null)
                    return false;
            }
            return true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var mostrar = Request.Params["mostrarTodos"];
            var mostrarTodos = Convert.ToBoolean(mostrar);

            if (!mostrarTodos)
            {            
                if (!LoginContadorPraca())
                {
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                IList<AlvaraSanitarioCDL> listaAlvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);

                //se já tem um alvará atual não deveria estar aqui
                if (listaAlvara.Any(item => item.AlvaraSanitarioAtual))
                {
                    Response.Redirect("AlvaraSanitario.aspx");
                    return;
                }

                UcSelecaoAlvaraSanitario1.ListaEntrada = listaAlvara;
                UcSelecaoAlvaraSanitario1.Processamento();
            }
            else
            {
                IList<AlvaraSanitarioCDL> listaAtivaNaoAtual = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasNaoAtuaisPorPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);

                UcSelecaoAlvaraSanitario1.ListaEntrada = listaAtivaNaoAtual;
                UcSelecaoAlvaraSanitario1.Processamento();
            }
        }

        protected void btnSelecionar_Click(object sender, EventArgs e)
        {
            if (UcSelecaoAlvaraSanitario1.Selecionados == null || UcSelecaoAlvaraSanitario1.Selecionados.Count == 0)
            {
                DevExpressMessage.ShowMessage("Selecione ao menos um alvará!");
                return;
            }

            foreach (var id in UcSelecaoAlvaraSanitario1.Selecionados)
            {
                var alvaraSelecionado = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(id);
                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                if (alvaraSelecionado != null)
                {
                    alvaraSelecionado.AlvaraSanitarioAtual = true;
                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraSelecionado);
                }
            }

            Response.Redirect("AlvaraSanitario.aspx");
        }
    }
}