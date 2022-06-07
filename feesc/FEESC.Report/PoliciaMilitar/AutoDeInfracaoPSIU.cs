using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.PoliciaMilitar;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Report.PoliciaMilitar
{
    public partial class AutoDeInfracaoPSIU : DevExpress.XtraReports.UI.XtraReport
    {
        //Inicializa os componentes
        public AutoDeInfracaoPSIU()
        {
            InitializeComponent();
        }

        //Seta a CDL usada no relatório
        public PmPsiuAutoConstatacaoCDL PmPsiuAutoConstatacaoCDL { get; set; }

        //Seta os valores do BidingSource
        public void GerarRelatorio()
        {
            bsPmPsiuAutoInfracao.DataSource = PmPsiuAutoConstatacaoCDL;
        }

        //Carrega o RG da pessoa física/contribuinte_física
        private void lbRG_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var constatacao = (PmPsiuAutoConstatacaoCDL)GetCurrentRow();

            //PessoaTipo - 1 = Pessoa Física
            //PessoaTipo - 3 = Pessoa Física Contribuinte
            if (constatacao.Pessoa.PessoaTipo == 1)
            {
                var pessoa = Singleton<PessoaPfBLL>.Instance.SelectByKey(constatacao.Pessoa.Id);
                lbRG.Text = pessoa.Rg;
            }
            else if (constatacao.Pessoa.PessoaTipo == 3)
            {
                var pessoa = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(constatacao.Pessoa.Id);
                lbRG.Text = pessoa.Rg;
            }
            else
                lbRG.Text = "";
        }

        private void lbDataAtual_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var dia = DateTime.Today.ToString("dd");
            var mes = DateTime.Today.ToString("MMMM");
            var ano = DateTime.Today.ToString("yyyy");

            lbDataAtual.Text = "Blumenau, " + dia + " de " + mes + " de " + ano + ".";
        }

        /*Carrega o dia atual
        private void lbDiaAtual_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbDiaAtual.Text = DateTime.Today.ToString("dd");
        }

        //Carrega o mês atual
        private void lbMesAtual_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbMesAtual.Text = DateTime.Today.ToString("MMMM");
        }

        //Carrega o ano atual
        private void lbAnoAtual_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbAnoAtual.Text = DateTime.Today.ToString("yyyy");
        }*/

        private void lbOrgaoAutuadorLB_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            string orgaoAutuaStr = PmPsiuAutoConstatacaoCDL.OrgaoAutuador.ToString();

            if (orgaoAutuaStr.Equals("BPM10"))
            {
                lbOrgaoAutuaBPM.Text = "( X )";
                lbOrgaoAutuaPMB.Text = "(   )"; 
            }
            else
            {
                lbOrgaoAutuaPMB.Text = "( X )";
                lbOrgaoAutuaBPM.Text = "(   )"; 
            }
        }

        private void lbInfracaoCometida_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (PmPsiuAutoConstatacaoCDL.Placa != null 
                || PmPsiuAutoConstatacaoCDL.Renavam != null 
                || PmPsiuAutoConstatacaoCDL.MarcaVeiculo != null 
                || PmPsiuAutoConstatacaoCDL.ModeloVeiculo != null)
            {
                lbInfracaoImovel.Text = "(   )";
                lbInfracaoVeiculo.Text = "( X )";
            }
            else
            {
                lbInfracaoVeiculo.Text = "(   )";
                lbInfracaoImovel.Text = "( X )";
            }
        }

        private void lbMedicao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (PmPsiuAutoConstatacaoCDL.RealizadaMedicaoLocal.Equals(true))
            {
                lbMedicaoSim.Text = "( X )";
                lbMedicaoNao.Text = "(   )";
            }
            else
            {
                lbMedicaoSim.Text = "(   )";
                lbMedicaoNao.Text = "( X )";
            }
        }

        private void lbEndereco_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var autoConst = PmPsiuAutoConstatacaoCDL;
            int idEndereco = autoConst.Endereco.Id;

            EnderecoCDL endereco = Singleton<EnderecoBLL>.Instance.SelectByKey(idEndereco);

            if (endereco.Logradouro != null)
            {
                lbEnderecoPessoa.Text = (endereco.Logradouro.LogradouroTipo.Descricao + " " + endereco.Logradouro.Descricao);
            }
            else
            {
                lbEnderecoPessoa.Text = (endereco.DescLogradouro);
            }
            lbNumeroPessoa.Text = endereco.Numero;

            if (!String.IsNullOrEmpty(endereco.Complemento))
            {
                lbComplementoPessoa.Text = endereco.Complemento;
            }

            if (endereco.Bairro != null)
                lbBairroPessoa.Text = endereco.Bairro.Descricao;
            else
                lbBairroPessoa.Text = endereco.DescBairro;

            lbCEPPessoa.Text = Convert.ToUInt64(endereco.Cep).ToString(@"00000\-000");
        }

        private void xrLabel32_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (xrLabel32.Text != "")
            {
                xrLabel32.Text = Convert.ToUInt64(xrLabel32.Text).ToString(@"000\.000\.000\-00");
            }
        }

        private void xrLabel59_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (xrLabel59.Text != "")
            {
                xrLabel59.Text = Convert.ToUInt64(xrLabel59.Text).ToString(@"00000\-000");
            }
        }

        private void xrLabel84_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (xrLabel84.Text != "")
            {
                xrLabel84.Text = Convert.ToUInt64(xrLabel84.Text).ToString(@"000\.000\.000\-00");
            }
        }

        private void xrLabel87_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (xrLabel87.Text != "")
            {
                xrLabel87.Text = Convert.ToUInt64(xrLabel87.Text).ToString(@"000\.000\.000\-00");
            }
        }

        private void xrLabel105_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (xrLabel105.Text != "")
            {
                xrLabel105.Text = Convert.ToUInt64(xrLabel105.Text).ToString(@"000\.000\.000\-00");
            }
        }

        private void lbHoraInfracao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbHoraInfracao.Text = Convert.ToDateTime(PmPsiuAutoConstatacaoCDL.Data).ToString("HH:mm");
        }

    }
}
