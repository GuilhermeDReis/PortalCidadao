using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Faema;
using FEESC.Framework;
using System.Collections.Generic;
using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Native;

namespace FEESC.Report.FAEMA.Analise_Processo
{
    public partial class SubDocAnalisados : DevExpress.XtraReports.UI.XtraReport
    {
        public SubDocAnalisados()
        {
            InitializeComponent();
        }

        int numeroDocs = 1;

        public void PreencheTableDocDAnalisados(int idFmAnalise)
        {
            IList<GnDocProcessoCDL> listaDocs = Singleton<GnDocProcessoBLL>.Instance.GetDocProcessoAnaliseDeferido(idFmAnalise);

            tblDocDigitais.Borders = DevExpress.XtraPrinting.BorderSide.All;

            foreach (GnDocProcessoCDL doc in listaDocs)
            {
                AdicionarLinhaDocumentoAnalisado(doc);
            }

            //listaDocs = Singleton<GnDocProcessoBLL>.Instance.GetDocumentacaoPendenteAnalise(idFmAnalise);
            //if (listaDocs != null)
            //{
            //    numeroDocs = 1;
            //    foreach (GnDocProcessoCDL doc in listaDocs)
            //    {
            //        AdicionarLinhaDocumentoPendente(doc);
            //    }
            //}

            if (tblDocDigitais.Rows.Count == 1)
            {
                XRTableRow linha = new XRTableRow();
                XRTableCell celula = new XRTableCell();

                celula.Text = "Não contém documentos";
                celula.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

                linha.Cells.Add(celula);
                linha.WidthF = tblDocDigitais.WidthF;
                linha.HeightF = tblDocDigitais.HeightF;
                tblDocDigitais.Rows.Add(linha);
            }
        }

        private XRTableCell GetCelulaGenerica()
        {
            XRTableCell celulaGenerica = new XRTableCell();
            celulaGenerica.Borders = BorderSide.All;
            celulaGenerica.BorderColor = Color.Black;
            celulaGenerica.WordWrap = true;
            celulaGenerica.Font = new Font("Bookman Old Style", 10f, FontStyle.Regular);
            return celulaGenerica;
        }

        private void AdicionarLinhaDocumentoAnalisado(GnDocProcessoCDL documento)
        {
            XRTableRow linha = new XRTableRow();
            linha.SizeF = tblDocDigitais.SizeF;

            XRTableCell numeroDoc = GetCelulaGenerica();
            numeroDoc.TextAlignment = TextAlignment.MiddleCenter;
            numeroDoc.SizeF = tbcNumDocDig.SizeF;
            numeroDoc.Text = numeroDocs.ToString();

            XRTableCell descricaoDoc = GetCelulaGenerica();
            descricaoDoc.TextAlignment = TextAlignment.MiddleLeft;
            descricaoDoc.Padding = new PaddingInfo(10, 10, 10, 10);
            descricaoDoc.SizeF = Documento.SizeF;
            descricaoDoc.Text = documento.DescricaoDocumento;

            //XRTableCell deferido = GetCelulaGenerica();
            //deferido.TextAlignment = TextAlignment.MiddleCenter;
            //deferido.SizeF = Deferido.SizeF;
            //deferido.Text = documento.Deferido == null ? "Não" : char.ToUpper((char)documento.Deferido).Equals('S') ? "Sim" : "Não";


            linha.Cells.AddRange(new XRControl[] { numeroDoc, descricaoDoc });

            tblDocDigitais.Rows.Add(linha);

            if (documento.ParecerDocumento.Parecer != null)
            {
                XRTableRow linhaParecer = new XRTableRow();
                linhaParecer.SizeF = tblDocDigitais.SizeF;

                XRTableCell parecer = GetCelulaGenerica();
                parecer.SizeF = linhaParecer.SizeF;
                parecer.WordWrap = false;
                parecer.TextAlignment = TextAlignment.MiddleJustify;
                parecer.Borders = BorderSide.Bottom | BorderSide.Left | BorderSide.Right;

                //Este richtext será adicionado a celula para manter a formatação do texto do parecer do documento
                XRRichText textoParecer = new XRRichText();
                textoParecer.SizeF = parecer.SizeF;
                textoParecer.Padding = new PaddingInfo((int)numeroDoc.WidthF + 10, 10, 10, 10);
                textoParecer.Rtf = documento.ParecerDocumento.Parecer;
                textoParecer.BeforePrint += textoParecer_BeforePrint;
                parecer.Controls.Add(textoParecer);
                linhaParecer.Cells.Add(parecer);
                tblDocDigitais.Rows.Add(linhaParecer);
            }
            numeroDocs++;
        }

        void textoParecer_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            RichEditDocumentServer docServer = new RichEditDocumentServer();
            docServer.RtfText = (sender as XRRichText).Rtf;
            docServer.Document.DefaultCharacterProperties.FontSize = 10f;
            docServer.Document.DefaultCharacterProperties.FontName = "Bookman Old Style";
            (sender as XRRichText).Rtf = docServer.RtfText;
        }
    }
}
