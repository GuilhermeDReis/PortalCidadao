using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Secretaria;
using FEESC.Framework;
using FEESC.Model.BLL;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Regin
{
    public partial class subRegin : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;
        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subRegin()
        {
            InitializeComponent();
        }
        
        public void CarregarDados()
        {
            CaSefazCDL sefaz = _consultaViabilidade.Sefaz;

            lblAreaUtilizada.Text = Convert.ToString(sefaz.AreaUtilizada);
            lblEmpresa1.Text = sefaz.Empresa1;
            lblEmpresa2.Text = sefaz.Empresa2;
            lblEmpresa3.Text = sefaz.Empresa3;
            CaReginTipoEmpresaCDL tipoEmpresa = Singleton<CaReginTipoEmpresaBLL>.Instance.SelectByKey(sefaz.TipoEmpresa.Id);
            lblTipoEmpresa.Text = tipoEmpresa.Descricao;
            
            if(sefaz.TipoInscricao != null){
                CaReginTipoInscricaoCDL tipoInscricao = Singleton<CaReginTipoInscricaoBLL>.Instance.SelectByKey(sefaz.TipoInscricao);
                lblTipoInscricao.Text = tipoInscricao.Descricao;
                lblTipoInscricao.Visible = true;
                labelTipoInsc.Visible = true;
            }

            lblNumeroProcessoRegin.Text = _consultaViabilidade.Sefaz.NumeroProtocoloREGIN.ToString();
            subSociosResponsavel socios = new subSociosResponsavel();            
            socios.ConsultaViabilidade = _consultaViabilidade;
            socios.CarregarDados();
            srSocioResponsavel.ReportSource = socios;

           
        }
    }
}
