using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Report.Cartografia.Consultas.Construir.TrechosLograouros
{
    public partial class GabaritoRua : DevExpress.XtraReports.UI.XtraReport
    {
        private int _idLogradouro;

        public int IdLogradouro
        {
            get { return _idLogradouro; }
            set { _idLogradouro = value; }
        }

        public GabaritoRua()
        {
            InitializeComponent();
        }

        public void GeraRelatorio() {
            bsGabarito.DataSource = Singleton<CaGabaritoRuaBLL>.Instance.RetornaGabaritoPorLogradouro(_idLogradouro);
        }
    }
}
