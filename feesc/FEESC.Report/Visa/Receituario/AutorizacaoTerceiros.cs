using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;

namespace FEESC.Report.Visa.Receituario
{
    public partial class AutorizacaoTerceiros : DevExpress.XtraReports.UI.XtraReport
    {
        private int _idPostoSaudeColaborador;

        public int IdPostoSaudeColaborador
        {
            get { return _idPostoSaudeColaborador; }
            set { _idPostoSaudeColaborador = value; }
        }

        public AutorizacaoTerceiros()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            VsPostoSaudeColaboradorCDL colaborador =
                Singleton<VsPostoSaudeColaboradorBLL>.Instance.SelectByKey(IdPostoSaudeColaborador);

            lblConteudo.Text =
                string.Format(
                    lblConteudo.Text,
                    colaborador.Pessoa.Nome,
                    colaborador.Pessoa.CpfCnpj,
                    colaborador.Pessoa.Rg,
                    colaborador.Matricula,
                    colaborador.PessoaPostoSaude.Nome,
                    colaborador.PessoaPostoSaude.CpfCnpj,
                    colaborador.PessoaPostoSaude.Cmc
                );

            lblData.Text =
                string.Format(
                    lblData.Text,
                    DateTime.Now.Day,
                    string.Format("{0:MMMM}", DateTime.Now),
                    DateTime.Now.Year
                );
        }

    }
}
