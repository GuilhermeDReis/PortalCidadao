using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.BLL;
using System.Collections.Generic;
using System.Text;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class CapaProcesso : DevExpress.XtraReports.UI.XtraReport
    {
        public CapaProcesso()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int idProcesso = int.Parse(Parameters["idProcesso"].Value.ToString());
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);

            bindingSourceGnProcesso.DataSource = processo;

            SwFiscSetorCDL setor;
            GnProcessoSetorCDL procSetor;
            procSetor = Singleton<GnProcessoSetorBLL>.Instance.SetorPrincipalByGnProcesso(idProcesso.ToString());
            if (procSetor != null)
            {
                setor = procSetor.Setor;
            }
            else
            {
                GnPercursoSetorTipoProcCDL percurso = 
                    Singleton<GnPercursoSetorTipoProcBLL>.Instance.GetSetorPrincByTipoProcesso(processo.TipoProcesso);
                setor = percurso.SwFiscSetor;

            }
            IList<GnSetorDocEntregaCDL> listSetor = Singleton<GnSetorDocEntregaBLL>.Instance.listaPorSetor(setor.Id);
            if (listSetor != null)
            {
                GnSetorDocEntregaCDL docSetor = listSetor[0];
                bindingSourceSetor.DataSource = docSetor;
            }
            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);
            lblNumeroProcesso.Text = proc.Numero + "/" + proc.Exercicio;
            CodBarras.Text = processo.Id.ToString();

            IList<GnDocProcessoCDL> listGnDocProcesso = Singleton<GnDocProcessoBLL>.Instance.GetDocumentoFisicoByProcesso(idProcesso);
            int n = 1;
            if (listGnDocProcesso != null)
            {
                StringBuilder sb = new StringBuilder();
                foreach (GnDocProcessoCDL doc in listGnDocProcesso)
                {
                    string.Concat(n.ToString(), " - ", sb.AppendLine(doc.Documento.Descricao));
                    n++;
                }
                lblDocumentos.Text = sb.ToString();
            }
            else
            {
                lblDocumentos.Text = "Não é necessária a entrega de nenhuma documentação.";
            }
        }

    }
}
