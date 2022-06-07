using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls
{
    public partial class UCEndereco : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(PessoaCDL pessoa, string areaTotal)
        {
            var pagina = Page as PracaEmpreendedorBaixa;

            tbxAreaTotal.Text = !String.IsNullOrEmpty(areaTotal) ? areaTotal + "m²" : "Sem área total cadastrada";

            if (pessoa.EnderecoFisico == null)
            {
                tbxLogradouro.Text = "Sem endereço cadastrado";
                return;
            }

            var endereco = pessoa.EnderecoFisico;

            if (endereco.Logradouro != null)
            {
                if (endereco.Logradouro.LogradouroTipo != null)
                    tbxLogradouro.Text = endereco.Logradouro.LogradouroTipo.Sigla + " ";

                tbxLogradouro.Text += endereco.Logradouro.Descricao;
                pagina.hfInformacoes.Set("idLogradouro", endereco.Logradouro.Id);
            }
            else if (!String.IsNullOrEmpty(endereco.DescLogradouro))
                tbxLogradouro.Text = endereco.DescLogradouro;
            else
                tbxLogradouro.Text = "Sem logradouro cadastrado";

            if (endereco.Bairro != null)
            {
                tbxBairro.Text = endereco.Bairro.Descricao;
                pagina.hfInformacoes.Set("idBairro", endereco.Bairro.Id);
            }
            else if (!String.IsNullOrEmpty(endereco.DescBairro))
                tbxBairro.Text = endereco.DescBairro;
            else
                tbxBairro.Text = "Sem bairro cadastrado";

            tbxNumero.Text = !String.IsNullOrEmpty(endereco.Numero) ? endereco.Numero : "-";

            tbxComplemento.Text = !String.IsNullOrEmpty(endereco.Complemento) ? endereco.Complemento : "Sem complemento cadastrado";

            tbxCep.Text = !String.IsNullOrEmpty(endereco.Cep) ? new StringBuilder(endereco.Cep).Replace("-", "").Insert(5, "-").ToString() : "-";

        }

        public void LimparCampos()
        {
            tbxAreaTotal.Text = "";
            tbxBairro.Text = "";
            tbxCep.Text = "";
            tbxComplemento.Text = "";
            tbxLogradouro.Text = "";
            tbxNumero.Text = "";
        }

        public void PegarInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim)
        {
            boletim.Complemento = tbxComplemento.Text;
            boletim.AreaUtilizada = Convert.ToDouble(Regex.Replace(tbxAreaTotal.Text, @"\D", ""));
            boletim.Numero = tbxNumero.Text;
            boletim.Cep = Regex.Replace(tbxCep.Text, @"\D", "");

            var pagina = Page as PracaEmpreendedorBaixa;

            if (pagina.hfInformacoes.Contains("idBairro"))
                boletim.IdBairro = Convert.ToInt32(pagina.hfInformacoes.Get("idBairro"));

            if (pagina.hfInformacoes.Contains("idLogradouro"))
                boletim.IdLogradouro = Convert.ToInt32(pagina.hfInformacoes.Get("idLogradouro"));

        }
    }
}