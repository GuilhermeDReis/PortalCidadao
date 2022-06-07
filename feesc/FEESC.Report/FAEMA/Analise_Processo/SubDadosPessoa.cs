using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;

namespace FEESC.Report.FAEMA.Analise_Processo
{
    public partial class SubDadosPessoa : DevExpress.XtraReports.UI.XtraReport
    {
        public SubDadosPessoa()
        {
            InitializeComponent();
        }

        public void PreencheDados(GnProcessoCDL processo)
        {
            ViImovelCDL imovel = null;
            if (processo.IdimovelSiatu.HasValue)
            {
                imovel = Singleton<ViImovelBLL>.Instance.GetImovelLicencaFAEMA(processo.Id);
            }
            ProcessoCDL p = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);

            lblTipoProcesso.Text = processo.TipoProcesso.ToString();
            lblProcesso.Text = p.Numero.ToString() + "/" + p.Exercicio.ToString();
            lblRequerente.Text = processo.Pessoa.Nome;
            lblCPF_CNPJ.Text = processo.Pessoa.CpfCnpj.ToString();
            lblComp.Text = "";

            FmComplementacaoProcessoCDL compl =
                Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(processo.Id);

            if (imovel != null)
            {
                lblEndereco.Text = imovel.LogradouroImovel + ", " + imovel.NumeroImovel + ", " +
                    imovel.ComplementoImovel +
                    (string.IsNullOrEmpty(compl.ComplementoAdicional) ? string.Empty : " - " + compl.ComplementoAdicional) +
                    " - " + imovel.BairroImovel + ", " + imovel.CepImovel;
                lblIC.Text = imovel.InscricaoCadastral.ToString();
            }
            else
            {
                lblIncraIC.Text = "Matrícula/INCRA:";
                if (compl != null && compl.Endereco != null)
                {
                    lblEndereco.Text = compl.Endereco.DescLogradouro + " - " + compl.Endereco.DescBairro + "/" + compl.Endereco.DescMunicipio;
                    lblComp.Text = compl.Endereco.Complemento;
                    lblIC.Text = string.IsNullOrEmpty(compl.MatriculaImovel) ? "Não informada/" : compl.MatriculaImovel + "/";
                    lblIC.Text += string.IsNullOrEmpty(compl.NumeroINCRA) ? "Não informado" : compl.NumeroINCRA;
                }
            }

            if (processo.Pessoa.ComplFisico != null)
            {
                lblComp.Text = processo.Pessoa.ComplFisico.ToString();
            }
        }
    }
}
