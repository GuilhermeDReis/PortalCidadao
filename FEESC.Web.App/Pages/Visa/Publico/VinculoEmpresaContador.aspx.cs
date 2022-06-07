using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Siatu;
using Coolite.Ext.Web;

namespace FEESC.Web.App.Pages.Visa.Publico
{
    public partial class VinculoEmpresaContador : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["CPFCNPJEmpresaContador"] != null)
                {
                    string cpf_cnpj = Session["CPFCNPJEmpresaContador"].ToString();

                    IList<ViPessoaTodasCDL> lista = Singleton<UserManagerPortal>.Instance.GetEmpresasContadorByCpfCnpj(cpf_cnpj);


                    GridViewEmpresas.DataSource = lista;
                    GridViewEmpresas.DataBind();
                    Session["VinculoEmpresasContador"] = lista;
                }
                else
                {
                    GridViewEmpresas.DataSource = null;
                    GridViewEmpresas.DataBind();
                    Session["VinculoEmpresasContador"] = 0;
                }
            }
        }

        protected void GridViewEmpresas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridViewEmpresas.PageIndex = e.NewPageIndex;
            GridViewEmpresas.DataSource = (IList<ViPessoaTodasCDL>)Session["VinculoEmpresasContador"];
            GridViewEmpresas.DataBind();
        }

        protected void GridViewEmpresas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            GridViewEmpresas.SelectedIndex = 0;
            if (GridViewEmpresas.SelectedValue != null)
            {
                Desvincular();
                /* PessoaCDL empresa = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(GridViewEmpresas.SelectedValue));

                 CooliteMsg mensage = new CooliteMsg("Deseja realmente desvincular a " + empresa.Nome + " de sua contabilidade?", "IMPORTANTE!", Coolite.Ext.Web.MessageBox.Button.YESNO, Coolite.Ext.Web.MessageBox.Icon.WARNING);
                 mensage.AdicionaBotao("Sim", "Desvincular()", TipoBotao.Yes);
                 mensage.AdicionaBotao("Não", TipoBotao.No);
                 mensage.ShowMessage();*/
            }
        }

        // [AjaxMethod]
        public void Desvincular()
        {
            PessoaCDL empresa = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(GridViewEmpresas.SelectedValue));
            ViPessoaTodasCDL contador = (ViPessoaTodasCDL)Session["Contador"];
            if (empresa != null)
            {
                if ((empresa.PessoaTipo == 3) || (empresa.PessoaTipo == 4))
                {
                    if (Singleton<ViPessoaTodasBLL>.Instance.DesvinculaEmpresaContador(empresa))
                    {
                        Session["VinculoEmpresasContador"] = 0;

                        GridViewEmpresas.SelectedIndex = -1;
                        GridViewEmpresas.DataSource = null;
                        GridViewEmpresas.DataBind();
                        GridViewEmpresas.Visible = false;
                        Button1.Visible = false;

                        CooliteMsg.ShowMessageAviso("A empresa " + empresa.Nome + " foi desvinculada com sucesso!");
                    }
                    else
                        CooliteMsg.ShowMessageAviso("Ocorreu um erro para desvincular a empresa " + empresa.Nome + " !");
                }
            }
            btnRetornar.Visible = true;
        }

        protected void btnRetornar_Click(object sender, EventArgs e)
        {
            ViPessoaTodasCDL pessoa = (ViPessoaTodasCDL)Session["Contador"];
            Singleton<ViPessoaTodasBLL>.Instance.CurrentSession.Clear();
            IList<ViEmpresaContadorCDL> lista = Singleton<UserManagerPortal>.Instance.BuscaEmpresasContador(pessoa.ChaveErp.ToString());
            Session["EmpresasContador"] = lista;

            Response.Redirect("~/Default.aspx");
        }
    }
}
