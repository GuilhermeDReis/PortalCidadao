using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Construir.VISA
{
    public partial class VisaExigencias : DevExpress.XtraReports.UI.XtraReport
    {

        IList<CaObservacaoCDL> _listaExigencias;

        public IList<CaObservacaoCDL> ListaExigencias
        {
            get { return _listaExigencias; }
            set { _listaExigencias = value; }
        }


        public VisaExigencias()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            /*
            IList<CaObservacaoCDL> exigencias = Singleton<CaObservacaoBLL>.Instance.re4
                Singleton<CaObservacaoBLL>.Instance.RetornaObservacoesPorSecretariaTipoObservacao(
                    4, 
                    CartografiaConstantes.ConsultaConstruir, 
                    (int)CartografiaConstantes.TipoObservacao.Exigencias
                    );*/

            bindingSourceExigencias.DataSource = ListaExigencias;
        }

    }
}
