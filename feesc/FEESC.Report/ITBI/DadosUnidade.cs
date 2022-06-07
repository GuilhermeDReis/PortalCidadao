using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model;
using System.Data;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Model.CDL.ITBI;
using FEESC.Model.BLL.ITBI;

namespace FEESC.Report.ITBI
{
    public partial class DadosUnidade : DevExpress.XtraReports.UI.XtraReport
    {
        public DadosUnidade()
        {
            InitializeComponent();
        }

        public void CarregarDadosUnidade(IList<ViItbiUnidadeCDL> listaTransacao)
        {

         /*   IList<ViItbiUnidadeCDL> lista = new List<ViItbiUnidadeCDL>();
            foreach (var item in listaTransacao)
            {
                ViItbiUnidadeCDL dadosUnidade = Singleton<ViItbiUnidadesBLL>.Instance.SelectByKey(item.IdImovelUnidade);
                
                lista.Add(dadosUnidade);
            } */
            bsUnidades.DataSource = listaTransacao;
        }

    }
}
