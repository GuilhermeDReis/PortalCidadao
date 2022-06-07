using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class BaixaRtAntigo : DevExpress.XtraReports.UI.XtraReport
    {
        public BaixaRtAntigo()
        {
            InitializeComponent();
        }

        AlvaraSanitarioCDL _alv = null;

        public AlvaraSanitarioCDL AlvaraSanitarioCDL
        {
            get { return _alv; }
            set { _alv = value; }
        }

        public ResponsavelTecnicoBaixaCDL ResponsavelTecnicoBaixaCDL;

        public void CarregarDados()
        {
            bsAlvara.DataSource = AlvaraSanitarioCDL;
            ResponsavelTecnicoBaixaCDL = Singleton<ResponsavelTecnicoBaixaBLL>.Instance.RetornaListaPorAlvara(AlvaraSanitarioCDL.Id)[0];
        }

        private void lbNumero_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alvara = (AlvaraSanitarioCDL)GetCurrentRow();
            lbNumero.Text = "Nroº " + ResponsavelTecnicoBaixaCDL.Id;
        }

        private void lbTextoPrinc_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alvara = (AlvaraSanitarioCDL)GetCurrentRow();
            string atividades = "";

            var listAtos = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAlvaraDoAlvara(alvara.Id);
            foreach (var ato in listAtos)
            {
                if (String.IsNullOrEmpty(atividades))
                    atividades = ato.Ato.Descricao;
                else
                    atividades += ", " + ato.Ato.Descricao;
            }
            string imovelStr = "";
            if (alvara.ImovelUnidade != null && alvara.ImovelUnidade.Imovel != null)
            {
                var imovel = alvara.ImovelUnidade.Imovel;
                imovelStr = imovel.LogradouroImovel;

                if (!string.IsNullOrEmpty(imovel.NumeroImovel))
                    imovelStr += ", Nº " + imovel.NumeroImovel;

                if (!string.IsNullOrEmpty(imovel.ComplementoImovel))
                    imovelStr += ", " + imovel.ComplementoImovel;

                if (!string.IsNullOrEmpty(imovel.BairroImovel))
                    imovelStr += " - Bairro: " + imovel.BairroImovel;

            }

            string texto = @"Certifica para os devidos fins, que em requerimento da parte de: " + ResponsavelTecnicoBaixaCDL.ResponsavelTecnico.Pessoa.Nome + @" da empresa: " + alvara.RazaoSocial + @" com atividade: " + atividades + @" localizada " + imovelStr + @". Encontra-se quites com esse Serviço de Fiscalização e que atende os requisitos da Lei Complementar Nr° 84/95 do Código de Saúde de Blumenau. Lei Federal Nr° 5991/73 e portaria Nr° 344/98 SVS/MS.";

            lbTextoPrinc.Text = texto;
        }

        private void lbData_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var data = DateTime.Now;
            lbData.Text = "Blumenau, " + String.Format("{0:dd/MM/yyyy}", data);
        }
    }
}
