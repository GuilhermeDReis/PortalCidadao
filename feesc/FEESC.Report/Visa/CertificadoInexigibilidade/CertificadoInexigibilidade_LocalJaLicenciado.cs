using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.Globalization;
using System.Threading;

namespace FEESC.Report.Visa.CertificadoInexigibilidade
{
    public partial class CertificadoInexigibilidade_LocalJaLicenciado : DevExpress.XtraReports.UI.XtraReport
    {
        private VsCertificadoInexigibilidadeCDL _certificado;

        public VsCertificadoInexigibilidadeCDL Certificado
        {
            get { return _certificado; }
            set { _certificado = value; }
        }

        public CertificadoInexigibilidade_LocalJaLicenciado()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            LogradouroCDL logradouro = Singleton<LogradouroBLL>.Instance.SelectByKey(Certificado.Pessoa.IdLogradouroFisico);

            var dataVencimento = Certificado.AlvaraSanitario.DataValidade != null ? Certificado.AlvaraSanitario.DataValidade.Value.ToString("dd/MM/yyyy") : "";

            TextInfo ti = CultureInfo.CurrentCulture.TextInfo;
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@cmc", ti.ToTitleCase(Certificado.Pessoa.Cmc));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@razao_social", ti.ToTitleCase(Certificado.Pessoa.Nome));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@cnpj", ti.ToTitleCase(Certificado.Pessoa.CpfCnpj));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@logradouro", ti.ToTitleCase(logradouro.LogradouroTipo.Descricao + " " + logradouro.Descricao));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@bairro", ti.ToTitleCase(Certificado.Pessoa.BairroFisico));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@numero", ti.ToTitleCase(Certificado.Pessoa.NumFisico));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@nro_alvara", ti.ToTitleCase(Certificado.AlvaraSanitario.NroAlvaraAno));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@data_vencimento", ti.ToTitleCase(dataVencimento));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@atuante_razao_social", ti.ToTitleCase(Certificado.AlvaraSanitario.RazaoSocial));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@atuante_cnpj", ti.ToTitleCase(Certificado.AlvaraSanitario.Pessoa.CpfCnpjFormatado));
            txtConteudo.Rtf = txtConteudo.Rtf.Replace("@data_atual", DateTime.Now.ToString("dd 'de' ") + ti.ToTitleCase(DateTime.Now.ToString("MMMM")) + DateTime.Now.ToString(" 'de' yyyy"));
        }
    }
}