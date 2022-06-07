using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.DynamicFactory.Mensagens;
using NHibernate;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Web.App.Pages.Visa.Cadastro
{
    public partial class SolicitacaoCadastroMedico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UcLookupPostoSaude1.ListaEntrada = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaCpfCnpj("82640558000104");
            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            lbNome.Text = pessoa.Nome;
        }

        protected void btSalvar_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtCrmCro.Text))
            {
                DevExpressMessage.ShowMessage("É necessário que seja informado o CRM/CRO.");
                return;
            }

            if (String.IsNullOrEmpty(txtUF.Text))
            {
                DevExpressMessage.ShowMessage("É necessário que seja informado a UF.");
                return;
            }

            if (String.IsNullOrEmpty(txtTelefone.Text))
            {
                DevExpressMessage.ShowMessage("É necessário que seja informado o telefone para contato.");
                return;
            }

            if (UcLookupPostoSaude1.Selecionado <= 0)
            {
                DevExpressMessage.ShowMessage("É necessário que seja informado a Unidade de Saúde.");
                return;
            }

            ITransaction trans = Singleton<VsSolicitacaoCadastroMedicoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                VsSolicitacaoCadastroMedicoCDL solicitacao =
                    Singleton<VsSolicitacaoCadastroMedicoBLL>.Instance.InserirSolicitacao(
                            Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                            txtCrmCro.Text,
                            txtUF.Text,
                            txtTelefone.Text,
                            UcLookupPostoSaude1.Selecionado,
                            memoObservacoes.Text
                        );
                trans.Commit();
                Response.Redirect("EnvioArquivosSolicitacao.aspx?id=" + solicitacao.Id, false);
            }
            catch
            {
                trans.Rollback();
                throw new Exception("Ocorreu um erro ao efetuar a solicitação.");
            }
        }
    }
}
