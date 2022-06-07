using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Cartografia;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControls
{
    public partial class UCPracaEmpEndereco : System.Web.UI.UserControl
    {
        private PracaEmpreendedor Pagina { get { return Page as PracaEmpreendedor; } }

        protected void Page_Load(object sender, EventArgs e)
        {
        }



        public void CarregarEnderecoBoletimRascunho(BcBoletimInformacaoCDL boletim)
        {
            if (boletim.IdLogradouro.HasValue)
                cbxLogradouro.Value = boletim.IdLogradouro.Value;

            if (boletim.IdBairro.HasValue)
                cbxBairro.Value = boletim.IdBairro.Value;

            tbxNumeroEndereco.Text = boletim.Numero;
            tbxComplementoLocalizacao.Text = boletim.Complemento;
            tbxCep.Text = boletim.Cep;
            spinAreaTotal.Text = boletim.AreaUtilizada.ToString();
        }

        public void LimparCampos()
        {
            cbxLogradouro.SelectedIndex = -1;
            tbxNumeroEndereco.Text = "";
            cbxBairro.SelectedIndex = -1;
            tbxCep.Text = "";
            spinAreaTotal.Text = "";
        }

        public void CarregarEndereco(string numConsulta, int cmc, bool preencherPorCmc, int tipoServico)
        {
            LimparCampos();

            List<EnderecoCDL> listaEnderecos = null;

            var consulta = Singleton<CaConsultaBLL>.Instance.RetornarConsultaComRestricoes(numConsulta);

            var complementoDaConsulta = string.Empty;

            //Inclusão                      = 1 <%-- Obrigatório informar consulta     --%>
            //Alteração - Opção removida    = 2 <%-- Não obrigatório informar consulta --%>
            //Exclusão  - Opção removida    = 3 <%-- Não obrigatório informar consulta --%>
            //Alter. de Endereço/Atividade  = 4 <%-- Obrigatório informar consulta     --%>
            //Alter. de Razão Social/Sócios = 5 <%-- Não obrigatório informar consulta --%>

            if (consulta != null && (tipoServico == 4 || tipoServico == 1 || tipoServico == 6 || tipoServico == 9))
            {
                listaEnderecos = Singleton<EnderecoBLL>.Instance.RetornarEnderecosConsultaViabilidadePracaEmpreendedor(consulta.Localizacao.Id).ToList();

                complementoDaConsulta = Singleton<CaTipoComplementoBLL>.Instance.RetornaComplementoDoEnderecoConsulta(consulta.Localizacao.Id);

                if (Singleton<CaRespostaEstacionamentoBLL>.Instance.VerificarSeTemRespostaEstacionamento(consulta.Sefaz.Id))
                    spinAreaTotal.Number = Convert.ToDecimal(Singleton<CaRespostaEstacionamentoBLL>.Instance.RetornaRespostaAreaTotal(consulta.Sefaz.Id));
                else
                    spinAreaTotal.Number = Convert.ToDecimal(Singleton<CaConsultaBLL>.Instance.RetornaAreaTotalPorIdConsulta(consulta.Id));
            }
            else if (preencherPorCmc && (tipoServico == 3 || tipoServico == 5))
            {
                listaEnderecos = Singleton<EnderecoBLL>.Instance.RetornaEnderecosFisicosPorCmc(cmc.ToString()).ToList();

                var pessoaPorCmc = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(cmc.ToString());

                if (pessoaPorCmc != null)
                    spinAreaTotal.Number = Convert.ToDecimal(pessoaPorCmc.AreaUtilizada);
            }
            else
            {
                return;
            }

            if (listaEnderecos == null)
                return;

            //TODO
            if (listaEnderecos.Count == 1)
            {
                var endereco = listaEnderecos[0];
                cbxLogradouro.Value = endereco.Logradouro.Id;
                tbxCep.Text = endereco.Cep;
                cbxBairro.DataBind();
                cbxBairro.Value = endereco.Bairro.Id;
                tbxNumeroEndereco.Text = endereco.Numero;
                tbxComplementoLocalizacao.Text = string.IsNullOrEmpty(complementoDaConsulta) ? endereco.Complemento : complementoDaConsulta;
            }
            else
            {
                gvEnderecos.DataSource = listaEnderecos;
                gvEnderecos.DataBind();
            }

            gvEnderecos.ClientVisible = listaEnderecos.Count > 1;
            panelUnicoEndereco.ClientVisible = !gvEnderecos.ClientVisible;
        }

        public void RetornarInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim, bool fazerVerificacoes)
        {
            var consulta = Singleton<CaConsultaBLL>.Instance.RetornarConsultaComRestricoes(Pagina.RetornarNumeroConsultaViabilidade());
            if (consulta != null)
            {
                var listaEnderecos = Singleton<EnderecoBLL>.Instance.RetornarEnderecosConsultaViabilidadePracaEmpreendedor(consulta.Localizacao.Id);
                if (listaEnderecos.Count > 1)
                {
                    if (fazerVerificacoes && gvEnderecos.Selection.Count == 0)
                        throw new PracaEmpreendedorException("Selecione um endereço!");

                    var valores = gvEnderecos.GetSelectedFieldValues("Logradouro.Id", "Bairro.Id", "Numero", "Complemento", "Cep")[0] as object[];
                    boletim.IdLogradouro = Convert.ToInt32(valores[0]);
                    boletim.IdBairro = Convert.ToInt32(valores[1]);
                    boletim.Numero = Convert.ToString(valores[2]);
                    boletim.Complemento = Convert.ToString(valores[3]);
                    boletim.Cep = Convert.ToString(valores[4]);
                }
                else
                {
                    var endereco = listaEnderecos[0];
                    boletim.IdLogradouro = Convert.ToInt32(cbxLogradouro.Value);
                    boletim.IdBairro = Convert.ToInt32(cbxBairro.Value);
                    boletim.Numero = endereco.Numero;
                    boletim.Complemento = tbxComplementoLocalizacao.Text;
                    boletim.Cep = endereco.Cep;
                }
            }
            else
            {
                boletim.IdLogradouro = Convert.ToInt32(cbxLogradouro.Value);
                boletim.IdBairro = Convert.ToInt32(cbxBairro.Value);
                boletim.Numero = tbxNumeroEndereco.Text;
                boletim.Complemento = tbxComplementoLocalizacao.Text;
                boletim.Cep = Regex.Replace(tbxCep.Text, @"\D", "");
            }

            boletim.AreaUtilizada = Convert.ToDouble(spinAreaTotal.Number);
        }

        protected void cbxBairro_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            cbxBairro.DataBind();

            if (cbxBairro.Items.Count == 1)
                cbxBairro.SelectedIndex = 0;
        }

        protected void odsBairro_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (cbxLogradouro.Value != null)
                e.InputParameters["idLogradouro"] = Convert.ToInt32(cbxLogradouro.Value);
        }

        public bool VerificarSeEnderecoDaConsultaEPessoaSaoIguais(BcBoletimInformacaoBLL.GravarBoletimParam boletim, PessoaPjContribuinteCDL pessoaPjContrib)
        {
            var idLogradouroBoletim = boletim.IdLogradouro;
            var idBairroBoletim = boletim.IdBairro;
            var numImovelBoletim = boletim.Numero != null ? boletim.Numero.Trim() : "";

            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(pessoaPjContrib.Id);

            if (pessoa.EnderecoFisico == null)
                return false;

            var enderecoPessoa = pessoa.EnderecoFisico;

            var idLogradouroPessoa = enderecoPessoa.Logradouro.Id;
            var idBairroPessoa = enderecoPessoa.Bairro.Id;
            var numImovelPessoa = enderecoPessoa.Numero != null ? enderecoPessoa.Numero.Trim() : "";

            if (idLogradouroBoletim != idLogradouroPessoa ||
                idBairroBoletim != idBairroPessoa ||
                numImovelBoletim != numImovelPessoa)
                return false;

            return true;
        }
    }
}