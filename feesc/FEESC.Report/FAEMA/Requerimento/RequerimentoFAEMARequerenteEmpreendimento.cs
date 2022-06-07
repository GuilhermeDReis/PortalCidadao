using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using System.Collections.Generic;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class RequerimentoFAEMARequerenteEmpreendimento : DevExpress.XtraReports.UI.XtraReport
    {
        public RequerimentoFAEMARequerenteEmpreendimento(GnProcessoCDL proc, ViImovelCDL imovel)
        {
            InitializeComponent();
            var compl = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(proc.Id);

            xrNomeRequerente.Text = proc.Pessoa.Nome;
            if (!string.IsNullOrWhiteSpace(compl.RazaoSocialRequerente))
                xrNomeRequerente.Text = compl.RazaoSocialRequerente;
            xrCnpjCpfRequerente.Text = proc.Pessoa.CpfCnpj;
            xrTelefoneRequerente.Text = proc.Pessoa.Telefone;

            if (proc.Pessoa.EnderecoFisico != null)
                xrEnderecoRequerente.Text = proc.Pessoa.LogradouroFisico + ", " + proc.Pessoa.NumFisico + ", " + proc.Pessoa.ComplFisico;

            if (proc.Pessoa.CepFisico != null)
                xrCepRequerente.Text = proc.Pessoa.CepFisico.Substring(0, 5) + "-" + proc.Pessoa.CepFisico.Substring(5, 3);

            if (proc.Pessoa.BairroFisico != null)
                xrBairroRequerente.Text = proc.Pessoa.BairroFisico;

            if (proc.Pessoa.MunicipioFisico != null)
                xrMunicipioRequerente.Text = proc.Pessoa.MunicipioFisico;

            if (compl.EnderecoRequerente != null)
            {
                xrEnderecoRequerente.Text = string.Concat(
                    compl.EnderecoRequerente.Logradouro.Descricao,
                    (" " + compl.EnderecoRequerente.Numero),
                    string.IsNullOrWhiteSpace(compl.EnderecoRequerente.Complemento) ?
                        string.Empty : (", " + compl.EnderecoRequerente.Complemento));
                xrCepRequerente.Text = string.Format("{0:00000-000}", long.Parse(compl.EnderecoRequerente.Cep));
                xrBairroRequerente.Text = compl.EnderecoRequerente.Bairro.Descricao;
                xrMunicipioRequerente.Text = compl.EnderecoRequerente.Municipio.Descricao;
            }


            if (imovel != null)
            {
                xrEnderecoImovel.Text = imovel.LogradouroImovel + ", " + imovel.NumeroImovel + ", " + imovel.ComplementoImovel +
                    (string.IsNullOrEmpty(compl.ComplementoAdicional) ? string.Empty : " - " + compl.ComplementoAdicional);
                xrCepImovel.Text = imovel.CepImovel.Substring(0, 5) + "-" + imovel.CepImovel.Substring(5, 3);
                xrBairroImovel.Text = imovel.BairroImovel;
                xrInscricaoCadastral.Text = "Inscrição cadastral: " + imovel.InscricaoCadastral.ToString();
            }
            else
            {
                xrInscricaoCadastral.Text = "Matrícula/INCRA: ";
                xrCepImovel.Text = "Não informado";
                if (compl != null && compl.Endereco != null)
                {
                    xrEnderecoImovel.Text = compl.Endereco.DescLogradouro;
                    xrBairroImovel.Text = compl.Endereco.DescBairro;
                    xrInscricaoCadastral.Text += string.IsNullOrEmpty(compl.MatriculaImovel) ? "Não informada/" : compl.MatriculaImovel + "/";
                    xrInscricaoCadastral.Text += string.IsNullOrEmpty(compl.NumeroINCRA) ? "Não informado" : compl.NumeroINCRA;
                }
            }
        }
    }
}
