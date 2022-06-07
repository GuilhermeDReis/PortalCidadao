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
    public partial class FormularioPeticao : DevExpress.XtraReports.UI.XtraReport
    {
        AlvaraSanitarioCDL _alvPeticao = null;
        enumTipoProcessoVisa _tpProc;

        public AlvaraSanitarioCDL AlvaraSanitario
        {
            get { return _alvPeticao; }
            set { _alvPeticao = value; }
        }

        public enumTipoProcessoVisa TipoProcesso
        {
            get { return _tpProc; }
            set { _tpProc = value; }
        }

        public FormularioPeticao()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            bsAlvaraPeticao.DataSource = AlvaraSanitario;
        }

        private void lbIECpf_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();
            if (alv.Pessoa.Tipo == "PF" || alv.Pessoa.Tipo == "PFC")
                lbIECpf.Text = alv.Pessoa.CpfCnpj;
        }

        private void lbRep1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();
            if (alv.Pessoa.Socios != null)
            {
                int cont = 1;
                foreach (ViPessoaTodasCDL socio in alv.Pessoa.Socios)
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
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();

            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alv.Pessoa.Id);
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
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();
            switch ((int)TipoProcesso)
            {
                case 2: cbAlvSan.Checked = true;
                    break;

                case 3: cbRevAlvSan.Checked = true;
                    break;

                case 10: cbBaxRespTec.Checked = true;
                    break;

                case 42: cbIncAlvSan.Checked = true;
                    break;

                case 7: cbBaxAlvSan.Checked = true;
                    break;

                case 61: cbAlteracaoAtiv.Checked = true;
                    break;
            }
        }

        private void xrPanel1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();

            if ((int)TipoProcesso == 2 || (int)TipoProcesso == 3)
                cbConc.Checked = true;

            else if ((int)TipoProcesso == 7)
                cbCancel.Checked = true;

            else if ((int)TipoProcesso == 42 || (int)TipoProcesso == 61 || (int)TipoProcesso == 10)
                cbAlt.Checked = true;
        }

        private void srSubForm_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();

            SubFormPeticao responsaveis = new SubFormPeticao();
            var listResps = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RetornaTecnicosPorAlvara(alv.Id);
            if (listResps != null)
            {
                List<ResponsavelTecnicoCDL> lista = new List<ResponsavelTecnicoCDL>();
                foreach (var item in listResps)
                {
                    if (!lista.Contains(item.ResponsavelTecnico))
                        lista.Add(item.ResponsavelTecnico);
                }
                responsaveis.ListaRespTec = lista;
                responsaveis.CarregarDados();
                srSubForm.ReportSource = responsaveis;
            }

        }

        private void lbEnd_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();
            if (alv.ImovelUnidade != null && alv.ImovelUnidade.Imovel != null)
                lbEnd.Text = alv.ImovelUnidade.Imovel.DescricaoLogradouroTipo + " " + alv.ImovelUnidade.Imovel.LogradouroImovel;
        }

        private void lbEmailCont_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();

            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alv.Pessoa.Id);
            var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);

            if (contador != null)
            {
                lbEmailCont.Text = contador.Email;
            }
        }

        private void lbTelCont_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();

            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alv.Pessoa.Id);
            var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);

            if (contador != null)
            {
                lbTelCont.Text = contador.Telefone;
            }
        }

        private void lbRepCpf1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();
            if (alv.Pessoa.Socios != null)
            {
                int cont = 1;
                foreach (ViPessoaTodasCDL socio in alv.Pessoa.Socios)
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
            var alv = (AlvaraSanitarioCDL)GetCurrentRow();
            if (alv.Pessoa.Tipo != "PF" && alv.Pessoa.Tipo != "PFC")
                lbIECNPJ.Text = alv.Pessoa.CpfCnpj;
        }

        private void txtAtos_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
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
            if((int)TipoProcesso == 61)
            {
                var inc = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaUltInclusaoAtivaPorProcessoOriginal(alv.Processo.Id);
                var listAtosInc = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inc.Id);
                foreach (var item in listAtosInc)
                {
                    text += ", " + item.Ato.Descricao;
                }
            }
            txtAtos.Text = text;
        }
    }
}
