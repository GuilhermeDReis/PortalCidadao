using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL;
using FEESC.Framework;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Secretaria;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Regin
{
    public partial class subSociosResponsavel : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;
        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subSociosResponsavel()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            CaSefazCDL sefaz = _consultaViabilidade.Sefaz;
            IList<CaReginSocioCDL> listaSocios = Singleton<CaReginSocioBLL>.Instance.RetornaListaSocios(sefaz.Id);
            bsRegin.DataSource = listaSocios;
        }
    }
}
