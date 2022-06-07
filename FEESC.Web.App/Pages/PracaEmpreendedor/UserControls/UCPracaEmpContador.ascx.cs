using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Framework.Util;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControls
{
    public partial class UCPracaEmpContador : System.Web.UI.UserControl
    {
        private PracaEmpreendedor Pagina { get { return Page as PracaEmpreendedor; } }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarContadorBoletimRascunho(BcBoletimInformacaoCDL boletim)
        {
            tbxNomeContador.Text = boletim.NomeContador;
            tbxCnpjCpfContador.Text = boletim.CpfCnpjContadorFormatado;
            tbxContadorEmail.Text = boletim.EmailContador;
            tbxContadorTelefones.Text = boletim.TelefoneContador;
        }

        public void RetornarInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim, bool fazerVerificacoes)
        {
            if (fazerVerificacoes && (string.IsNullOrEmpty(tbxNomeContador.Text.Trim()) || string.IsNullOrEmpty(tbxCnpjCpfContador.Text.Trim())))
                throw new PracaEmpreendedorException("O nome e o CNPJ/CPF do contador devem ser informados!");

            if (!Util.CPFCNPJValido(tbxCnpjCpfContador.Text.Trim(), false))
            {
                throw new PracaEmpreendedorException("Favor informar um CNPJ/CPF do contador válido!");
            }

            boletim.Contador = new BcBoletimInformacaoBLL.ContadorGravarBoletim();

            if (Session["Contador"] != null)
                boletim.Contador.IdContadorPessoa = (Session["Contador"] as ViPessoaTodasCDL).Id;
            else if (Session[Pagina.PaginaName + "IdContadorPesquisado"] != null)
                boletim.Contador.IdContadorPessoa = (int)Session[Pagina.PaginaName + "IdContadorPesquisado"];

            boletim.Contador.Nome = tbxNomeContador.Text;
            boletim.Contador.CnpjCpf = tbxCnpjCpfContador.Text.Replace(".", "").Replace("-", "").Replace("/", "");
            boletim.Contador.Email = tbxContadorEmail.Text;
            boletim.Contador.Telefones = Regex.Replace(tbxContadorTelefones.Text, @"\(|\)|-|\s", ""); ;
        }

        public void LimparCampos()
        {
            tbxNomeContador.Text = "";
            tbxCnpjCpfContador.Text = "";
            tbxContadorEmail.Text = "";
            tbxContadorTelefones.Text = "";
        }

        /// <summary>
        /// Preenche os dados do contador através do cmc ou do CNPJ da pessoa
        /// </summary>
        /// <param name="cmc"></param>
        /// <param name="preencherPorCmc"></param>
        /// <returns>Retorna se o contador foi localizado ou não</returns>
        public bool PreencherContador(int cmc, bool preencherPorCmc, string cpfCnpj = "")
        {
            LimparCampos();

            //se estiver logado como contador
            if (Session["Contador"] != null)
            {
                panelLocalizarContador.ClientVisible = false;
                var contador = Session["Contador"] as ViPessoaTodasCDL;

                tbxNomeContador.Text = contador.Nome;

                bool naoTemTelefoneDigitado = tbxContadorTelefones.Text.Replace("(", "").Replace(")", "").Trim().Equals("");

                if (naoTemTelefoneDigitado && !string.IsNullOrEmpty(contador.Telefone))
                    tbxContadorTelefones.Text = Regex.Replace(contador.Telefone, @"\D", "");//remove tudo que não é dígito

                if (tbxContadorEmail.Text.Equals(""))
                    tbxContadorEmail.Text = contador.Email;

                tbxCnpjCpfContador.Text = contador.CpfCnpjFormatado;

                tbxNomeContador.ReadOnly = !tbxNomeContador.Text.Equals("");
                tbxCnpjCpfContador.ReadOnly = !tbxCnpjCpfContador.Text.Equals("");
            }
            else if (preencherPorCmc)
            {
                var pessoaContador = Singleton<PessoaBLL>.Instance.RetornaPessoaContadorPorCmcContribuinte(cmc.ToString());

                if (pessoaContador != null)
                {
                    tbxNomeContador.Text = pessoaContador.Nome;

                    if (!String.IsNullOrEmpty(pessoaContador.CpfCnpj))
                        tbxCnpjCpfContador.Text = pessoaContador.CpfCnpj;

                    if (!String.IsNullOrEmpty(pessoaContador.CpfCnpj) && pessoaContador.CpfCnpj.Length == 11)
                    {
                        var pessoaPfContador = Singleton<PessoaPfBLL>.Instance.RetornarPessoaPorCpf(pessoaContador.CpfCnpj);

                        if (pessoaPfContador != null)
                        {
                            tbxContadorEmail.Text = pessoaPfContador.Email;
                            tbxContadorTelefones.Text = pessoaPfContador.Telefone;
                        }
                        else
                        {
                            var pessoaPfContContador = Singleton<PessoaPfContribuinteBLL>.Instance.RetornaPessoaPF(pessoaContador.Id);

                            tbxContadorEmail.Text = pessoaPfContContador.Email;
                            tbxContadorTelefones.Text = pessoaPfContContador.Telefone;
                        }
                    }
                    else if (!String.IsNullOrEmpty(pessoaContador.CpfCnpj) && pessoaContador.CpfCnpj.Length == 14)
                    {
                        var pessoaPjContador = Singleton<PessoaPjBLL>.Instance.RetornaPessoaPjPorCnpj(pessoaContador.CpfCnpj);

                        if (pessoaPjContador != null)
                        {
                            tbxContadorEmail.Text = pessoaPjContador.Email;
                            tbxContadorTelefones.Text = pessoaPjContador.Telefone;
                        }
                        else
                        {
                            var pessoaPjContContador = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPJ(pessoaContador.Id);

                            if (pessoaPjContContador == null)
                            {
                                Pagina.Master.MostrarAvisoCallback("Contador não localizado!",callbackPanelContador);
                            }

                            tbxContadorEmail.Text = pessoaPjContContador.Email;
                            tbxContadorTelefones.Text = pessoaPjContContador.Telefone;
                        }
                    }
                }
            }
            else
            {
                var cpfCnpjPesquisar = string.IsNullOrEmpty(cpfCnpj)? tbxCpfLocalizarContador.Text.Replace(".", "").Replace("-", "").Replace("/", ""): cpfCnpj.Trim();

                var pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(cpfCnpjPesquisar);

                if (pessoa != null)
                {
                    tbxNomeContador.Text = pessoa.Nome;
                    var pessoaTodas = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(cpfCnpjPesquisar);
                    if (pessoaTodas != null)
                    {
                        if (!string.IsNullOrEmpty(pessoaTodas.Telefone))
                        {
                            //Remove tudo que não é dígito
                            tbxContadorTelefones.Text = Regex.Replace(pessoaTodas.Telefone, @"\D", "");
                        }
                        tbxContadorEmail.Text = pessoaTodas.Email;
                        //a view retorna o cpf/cnpj formatado \o/
                        tbxCnpjCpfContador.Text = pessoaTodas.CpfCnpjFormatado;
                    }
                    else
                    {
                        //se não tem que formatar na mão :/
                        string mask = cpfCnpjPesquisar.Length == 11 ? @"000\.000\.000\-00" : @"00\.000\.000\/0000\-00";
                        tbxCnpjCpfContador.Text = Convert.ToDouble(pessoa.CpfCnpj).ToString(mask);
                    }

                    tbxNomeContador.ReadOnly = !tbxNomeContador.Text.Equals("");
                    tbxCnpjCpfContador.ReadOnly = !tbxCnpjCpfContador.Text.Equals("");
                    Session[Pagina.PaginaName + "IdContadorPesquisado"] = pessoa.Id;
                }
                else
                {
                    tbxNomeContador.ReadOnly = false;
                    tbxCnpjCpfContador.ReadOnly = false;
                    return false;
                }
            }

            return true;
        }

        protected void callbackPanelContador_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (!PreencherContador(0, false))
                Pagina.Master.MostrarAvisoCallback("Contador não localizado! Informe os dados dele nos campos abaixo.", callbackPanelContador);
        }
    }
}