using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using System.Collections.Generic;
using NHibernate;
using FEESC.Model.BLL;
using FEESC.Framework;
using NHibernate.Criterion;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Globalization;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Visa;
using System.Text;

namespace FEESC.Web.App.Pages.Licencas
{
    public enum SessoesLicencaAmbiental
    {
        Cabecalho = 1,
        EnquadramentoLegal = 2,
        CaracterizacaoAtivEmpresarial = 3,
        Restricoes = 4,
        CondicoesValidade = 5,
        CondicoesGerais = 6
    }

    public partial class LicencaAmbiental : DevExpress.XtraReports.UI.XtraReport
    {
        public LicencaAmbiental()
        {
            InitializeComponent();

        }

        private GnConteudoLicencaCDL sessaoLicenca(GnLicencaImovelCDL licenca, int sessao)
        {
            //IList<GnConteudoLicencaCDL> list;
            //ICriteria criteria = Singleton<GnConteudoLicencaBLL>.Instance.CreateCriteria();
            //criteria.Add(Expression.Eq("LicencaImovel", licenca));
            //criteria.Add(Expression.Eq("Sessao", sessao));
            //list = criteria.List<GnConteudoLicencaCDL>();

            return Singleton<GnConteudoLicencaBLL>.Instance.SelectByLicencaSessao(licenca, sessao);

            //return list[0];

        }

        private void LicencaAmbiental_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnLicencaImovelCDL licenca = Singleton<GnLicencaImovelBLL>.Instance.SelectByIdProcesso(int.Parse(Parameters["idProcesso"].Value.ToString()));

            lblTitulo.Text = licenca.GnProcesso.TipoProcesso.ToString() + " nº " + licenca.GnProcesso.Numero + "/" + licenca.GnProcesso.Exercicio;

            GnConteudoLicencaCDL sessao;

            sessao = sessaoLicenca(licenca, (int)SessoesLicencaAmbiental.Cabecalho);
            lblCabecalho.Text = sessao.Conteudo;

            sessao = sessaoLicenca(licenca, (int)SessoesLicencaAmbiental.EnquadramentoLegal);
            lblEnquadramento.Text = sessao.Conteudo;

            sessao = sessaoLicenca(licenca, (int)SessoesLicencaAmbiental.CaracterizacaoAtivEmpresarial);
            lblRamo.Text = sessao.Conteudo;

            sessao = sessaoLicenca(licenca, (int)SessoesLicencaAmbiental.Restricoes);
            lblRestricoes.Text = sessao.Conteudo;

            sessao = sessaoLicenca(licenca, (int)SessoesLicencaAmbiental.CondicoesValidade);
            lblCondicoesValidade.Text = sessao.Conteudo;

            sessao = sessaoLicenca(licenca, (int)SessoesLicencaAmbiental.CondicoesGerais);
            lblCondicoesGerais.Text = sessao.Conteudo;

            //Dados Pessoa
            ViPessoaPfPjSiatuCDL pessoa = licenca.GnProcesso.Pessoa;
            lblNomePessoa.Text = pessoa.Nome;
            lblEnderecoPessoa.Text = String.Concat(pessoa.LogradouroFisico, ", ", pessoa.NumFisico != "" ? pessoa.NumFisico : "S/N");
            lblCEPPessoa.Text = String.Concat(pessoa.CepFisico.Substring(0, 5), "-", pessoa.CepFisico.Substring(pessoa.CepFisico.Length - 3, 3));
            lblBairroPessoa.Text = pessoa.BairroFisico;
            lblMunicipioPessoa.Text = pessoa.MunicipioFisico;
            lblFonePessoa.Text = pessoa.Telefone;
            lblCpfCnpjPessoa.Text = pessoa.CpfCnpj;

            //Dados do Empreendimento
            licenca.GnProcesso.Imoveis = Singleton<GnProcessoBLL>.Instance.getImoveisProcesso(licenca.GnProcesso.Id);
            ViImovelCDL imovel = licenca.GnProcesso.Imoveis[0].Imovel;
            lblEnderecoEmpreendimento.Text = String.Concat(imovel.LogradouroImovel, ",", imovel.NumeroImovel != "" ? imovel.NumeroImovel : "S/N");
            lblCEPEmpreendimento.Text = String.Concat(imovel.CepImovel.Substring(0, 5), "-", imovel.CepImovel.Substring(pessoa.CepFisico.Length - 3, 3));
            lblBairroEmpreendimento.Text = imovel.BairroImovel;
            lblMunicipioEmpreendimento.Text = imovel.CidadeImovel;
            StringBuilder sbConteudo = new StringBuilder();
            foreach (GnProcessoImovelCDL pi in licenca.GnProcesso.Imoveis)
            {
                if (licenca.GnProcesso.Imoveis.IndexOf(pi) == 0)
                    sbConteudo.Append("Imovel: ");
                else
                {
                    sbConteudo.AppendLine("Imovel: ");
                }
                sbConteudo.AppendFormat(" {0}/Número: {1}", pi.Imovel.InscricaoCadastral, string.Format(pi.Imovel.NumeroImovel, "<br />"));
                if (pi.Imovel.ImovelUnidade.Count > 0)
                {
                    sbConteudo.Append(" - Unidade(s):");
                    foreach (ViImovelUnidadeCDL vu in pi.Imovel.ImovelUnidade)
                    {
                        if (pi.Imovel.ImovelUnidade.IndexOf(vu) == 0)
                            sbConteudo.AppendFormat(" {0} ", vu.PavNumeroUnidade);
                        else
                            sbConteudo.AppendFormat(", {0} ", vu.PavNumeroUnidade);
                    }
                }
            }

            lblimovel.Text = sbConteudo.ToString();

            //Local e data
            //lblLocalData.Text = String.Concat("Blumenau, ", licenca.Data.Day, " de ", CultureInfo.CurrentCulture.DateTimeFormat.MonthNames[licenca.Data.Month], " de ", licenca.Data.Year);

            lblHash.Text = licenca.Hash;

            //Usuário que está imprimindo
            FmAnaliseProcessoCDL analise = Singleton<FmAnaliseProcessoBLL>.Instance.GetUltimaAnaliseByProcesso(int.Parse(Parameters["idProcesso"].Value.ToString()));
            //SisUsuarioCDL usuarioSistema = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            SisUsuarioCDL usuarioSistema = analise.Usuario;

            lblIdUsuario.Text = analise.Usuario.Id.ToString();//Parameters["idUsuario"].Value.ToString();

            //cabeçalho
            FmParametrosCDL parametros = Singleton<FmParametrosBLL>.Instance.Select()[0];

            lblOrgao.Text = parametros.NomeOrgao;
            lblEndereco.Text =
                String.Concat(
                    parametros.Endereco,
                    ", nº ",
                    parametros.Numero,
                    " - ",
                    parametros.Bairro,
                    " - ",
                    parametros.Cidade,
                    "/",
                    parametros.Uf,
                    " - CEP: ",
                    parametros.Cep
                );

            lblTelefone.Text = String.Concat("Fone: ", parametros.Telefone);


            AtividadeEconomicaCboCDL formacao = Singleton<AtividadeEconomicaCboBLL>.Instance.SelectByKey(usuarioSistema.IdAtividadeEconomicaCBO);
            ConselhoTecnicoCDL conselho = Singleton<ConselhoTecnicoBLL>.Instance.SelectByKey(usuarioSistema.IdConselhoTecnico);

            lblNomeResponsavelAnalise.Text = usuarioSistema.Nome;
            if (formacao != null)
                lblFormacao.Text = formacao.Descricao;
            else
                lblFormacao.Text = "Não informada no cadastro do usuário";
            if (conselho != null)
                lblNumeroRegistroConselho.Text = conselho.Sigla + " " + usuarioSistema.RegistroConselhoTecnico.ToString();
            else
                lblNumeroRegistroConselho.Text = "Não informado no cadastro do usuário";
        }
    }
}
