using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using System.Text;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class ResumoProcessoAverbacao : DevExpress.XtraReports.UI.XtraReport
    {
        public ResumoProcessoAverbacao()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int idProcesso = int.Parse(Parameters["idProcesso"].Value.ToString());
            string tipoAverbacao = Parameters["tipoAverbacao"].Value.ToString();

            if (tipoAverbacao == "reservaLegal")
                lblTitulo.Text = "Resumo do Processo - Averbação de reserva legal";
            else
                lblTitulo.Text = "Resumo do Processo - Averbação de área verde";

            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);
            FmProcessoAverbacaoCDL complementoProcesso = Singleton<FmProcessoAverbacaoBLL>.Instance.SelectByIdGnProcesso(idProcesso);

            bindingSourceProcesso.DataSource = processo;
            bindingSourceComplementoProcesso.DataSource = complementoProcesso;

            string procNumero = Singleton<ProcessoBLL>.Instance.SelecaoPorAtributo(processo.IdProcessoSiatu, "Numero", ProcessoBLL.NomeClasse()).ToString();
            string procExercicio = Singleton<ProcessoBLL>.Instance.SelecaoPorAtributo(processo.IdProcessoSiatu, "Exercicio", ProcessoBLL.NomeClasse()).ToString();
            lblProcesso.Text = procNumero + "/" + procExercicio;

            StringBuilder sb = new StringBuilder();
            if (complementoProcesso.ComplementoRural != null)
            {
                sb.Append(complementoProcesso.LogradouroRural);
                sb.Append(" - ");
                sb.AppendLine(complementoProcesso.ComplementoRural);
                sb.Append("INCRA: ");
                sb.Append(complementoProcesso.NumeroIncra);
                lblArea.Text = "-";
                lblIC.Text = "-";
            }
            else
            {
                ViImovelCDL imv = Singleton<ViImovelBLL>.Instance.GetImovelLicencaFAEMA(processo.Id);
                sb.Append(imv.LogradouroImovel);
                sb.Append(", ");
                sb.Append(imv.NumeroImovel);
                sb.Append(imv.BairroImovel);
                lblArea.Text = complementoProcesso.AreaImovel.ToString() + "m²";
                lblIC.Text = imv.InscricaoCadastral;
            }
            lblEndereco.Text = sb.ToString();

            IList<GnFinalidadeCDL> finalidades = Singleton<GnFinalidadeProcessoBLL>.Instance.listaFinalidadesProcesso(idProcesso);

            StringBuilder sbFinalidades = new StringBuilder();
            if (finalidades != null)
            {
                foreach (GnFinalidadeCDL finalidade in finalidades)
                {
                    sbFinalidades.AppendLine(finalidade.Descricao);
                }
            }
            else
            {
                sbFinalidades.Append("Não foi informada nenhuma finalidade para este processo.");
            }

            lblFinalidades.Text = sbFinalidades.ToString();

            StringBuilder sbDocumentos = new StringBuilder();
            IList<GnDocProcessoCDL> docs = Singleton<GnDocProcessoBLL>.Instance.GetDocumentoByProcesso(idProcesso);
            if (docs != null)
            {
                foreach (GnDocProcessoCDL doc in docs)
                {
                    sbDocumentos.AppendLine(doc.Documento.Descricao);
                }
            }

            if (sbDocumentos.Length > 0)
                lblDocumentos.Text = sbDocumentos.ToString();
            else
                lblDocumentos.Text = "Nenhuma documentação é requerida para este processo.";

            lblAreaCorte.Text = complementoProcesso.AreaSolicitada + "m²";

        }

    }
}
