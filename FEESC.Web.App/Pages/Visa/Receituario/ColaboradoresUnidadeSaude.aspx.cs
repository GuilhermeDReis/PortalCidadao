using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using NHibernate;
using FEESC.Framework.DynamicFactory.Mensagens;

namespace FEESC.Web.App.Pages.Visa.Receituario
{
    public partial class ColaboradoresUnidadeSaude : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int idPessoaMedico = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
            IList<VsPostoSaudeColaboradorCDL> lista =
                Singleton<VsPostoSaudeColaboradorBLL>.Instance.retornaPostosSaudeMedico(idPessoaMedico);

            UcLookupPostoSaude.DelegateSelectionChanged = AtualizaListaColaboradores;

            if (lista != null)
                foreach (var c in lista)
                {
                    UcLookupPostoSaude.ListaEntrada.Add(c.PessoaPostoSaude);
                }
            else
                Response.Redirect("~/Default.aspx");
        }

        private void AtualizaListaColaboradores()
        {
            if (UcLookupPostoSaude.Selecionado > 0)
            {
                IList<VsPostoSaudeColaboradorCDL> colaboradores =
                    Singleton<VsPostoSaudeColaboradorBLL>.Instance.retornaColaboradoresPostoSaude(UcLookupPostoSaude.Selecionado);
                UcSelecaoPostoSaudeColaborador.ListaEntrada = colaboradores;
                UcSelecaoPostoSaudeColaborador.Processamento();
            }
        }

        protected void btRemoverPermissao_Click(object sender, EventArgs e)
        {
            if (UcSelecaoPostoSaudeColaborador.Selecionado > 0)
            {
                ITransaction trans = Singleton<VsPostoSaudeColaboradorBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    Singleton<VsPostoSaudeColaboradorBLL>.Instance.RemoverPermissaoColaborador(UcSelecaoPostoSaudeColaborador.Selecionado);
                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    DevExpressMessage.ShowMessage("Ocorreu um problema ao remover a permissão do colaborador.");
                }
                AtualizaListaColaboradores();
            }
        }
    }
}
