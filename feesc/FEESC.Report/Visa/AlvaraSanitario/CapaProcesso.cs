using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.ERP;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class CapaProcesso : DevExpress.XtraReports.UI.XtraReport
    {
        public ProcessoCDL Processo { get; set; }

        public CapaProcesso()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            obsProcesso.DataSource = Processo;
        }

        private void lbData_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbData.Text = String.Format("{0:dd/MM/yyyy}", DateTime.Now);
        }

        private void lbAbertura_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            lbAbertura.Text = "Vigilância Sanitária " + proc.Numero + "/" + proc.Exercicio;
        }

        private void lbTelEmail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(proc.IdPessoa);
            var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);

            if (contador != null)
            {
                lbTelEmail.Text = contador.Telefone + "/" + contador.Email;
            }
        }

        private void lbSolicitante_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(proc.IdPessoa);
            var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);

            if (contador != null)
            {
                lbSolicitante.Text = contador.Nome;
            }
        }

        private void lbTipoProc_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();

            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(proc.Id);
            var licenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(proc.Id);

            if(alvara != null)
            {
                lbTipoProc.Text = "Alvará sanitário - " + alvara.TipoProcesso.Nome;
            }
            else if (licenca != null)
            {
                lbTipoProc.Text = "Licença de transporte - " + licenca.TipoProcesso.Nome;
            }
            else if (Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(proc.Id) != null)
            {
                lbTipoProc.Text = "Solicitação de segunda via";
            }
            else if (Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(proc.Id) != null)
            {
                lbTipoProc.Text = "Baixa de responsável técnico";
            }
            else if (Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(proc.Id) != null)
            {
                lbTipoProc.Text = "Inclusão de responsável técnico";
            }
        }

        private void lbSintese_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            lbSintese.Text = Singleton<ProtocoloConsultaERPBLL>.Instance.RetornaProtocoloPorChaveUnica((int)proc.ChaveErpProtocolo).Sintese;
        }

        private void lbRequerente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            var pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(proc.IdPessoa);
            lbRequerente.Text = pessoa.Nome + ", " + pessoa.EnderecoFisico;
        }

        private void lbCpf_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            var pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(proc.IdPessoa);
            lbCpf.Text = pessoa.CpfCnpjFormatado;
        }

        private void lbTelEmailReq_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var proc = (ProcessoCDL)GetCurrentRow();
            var pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(proc.IdPessoa);
            lbTelEmailReq.Text = pessoa.Telefone;
        }

        private void lbUltTram_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ;
        }

    }
}
