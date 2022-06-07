using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Secretaria;
using FEESC.Model.BLL.Cartografia.Sefaz;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.SiatuWeb;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Regin;
using FEESC.Model.CDL.Siatu;
using System;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControls
{
    public partial class UCPracaEmpCadastroInfoBasico : System.Web.UI.UserControl
    {
        private PracaEmpreendedor Pagina { get { return Page as PracaEmpreendedor; } }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public string RetornaCmcInformado()
        {
            if (spinCmc.Number > 0)
                return spinCmc.Number.ToString();
            else
                return "0";
        }

        public string RetornaCMC(string cpfCnpj)
        {
            var cmc = Singleton<PessoaBLL>.Instance.RetornaCMC(cpfCnpj);
            return cmc;

        }

        public string RetornaProtocoloLegalizacaoInformado()
        {
            if (!string.IsNullOrEmpty(txtProtocoloLegalizacao.Text))
                return txtProtocoloLegalizacao.Text.Trim().ToString();
            else
                return "0";
        }

        public string RetornaProtocoloViabilidadeInformado()
        {
            if (!string.IsNullOrEmpty(txtProtocoloRegin.Text))
                return txtProtocoloRegin.Text.Trim().ToString();
            else
                return "0";
        }

        public void DefineTextoProtocoloLegalizacao(string numeroProtocolo)
        {
            if (string.IsNullOrEmpty(txtProtocoloLegalizacao.Text))
                txtProtocoloLegalizacao.Text = numeroProtocolo;

        }

        public void DefineTextoProtocoloViabilidade(string numeroProtocolo)
        {
            if (string.IsNullOrEmpty(txtProtocoloRegin.Text))
                txtProtocoloRegin.Text = numeroProtocolo;

        }

        public string RetornaCpfCnpjInformado()
        {
            if (!Util.CPFCNPJValido(tbxCnpjCpf.Text.Trim(), true))
            {
                throw new PracaEmpreendedorException("Favor informar um CNPJ/CPF válido!");
            }

            return tbxCnpjCpf.Text;
        }

        public void RetornarInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim)
        {
            boletim.TipoServico = Pagina.RetornaTipoServico();
            boletim.NomeRazaoSocial = tbxRazaoSocial.Text.ToUpper();
            boletim.NomeFantasia = tbxNomeFantasia.Text;
            boletim.NomeRazaoSocialAnterior = tbxRazaoSocialAnterior.Text;
            boletim.CpfCnpj = String.Join("", System.Text.RegularExpressions.Regex.Split(tbxCnpjCpf.Text, @"[^\d]"));
            //tbxCnpjCpf.Text.Replace(".", "").Replace("-", "").Replace("/", "").Trim();
            boletim.DataAbertura = dtAbertura.Date;
            boletim.TipoEmpresa = (int)rbTipoEmpresa.SelectedItem.Value;
            boletim.Observacao = memoObservacao.Text;
            boletim.TelefoneComercial = Regex.Replace(tbxTelComercial.Text, @"\(|\)|-|\s", "");
            boletim.Email = tbxEmail.Text;
            boletim.Cmc = spinCmc.Text;
            boletim.IdNaturezaJuridica = (int?)gridLkpNaturezaJuridica.Value;
            boletim.EhMei = cbxEhMei.Checked;
            boletim.NumeroProtocoloLegalizacao = RetornaProtocoloLegalizacaoInformado();
            boletim.NumeroProtocoloViabilidade = RetornaProtocoloViabilidadeInformado();

            if (Convert.ToInt32(spinNrEmpregado.Value) != 0)
                boletim.NrEmpregado = Convert.ToInt32(spinNrEmpregado.Number);
            else
                boletim.NrEmpregado = null;

            if (Convert.ToInt32(tbxTotalPessoasEnvolvidas.Text) != 0)
                boletim.TotalPessoasEnvolvidas = Convert.ToInt32(tbxTotalPessoasEnvolvidas.Text);
            else
                boletim.TotalPessoasEnvolvidas = null;

            if (dtEncerramento.Value != null)
                boletim.DataEncerramento = dtEncerramento.Date;
        }

        public void LimparCampos()
        {
            int tipoServico = Pagina.RetornaTipoServico();

            if (tipoServico != 5)
                spinCmc.Text = "";

            tbxCnpjCpf.Text = "";
            tbxRazaoSocial.Text = "";
            tbxNomeFantasia.Text = "";
            tbxRazaoSocialAnterior.Text = "";
            dtAbertura.Text = "";
            dtEncerramento.Text = "";
            tbxCnpjMatriz.Text = "";
            //rbTipoEmpresa.SelectedIndex = -1;
            memoObservacao.Text = "";
            spinNrEmpregado.Text = "";
            tbxTelComercial.Text = "";
            tbxEmail.Text = "";
            tbxNumeroSocios.Text = string.Empty;
            gridLkpNaturezaJuridica.Value = null;
            cbxEhMei.Checked = false;
            //tbxTotalPessoasEnvolvidas.Text = string.Empty;
        }

        public void CarregarInformacoesBasicasPorConsulta(string numeroConsulta)
        {
            LimparCampos();

            var legalizacao = Singleton<LegalizacaoReginBLL>.Instance.RetornarPorConsultadeViabilidade(numeroConsulta);


            var consulta = Singleton<CaConsultaBLL>.Instance.RetornarConsultaComRestricoes(numeroConsulta);

            if (consulta == null)
                return;

            var caSefaz = Singleton<CaSefazBLL>.Instance.RecuperaSefazPorNroConsulta(consulta.NumeroConsulta);

            if (legalizacao != null)
            {
                dtAbertura.Date = legalizacao.DataInicioAtividade;
                tbxRazaoSocial.Text = legalizacao.RazaoSocial;
                tbxCnpjCpf.Text = legalizacao.CpfCnpj;
            }
            
            tbxTotalPessoasEnvolvidas.Text = caSefaz.NumeroFuncionarios.ToString();

            if (caSefaz.NumeroSocios.HasValue)
                tbxNumeroSocios.Text = caSefaz.NumeroSocios.Value.ToString();

            if (caSefaz.NumeroEmpregados.HasValue)
                spinNrEmpregado.Text = caSefaz.NumeroEmpregados.Value.ToString();

            /* if (caSefaz.TipoEmpresa != null)
                txtNaturezaJuridica.Text = caSefaz.TipoEmpresa.Descricao;
            else
                txtNaturezaJuridica.Text = caSefaz.NaturezaJuridica.Descricao; */

            if (caSefaz.NaturezaJuridica != null)
                gridLkpNaturezaJuridica.Value = caSefaz.NaturezaJuridica.NaturezaJuridica.Id;

            cbxEhMei.Checked = caSefaz.EhMei;

            //está certo assim, o ClientEnabled é fora do if
            gridLkpNaturezaJuridica.ClientEnabled = false;
            lblNaturezaJuridica.ClientEnabled = false;
            cbxEhMei.ClientEnabled = false;
            cbxEhMei.ClientVisible = caSefaz.NaturezaJuridica != null && caSefaz.NaturezaJuridica.Codigo.Equals("2135");

            if ((int)consulta.TipoEmpresa > 0)
            {
                int valueTipoEmpresa = (int)consulta.TipoEmpresa;
                rbTipoEmpresa.Value = valueTipoEmpresa;
                rbTipoEmpresa.ReadOnly = true;
            }

            labelCnpjMatriz.ClientVisible = consulta.TipoEmpresa == Model.CDL.Cartografia.Consultas.CaConsultaTipoEmpresa.UnidadeAuxiliar;
            tbxCnpjMatriz.ClientVisible = labelCnpjMatriz.ClientVisible;

            if (consulta.TipoEmpresa == Model.CDL.Cartografia.Consultas.CaConsultaTipoEmpresa.UnidadeAuxiliar && !string.IsNullOrEmpty(consulta.CnpjMatriz))
                tbxCnpjMatriz.Text = Convert.ToDouble(consulta.CnpjMatriz).ToString(@"00\.000\.000\/0000\-00");
        }

        public void CarregarInformacoesBasicasPorCmc(LegalizacaoReginCDL legalizacao, PessoaPjContribuinteCDL pessoaPjContrib, int tipoServico, string numeroConsulta)
        {
            LimparCampos();

            if (tipoServico == 2 || tipoServico == 5 || tipoServico == 6)
                tbxRazaoSocialAnterior.Text = pessoaPjContrib.Nome;
            else
                tbxRazaoSocial.Text = pessoaPjContrib.Nome;

            spinCmc.Text = pessoaPjContrib.Cmc;
            tbxCnpjCpf.Text = Convert.ToDouble(pessoaPjContrib.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            tbxEmail.Text = pessoaPjContrib.Email;
            tbxNomeFantasia.Text = pessoaPjContrib.NomeFantasia;

            var telefone = "";

            if (pessoaPjContrib.Telefone != null)
                telefone = pessoaPjContrib.Telefone.Replace("(", "").Replace(")", "").Replace("-", "").Trim();

            if (!telefone.Equals("") && telefone.Length >= 10)
                tbxTelComercial.Text = telefone;

            dtAbertura.Date = pessoaPjContrib.DataAbertura;

            if (pessoaPjContrib.DataEncerramento.HasValue)
                dtEncerramento.Date = pessoaPjContrib.DataEncerramento.Value;

            if (legalizacao != null && legalizacao.NaturezaJuridica != null)
            {
                var codigo = (int)legalizacao.NaturezaJuridica;
                var naturezaJuridica = Singleton<PessoaNaturezaJuridicaBLL>.Instance.GetNaturezaJuridica(codigo.ToString());
                gridLkpNaturezaJuridica.Value = naturezaJuridica.Id;

            }

            if (tipoServico != 4 && tipoServico != 9)
            {
                spinNrEmpregado.Text = pessoaPjContrib.NumeroEmpregados.ToString();
                tbxNumeroSocios.Text = pessoaPjContrib.NumeroEmpregadores.ToString();
                tbxTotalPessoasEnvolvidas.Text = (pessoaPjContrib.NumeroEmpregados + pessoaPjContrib.NumeroEmpregadores).ToString();
            }
            else
            {
                var consulta = Singleton<CaConsultaBLL>.Instance.RetornarConsultaComRestricoes(numeroConsulta);

                if (consulta != null)
                {
                    var caSefaz = Singleton<CaSefazBLL>.Instance.RecuperaSefazPorNroConsulta(consulta.NumeroConsulta);

                    if (caSefaz.NumeroEmpregados.HasValue)
                        spinNrEmpregado.Number = caSefaz.NumeroEmpregados.Value;

                    if (caSefaz.NumeroSocios.HasValue)
                        tbxNumeroSocios.Text = caSefaz.NumeroSocios.Value.ToString();

                    if (caSefaz.NumeroEmpregados.HasValue)
                        tbxTotalPessoasEnvolvidas.Text = caSefaz.NumeroFuncionarios.ToString();

                    /*if (caSefaz.TipoEmpresa != null)
                        txtNaturezaJuridica.Text = caSefaz.TipoEmpresa.Descricao;
                    else
                        txtNaturezaJuridica.Text = caSefaz.NaturezaJuridica.Descricao;*/

                    if (caSefaz.NaturezaJuridica != null)
                        gridLkpNaturezaJuridica.Value = caSefaz.NaturezaJuridica.NaturezaJuridica.Id;

                    cbxEhMei.Checked = caSefaz.EhMei;

                    //está certo assim, o readonly é fora do if
                    gridLkpNaturezaJuridica.ClientEnabled = false;
                    lblNaturezaJuridica.ClientEnabled = false;
                    cbxEhMei.ClientEnabled = false;
                    cbxEhMei.ClientVisible = caSefaz.NaturezaJuridica != null && caSefaz.NaturezaJuridica.Codigo.Equals("2135");
                }
                else
                {
                    if (pessoaPjContrib.IdNaturezaJuridica.HasValue)
                    {
                        var naturezaJuridica = Singleton<PessoaNaturezaJuridicaBLL>.Instance.SelectByKey(pessoaPjContrib.IdNaturezaJuridica.Value);

                        gridLkpNaturezaJuridica.Value = naturezaJuridica.Id;

                        cbxEhMei.ClientVisible = naturezaJuridica.Codigo.Equals("2135");

                        cbxEhMei.Checked = pessoaPjContrib.EhMei != null && pessoaPjContrib.EhMei.Equals("S");
                    }
                    else
                        cbxEhMei.ClientVisible = false;
                }

            }
        }

        public void CarregarInformacoesBasicasBoletimRascunho(BcBoletimInformacaoCDL boletim)
        {
            spinCmc.Text = boletim.Cmc;
            tbxCnpjCpf.Text = Convert.ToDouble(boletim.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            tbxRazaoSocial.Text = boletim.RazaoSocial;
            tbxNomeFantasia.Text = boletim.NomeFantasia;
            tbxRazaoSocialAnterior.Text = boletim.RazaoSocialAnterior;
            dtAbertura.Date = boletim.DataAbertura;
            rbTipoEmpresa.SelectedItem = rbTipoEmpresa.Items.FindByValue((int)boletim.Tipo);
            memoObservacao.Text = boletim.Observacao;
            tbxEmail.Text = boletim.Email;
            tbxTelComercial.Text = boletim.Telefone;
            txtProtocoloLegalizacao.Text = boletim.NumeroProtocoloLegalizacao;
            txtProtocoloRegin.Text = boletim.NumeroProtocoloViabilidade;
           

            spinNrEmpregado.Text = boletim.NumeroEmpregados.ToString();
            if (boletim.TotalPessoasEnvolvidas.HasValue)
                tbxTotalPessoasEnvolvidas.Text = boletim.TotalPessoasEnvolvidas.Value.ToString();

            if (boletim.Consulta != null)
            {
                if (boletim.Consulta.Sefaz.NumeroEmpregados.HasValue)
                    spinNrEmpregado.Text = boletim.Consulta.Sefaz.NumeroEmpregados.Value.ToString();

                if (boletim.TipoServico == BcBoletimTipoServico.Inclusao ||
                    boletim.TipoServico == BcBoletimTipoServico.AlterEnderecoEAtividade ||
                    boletim.TipoServico == BcBoletimTipoServico.Reativacao ||
                    boletim.TipoServico == BcBoletimTipoServico.Metragem)
                    if (boletim.Consulta.Sefaz.NumeroSocios.HasValue)
                        tbxNumeroSocios.Text = boletim.Consulta.Sefaz.NumeroSocios.Value.ToString();

                /*if (boletim.Consulta.Sefaz.TipoEmpresa != null)
                    txtNaturezaJuridica.Text = boletim.Consulta.Sefaz.TipoEmpresa.Descricao;
                else
                    txtNaturezaJuridica.Text = boletim.Consulta.Sefaz.NaturezaJuridica.Descricao;*/

                if (boletim.Consulta.Sefaz.NaturezaJuridica != null)
                    gridLkpNaturezaJuridica.Value = boletim.Consulta.Sefaz.NaturezaJuridica.NaturezaJuridica.Id;

                cbxEhMei.Checked = boletim.Consulta.Sefaz.EhMei;

                //está certo assim, o readonly é fora do if
                gridLkpNaturezaJuridica.ClientEnabled = false;
                lblNaturezaJuridica.ClientEnabled = false;
                cbxEhMei.ClientEnabled = false;
                cbxEhMei.ClientVisible = boletim.Consulta.Sefaz.NaturezaJuridica == null ? cbxEhMei.ClientVisible : boletim.Consulta.Sefaz.NaturezaJuridica.Codigo.Equals("2135");
            }
            else
            {
                tbxNumeroSocios.Text = Singleton<PessoaPjContribuinteBLL>.Instance
                                              .RetornaPessoaPorCMC(boletim.Cmc)
                                              .NumeroEmpregadores.ToString();

                cbxEhMei.Checked = boletim.EhMei.HasValue ? boletim.EhMei.Value : false;
            }

        }

        protected void cbVerificaCnpj_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var cnpj = e.Parameter.Replace("-", "").Replace(".", "").Replace("/", "").Trim();
            var contrib = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPjPorCpfCnpj(cnpj);

            if (contrib != null)
                e.Result = contrib.Cmc;
            else if (Pagina.RetornaTipoServico() == 1 && Singleton<BcBoletimInformacaoBLL>.Instance.VerificaSeJaTemUmBoletimInscInicialAbertoParaCnpjInformado(cnpj))
                e.Result = "bicimExistente";
        }

        protected void cbVerificaEmpresaParaReativacao_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var pessoaPjContrib = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(e.Parameter);

            if (pessoaPjContrib != null)
            {
                if (!pessoaPjContrib.DataEncerramento.HasValue || !pessoaPjContrib.IdPessoaSituacaoAlvara.HasValue || (pessoaPjContrib.IdPessoaSituacaoAlvara.HasValue && pessoaPjContrib.IdPessoaSituacaoAlvara != 8))
                    e.Result = "nok";//A empresa não se encontra desativada
                else
                    e.Result = Convert.ToDouble(pessoaPjContrib.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");//A empresa está desativada, permite-se então fazer BICIM de Reativação
            }
            else
            {
                e.Result = "null";
            }
        }

        protected void gridLkpNaturezaJuridica_Load(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = Unit.Pixel(485);
        }
    }
}