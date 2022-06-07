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
    public partial class BaixaRt : DevExpress.XtraReports.UI.XtraReport
    {
        public BaixaRt()
        {
            InitializeComponent();
        }

         VsAlvsanRespTecBaixaCDL _alvBaixaRt = null;

         public VsAlvsanRespTecBaixaCDL AlvaraSanitarioBaixaRt
        {
            get { return _alvBaixaRt; }
            set { _alvBaixaRt = value; }
        }

        public void CarregarDados()
        {
            bsBaixa.DataSource = AlvaraSanitarioBaixaRt;
        }

        private void lbNumero_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alvBaixa = (VsAlvsanRespTecBaixaCDL)GetCurrentRow();
            lbNumero.Text = "Nroº " + alvBaixa.AlvaraSanitBaixaRt.Numero;
        }

        private void lbTextoPrinc_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alvBaixa = (VsAlvsanRespTecBaixaCDL)GetCurrentRow();
            string atividades = "";

            var listAtos = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAlvaraDoAlvara(alvBaixa.AlvaraSanitBaixaRt.AlvaraSanitario.Id);
            foreach (var ato in listAtos)
            {
                if (String.IsNullOrEmpty(atividades))
                    atividades = ato.Ato.Descricao;
                else
                    atividades += ", " + ato.Ato.Descricao;
            }
            string imovelStr = "";
            if (alvBaixa.AlvaraSanitBaixaRt.AlvaraSanitario.ImovelUnidade != null && alvBaixa.AlvaraSanitBaixaRt.AlvaraSanitario.ImovelUnidade.Imovel != null)
            {
                var imovel = alvBaixa.AlvaraSanitBaixaRt.AlvaraSanitario.ImovelUnidade.Imovel;
                imovelStr = imovel.LogradouroImovel;

                if (!string.IsNullOrEmpty(imovel.NumeroImovel))
                    imovelStr += ", Nº " + imovel.NumeroImovel;

                if (!string.IsNullOrEmpty(imovel.ComplementoImovel))
                    imovelStr += ", " + imovel.ComplementoImovel;

                if (!string.IsNullOrEmpty(imovel.BairroImovel))
                    imovelStr += " - Bairro: " + imovel.BairroImovel;

            }

            string texto = @"Certifica para os devidos fins, que em requerimento da parte de: " + alvBaixa.ResponsavelTecnico.Pessoa.Nome + @" da empresa: " + alvBaixa.AlvaraSanitBaixaRt.AlvaraSanitario.RazaoSocial + @" com atividade: " + atividades + @" localizada " + imovelStr + @". Encontra-se quites com esse Serviço de Fiscalização e que atende os requisitos da Lei Complementar Nr° 84/95 do Código de Saúde de Blumenau. Lei Federal Nr° 5991/73 e portaria Nr° 344/98 SVS/MS.";

            lbTextoPrinc.Text = texto;
        }

        private void lbData_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var data = DateTime.Now;
            lbData.Text = "Blumenau, " + String.Format("{0:dd/MM/yyyy}", data);
        }

        private void qrCode_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            qrCode.Text = "www.blumenau.sc.gov.br/cidadao/Pages/Visa/Peticoes/ConfirmaProcesso/ConfirmaProcesso.aspx?codigo=" + AlvaraSanitarioBaixaRt.AlvaraSanitBaixaRt.Hash;
        }
    }
}
