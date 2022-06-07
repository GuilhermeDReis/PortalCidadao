using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class FormularioPeticaoBaixaRt : DevExpress.XtraReports.UI.XtraReport
    {
        VsAlvaraSanitBaixaRtCDL _alvPeticao = null;

        public VsAlvaraSanitBaixaRtCDL AlvaraSanitarioBaixa
        {
            get { return _alvPeticao; }
            set { _alvPeticao = value; }
        }

        public FormularioPeticaoBaixaRt()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            bsAlvaraPeticao.DataSource = AlvaraSanitarioBaixa;
        }

        private void lbIECpf_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvaraSanitBaixaRtCDL)GetCurrentRow();
            if (alv.AlvaraSanitario.Pessoa.Tipo == "PF" || alv.AlvaraSanitario.Pessoa.Tipo == "PFC")
                lbIECpf.Text = alv.AlvaraSanitario.Pessoa.CpfCnpj;
        }

        private void lbRep1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvaraSanitBaixaRtCDL)GetCurrentRow();

            if (alv.AlvaraSanitario.Pessoa.Socios != null)
            {
                int cont = 1;
                foreach (ViPessoaTodasCDL socio in alv.AlvaraSanitario.Pessoa.Socios)
                {
                    if (cont == 1)
                    {
                        lbRep1.Text = socio.Nome;
                        lbRepCpf1.Text = socio.CpfCnpj;
                    }
                    else if (cont == 2)
                    {
                        lbRep2.Text = socio.Nome;
                        lbRepCpf2.Text = socio.CpfCnpj;
                    }
                    else
                        break;
                    cont++;
                }
            }
        }

        private void lbContabilidade_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvaraSanitBaixaRtCDL)GetCurrentRow();


            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alv.AlvaraSanitario.Pessoa.Id);
            var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
            
            if (contador != null)
            {
                lbContabilidade.Text = contador.Nome;
            }
        }

        private void lbData_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var data = DateTime.Now;
            lbData.Text = String.Format("{0:dd/MM/yyyy}", data);
        }

        private void xrPanel2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            cbBaxRespTec.Checked = true;
        }

        private void xrPanel1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            cbAlt.Checked = true;
        }

        private void srSubForm_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvaraSanitBaixaRtCDL)GetCurrentRow();

            SubFormPeticao responsaveis = new SubFormPeticao();
            var listResps = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosResponsaveis(alv.Id);
            if (listResps != null)
            {
                List<ResponsavelTecnicoCDL> lista = new List<ResponsavelTecnicoCDL>();
                foreach (var item in listResps)
                {
                    lista.Add(item.ResponsavelTecnico);
                }
                responsaveis.ListaRespTec = lista;
                responsaveis.CarregarDados();
                srSubForm.ReportSource = responsaveis;
            }

        }

        private void lbEnd_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvaraSanitBaixaRtCDL)GetCurrentRow();

            if (alv.AlvaraSanitario.ImovelUnidade != null && alv.AlvaraSanitario.ImovelUnidade.Imovel != null)
                lbEnd.Text = alv.AlvaraSanitario.ImovelUnidade.Imovel.DescricaoLogradouroTipo + " " + alv.AlvaraSanitario.ImovelUnidade.Imovel.LogradouroImovel;
        }

        private void lbEmailCont_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvaraSanitBaixaRtCDL)GetCurrentRow();


            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alv.AlvaraSanitario.Pessoa.Id);
            var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);

            if (contador != null)
            {
                lbEmailCont.Text = contador.Email;
            }
        }

        private void lbTelCont_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvaraSanitBaixaRtCDL)GetCurrentRow();


            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alv.AlvaraSanitario.Pessoa.Id);
            var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);

            if (contador != null)
            {
                lbTelCont.Text = contador.Telefone;
            }
        }

        private void lbRepCpf1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvaraSanitBaixaRtCDL)GetCurrentRow();

            if (alv.AlvaraSanitario.Pessoa.Socios != null)
            {
                int cont = 1;
                foreach (ViPessoaTodasCDL socio in alv.AlvaraSanitario.Pessoa.Socios)
                {
                    if (cont == 1)
                    {
                        lbRepCpf1.Text = socio.CpfCnpj;
                    }
                    else
                        break;
                    cont++;
                }
            }
        }

        private void lbIECNPJ_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (VsAlvaraSanitBaixaRtCDL)GetCurrentRow();

            if (alv.AlvaraSanitario.Pessoa.Tipo != "PF" && alv.AlvaraSanitario.Pessoa.Tipo != "PFC")
                lbIECNPJ.Text = alv.AlvaraSanitario.Pessoa.CpfCnpj;
        }
    }
}
