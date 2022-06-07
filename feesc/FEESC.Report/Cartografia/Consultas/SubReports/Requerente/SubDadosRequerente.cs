using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using FEESC.Model.CDL.Cartografia.Consultas.Lotear;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.SubReports.Requerente
{
    public partial class SubDadosRequerente : DevExpress.XtraReports.UI.XtraReport
    {
        public ConsultaCDL Consulta { get; set; }

        public SubDadosRequerente()
        {
            InitializeComponent();
        }

        public void geraRelatorio()
        {
            ViPessoaPfPjSiatuCDL pessoa;
            ViPessoaPfPjSiatuCDL pessoaResp;
            if (Consulta is CaConsultaLotearCDL)
            {
                if (((CaConsultaLotearCDL)Consulta).IdPessoa > 0)
                {
                    pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(((CaConsultaLotearCDL)Consulta).IdPessoa);
                    txtNomeReq.Text = pessoa.Nome;
                    txtCpfCnpjreq.Text = pessoa.CpfCnpj;
                }
                else {
                    lbCpfCnpjReq.Visible = false;
                    lbnomeReq.Visible = false;
                    lbreq.Visible = false;
                }

                if (((CaConsultaLotearCDL)Consulta).IdPessoaContador > 0)
                {
                    pessoaResp = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(((CaConsultaLotearCDL)Consulta).IdPessoaContador);
                    txtNomeResp.Text = pessoaResp.Nome;
                    txtCpfCnpjResp.Text = pessoaResp.CpfCnpj;
                }
                else
                {
                    lbResp.Visible = false;
                    lbResponsavel.Visible = false;
                    lbCpfCnpjResponsavel.Visible = false;
                }
            }
        }
    }
}
