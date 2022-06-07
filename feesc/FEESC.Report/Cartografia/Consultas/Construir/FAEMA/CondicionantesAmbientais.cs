using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    public partial class CondicionantesAmbientais : DevExpress.XtraReports.UI.XtraReport
    {

        private IList<FmConsemaCDL> _listaConsema;

        //public IList<FmConsemaCDL> ListaConsema
        //{
        //    get { return _listaConsema; }
        //    set { _listaConsema = value; }
        //}

        private IList<CaObservacaoCDL> _observacoes;

        public IList<CaObservacaoCDL> Observacoes
        {
            get { return _observacoes; }
            set { _observacoes = value; }
        }        

        public CondicionantesAmbientais()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            ListaObservacoes();
        }

        private void ListaObservacoes()
        {
            if (Observacoes != null)
            {
                //bsCondicionantes.DataSource = Singleton<CaObservacaoBLL>.Instance.RetornaListaCondicionantes(_listaConsema);
                bsCondicionantes.DataSource = Observacoes;
            }
            else
                bsCondicionantes.DataSource = Singleton<CaObservacaoBLL>.Instance.RetornaCondicionantesGerais();
        }

        private void lblNumero_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lblNumero.Text = bsCondicionantes.IndexOf(this.GetCurrentRow()) + 1 + ".";
        }


    }
}
