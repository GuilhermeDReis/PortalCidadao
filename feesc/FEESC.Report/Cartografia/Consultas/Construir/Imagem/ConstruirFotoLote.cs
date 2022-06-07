using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.IO;

namespace FEESC.Report.Cartografia.Consultas.Construir.Imagem
{
    public partial class ConstruirFotoLote : DevExpress.XtraReports.UI.XtraReport
    {
        private byte[] _imagemMapa;

        public byte[] ImagemMapa
        {
            get { return _imagemMapa; }
            set { _imagemMapa = value; }
        }

        public ConstruirFotoLote()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            System.Drawing.Image newImage;
            if (_imagemMapa != null)
            {
                MemoryStream ms = new MemoryStream(_imagemMapa, 0, _imagemMapa.Length);

                ms.Write(_imagemMapa, 0, _imagemMapa.Length);
                newImage = Image.FromStream(ms, true);

                xrPbMapa.Image = newImage;
            }
        }
    }
}
