using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class CapaProcessoAlvara : DevExpress.XtraReports.UI.XtraReport
    {
        public AlvaraSanitarioCDL AlvaraSanitarioCDL { get; set; }

        public CapaProcessoAlvara()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsCapaAlvara.DataSource = AlvaraSanitarioCDL;
        }

        private void TopMargin_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrLabelDataAtual.Text = DateTime.Now.ToString("dd/MM/yyyy");
            xrLabelNrProcesso.Text = AlvaraSanitarioCDL.Processo.Numero + "/" + AlvaraSanitarioCDL.Processo.Exercicio;

            var endereco = GetEndereco();
            xrLabelEndereco.Text = endereco.Logradouro + " " + endereco.Numero;
            xrLabelComplto.Text = endereco.Complemento;
            xrLabelBairro.Text = endereco.Bairro;
        }

        private Endereco GetEndereco()
        {
            string logradouro = "", numero = "", bairro = "", complemento = "";
            if (AlvaraSanitarioCDL.Pessoa.EnderecoFisico != null)
            {
                logradouro = AlvaraSanitarioCDL.Pessoa.Logradouro;
                numero = AlvaraSanitarioCDL.Pessoa.Numero;
                bairro = AlvaraSanitarioCDL.Pessoa.Bairro;
                complemento = AlvaraSanitarioCDL.Pessoa.Complemento;
            }
            else if (AlvaraSanitarioCDL.ImovelUnidade != null)
            {
                logradouro = AlvaraSanitarioCDL.ImovelUnidade.Imovel.LogradouroImovel;
                numero = AlvaraSanitarioCDL.ImovelUnidade.Imovel.NumeroImovel;
                bairro = AlvaraSanitarioCDL.ImovelUnidade.Imovel.BairroImovel;
                complemento = AlvaraSanitarioCDL.ImovelUnidade.Imovel.ComplementoImovel;
            }
            else
            {
                logradouro = AlvaraSanitarioCDL.Pessoa.EnderecoCorrespondencia.Endereco;
                numero = AlvaraSanitarioCDL.Pessoa.EnderecoCorrespondencia.Numero;
                bairro = AlvaraSanitarioCDL.Pessoa.EnderecoCorrespondencia.Bairro;
                complemento = AlvaraSanitarioCDL.Pessoa.EnderecoCorrespondencia.Complemento;
            }
            return new Endereco { Logradouro = logradouro, Numero = numero, Bairro = bairro, Complemento = complemento };
        }

        private class Endereco
        {
            public string Logradouro { get; set; }
            public string Numero { get; set; }
            public string Bairro { get; set; }
            public string Complemento { get; set; }
        }

    }
}
