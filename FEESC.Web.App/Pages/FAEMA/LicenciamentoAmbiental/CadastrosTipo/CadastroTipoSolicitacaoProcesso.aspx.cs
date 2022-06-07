using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Framework.DynamicFactory.Mensagens;

namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.CadastrosTipo
{
    public partial class CadastroTipoSolicitacaoProcesso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            gvTipoSolicitacao.DataSource = Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.Select();
            gvTipoSolicitacao.DataBind();
        }
        
        protected void btAlterarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                List<object> l = gvTipoSolicitacao.GetSelectedFieldValues("Id");
                if (l != null)
                {
                    int id = (int)l[0];
                    FmTipoSolicitacaoProcessoCDL _solicitacao = Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.SelectByKey(id);
                    _solicitacao.Ativo = !_solicitacao.Ativo;
                    Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.Update(_solicitacao);                  
                }
            }
            catch (Exception ex)
            {
                DevExpressMessage.ShowMessage(ex.Message);
            }
            gvTipoSolicitacao.DataSource = Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.Select();
            gvTipoSolicitacao.DataBind();
        }

        protected void btTipoSolicitacao_Click(object sender, EventArgs e)
        {
            if (txtTipoSolicitacao.Text != String.Empty)
            {
                if (!Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.TipoJaCadastrado(txtTipoSolicitacao.Text))
                {
                    FmTipoSolicitacaoProcessoCDL _novoTipo = new FmTipoSolicitacaoProcessoCDL();
                    _novoTipo.Descricao = txtTipoSolicitacao.Text;
                    _novoTipo.Ativo = true;

                    Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.Insert(_novoTipo);

                    gvTipoSolicitacao.DataSource = Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.Select();
                    gvTipoSolicitacao.DataBind();
                }
                else
                    DevExpressMessage.ShowMessage("Tipo já cadastrado.");
                txtTipoSolicitacao.Text = String.Empty;
            }
            else
                DevExpressMessage.ShowMessage("Complete o campo.");
        }

        protected void gvTipoSolicitacao_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            Singleton<FmTipoSolicitacaoProcessoBLL>.Instance.UpdateDevExpressGrid(e.Keys[0], e.NewValues);
            e.Cancel = true;
            gvTipoSolicitacao.CancelEdit();

        }
    }
}