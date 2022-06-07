using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using System.Text;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Web.App.Pages.FAEMA.AuC
{
    public partial class LicencaCorteVegetacao : DevExpress.XtraReports.UI.XtraReport
    {
        public LicencaCorteVegetacao()
        {
            InitializeComponent();
        }

        private void bindingSourceFmProcessoCorteVegetacao_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnProcessoCDL processo =
                Singleton<GnProcessoBLL>.Instance.SelectByKey(
                    int.Parse(Parameters["idProcesso"].ToString())
                );

            if (processo.Pessoa.Tipo == "F")
            {
                ViPessoaPfPjSiatuCDL pessoa =
                    Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(processo.Pessoa.IdPessoa);
                lblRG.Text = pessoa.Rg;
                lblOrgaoExpedidor.Text = pessoa.OrgaoExpedidor;
                lblDataExpedicao.Text = "";
            }
            else
            {
                lblRG.Text = "";
                lblOrgaoExpedidor.Text = "";
                lblDataExpedicao.Text = "";
            }

            FmProcessoCorteVegetacaoCDL complementoProcesso =
                Singleton<FmProcessoCorteVegetacaoBLL>.Instance.SelectByIdGnProcesso(processo.Id);

            StringBuilder sb = new StringBuilder();
            if (complementoProcesso.ComplementoRural.Length > 0)
            {
                sb.Append(complementoProcesso.LogradouroRural);
                sb.Append(" - ");
                sb.Append(complementoProcesso.ComplementoRural.Trim());
                if(sb.ToString().Substring(sb.ToString().Length - 1, 1) == ".")
                    sb.Append(" INCRA: ");
                else
                    sb.Append(". INCRA: ");
                sb.Append(complementoProcesso.NumeroINCRA);
            }
            else
            {
                ViImovelCDL imv = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(processo.IdimovelSiatu.ToString());
                sb.Append(imv.LogradouroImovel);
                sb.Append(", ");
                sb.Append(imv.NumeroImovel);
                sb.Append(imv.BairroImovel);
            }
            lblEnderecoAtividade.Text = sb.ToString();

            lblLocalData.Text = 
                string.Format(
                "Blumenau, {dd} de {MMMM} de {yyyy}.", 
                processo.DataInclusao.Day,
                processo.DataInclusao.Month,
                processo.DataInclusao.Year
                );
        }
    }
}
