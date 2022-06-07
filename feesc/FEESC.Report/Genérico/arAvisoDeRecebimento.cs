using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.PoliciaMilitar;
using FEESC.Framework;
using FEESC.Model.BLL.PoliciaMilitar;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using DevExpress.Web;

namespace FEESC.Report.Genérico
{
    public partial class arAvisoDeRecebimento : DevExpress.XtraReports.UI.XtraReport
    {
        public arAvisoDeRecebimento()
        {
            InitializeComponent();
        }

        public EnderecoCDL Endereco { get; set; }
        public PessoaCDL Pessoa { get; set; }
        public string NumeroNotificao { get; set; }
        public RemetenteAr EnderecoRemetente { get; set; }


        private void arAvisoDeRecebimento_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbPessoaNome.Text = Pessoa.Nome;
            lbDestPessoa.Text = Pessoa.Nome;

            if (Endereco.Logradouro != null)
            {
                lbLogradouro.Text = (Endereco.Logradouro.LogradouroTipo.Descricao + " " + Endereco.Logradouro.Descricao + ", " + Endereco.Numero);
                lbDestLogradouro.Text = (Endereco.Logradouro.LogradouroTipo.Descricao + " " + Endereco.Logradouro.Descricao + ", " + Endereco.Numero);
            }
            else
            {
                lbLogradouro.Text = (Endereco.DescLogradouro + ", " + Endereco.Numero);
                lbDestLogradouro.Text = (Endereco.DescLogradouro + ", " + Endereco.Numero);
            }

            if (Endereco.Bairro != null)
            {
                lbBairro.Text = Endereco.Bairro.Descricao;
                lbDestBairro.Text = Endereco.Bairro.Descricao;
            }
            else
            {
                lbBairro.Text = Endereco.DescBairro;
                lbDestBairro.Text = Endereco.DescBairro;
            }

            lbCEP.Text = Endereco.Cep + " - " + Endereco.Municipio.Descricao + " - " + Endereco.Estado.Sigla;
            lbDestCEP.Text = Endereco.Cep + " - " + Endereco.Municipio.Descricao + " - " + Endereco.Estado.Sigla;
        }

        private void xrLabel9_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrLabel9.Text = NumeroNotificao;
        }

        private void lbSecretariaRemetente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            (sender as XRLabel).Text = EnderecoRemetente.Secretaria;
        }

        private void lbNomeCompRemetente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            (sender as XRLabel).Text = String.IsNullOrEmpty(EnderecoRemetente.Complemento) ? EnderecoRemetente.NomeRemetente : EnderecoRemetente.NomeRemetente + ", " + EnderecoRemetente.Complemento;
        }

        private void lbLogradouroNumRemetente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            (sender as XRLabel).Text = EnderecoRemetente.Logradouro + ", Nº " + EnderecoRemetente.Numero;
        }

        private void lbBairroRemetente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            (sender as XRLabel).Text = EnderecoRemetente.Bairro;
        }

        private void lbCepRemetente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            (sender as XRLabel).Text = EnderecoRemetente.Cep + " - ";
        }

        private void lbCidadeUfRemetente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            (sender as XRLabel).Text = EnderecoRemetente.Cidade + " - " + EnderecoRemetente.Uf;
        }
    }
}