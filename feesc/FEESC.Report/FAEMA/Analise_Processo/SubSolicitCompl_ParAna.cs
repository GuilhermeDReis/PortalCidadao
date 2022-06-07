using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using System.Collections.Generic;
using DevExpress.XtraPrinting;
using System.Linq;
using DevExpress.XtraRichEdit;

namespace FEESC.Report.FAEMA.Analise_Processo
{
    public partial class SubSolicitCompl_ParAna : DevExpress.XtraReports.UI.XtraReport
    {
        public SubSolicitCompl_ParAna()
        {
            InitializeComponent();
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

        public void PreencheTables(int idFmAnalise)
        {
            FmAnaliseProcessoCDL analiseProc = Singleton<FmAnaliseProcessoBLL>.Instance.SelectByKey(idFmAnalise);


            IList<GnDocProcessoCDL> listaGnDocProcesso = null;
            if (analiseProc.ProcessoSetor.Principal)
            {
                listaGnDocProcesso = Singleton<GnDocProcessoBLL>.Instance.GetNovasSolicitacoesByGnProcesso(analiseProc.GnProcesso.Id);
            }
            else
            {
                listaGnDocProcesso =
                    ConverterParaDocProcesso(Singleton<FmItemAnaliseBLL>.Instance.RetornaItemNovasSolicitacoes(idFmAnalise));
            }

            int cont = 1;
            if (listaGnDocProcesso != null)
            {
                foreach (GnDocProcessoCDL itemProcesso in listaGnDocProcesso)
                {
                    XRTableRow linha = new XRTableRow();
                    linha.SizeF = new SizeF(tblSolicitCompl.WidthF, tblSolicitCompl.HeightF);

                    for (int i = 0; i < tblSolicitCompl.Rows[0].Cells.Count; i++)
                    {
                        XRTableCell celula = GetCelulaGenerica();
                        celula.WordWrap = true;
                        linha.Cells.Add(celula);
                    }

                    linha.Cells[0].WidthF = cellNum.WidthF;
                    linha.Cells[0].Text = cont.ToString();
                    linha.Cells[0].TextAlignment = TextAlignment.MiddleCenter;

                    linha.Cells[1].Text = " " + itemProcesso.DescricaoDocumento;
                    linha.Cells[1].WidthF = Documento.WidthF;

                    XRTableRow linhaParecer = new XRTableRow();
                    linhaParecer.SizeF = tblSolicitCompl.SizeF;
                    linhaParecer.KeepTogether = false;

                    XRTableCell parecer = GetCelulaGenerica();
                    parecer.SizeF = linhaParecer.SizeF;
                    parecer.TextAlignment = TextAlignment.MiddleJustify;
                    parecer.Multiline = true;
                    parecer.Borders = BorderSide.Bottom | BorderSide.Left | BorderSide.Right;

                    //Este richtext será adicionado a celula para manter a formatação do texto do parecer do documento
                    XRRichText textoParecer = new XRRichText();
                    textoParecer.SizeF = parecer.SizeF;
                    textoParecer.Padding = new PaddingInfo((int)cellNum.WidthF, 10, 10, 10);
                    textoParecer.KeepTogether = false;
                    //Evento para colocar o tamanho da fonte do texto
                    textoParecer.BeforePrint += textoParecer_BeforePrint;

                    tblSolicitCompl.Rows.Add(linha);
                    if (itemProcesso.ParecerDocumento != null)
                    {
                        textoParecer.Rtf = itemProcesso.ParecerDocumento.Parecer;
                        parecer.Controls.Add(textoParecer);
                        linhaParecer.Cells.Add(parecer);
                        tblSolicitCompl.Rows.Add(linhaParecer);
                    }
                    else
                    {
                        FmItemAnaliseCDL itemAnalise = Singleton<FmItemAnaliseBLL>.Instance.GetItemByDocProcesso(itemProcesso.Id);
                        if (itemAnalise != null)
                        {
                            if (itemAnalise.GnDocProcessoOrigem != null)
                            {
                                GnDocProcessoCDL docIndeferido = itemAnalise.GnDocProcessoOrigem;
                                if (docIndeferido.ParecerDocumento != null && docIndeferido.Deferido.HasValue && docIndeferido.Deferido.Value.Equals('N'))
                                {
                                    textoParecer.Rtf = docIndeferido.ParecerDocumento.Parecer;
                                    parecer.Controls.Add(textoParecer);
                                    linhaParecer.Cells.Add(parecer);
                                    tblSolicitCompl.Rows.Add(linhaParecer);
                                }
                            }
                            //adicionar descrição do documento quando for solicitado portal somente
                            else if (itemAnalise.TipoItem.Equals('1') && !string.IsNullOrEmpty(itemAnalise.Descricao) &&
                                (!itemAnalise.GnDocProcesso.SolicitadoPortal && 
                                !itemAnalise.GnDocProcesso.Documento.Id.Equals(454)))
                            {
                                textoParecer.Rtf = itemAnalise.Descricao;
                                parecer.Controls.Add(textoParecer);
                                linhaParecer.Cells.Add(parecer);
                                tblSolicitCompl.Rows.Add(linhaParecer);
                            }
                        }
                    }
                    cont++;
                }
            }

            if (tblSolicitCompl.Rows.Count == 1)
            {
                XRTableRow linha = new XRTableRow();
                linha.SizeF = tblSolicitCompl.SizeF;

                XRTableCell celula = new XRTableCell();
                celula.Text = "Não contém documentos de complementações ou esclarecimentos";
                celula.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                celula.SizeF = tblSolicitCompl.SizeF;

                linha.Cells.Add(celula);

                tblSolicitCompl.Rows.Add(linha);
            }
        }

        void textoParecer_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            RichEditDocumentServer docServer = new RichEditDocumentServer();
            docServer.RtfText = (sender as XRRichText).Rtf;
            docServer.Document.DefaultCharacterProperties.FontSize = 10f;
            docServer.Document.DefaultCharacterProperties.FontName = "Bookman Old Style";
            (sender as XRRichText).Rtf = docServer.RtfText;
        }

        IList<GnDocProcessoCDL> ConverterParaDocProcesso(IList<FmItemAnaliseCDL> itensAnalise)
        {
            IList<GnDocProcessoCDL> result = new List<GnDocProcessoCDL>();
            if (itensAnalise != null)
            {
                itensAnalise.ToList().ForEach(item =>
                {
                    if (item.GnDocProcesso != null)
                    {
                        result.Add(item.GnDocProcesso);
                    }
                });
            }
            if (result.Count == 0)
            {
                return null;
            }
            return result;
        }
    }
}
