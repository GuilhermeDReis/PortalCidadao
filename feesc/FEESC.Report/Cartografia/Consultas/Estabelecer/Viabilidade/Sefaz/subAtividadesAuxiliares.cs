using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz
{
    public partial class subAtividadesAuxiliares : DevExpress.XtraReports.UI.XtraReport
    {
        IList<AtividadeCnaeAuxiliarCDL> listaAtividadesAuxiliares;

        public IList<AtividadeCnaeAuxiliarCDL> ListaAtividadesAuxiliares
        {
            get { return listaAtividadesAuxiliares; }
            set { listaAtividadesAuxiliares = value; }
        }

        public subAtividadesAuxiliares()
        {
            InitializeComponent();
        }


        public void CarregaDados()
        {
            bsAtividadesAuxiliares.DataSource = listaAtividadesAuxiliares;

        }
    }
}
