using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using DevExpress.XtraPrinting;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Framework;

namespace FEESC.Report.FAEMA.Documentacao
{
    public partial class RelacaoDocumentosProcesso : DevExpress.XtraReports.UI.XtraReport
    {
        public static readonly string SOLICITACAO = "Solicitacao";
        public static readonly string MODALIDADE = "Modalidade";
        public static readonly string TIPO_PROCESSO = "TipoProcesso";
        public static readonly string DOCUMENTOS = "Documentos";
        public static readonly string EQUIVALE_LP = "EquivaleLP";
        public static readonly string EQUIVALE_LI = "EquivaleLI";
        public static readonly string ID_TIPO_PROCESSO = "IdTipoProcessoSelecionado";

        string Modalidade { get; set; }
        string Solicitacao { get; set; }
        string TipoProcesso { get; set; }
        bool EquivaleLP { get; set; }
        bool EquivaleLI { get; set; }
        int IdTipoProcesso
        {
            get { return (int)Parameters[ID_TIPO_PROCESSO].Value; }
        }

        IList<DocumentoCDL> Documentos { get; set; }

        public RelacaoDocumentosProcesso()
        {
            InitializeComponent();
            this.BeforePrint += RelacaoDocumentosProcesso_BeforePrint;
        }

        void RelacaoDocumentosProcesso_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            Solicitacao = (string)Parameters[SOLICITACAO].Value;
            Modalidade = (string)Parameters[MODALIDADE].Value;
            TipoProcesso = (string)Parameters[TIPO_PROCESSO].Value;
            EquivaleLI = (bool)Parameters[EQUIVALE_LI].Value;
            EquivaleLP = (bool)Parameters[EQUIVALE_LP].Value;
            Documentos = (IList<DocumentoCDL>)Parameters[DOCUMENTOS].Value;

            lblSolicitacao.Text = Solicitacao;
            lblModalidade.Text = Modalidade;
            string tipoProcesso = TipoProcesso;
            if (EquivaleLI)
            {
                tipoProcesso += " / Licença de Instalação - LI";
            }
            if (EquivaleLP)
            {
                tipoProcesso += " / Licença Prévia - LP";
            }
            lblLicenciamento.Text = tipoProcesso;

            MontarTabelaDocumentos();
        }

        void MontarTabelaDocumentos()
        {
            int numDoc = 1;
            XRTableRow primeiraLinha = tblDocsRequeridos.Rows.FirstRow;
            tblDocsRequeridos.Rows.Clear();
            tblDocsRequeridos.Rows.Add(primeiraLinha);
            if (Documentos != null && Documentos.Count > 0)
            {
                foreach (DocumentoCDL doc in Documentos)
                {
                    XRTableRow linha = GetLinhaTabela();
                    XRTableCell numero = GetCelulaGenerica();
                    numero.SizeF = tbcNumeracao.SizeF;
                    numero.TextAlignment = TextAlignment.MiddleCenter;
                    numero.Text = numDoc.ToString();
                    numDoc++;

                    XRTableCell documento = GetCelulaGenerica();
                    documento.SizeF = tbcDocumento.SizeF;
                    documento.Padding = new PaddingInfo(5, 1, 1, 1);
                    documento.Text = doc.Descricao;

                    XRTableCell fisico = GetCelulaGenerica();
                    fisico.SizeF = tbcFisico.SizeF;
                    fisico.TextAlignment = TextAlignment.MiddleCenter;
                    fisico.Text = doc.Fisico ? "Sim" : "Não";

                    XRTableCell obrigatorio = GetCelulaGenerica();
                    obrigatorio.SizeF = tbcObrigatorio.SizeF;
                    obrigatorio.TextAlignment = TextAlignment.MiddleCenter;
                    SwFiscDocTipoProcessoCDL docObrigatorio = Singleton<SwFiscDocTipoProcessoBLL>.Instance.GetFiscTipoDocumentoTipoProcesso(doc.Id, IdTipoProcesso,
                       false, false);
                    if (docObrigatorio != null)
                    {
                        obrigatorio.Text = docObrigatorio.Obrigatorio == 'S' ? "Sim" : "Não";
                    }
                    else if (EquivaleLI)
                    {
                        docObrigatorio = Singleton<SwFiscDocTipoProcessoBLL>.Instance.GetFiscTipoDocumentoTipoProcesso(doc.Id, 161, false, false);
                        if (docObrigatorio != null)
                        {
                            obrigatorio.Text = docObrigatorio.Obrigatorio == 'S' ? "Sim" : "Não";
                        }
                        else if (EquivaleLP)
                        {
                            docObrigatorio = Singleton<SwFiscDocTipoProcessoBLL>.Instance.GetFiscTipoDocumentoTipoProcesso(doc.Id, 229, false, false);
                            if (docObrigatorio != null)
                            {
                                obrigatorio.Text = docObrigatorio.Obrigatorio == 'S' ? "Sim" : "Não";
                            }
                        }
                    }

                    linha.Cells.AddRange(new XRControl[] { numero, documento, fisico, obrigatorio });
                    tblDocsRequeridos.Rows.Add(linha);
                }
            }
            else
            {
                XRTableRow linha = GetLinhaTabela();
                XRTableCell celula = GetCelulaGenerica();
                celula.SizeF = linha.SizeF;
                celula.Text = "Nenhum documento encontrado";

                linha.Cells.Add(celula);
                tblDocsRequeridos.Rows.Add(linha);
            }
        }

        XRTableRow GetLinhaTabela()
        {
            XRTableRow linha = new XRTableRow();
            linha.SizeF = tblDocsRequeridos.SizeF;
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
}
