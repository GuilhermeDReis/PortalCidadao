using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.DadosRequerenteContador
{
    public partial class subContador : DevExpress.XtraReports.UI.XtraReport
    {

        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subContador()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            if (_consultaViabilidade.Sefaz.IdSolicitante > 0)
            {


                ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(_consultaViabilidade.Sefaz.IdSolicitante);
                if (pessoa != null)
                {
                    lblNomeRequerente.Text = pessoa.Nome;
                    lblCPFCNPJ.Text = pessoa.CpfCnpj;
                    lblCMC.Text = pessoa.Cmc;
                    lblRG.Text = pessoa.Rg;
                    lblTelefone.Text = pessoa.Telefone;
                    lblNumero.Text = pessoa.NumFisico;
                    lblMunicipio.Text = pessoa.MunicipioFisico;
                    lblLogradouro.Text = pessoa.LogradouroFisico;
                    lblBairro.Text = pessoa.BairroFisico;
                    lblCEP.Text = pessoa.CepFisico;
                    lblEmail.Text = pessoa.Email;
                    lblEmailConsulta.Text = _consultaViabilidade.Sefaz.Email;
                }
            }
            else
                this.Visible = false;
        }

    }
}
