using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System.Collections.Generic;
using FEESC.Model.BLL.Visa;

namespace FEESC.Report.Visa.LicencaTransporte
{
    public partial class FormularioPeticaoLT : DevExpress.XtraReports.UI.XtraReport
    {
        public LicencaTransporteCDL LicencaTransporteCDL { get; set; }

        public FormularioPeticaoLT()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsLicencaTransporte.DataSource = LicencaTransporteCDL;
        }

        private void lbIECpf_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var lt = (LicencaTransporteCDL)GetCurrentRow();
            if (lt.Pessoa.Tipo == "PF" || lt.Pessoa.Tipo == "PFC")
                lbIECpf.Text = lt.Pessoa.CpfCnpj;
        }

        private void lbRep1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var lt = (LicencaTransporteCDL)GetCurrentRow();
            if (lt.Pessoa.Socios != null)
            {
                int cont = 1;
                foreach (ViPessoaTodasCDL socio in lt.Pessoa.Socios)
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
            var lt = (LicencaTransporteCDL)GetCurrentRow();

            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(lt.Pessoa.Id);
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
            var lt = (LicencaTransporteCDL)GetCurrentRow();
            switch (lt.TipoProcesso.Id)
            {
                case 2: cbAlvSan.Checked = true;
                    break;

                case 12: cbLicenTrans.Checked = true;
                    break;

                case 29: cbLicenTrans.Checked = true;
                    break;

                case 21: cbLicenTrans.Checked = true;
                    break;

                case 3: cbRevAlvSan.Checked = true;
                    break;

                case 10: cbBaxRespTec.Checked = true;
                    break;

                case 42: cbIncAlvSan.Checked = true;
                    break;

                case 7: cbBaxAlvSan.Checked = true;
                    break;
            }
        }

        private void xrPanel1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var lt = (LicencaTransporteCDL)GetCurrentRow();

            if (lt.TipoProcesso.Id == 2 || lt.TipoProcesso.Id == 3 || lt.TipoProcesso.Id == 12 || lt.TipoProcesso.Id == 29)
                cbConc.Checked = true;

            else if (lt.TipoProcesso.Id == 7 || lt.TipoProcesso.Id == 21)
                cbCancel.Checked = true;

            else if (lt.TipoProcesso.Id == 42 || lt.TipoProcesso.Id == 61 || lt.TipoProcesso.Id == 10)
                cbAlt.Checked = true;
        }

        private void lbEnd_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var lt = (LicencaTransporteCDL)GetCurrentRow();
            if (lt.Pessoa != null)
                lbEnd.Text = lt.Pessoa.EnderecoFisico.ObjLogradouro.LogradouroTipo + " " + lt.Pessoa.Logradouro;
        }

        private void lbEmailCont_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var lt = (LicencaTransporteCDL)GetCurrentRow();

            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(lt.Pessoa.Id);
            var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);

            if (contador != null)
            {
                lbEmailCont.Text = contador.Email;
            }
        }

        private void lbTelCont_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var lt = (LicencaTransporteCDL)GetCurrentRow();

            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(lt.Pessoa.Id);
            var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);

            if (contador != null)
            {
                lbTelCont.Text = contador.Telefone;
            }
        }

        private void lbRepCpf1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var lt = (LicencaTransporteCDL)GetCurrentRow();
            if (lt.Pessoa.Socios != null)
            {
                int cont = 1;
                foreach (ViPessoaTodasCDL socio in lt.Pessoa.Socios)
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
            var lt = (LicencaTransporteCDL)GetCurrentRow();
            if (lt.Pessoa.Tipo != "PF" && lt.Pessoa.Tipo != "PFC")
                lbIECNPJ.Text = lt.Pessoa.CpfCnpj;
        }

        private void xrLabel51_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var lt = (LicencaTransporteCDL)GetCurrentRow();
            var list = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtosAtivos(lt.Id);
            string atos = "";
            foreach(var item in list)
            {
                if(String.IsNullOrEmpty(atos))
                    atos = item.Descricao;
                else
                    atos = atos + ";" + item.Descricao;
            }
            xrLabel51.Text = atos;
        }
    }
}
