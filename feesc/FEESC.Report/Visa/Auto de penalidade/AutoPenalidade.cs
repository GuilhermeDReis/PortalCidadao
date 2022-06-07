using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Report.Visa.Auto_de_penalidade
{
    public partial class AutoPenalidade : DevExpress.XtraReports.UI.XtraReport
    {
        public VsAutoImposicaoPenalidadeCDL autoImp { get; set; }
        
        public void CarregaDados()
        {
            bsAutoImp.DataSource = autoImp;
        }

        public AutoPenalidade()
        {
            InitializeComponent();
        }

        private void lbEnderecoComp_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var auto = this.GetCurrentRow() as VsAutoImposicaoPenalidadeCDL;
            lbEnderecoComp.Text = Singleton<PessoaBLL>.Instance.MontaEndereco(auto.Pessoa);
        }

        public void DesmarcarTodos()
        {
            cbAdv.Checked = false;
            cbAlvara.Checked = false;
            cbApreencaoProd.Checked = false;
            cbCancAutoFunc.Checked = false;
            cbCancRegisProd.Checked = false;
            cbInterdicao.Checked = false;
            cbInterdicaoEstab.Checked = false;
            cbInutiliza.Checked = false;
            cbMulta.Checked = false;
            cbProduto.Checked = false;
            cbProibProg.Checked = false;
            cbSuspFabProd.Checked = false;
            cbSuspVend.Checked = false;
        }

        private void pAuto_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var auto = this.GetCurrentRow() as VsAutoImposicaoPenalidadeCDL;

            switch(auto.PenalidadeTipo.Codigo)
            {
                case 1: cbAdv.Checked = true;
                    break;
                case 2: cbMulta.Checked = true;
                    break;
                case 3: cbApreencaoProd.Checked = true;
                    break;
                case 4: cbInutiliza.Checked = true;
                    break;
                case 5: cbSuspFabProd.Checked = true;
                    break;
                case 6: cbInterdicao.Checked = true;
                    break;
                case 7: cbCancRegisProd.Checked = true;
                    break;
                case 8: cbSuspVend.Checked = true;
                    break;
                case 9: cbInterdicaoEstab.Checked = true;
                    break;
                case 10: cbInterdicaoEstab.Checked = true;
                    break;
                case 11: cbProibProg.Checked = true;
                    break;
                case 12: cbCancAutoFunc.Checked = true;
                    break;
                case 13: cbAlvara.Checked = true;
                    break;
            }
        }

        private void lbResp_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var auto = this.GetCurrentRow() as VsAutoImposicaoPenalidadeCDL;
            var viPessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(auto.Pessoa.Id);
            lbResp.Text = String.IsNullOrEmpty(viPessoa.NomeResponsavel) ? "" : viPessoa.NomeResponsavel;
        }

        private void lbAtividades_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var auto = this.GetCurrentRow() as VsAutoImposicaoPenalidadeCDL;
            var viPessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(auto.Pessoa.Id);
            if (viPessoa.AtividadesCNAE == null || viPessoa.AtividadesCNAE.Count == 0)
                return;
            string cnaes = "";
            foreach(var item in viPessoa.AtividadesCNAE)
            {
                cnaes += String.IsNullOrEmpty(cnaes) ? item.Descricao : ", " + item.Descricao;
            }
        }

        private void lbData_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbData.Text = "Blumenau, " + string.Format("{0:dd/MM/yyyy}", DateTime.Now);
        }

        private void lbNumero_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var auto = this.GetCurrentRow() as VsAutoImposicaoPenalidadeCDL;
            lbNumero.Text += auto.NumeroAutoInfracao;
        }

    }
}
