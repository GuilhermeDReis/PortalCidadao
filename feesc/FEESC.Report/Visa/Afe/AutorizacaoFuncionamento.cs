using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;

namespace FEESC.Report.Visa.Afe
{
    public partial class AutorizacaoFuncionamento : DevExpress.XtraReports.UI.XtraReport
    {
        public VsAutorizacaoFuncionamentoCDL AutFuncionamento { get; set; }

        public AutorizacaoFuncionamento()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            bsAutorizacaoFuncionamento.DataSource = AutFuncionamento;

            string endereco = AutFuncionamento.Pessoa.EnderecoFisico;
            endereco += ", Nº " + AutFuncionamento.Pessoa.NumFisico;
            if (!string.IsNullOrEmpty(AutFuncionamento.Pessoa.ComplFisico))
                endereco += " - " + AutFuncionamento.Pessoa.ComplFisico;

            xrLabelEndereco.Text = endereco;

            string bairroMunUf = AutFuncionamento.Pessoa.BairroFisico;
            bairroMunUf += " / " + AutFuncionamento.Pessoa.MunicipioFisico;

            xrLabelBairroMunUf.Text = bairroMunUf;

            string cep = AutFuncionamento.Pessoa.CepFisico;
            if (!string.IsNullOrEmpty(AutFuncionamento.Pessoa.Telefone))
                cep += " / " + AutFuncionamento.Pessoa.Telefone;

            xrLabelCEP.Text = cep;

            xrLabelNrLicFunc.Text = AutFuncionamento.NrLicencaFunc + " / " + AutFuncionamento.DataLicencaFunc.ToString("dd/MM/yyyy");
            xrLabelAutEspecial.Text = AutFuncionamento.NrAutEspecial + " / " + AutFuncionamento.DataAutEspecial.ToString("dd/MM/yyyy");

            string selecionado = "( X )";
            switch (AutFuncionamento.TipoInspecao)
            {
                case EnumTipoInspecao.Inicial:
                    xrLabelTpInicial.Text = selecionado; break;
                case EnumTipoInspecao.Alteracoes:
                    xrLabelTpAlt.Text = selecionado; break;
                case EnumTipoInspecao.Sistematica:
                    xrLabelTpSis.Text = selecionado; break;
                case EnumTipoInspecao.Emergencial:
                    xrLabelEmerg.Text = selecionado; break;
            }
        }

        private void xrSubreport1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var relatRespTec = new AutFunRespTec();
            relatRespTec.ResponsaveisTecnicos = Singleton<VsAutFuncRespTecBLL>.Instance.RetornaResponsaveisTecnicosAutorizaocaFuncionamento(AutFuncionamento.Id);
            relatRespTec.GerarRelatorio();

            xrSubreport1.ReportSource = relatRespTec;
        }

        private void xrSubreport2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var relatAtos = new AutFunAtos();
            relatAtos.Atos = Singleton<VsAutFuncAtoBLL>.Instance.RetornaAtosAutorizacaoFuncionamento(AutFuncionamento.Id);
            relatAtos.GerarRelatorio();

            xrSubreport2.ReportSource = relatAtos;
        }

        private void xrSubreport3_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var relatEquipe = new AutFunEquipe();
            relatEquipe.Equipe = Singleton<VsAutFuncEquipeBLL>.Instance.RetornaEquipeAutorizacaoFuncionamento(AutFuncionamento.Id);
            relatEquipe.GerarRelatorio();

            xrSubreport3.ReportSource = relatEquipe;
        }
    }
}