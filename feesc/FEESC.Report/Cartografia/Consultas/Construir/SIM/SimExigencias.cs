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
    public partial class SimExigencias : DevExpress.XtraReports.UI.XtraReport
    {
        public SimExigencias()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            IList<CaObservacaoCDL> exigencias =
                Singleton<CaObservacaoBLL>.Instance.RetornaObservacoesPorSecretariaTipoObservacao(
                    14, 
                    CartografiaConstantes.ConsultaConstruir, 
                    (int)CartografiaConstantes.TipoObservacao.TipoObsExigencias
                    );

            bindingSourceExigencias.DataSource = exigencias;
        }

    }
}
