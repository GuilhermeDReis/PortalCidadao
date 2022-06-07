using FEESC.Componentes.Generico;
using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls
{
    public partial class UCContador : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public bool CarregarInformacoes(PessoaPjContribuinteCDL pessoaPjContrib)
        {
            ViPessoaTodasCDL pessoaContador = null;

            if (pessoaPjContrib != null && pessoaPjContrib.IdPessoaContador.HasValue)
            {
                pessoaContador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(pessoaPjContrib.IdPessoaContador.Value);

                if (pessoaContador != null)
                {
                    tbxNome.ReadOnly = true;
                    tbxCpfCnpj.ReadOnly = true;
                }

            }
            else if (Session["Contador"] != null)
            {
                pessoaContador = Session["Contador"] as ViPessoaTodasCDL;

                panelLocalizarContador.ClientVisible = false;
                tbxNome.ReadOnly = false;
                tbxCpfCnpj.ReadOnly = false;
            }
            else if (!tbxCpfCnpjLocalizarContador.Text.Equals(""))
            {
                var cpfCnpjLocalizar = Regex.Replace(tbxCpfCnpjLocalizarContador.Text, @"\D", "");
                pessoaContador = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(cpfCnpjLocalizar);

                if (pessoaContador != null)
                {
                    tbxNome.ReadOnly = false;
                    tbxCpfCnpj.ReadOnly = false;
                }
                else
                {
                    tbxNome.Text = "";
                    tbxEmail.Text = "";
                    tbxTelefone.Text = "";
                    tbxCpfCnpj.Text = "";

                    return false;
                }

            }

            if (pessoaContador != null)
            {
                tbxNome.Text = pessoaContador.Nome;
                tbxEmail.Text = pessoaContador.Email;
                tbxTelefone.Text = pessoaContador.Telefone;
                tbxCpfCnpj.Text = pessoaContador.CpfCnpjFormatado;

                return true;
            }
            else
            {
                tbxNome.Text = "";
                tbxEmail.Text = "";
                tbxTelefone.Text = "";
                tbxCpfCnpj.Text = "";

                return false;
            }
        }

        public void PegarInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim)
        {
            boletim.Contador = new BcBoletimInformacaoBLL.ContadorGravarBoletim();

            if (Session["Contador"] != null)
            {
                var pessoaContador = Session["Contador"] as ViPessoaTodasCDL;
                boletim.Contador.IdContadorPessoa = pessoaContador.Id;
                boletim.Contador.Nome = pessoaContador.Nome;
                boletim.Contador.Email = pessoaContador.Email;
                boletim.Contador.CnpjCpf = pessoaContador.CpfCnpj;
                boletim.Contador.Telefones = pessoaContador.Telefone;
            }
            else
            {
                boletim.Contador.Nome = tbxNome.Text;
                boletim.Contador.Email = tbxEmail.Text;
                boletim.Contador.Telefones = tbxTelefone.Text;
                boletim.Contador.CnpjCpf = Regex.Replace(tbxCpfCnpj.Text, @"\D", "");
            }
        }

        public void LimparCampos()
        {
            tbxCpfCnpj.Text = "";
            tbxEmail.Text = "";
            tbxNome.Text = "";
            tbxTelefone.Text = "";
            tbxCpfCnpjLocalizarContador.Text = "";
        }

        protected void callbackPanelContador_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            CarregarInformacoes(null);
        }
    }
}