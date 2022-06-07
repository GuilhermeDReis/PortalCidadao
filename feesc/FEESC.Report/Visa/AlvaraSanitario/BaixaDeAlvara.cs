using System;
using System.Linq;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class BaixaDeAlvara : DevExpress.XtraReports.UI.XtraReport
    {
        public AlvaraSanitarioCDL AlvaraSanitarioCDL { get; set; }

        public BaixaDeAlvara()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsBaixaAlvara.DataSource = AlvaraSanitarioCDL;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var endereco = GetEndereco();

            var msg = "Certifico para os devidos fins e efeitos legais, que em requerimento da parte de: {0} com atividade(s) de: {1}, de propriedade de: {2}, localizado(a) a: {3}, Nrº {4} Bairro: {5}, referente ao Processo N° {6} - {7}/SC. Encontram-se quites com esse serviço de Fiscalização e que atende os requisitos da Lei Complementar N° 84/95 do Código de Saúde de Blumenau.";

            xrLabelMsg.Text = string.Format(msg, AlvaraSanitarioCDL.Pessoa.Nome, GetAtividades(), GetSocios(), endereco.Logradouro, endereco.Numero, endereco.Bairro, AlvaraSanitarioCDL.Processo, endereco.Municipio);

            xrLabelCidadeData.Text = AlvaraSanitarioCDL.Pessoa.Municipio + " " + AlvaraSanitarioCDL.DataEmissao.Value.ToString("dd 'de' MMMM 'de' yyyy") + ".";
        }

        private string GetAtividades()
        {
            if (AlvaraSanitarioCDL.Atos == null)
                return "";
            return string.Join(", ", AlvaraSanitarioCDL.Atos.Select(item => item.Descricao).ToArray<string>());
        }

        private string GetSocios()
        {
            if (AlvaraSanitarioCDL.Pessoa.Socios == null)
                return "";
            return string.Join(", ", AlvaraSanitarioCDL.Pessoa.Socios.Select(item => item.Nome).ToArray<string>());
        }

        private Endereco GetEndereco()
        {
            LogradouroCDL logradouroCDL = Singleton<LogradouroBLL>.Instance.SelectByKey(AlvaraSanitarioCDL.IdLogradouro);
            BairroCDL bairroCDL = Singleton<BairroBLL>.Instance.SelectByKey(AlvaraSanitarioCDL.IdBairro);

            string logradouro = "", numero = "", bairro = "", municipio = "";

            if ((logradouroCDL != null) && (bairroCDL != null))
            {
                logradouro = logradouroCDL.Descricao;
                numero = AlvaraSanitarioCDL.NumeroParede;
                bairro = bairroCDL.Descricao;
                municipio = string.IsNullOrEmpty(AlvaraSanitarioCDL.Pessoa.Logradouro) ? "" : AlvaraSanitarioCDL.Pessoa.Municipio;
            }
            else if (AlvaraSanitarioCDL.ImovelUnidade != null)
            {
                logradouro = AlvaraSanitarioCDL.ImovelUnidade.Imovel.LogradouroImovel;
                numero = AlvaraSanitarioCDL.ImovelUnidade.Imovel.NumeroImovel;
                bairro = AlvaraSanitarioCDL.ImovelUnidade.Imovel.BairroImovel;
                municipio = AlvaraSanitarioCDL.ImovelUnidade.Imovel.CidadeImovel;
            }
            else if (AlvaraSanitarioCDL.Pessoa.Logradouro != null)
            {
                logradouro = AlvaraSanitarioCDL.Pessoa.Logradouro;
                numero = AlvaraSanitarioCDL.Pessoa.Numero;
                bairro = AlvaraSanitarioCDL.Pessoa.Bairro;
                municipio = AlvaraSanitarioCDL.Pessoa.Municipio;
            }

            return new Endereco { Logradouro = logradouro, Numero = numero, Bairro = bairro, Municipio = municipio };
        }

        private class Endereco
        {
            public string Logradouro { get; set; }
            public string Numero { get; set; }
            public string Bairro { get; set; }
            public string Municipio { get; set; }
        }

        private void qrCode_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            qrCode.Text = "www.blumenau.sc.gov.br/cidadao/Pages/Visa/Peticoes/ConfirmaProcesso/ConfirmaProcesso.aspx?codigo=" + Convert.ToString(AlvaraSanitarioCDL.Hash);
        }
    }
}