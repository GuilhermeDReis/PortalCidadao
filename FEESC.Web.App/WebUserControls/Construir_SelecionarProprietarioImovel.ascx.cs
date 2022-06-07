using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Web.App.WebUserControls
{
    public partial class Construir_SelecionarProprietarioImovel : System.Web.UI.UserControl
    {

        public PessoaCDL Pessoa
        {
            set {
                Session[txtCpfCnpj.ClientID] = value;
            }
            get {
                if (Session[txtCpfCnpj.ClientID] != null)
                    return (PessoaCDL)Session[txtCpfCnpj.ClientID];
                else
                {
                    return Singleton<PessoaBLL>.Instance.SelectByKey(
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id
                        );
                }
            }
        }

        public bool PessoaEncontrada {
            set {
                Session[txtCpfCnpj.ClientID + "_encontrada"] = value;
            }

            get {
                if (rbUsuarioLogado.Checked)
                    return true;
                else
                {
                    if (Session[txtCpfCnpj.ClientID + "_encontrada"] != null)
                        return (bool)Session[txtCpfCnpj.ClientID + "_encontrada"];
                    else
                        return false;
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PessoaEncontrada = true;

                rbUsuarioLogado.Text = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Nome;
            }
        }

        protected void linkVoltar_Click(object sender, EventArgs e)
        {
            mv.SetActiveView(viewPesquisa);
            Pessoa = null;
            PessoaEncontrada = false;
        }

        private void Consultar()
        {
            PessoaCDL pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(txtCpfCnpj.Text.Trim());
            if (pessoa != null)
            {
                lblPessoaEncontrada.Text = pessoa.Nome;
                Pessoa = pessoa;
                mv.SetActiveView(viewEncontrado);
                PessoaEncontrada = true;
            }
            else
            {
                Pessoa = null;
                mv.SetActiveView(viewNaoEncontrado);
                PessoaEncontrada = false;
            }
        }

        protected void rbOutro_CheckedChanged(object sender, EventArgs e)
        {
            pnlProprietario.Visible = rbOutro.Checked;
            if (rbOutro.Checked)
            {
                PessoaEncontrada = false;
            }
        }

        protected void btConsultar_Click(object sender, EventArgs e)
        {
            Consultar();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            mv.SetActiveView(viewPesquisa);
            PessoaEncontrada = false;
            Pessoa = null;
        }

        protected void rbUsuarioLogado_CheckedChanged(object sender, EventArgs e)
        {
            if (rbUsuarioLogado.Checked)
            {
                PessoaEncontrada = true;
                Pessoa = null;
                mv.SetActiveView(viewPesquisa);
            }
        }
    }
}