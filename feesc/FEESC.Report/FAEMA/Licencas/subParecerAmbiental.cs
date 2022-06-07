using System;
using System.Linq;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using System.Collections.Generic;
using DevExpress.XtraRichEdit;
using System.IO;
using DevExpress.XtraRichEdit.API.Native;
using DevExpress.XtraPrinting;
using FEESC.Model.BLL;

namespace FEESC.Report.FAEMA.Licencas
{
    public partial class subParecerAmbiental : DevExpress.XtraReports.UI.XtraReport
    {
        public subParecerAmbiental()
        {
            InitializeComponent();
        }
        public XtraReport ParentReport { get; set; }

        public subParecerAmbiental(XtraReport parent)
        {
            InitializeComponent();
            ParentReport = parent;
        }

        public void CarregaSessoes(GnLicencaImovelCDL licenca)
        {
            this.PaperKind = ParentReport.PaperKind;
            this.Margins = ParentReport.Margins;
            IList<GnConteudoLicencaCDL> conteudo = Singleton<GnConteudoLicencaBLL>.Instance.SelectLicencaSessao(licenca);
            XRTable table = new XRTable();
            table.WidthF = (float)this.PageWidth - this.Margins.Right - this.Margins.Right - 5;
            //Detail.Controls.Add(table);

            int contSessao = 1;
            PointF posicaoAnterior = new PointF(1, 0);
            IList<GnAtivProcessoCDL> atividadesPrincipais =
                Singleton<GnAtivProcessoBLL>.Instance.GetAtividadesPrincipaisByProcesso(licenca.GnProcesso.Id);

            foreach (GnConteudoLicencaCDL c in conteudo)
            {
                XRRichText textoDesc = new XRRichText();
                if (string.IsNullOrEmpty(c.ConteudoClob))
                {
                    continue;
                }
                else if (c.ConteudoClob.Contains("rtf1"))
                {
                    textoDesc.Rtf = c.ConteudoClob;
                }
                else
                {
                    textoDesc.Html = c.ConteudoClob;
                }

                if (string.IsNullOrEmpty(textoDesc.Text))
                {
                    continue;
                }

                //XRTableRow linhaMestre = new XRTableRow();
                //linhaMestre.WidthF = table.WidthF - 50;
                //table.Rows.Add(linhaMestre);

                //XRTableCell celulaMestre = new XRTableCell();
                //celulaMestre.WidthF = linhaMestre.WidthF;
                //celulaMestre.HeightF = 50f;
                //celulaMestre.Font = new Font(new FontFamily("Bookman Old Style"), 10f, FontStyle.Bold);
                //linhaMestre.Cells.Add(celulaMestre);

                //XRTableRow linhaTexto = new XRTableRow();
                //linhaTexto.WidthF = table.WidthF - 50;
                //table.Rows.Add(linhaTexto);

                //XRTableCell celulaTexto = new XRTableCell();
                //celulaTexto.WidthF = linhaTexto.WidthF;
                //celulaTexto.WordWrap = true;
                //linhaTexto.Cells.Add(celulaTexto);

                XRLabel textoTitulo = new XRLabel();
                textoTitulo.WidthF = (float)this.PageWidth - this.Margins.Right - this.Margins.Right - 5;
                //celulaMestre.WidthF;
                textoTitulo.Font = new Font(new FontFamily("Bookman Old Style"), 10f, FontStyle.Bold);
                textoTitulo.LocationF = posicaoAnterior;
                Detail.Controls.Add(textoTitulo);

                textoDesc.WidthF = (float)this.PageWidth - this.Margins.Right - this.Margins.Right - 5;
                //celulaTexto.WidthF - 10;
                //celulaTexto.Controls.Add(textoDesc);
                Detail.Controls.Add(textoDesc);
                textoDesc.LocationF = new PointF(textoTitulo.LocationF.X, textoTitulo.LocationF.Y + 21);
                textoDesc.BeforePrint += textoDesc_BeforePrint;

                posicaoAnterior = new PointF(1, textoDesc.LocationF.Y + 23);

                if (licenca.TipoParecer.Id == (int)TipoParecer.LicenciamentoAmbiental)
                {
                    textoTitulo.Text = Singleton<GnLicencaImovelSessaoBLL>.Instance.SelectByKey(c.Sessao).Nome;
                    textoTitulo.Font = new Font(new FontFamily("Bookman Old Style"), 10f, FontStyle.Bold);
                    textoDesc.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
                    textoDesc.BorderWidth = 1f;
                    textoDesc.Borders = DevExpress.XtraPrinting.BorderSide.All;
                    if (contSessao.Equals(1) && atividadesPrincipais != null && atividadesPrincipais.Count > 0)
                    {
                        Detail.Controls.Add(new XRPageBreak() { LocationF = posicaoAnterior });
                    }
                    else if (contSessao.Equals(2) && (atividadesPrincipais == null || atividadesPrincipais.Count == 0))
                    {
                        Detail.Controls.Add(new XRPageBreak() { LocationF = posicaoAnterior });
                    }
                }
                else
                {
                    textoTitulo.Text = contSessao + ". " + Singleton<GnLicencaImovelSessaoBLL>.Instance.SelectByKey(c.Sessao).Nome;
                }

                contSessao++;

                textoDesc.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 3, 5);
            }
        }

        void textoDesc_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            RichEditDocumentServer docServer = new RichEditDocumentServer();
            docServer.RtfText = (sender as XRRichText).Rtf;

            //Espaçamento entre linhas e alinhamento de texto
            //ParagraphProperties pp = docServer.Document.BeginUpdateParagraphs(docServer.Document.Range);
            //pp.LineSpacingType = ParagraphLineSpacing.Multiple;
            //pp.LineSpacingMultiplier = 1.5f;
            ////pp.Alignment = ParagraphAlignment.Justify;
            //docServer.Document.EndUpdateParagraphs(pp);

            //Fonte e tamanho da fonte
            CharacterProperties cp = docServer.Document.BeginUpdateCharacters(docServer.Document.Range);
            cp.FontName = "Bookman Old Style";
            cp.FontSize = 10f;
            docServer.Document.EndUpdateCharacters(cp);

            //(sender as XRRichText).Html = string.Empty;
            (sender as XRRichText).Rtf = docServer.RtfText;
        }
    }
}
