using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz
{
    public partial class subCnaesLayers : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subCnaesLayers()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            IList<CaAtividadeLayerCDL> listaAtividades = Singleton<CaAtividadeLayerBLL>.Instance.ListaAtividadesCnae(_consultaViabilidade.Sefaz.CnaeSelecionados);

            if (listaAtividades != null)
            {
                if (listaAtividades.Count > 0)
                    bsCnaesLayers.DataSource = listaAtividades;
                else
                    this.Visible = false;
            }else
                this.Visible = false;
        }

    }
}
