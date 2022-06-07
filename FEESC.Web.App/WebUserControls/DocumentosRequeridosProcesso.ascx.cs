using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.WebUserControls
{
    public partial class DocumentosRequeridosProcesso : System.Web.UI.UserControl
    {
        const string NOME_PROPRIEDADE_HIDDEN_FIELD = "idsDocsRequeridosProc";
        public IList<DocumentoCDL> DocumentosRequeridos
        {
            get
            {
                if (!hfIdsDocumentos.Contains(NOME_PROPRIEDADE_HIDDEN_FIELD))
                {
                    return null;
                }
                string[] idsDocumentosRequeridos =
                    hfIdsDocumentos[NOME_PROPRIEDADE_HIDDEN_FIELD].ToString().Split(
                    new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                IList<DocumentoCDL> documentos = new List<DocumentoCDL>();
                foreach (string idDocumento in idsDocumentosRequeridos)
                {
                    documentos.Add(Singleton<DocumentoBLL>.Instance.SelectByKey(int.Parse(idDocumento)));
                }
                return documentos;
            }
            set
            {
                if (value == null)
                {
                    hfIdsDocumentos.Clear();
                    return;
                }
                hfIdsDocumentos.Set(NOME_PROPRIEDADE_HIDDEN_FIELD, string.Join(",", value.Select(x => x.Id)));
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void LimparDocumentosRequeridos()
        {
            hfIdsDocumentos.Clear();
        }

        public void BuscarDocumentos(SwFiscTipoProcessoCDL tipoProcesso, FmModalidadeProcessoCDL modalidade,
            FmTipoSolicitacaoProcessoCDL tipoSolicitacao, int processoConjunto, bool equivaleLiLp, bool equivaleLoLi)
        {
            if (tipoProcesso == null)
            {
                return;
            }
            IList<DocumentoCDL> documentosRequeridos = Singleton<DocumentoBLL>.Instance.GetDocumentacaoRequerida(
                tipoProcesso.Id,
                modalidade != null ? modalidade.Id.ToString() : string.Empty,
                tipoSolicitacao != null ? tipoSolicitacao.Id.ToString() : string.Empty,
                processoConjunto,
                tipoSolicitacao != null ? tipoSolicitacao.Id.ToString() : string.Empty,
                equivaleLiLp, equivaleLoLi);

            if (documentosRequeridos != null)
            {
                hfIdsDocumentos.Set(NOME_PROPRIEDADE_HIDDEN_FIELD, string.Join(",", documentosRequeridos.Select(x => x.Id)));
            }
        }

        public void CarregarDocumentos()
        {
            tableDocumentos.Rows.Clear();
            if (DocumentosRequeridos != null)
            {
                int nDoc = 1;
                foreach (DocumentoCDL doc in DocumentosRequeridos)
                {
                    TableRow row = new TableRow();
                    TableCell cell = new TableCell();

                    ASPxLabel lblDoc = new ASPxLabel();
                    lblDoc.Text = nDoc.ToString() + " - " + doc.Descricao;
                    cell.Controls.Add(lblDoc);
                    row.Cells.Add(cell);
                    tableDocumentos.Rows.Add(row);
                    nDoc++;
                }
            }
            else
            {
                TableRow row = new TableRow();
                TableCell cell = new TableCell();

                ASPxLabel lblDoc = new ASPxLabel();
                lblDoc.Text = "Nenhum documento é requerido para a análise do processo.";
                cell.Controls.Add(lblDoc);
                row.Cells.Add(cell);
                tableDocumentos.Rows.Add(row);
            }
        }

        public void BuscarDocumentos(SwFiscTipoProcessoCDL tipoProcesso)
        {
            if (tipoProcesso != null)
            {
                BuscarDocumentos(tipoProcesso, null, null, 0, false, false);
            }
        }

    }
}