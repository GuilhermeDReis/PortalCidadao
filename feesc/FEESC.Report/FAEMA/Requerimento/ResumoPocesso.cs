using System;
using System.Drawing;
using FEESC.Framework;
using System.Collections;
using NHibernate.Mapping;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.ComponentModel;
using FEESC.Model.CDL.Faema;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class ResumoPocesso : DevExpress.XtraReports.UI.XtraReport
    {
        public ResumoPocesso()
        {
            InitializeComponent();

        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnProcessoCDL processo = (GnProcessoCDL)Parameters["GnProcesso"].Value;
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(processo.Consulta);
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.GetImovelLicencaFAEMA(processo.Id);

            string procNumero = Singleton<ProcessoBLL>.Instance.SelecaoPorAtributo(processo.IdProcessoSiatu, "Numero", ProcessoBLL.NomeClasse()).ToString();
            string procExercicio = Singleton<ProcessoBLL>.Instance.SelecaoPorAtributo(processo.IdProcessoSiatu, "Exercicio", ProcessoBLL.NomeClasse()).ToString();

            lblNome.Text = processo.Pessoa.Nome;
            lblCPFCNPJ.Text = processo.Pessoa.CpfCnpj;
            lblProcesso.Text = procNumero + "/" + procExercicio + " - " + processo.TipoProcesso.AssuntoErp.Assunto;

            string licencaEquivalente = string.Empty;
            if (!string.IsNullOrEmpty(processo.EquivaleLI) && processo.EquivaleLI.Equals("S"))
            {
                licencaEquivalente += "Licença de Instalação - LI";
            }
            if (!string.IsNullOrEmpty(processo.EquivaleLP) && processo.EquivaleLP.ToUpper().Equals("S"))
            {
                if (!string.IsNullOrEmpty(licencaEquivalente))
                {
                    licencaEquivalente += " / ";
                }
                licencaEquivalente += "Licença Prévia - LP";
            }
            if (!string.IsNullOrEmpty(licencaEquivalente))
            {
                lblProcesso.Text += " / " + licencaEquivalente;
            }

            FmComplementacaoProcessoCDL compl =
               Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(processo.Id);
            lblData.Text = processo.DataInclusao.ToShortDateString();
            if (imovel != null)
            {

                lblLocalizacao.Text = imovel.SiglaLogradouroTipo + " " +
                                      imovel.LogradouroImovel + ", " +
                                      imovel.NumeroImovel + ", " +
                                      imovel.ComplementoImovel +
                                      (string.IsNullOrEmpty(compl.ComplementoAdicional) ?
                                      string.Empty : " - " + compl.ComplementoAdicional) +
                                      " - Bairro " + imovel.BairroImovel;
            }
            else
            {
                if (compl != null && compl.Endereco != null)
                {
                    lblLocalizacao.Text = compl.Endereco.DescLogradouro + " - " + compl.Endereco.DescBairro + "Matrícula/INCRA: ";
                    lblLocalizacao.Text += string.IsNullOrEmpty(compl.MatriculaImovel) ?
                        "Não informada/" : compl.MatriculaImovel + "/";
                    lblLocalizacao.Text += string.IsNullOrEmpty(compl.NumeroINCRA) ? "Não informado" : compl.NumeroINCRA;
                }
            }

            List<FmConsemaCDL> consemas = new List<FmConsemaCDL>();
            if (consulta != null)
            {
                foreach (CaConsultaAtivFaemaCDL ativ in consulta.AtividadesFaema)
                    if (ativ.Consema != null)
                        consemas.Add(ativ.Consema);
            }
            else
            {
                IList<FmConsemaCDL> con = Singleton<GnAtivProcessoBLL>.Instance.listaConsemaDeAtividadesFAEMA(processo);
                if (con != null)
                    foreach (FmConsemaCDL c in con)
                        consemas.Add(c);
            }
            (srConsemas.ReportSource as ResumoProcessoConsemas).Consemas = consemas;

            List<DocumentoCDL> docs = new List<DocumentoCDL>();
            IList<GnDocProcessoCDL> listaDocs = Singleton<GnDocProcessoBLL>.Instance.GetDocumentoByProcesso(processo.Id);

            if (listaDocs != null)
                foreach (GnDocProcessoCDL doc in listaDocs)
                    if (doc.Documento != null)
                        docs.Add(doc.Documento);

            (srDocumentos.ReportSource as ResumoProcessoDocumentos).Documentos = docs;

            IList<GnOcorrenciaProcessoCDL> ocorrencias = Singleton<GnOcorrenciaProcessoBLL>.Instance.listaOcorrenciasProcesso(processo);
            (srOcorrencias.ReportSource as ResumoProcessoOcorrencias).Ocorrencias = ocorrencias;

            lblDataImpressao.Text = "Emitido em " + DateTime.Now.ToShortDateString();
        }
    }
}