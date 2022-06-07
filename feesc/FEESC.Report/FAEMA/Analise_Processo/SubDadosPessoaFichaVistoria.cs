using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;

namespace FEESC.Report.FAEMA.Analise_Processo
{
    public partial class SubDadosPessoaFichaVistoria : DevExpress.XtraReports.UI.XtraReport
    {
        public SubDadosPessoaFichaVistoria()
        {
            InitializeComponent();
        }

        public void PreencheDadosPessoa(int idGnProcesso)
        {
            GnProcessoCDL gnProcesso = Singleton<GnProcessoBLL>.Instance.SelectByKey(idGnProcesso);
            lblProcesso.Text =
                Singleton<ProcessoBLL>.Instance.GetNumeroExercicioFormattedByProcesso(gnProcesso.IdProcessoSiatu, '/', true);

            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.GetImovelLicencaFAEMA(gnProcesso.Id);

            lblRequerente.Text = gnProcesso.Pessoa.Nome;
            lblTelefoneReq.Text = gnProcesso.Pessoa.Telefone;
            lblCPF_CNPJ.Text = gnProcesso.Pessoa.CpfCnpj.ToString();

            FmComplementacaoProcessoCDL compl =
               Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(idGnProcesso);

            if (imovel != null)
            {
                lblEndereco.Text = imovel.ToString("tpl lgr, nrm - brr - CP");
                lblComp.Text = imovel.ComplementoImovel +
                    (string.IsNullOrEmpty(compl.ComplementoAdicional) ? string.Empty : " - " + compl.ComplementoAdicional); ;
                lblEdificacao.Text = imovel.InscricaoCadastral;
                lblCep.Text = imovel.CepImovel;
                lblCidade.Text = imovel.CidadeImovel;
                lblIPTU.Text = imovel.NumeroCadastro.ToString();
                lblEstado.Text = "SC";
            }
            else
            {
                lblIncraIPTU.Text = "INCRA:";
                lblEdfMatricula.Text = "Matrícula:";
                lblEstado.Text = "SC";
                if (compl != null && compl.Endereco != null)
                {
                    lblEndereco.Text = compl.Endereco.DescLogradouro + " - " + compl.Endereco.DescBairro;
                    lblComp.Text = compl.Endereco.Complemento;
                    lblCep.Text = "Não cadastrado";
                    lblCidade.Text = compl.Endereco.DescMunicipio;
                    lblEdificacao.Text =
                        (string.IsNullOrEmpty(compl.MatriculaImovel) ? "Não informado" : compl.MatriculaImovel); ;
                    lblIPTU.Text = string.IsNullOrEmpty(compl.NumeroINCRA) ? "Não informado" : compl.NumeroINCRA;
                }
            }

            string licencaEquivalente = string.Empty;
            lblProcesso.Text += " - " + gnProcesso.TipoProcesso.AssuntoErp.Assunto;
            if (!string.IsNullOrEmpty(gnProcesso.EquivaleLI) && gnProcesso.EquivaleLI.Equals("S"))
            {
                licencaEquivalente += "Licença de Instalação - LI";
            }
            if (!string.IsNullOrEmpty(gnProcesso.EquivaleLP) && gnProcesso.EquivaleLP.ToUpper().Equals("S"))
            {
                if (!string.IsNullOrEmpty(licencaEquivalente))
                {
                    licencaEquivalente += " / ";
                }
                licencaEquivalente += "Licença Prévia - LP";
            }
            if (!string.IsNullOrEmpty(licencaEquivalente))
            {
                lblProcesso.Text += " / " + licencaEquivalente;
            }
        }

    }
}
