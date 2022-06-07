using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Framework.CDL;
using DevExpress.XtraPrinting;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;

namespace FEESC.Report.FAEMA.Documentacao
{
    public partial class ComprovanteEntregaDocumentacao : DevExpress.XtraReports.UI.XtraReport
    {

        GnProcessoCDL GnProcesso { get; set; }
        bool Fisico { get; set; }
        SisUsuarioCDL UsuarioLogado { get; set; }

        public ComprovanteEntregaDocumentacao()
        {
            InitializeComponent();
            this.BeforePrint += ComprovanteEntregaDocumentacao_BeforePrint;
        }

        void ComprovanteEntregaDocumentacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Parameters.Count != 3)
            {
                throw new Exception("Parâmetros insuficentes.");
            }

            GnProcesso = (GnProcessoCDL)Parameters[ParametroRelatorio.GnProcesso.ToString()].Value;
            Fisico = (bool)Parameters[ParametroRelatorio.Fisico.ToString()].Value;
            UsuarioLogado = (SisUsuarioCDL)Parameters[ParametroRelatorio.UsuarioLogado.ToString()].Value;

            if (GnProcesso != null)
            {
                lblCertifica.Text = "A FAEMA certifica que " + GnProcesso.Pessoa.Nome +
                                    " entregou os documentos " + (Fisico ? "físicos" : "virtuais") +
                                    " abaixo:";
                MontarTabelaDocumentos();
            }
            else
            {
                lblCertifica.Text = "Processo não encontrado!";
            }

            if (UsuarioLogado != null)
            {
                lblUsuarioLogado.Text = UsuarioLogado.Nome;
            }

            lblDataAtual.Text = "Blumenau, " + DateTime.Now.ToString("dd \\de MMMM \\de yyyy");

        }

        void MontarTabelaDocumentos()
        {
            int numDoc = 1;
            XRTableRow primeiraLinha = tblDocumentosEntregues.Rows.FirstRow;
            tblDocumentosEntregues.Rows.Clear();
            tblDocumentosEntregues.Rows.Add(primeiraLinha);
            IList<GnDocProcessoCDL> docProcesso = Singleton<GnDocProcessoBLL>.Instance.GetDocumentoByProcesso(GnProcesso.Id);
            if (docProcesso != null && docProcesso.Count > 0)
            {
                foreach (GnDocProcessoCDL doc in docProcesso)
                {
                    if (doc.Documento.Fisico != Fisico || doc.DataRecebimento == null)
                    {
                        continue;
                    }

                    XRTableRow linha = GetLinhaTabela();
                    XRTableCell numero = GetCelulaGenerica();
                    numero.SizeF = tbcNumero.SizeF;
                    numero.TextAlignment = TextAlignment.MiddleCenter;
                    numero.Text = numDoc.ToString();
                    numDoc++;

                    XRTableCell documento = GetCelulaGenerica();
                    documento.SizeF = tbcDocumento.SizeF;
                    documento.Padding = new PaddingInfo(5, 1, 1, 1);
                    documento.Text = doc.Documento.Descricao;

                    XRTableCell data = GetCelulaGenerica();
                    data.SizeF = tbcDataEntrega.SizeF;
                    data.TextAlignment = TextAlignment.MiddleCenter;
                    data.Text = doc.DataRecebimento.ToString();

                    linha.Cells.AddRange(new XRControl[] { numero, documento, data });
                    tblDocumentosEntregues.Rows.Add(linha);

                    if (!string.IsNullOrEmpty(doc.Observacao))
                    {
                        XRTableRow linhaObs = GetLinhaTabela();
                        XRTableCell obs = GetCelulaGenerica();
                        obs.SizeF = linhaObs.SizeF;
                        obs.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleJustify;

                        XRRichText rtObs = new XRRichText();
                        rtObs.SizeF = linhaObs.SizeF;
                        rtObs.Padding = new PaddingInfo(5, 1, 1, 1);
                        rtObs.Rtf = "Observação: " + doc.Observacao;
                        obs.Controls.Add(rtObs);

                        linhaObs.Cells.Add(obs);
                        tblDocumentosEntregues.Rows.Add(linhaObs);
                    }

                }
            }
            else
            {
                XRTableRow linha = GetLinhaTabela();
                XRTableCell celula = GetCelulaGenerica();
                celula.SizeF = linha.SizeF;
                celula.Text = "Nenhum documento encontrado";

                linha.Cells.Add(celula);
                tblDocumentosEntregues.Rows.Add(linha);
            }
        }


        XRTableRow GetLinhaTabela()
        {
            XRTableRow linha = new XRTableRow();
            linha.SizeF = tblDocumentosEntregues.SizeF;
            return linha;
        }

        XRTableCell GetCelulaGenerica()
        {
            XRTableCell celula = new XRTableCell();
            celula.TextAlignment = TextAlignment.MiddleLeft;
            celula.Borders = BorderSide.All;
            celula.BorderDashStyle = BorderDashStyle.Solid;
            celula.BorderColor = Color.Black;
            celula.Font = new Font("Bookman Old Style", 10f, FontStyle.Regular);
            return celula;
        }


    }

    public enum ParametroRelatorio
    {
        GnProcesso,
        Fisico,
        UsuarioLogado
    }
}
