using FEESC.Framework;
using FEESC.Model.BLL;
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
    public partial class UCContribuinte : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(PessoaPjContribuinteCDL pessoaPjContrib)
        {
            if (!String.IsNullOrEmpty(pessoaPjContrib.Nome))
                tbxRazaoSocial.Text = pessoaPjContrib.Nome.ToUpper();
            else
                tbxRazaoSocial.Text = "Não possui razão social cadastrada";

            if (!String.IsNullOrEmpty(pessoaPjContrib.CpfCnpj))
                tbxCnpj.Text = Convert.ToDouble(pessoaPjContrib.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            else
                tbxCnpj.Text = "Não possui CNPJ cadastrado";

            if (!String.IsNullOrEmpty(pessoaPjContrib.NomeFantasia))
                tbxNomeFantasia.Text = pessoaPjContrib.NomeFantasia.ToUpper();
            else
                tbxNomeFantasia.Text = "Não possui nome fantasia cadastrado";

            if (!string.IsNullOrEmpty(pessoaPjContrib.Email))
                tbxEmailRequerente.Text = pessoaPjContrib.Email;

            if (pessoaPjContrib.DataAbertura != null && pessoaPjContrib.DataAbertura != new DateTime())
                tbxDataDeAbertura.Text = pessoaPjContrib.DataAbertura.ToString("dd/MM/yyyy");
            else
                tbxDataDeAbertura.Text = "Não possui data de abertura cadastrada";

            if (tbxDataDeAbertura.Text.Length > 10)
                tbxDataDeAbertura.Width = Unit.Pixel(300);

            if (pessoaPjContrib.IdPessoaSituacaoAlvara.HasValue)
            {
                var pessoaSituacaoAlvara = Singleton<PessoaSituacaoAlvaraBLL>.Instance.SelectByKey(pessoaPjContrib.IdPessoaSituacaoAlvara.Value);
                if (pessoaSituacaoAlvara != null)
                    tbxSituacaoDoAlvara.Text = pessoaSituacaoAlvara.Codigo + " - " + pessoaSituacaoAlvara.Descricao;
                else
                    tbxSituacaoDoAlvara.Text = "Situação não encontrada";
            }
            else
            {
                tbxSituacaoDoAlvara.Text = "Não possui situação de alvará cadastrada";
            }

            var pagina = Page as PracaEmpreendedorBaixa;

            if (pessoaPjContrib.IdPessoaCaracteristica.HasValue)
            {
                var pessoaCaracteristica = Singleton<PessoaCaracteristicaBLL>.Instance.SelectByKey(pessoaPjContrib.IdPessoaCaracteristica.Value);
                pagina.hfInformacoes.Set("tipoContribuinte", pessoaCaracteristica.Codigo);
            }
        }

        public void PegarInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim)
        {
            boletim.NomeRazaoSocial = tbxRazaoSocial.Text;
            boletim.CpfCnpj = Regex.Replace(tbxCnpj.Text, @"\D", "");
            boletim.NomeFantasia = tbxNomeFantasia.Text;
            boletim.DataAbertura = Convert.ToDateTime(tbxDataDeAbertura.Text);
            boletim.Email = tbxEmailRequerente.Text;
            

            var pagina = Page as PracaEmpreendedorBaixa;

            if (pagina.hfInformacoes.Contains("tipoContribuinte"))
            {
                var codigoTipoContribuinte = pagina.hfInformacoes.Get("tipoContribuinte").ToString();

                switch (codigoTipoContribuinte)
                {
                    case "393":
                        {
                            boletim.TipoEmpresa = 1;
                            break;
                        }
                    case "394":
                        {
                            boletim.TipoEmpresa = 2;
                            break;
                        }
                    case "":
                        {
                            boletim.TipoEmpresa = 3;
                            break;
                        }
                }
            }
        }

        public void LimparCampos()
        {
            tbxRazaoSocial.Text = "";
            tbxDataDeAbertura.Text = "";
            tbxNomeFantasia.Text = "";
            tbxSituacaoDoAlvara.Text = "";
        }
    }
}