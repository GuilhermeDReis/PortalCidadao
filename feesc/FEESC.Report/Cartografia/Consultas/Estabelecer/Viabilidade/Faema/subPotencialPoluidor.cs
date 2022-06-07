using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.BLL;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Faema
{
    public partial class subPotencialPoluidor : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaAtivFaemaCDL ativFaema;

        public CaConsultaAtivFaemaCDL AtivFaema
        {
            get { return ativFaema; }
            set { ativFaema = value; }
        }


        public subPotencialPoluidor()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                if (ativFaema != null)
                {
                    //IList<FmPotPoluidorConsemaCDL> listaP = Singleton<FmPotPoluidorConsemaBLL>.Instance.retornaPotencialPoluidorConsulta(ativFaema.Porte.Id, ativFaema.Consema.Id);
                    bsPotencialPoluidor.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
