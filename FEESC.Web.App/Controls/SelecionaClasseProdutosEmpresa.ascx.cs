using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL;

namespace FEESC.Web.App.Controls
{
    public partial class SelecionaClasseProdutosEmpresa : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                IList<VsClasseProdutoEmpresaCDL> listaclasseprodutos = Singleton<VsClasseProdutoEmpresaBLL>.Instance.SelectClasseProdutos();
                CheckBoxListClasseProdutos.Items.Clear();
                if (listaclasseprodutos != null)
                {
                    foreach (VsClasseProdutoEmpresaCDL classeproduto in listaclasseprodutos)
                        CheckBoxListClasseProdutos.Items.Add(new ListItem(classeproduto.Descricao));
                }
            }
        }

        public List<VsClasseProdutoEmpresaCDL> GetClasseProdutosSelecionados()
        {

            List<VsClasseProdutoEmpresaCDL> list = new List<VsClasseProdutoEmpresaCDL>();
            foreach (ListItem item in CheckBoxListClasseProdutos.Items)
            {
                if (item.Selected)
                {
                    IList<VsClasseProdutoEmpresaCDL> listaclasseprodutos = Singleton<VsClasseProdutoEmpresaBLL>.Instance.SelectClasseProdutos();
                    if (listaclasseprodutos != null)
                    {
                        foreach (VsClasseProdutoEmpresaCDL classeproduto in listaclasseprodutos)
                        {
                            if (classeproduto.Descricao.ToString().Equals(item.Value))
                            {
                                list.Add(classeproduto);
                            }
                        }
                    }
                }
            }

            return list;
        }

        public bool ExisteClasseProdutosSelecionados()
        {
            foreach (ListItem item in CheckBoxListClasseProdutos.Items)
            {
                if (item.Selected)
                    return true;
            }
            return false;
        }

        public void SelecionaClasseProdutos(IList<VsClasseProdutoEmpresaCDL> listaclasseprodutos)
        {
            foreach (ListItem item in CheckBoxListClasseProdutos.Items)
            {
                foreach (VsClasseProdutoEmpresaCDL classeproduto in listaclasseprodutos)
                {
                    if (classeproduto.Descricao.ToString().Equals(item.Value))
                        item.Selected = true;
                }
            }
        }

        public void SelecionaClasseProdutosOutros(string outraclass)
        {
            cbOutros.Checked = true;
            txtOutros.Text = outraclass;
            txtOutros.Visible = true;
        }

        public string OutraClasseProdutos()
        {
            string outraclasse = "";
            if (txtOutros.Text != null)
                outraclasse = txtOutros.Text.ToUpper();
            return outraclasse;
        }

        public void LimpaSelecao()
        {
            foreach (ListItem item in CheckBoxListClasseProdutos.Items)
                item.Selected = false;
        }

        protected void cbOutros_CheckedChanged(object sender, EventArgs e)
        {
            txtOutros.Visible = cbOutros.Checked;
            if (!cbOutros.Checked)
                txtOutros.Text = "";
        }
    }
}