using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Web.Services.Description;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.IO;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Imovel
{
    public partial class subMapa : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        } 


        public subMapa()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            if (_consultaViabilidade.Mapa == null) return;

            System.Drawing.Image newImage; 
            MemoryStream ms = new MemoryStream(_consultaViabilidade.Mapa, 0, _consultaViabilidade.Mapa.Length);

            ms.Write(_consultaViabilidade.Mapa, 0, _consultaViabilidade.Mapa.Length);
            newImage = Image.FromStream(ms, true);
            xrPictureBox1.Image = newImage;
        }

    }
}
