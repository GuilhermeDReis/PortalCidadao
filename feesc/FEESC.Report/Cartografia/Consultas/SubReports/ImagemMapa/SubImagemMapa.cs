using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.IO;

namespace FEESC.Report.Cartografia.Consultas.SubReports.ImagemMapa
{
    public partial class SubImagemMapa : DevExpress.XtraReports.UI.XtraReport
    {
        private byte[] _imagem;

        public byte[] Imagem
        {
            get { return _imagem; }
            set { _imagem = value; }
        }

        public SubImagemMapa()
        {
            InitializeComponent();
        }

        public void GeraRelatorio() {                        
            System.Drawing.Image newImage;
            MemoryStream ms = new MemoryStream(_imagem, 0, _imagem.Length);

            ms.Write(_imagem, 0, _imagem.Length);
            newImage = Image.FromStream(ms, true);            
            xrPbMapa.Image = newImage;
        }
    }
}
