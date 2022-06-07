using System;
using System.Drawing;
using System.Linq;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.Text;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using DevExpress.XtraPrinting.BarCode;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class AlvaraSanitario : DevExpress.XtraReports.UI.XtraReport
    {
        public AlvaraSanitarioCDL AlvaraSanitarioCDL { get; set; }

        public AlvaraSanitario()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsAlvara.DataSource = AlvaraSanitarioCDL;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var socios = string.Join("; ", AlvaraSanitarioCDL.Pessoa.Socios.Select(item => item.Nome).ToArray<string>());
            xrLabelProp.Text = socios;

            var alv = (AlvaraSanitarioCDL)GetCurrentRow();
            var listAtos = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAlvaraDoAlvara(alv.Id);
            string text = "";
            foreach (var ato in listAtos)
            {
                if (ato.Status == 3)
                    continue;
                if (String.IsNullOrEmpty(text))
                    text = ato.Ato.Descricao;
                else
                    text += ", " + ato.Ato.Descricao;
            }

            //var ramos = string.Join("; ", AlvaraSanitarioCDL.Atos.Select(item => item.Descricao).ToArray<string>());
            xrLabelRamoAtiv.Text = text;

            if (AlvaraSanitarioCDL.DataValidade != null && AlvaraSanitarioCDL.DataValidade.HasValue)
                xrLabelPrazoValidade.Text = "Blumenau " + AlvaraSanitarioCDL.DataValidade.Value.ToString("dd 'de' MMMM 'de' yyyy");
            //if (AlvaraSanitarioCDL.DataEmissao != null && AlvaraSanitarioCDL.DataEmissao.HasValue)
            //    xrLabelDataAtual.Text = "Blumenau " + AlvaraSanitarioCDL.DataEmissao.Value.ToString("dd 'de' MMMM 'de' yyyy");

            xrLabelNomeFantasia.Text = string.IsNullOrEmpty(AlvaraSanitarioCDL.Pessoa.NomeFantasia) ? AlvaraSanitarioCDL.RazaoSocial : AlvaraSanitarioCDL.Pessoa.NomeFantasia;

            xrLabelProcNumero.Text = AlvaraSanitarioCDL.Processo.Numero + "/" + AlvaraSanitarioCDL.Processo.Exercicio;

            xrLabelResponsavel.Text = CriaParametrosListaResponsavel();

            PreencheEndereco();
        }

        private string CriaParametrosListaResponsavel()
        {
            StringBuilder sb = new StringBuilder();

            if (AlvaraSanitarioCDL.Tecnicos != null)
            {
                foreach (var tecnico in AlvaraSanitarioCDL.Tecnicos)
                {
                    sb.Append(tecnico.Pessoa.Nome);
                    if (!String.IsNullOrEmpty(tecnico.NroConselho) && tecnico.NroConselho != "0")
                    {
                        sb.Append(" - ");
                        if(tecnico.ConselhoTecnico != null)
                            sb.Append(tecnico.ConselhoTecnico.Sigla);
                        sb.Append(" ");
                        sb.Append(tecnico.NroConselho);
                    }
                    else
                    {
                        sb.AppendLine();
                    }
                    sb.Append("; ");
                }
            }

            return sb.ToString();
        }

        private void PreencheEndereco()
        {
            var logradouroCDL = Singleton<LogradouroBLL>.Instance.SelectByKey(AlvaraSanitarioCDL.IdLogradouro);
            var bairroCDL = Singleton<BairroBLL>.Instance.SelectByKey(AlvaraSanitarioCDL.IdBairro);

            string logradouro, bairro, numero;

            if (logradouroCDL != null && bairroCDL != null)
            {
                logradouro = logradouroCDL.Descricao;
                numero = string.IsNullOrEmpty(AlvaraSanitarioCDL.NumeroParede) ? "" : AlvaraSanitarioCDL.NumeroParede;
                bairro = bairroCDL.Descricao;
            }
            else if (AlvaraSanitarioCDL.ImovelUnidade != null)
            {
                logradouro = AlvaraSanitarioCDL.ImovelUnidade.Imovel.LogradouroImovel;
                numero = AlvaraSanitarioCDL.ImovelUnidade.Imovel.NumeroImovel;
                bairro = AlvaraSanitarioCDL.ImovelUnidade.Imovel.BairroImovel;
            }
            else if (AlvaraSanitarioCDL.Pessoa.EnderecoFisico != null)
            {
                logradouro = AlvaraSanitarioCDL.Pessoa.Logradouro;
                numero = AlvaraSanitarioCDL.Pessoa.Numero;
                bairro = AlvaraSanitarioCDL.Pessoa.Bairro;
            }
            else
            {
                logradouro = AlvaraSanitarioCDL.Pessoa.EnderecoCorrespondencia.Endereco;
                numero = AlvaraSanitarioCDL.Pessoa.EnderecoCorrespondencia.Numero;
                bairro = AlvaraSanitarioCDL.Pessoa.EnderecoCorrespondencia.Bairro;
            }

            xrLabelEndereco.Text = logradouro;
            xrLabelEnderecoNr.Text = numero;
            xrLabelBairro.Text = bairro;
        }

        private void qrCode_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            qrCode.Text = "www.blumenau.sc.gov.br/cidadao/Pages/Visa/Peticoes/ConfirmaProcesso/ConfirmaProcesso.aspx?codigo=" + Convert.ToString(AlvaraSanitarioCDL.Hash);
        }
    }
}