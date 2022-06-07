using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Native;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using System.Collections.Generic;

namespace FEESC.Report.FAEMA.Licencas
{
    public partial class LicencaDILA : DevExpress.XtraReports.UI.XtraReport
    {
        public LicencaDILA()
        {
            InitializeComponent();
        }

        private void LicencaDILA_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnLicencaImovelCDL licenca = (GnLicencaImovelCDL)Parameters["LicencaObject"].Value;
            if (licenca == null)
            {
                e.Cancel = true;
                return;
            }
            GnProcessoCDL proc = licenca.GnProcesso;

            lblData.Text = DateTime.Now.ToString("Blu\\menau,  dd \\de MMMM \\de yyyy");

            lblTitulo.Text += "D E C L A R A Ç Ã O - ";
            lblTitulo.Text += " Nº " + licenca.Numero + "/" + licenca.Exercicio + "/GCP";
            
            lblValidade.Visible = licenca.Validade.HasValue;
            if (licenca.Validade.HasValue)
            {
                lblValidade.Text = "VALIDADE: " + licenca.Validade.Value.ToShortDateString();
            }

            FmParametrosCDL parametros = Singleton<FmParametrosBLL>.Instance.Select()[0];

            lblOrgao.Text = parametros.NomeOrgao;
            lblEndereco.Text =
                String.Concat(
                    parametros.Endereco,
                    ", nº ",
                    parametros.Numero,
                    " - ",
                    parametros.Bairro,
                    " - ",
                    parametros.Cidade,
                    "/",
                    parametros.Uf,
                    " - CEP: ",
                    parametros.Cep
                );

            lblTelefone.Text = String.Concat("Fone: ", parametros.Telefone);

            IList<GnConteudoLicencaCDL> conteudo = Singleton<GnConteudoLicencaBLL>.Instance.SelectLicencaSessao(licenca);

            foreach (GnConteudoLicencaCDL c in conteudo)
            {
                if (string.IsNullOrEmpty(c.ConteudoClob))
                {
                    continue;
                }
                else if (c.ConteudoClob.Contains("rtf1"))
                {
                    textoLicenca.Rtf = c.ConteudoClob;
                }
                else
                {
                    textoLicenca.Html = c.ConteudoClob;
                }

            }

        }

        private void textoLicenca_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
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

            (sender as XRRichText).Html = string.Empty;
            (sender as XRRichText).Rtf = docServer.RtfText;
        }

    }
}
