using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.SiatuWeb;
using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim
{
    public partial class VisualizarInformacoesBasicas : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(BcBoletimInformacaoCDL boletim)
        {
            tbxTipoDeServico.Text = boletim.TipoServicoTexto;
            tbxCmc.Text = boletim.Cmc;
            tbxCnpj.Text = Convert.ToDouble(boletim.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            tbxRazaoSocial.Text = boletim.RazaoSocial;
            tbxNomeFantasia.Text = boletim.NomeFantasia;
            tbxDataDeAbertura.Text = boletim.DataAbertura.ToString("dd/MM/yyyy");
            tbxDataDeEncerramento.Text = boletim.DataEncerramento.HasValue && boletim.DataEncerramento.Value != DateTime.MinValue ? boletim.DataEncerramento.Value.ToString("dd/MM/yyyy") : "";
            tbxNumDeTelefone.Text = !String.IsNullOrEmpty(boletim.Telefone) ? "(" + boletim.Telefone.Substring(0, 2) + ") " + boletim.Telefone.Substring(2) : "";
            memoObservacao.Text = boletim.Observacao;
            tbxEmail.Text = boletim.Email;
            cbxEhMei.Checked = boletim.EhMei.HasValue ? boletim.EhMei.Value : false;

            tbxNumeroEmpregados.Text = boletim.NumeroEmpregados.ToString();

            if (boletim.TotalPessoasEnvolvidas.HasValue)
                tbxTotalPessoasEnvolvidas.Text = boletim.TotalPessoasEnvolvidas.Value.ToString();

            if (boletim.Consulta != null)
            {
                if (boletim.Consulta.Sefaz.NumeroEmpregados.HasValue)
                    tbxNumeroEmpregados.Text = boletim.Consulta.Sefaz.NumeroEmpregados.Value.ToString();

                if (boletim.TipoServico == BcBoletimTipoServico.Inclusao ||
                    boletim.TipoServico == BcBoletimTipoServico.AlterEnderecoEAtividade ||
                    boletim.TipoServico == BcBoletimTipoServico.Reativacao)
                    if (boletim.Consulta.Sefaz.NumeroSocios.HasValue)
                        tbxNumeroSocios.Text = boletim.Consulta.Sefaz.NumeroSocios.Value.ToString();

                /*if (boletim.Consulta.Sefaz.TipoEmpresa != null)
                    txtNaturezaJuridica.Text = boletim.Consulta.Sefaz.TipoEmpresa.Descricao;
                else
                    txtNaturezaJuridica.Text = boletim.Consulta.Sefaz.NaturezaJuridica.Descricao;*/

                if (boletim.Consulta.Sefaz.NaturezaJuridica != null)
                    txtNaturezaJuridica.Text = boletim.Consulta.Sefaz.NaturezaJuridica.Descricao;
            }
            else
            {
                tbxNumeroSocios.Text = Singleton<PessoaPjContribuinteBLL>.Instance
                                              .RetornaPessoaPorCMC(boletim.Cmc)
                                              .NumeroEmpregadores.ToString();

                if (boletim.IdNaturezaJuridica.HasValue)
                    txtNaturezaJuridica.Text = Singleton<PessoaNaturezaJuridicaBLL>.Instance.SelectByKey(boletim.IdNaturezaJuridica.Value).Descricao;

            }

            var tipoDeEmpresa = "";

            switch (boletim.Tipo)
            {
                case BcBoletimTipoEmpresa.Filial: { tipoDeEmpresa = "Filial"; break; }
                case BcBoletimTipoEmpresa.Matriz: { tipoDeEmpresa = "Matriz"; break; }
                case BcBoletimTipoEmpresa.UnidadeAuxiliar: { tipoDeEmpresa = "Unidade auxiliar"; break; }
            }

            tbxTipoDeEmpresa.Text = tipoDeEmpresa;
        }
    }
}