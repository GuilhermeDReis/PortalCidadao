using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using DevExpress.Web;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Fluxo;

namespace FEESC.Web.App.WebUserControls
{
    public partial class ListaDocsRequeridosProcesso : System.Web.UI.UserControl
    {
        #region Tipos publicos
        public GnClassificacaoCDL Classificacao
        {
            set
            {
                Session["ListaDocsRequeridos_Classificacao"] = value;
            }
            get
            {
                if (Session["ListaDocsRequeridos_Classificacao"] != null)
                    return (GnClassificacaoCDL)Session["ListaDocsRequeridos_Classificacao"];
                else
                    return null;
            }
        }

        public FmModalidadeProcessoCDL Modalidade
        {
            set
            {
                Session["ssModalidadde"] = value;
            }
            get
            {
                if (Session["ssModalidadde"] != null)
                    return (FmModalidadeProcessoCDL)Session["ssModalidadde"];
                else
                    return null;
            }
        }

        public IList<DocumentoCDL> DocumentosProcesso
        {
            set
            {
                Session["ssDocumentosProcesso"] = value;
            }
            get
            {
                if (Session["ssDocumentosProcesso"] != null)
                    return (IList<DocumentoCDL>)Session["ssDocumentosProcesso"];
                else
                    return null;
            }
        }

        public FmTipoSolicitacaoProcessoCDL TipoSolicitacao
        {
            set
            {
                Session["ssTipoSolicitacao"] = value;
            }
            get
            {
                if (Session["ssTipoSolicitacao"] != null)
                    return (FmTipoSolicitacaoProcessoCDL)Session["ssTipoSolicitacao"];
                else
                    return null;
            }
        }

        public List<FmTipoSolicitacaoProcessoCDL> ListaTipoSolicitacao
        {
            set
            {
                Session["ssTipoSolicitacaoLista"] = value;
            }
            get
            {
                if (Session["ssTipoSolicitacaoLista"] != null)
                    return (List<FmTipoSolicitacaoProcessoCDL>)Session["ssTipoSolicitacaoLista"];
                else
                    if (Session["ssTipoSolicitacaoLista"] == null)
                        Session["ssTipoSolicitacaoLista"] = new List<FmTipoSolicitacaoProcessoCDL>();

                return (List<FmTipoSolicitacaoProcessoCDL>)Session["ssTipoSolicitacaoLista"];
            }
        }

        public List<GnNormaCDL> Normas
        {
            set
            {
                Session["ListaDocsRequeridos_Normas"] = value;
            }
            get
            {
                if (Session["ListaDocsRequeridos_Normas"] == null)
                    Session["ListaDocsRequeridos_Normas"] = new List<GnNormaCDL>();

                return (List<GnNormaCDL>)Session["ListaDocsRequeridos_Normas"];
            }
        }

        public List<SwFiscTipoProcessoCDL> TiposProcesso
        {
            set
            {
                Session["ListaTipoProcesso"] = value;
            }
            get
            {
                if (Session["ListaDocsRequeridos_TiposProcesso"] == null)
                    Session["ListaDocsRequeridos_TiposProcesso"] = new List<SwFiscTipoProcessoCDL>();

                return (List<SwFiscTipoProcessoCDL>)Session["ListaDocsRequeridos_TiposProcesso"];
            }
        }

        public List<FmConsemaCDL> Consemas
        {
            set
            {
                Session["ListaDocsRequeridos_Consemas"] = value;
            }
            get
            {
                if (Session["ListaDocsRequeridos_Consemas"] == null)
                    Session["ListaDocsRequeridos_Consemas"] = new List<FmConsemaCDL>();

                return (List<FmConsemaCDL>)Session["ListaDocsRequeridos_Consemas"];
            }
        }

        public List<AtoCDL> Atos
        {
            set
            {
                Session["ListaDocsRequeridos_Atos"] = value;
            }
            get
            {
                if (Session["ListaDocsRequeridos_Atos"] == null)
                    Session["ListaDocsRequeridos_Atos"] = new List<AtoCDL>();
                return (List<AtoCDL>)Session["ListaDocsRequeridos_Atos"];
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void preencheTabelaDocumentos()
        {
            List<DocumentoCDL> documentos = Singleton<GnProcessoBLL>.Instance.documentosRequeridos(
                TiposProcesso != null ? TiposProcesso : new List<SwFiscTipoProcessoCDL>(),
                Consemas != null ? Consemas : new List<FmConsemaCDL>(),
                Atos != null ? Atos : new List<AtoCDL>(),
                Normas != null ? Normas : new List<GnNormaCDL>(),
                Classificacao != null ? Classificacao : new GnClassificacaoCDL(),
                Modalidade,
                TipoSolicitacao,
                ListaTipoSolicitacao);

            if (documentos != null)
                DocumentosProcesso = documentos.OrderBy(c => c.Descricao).ToList();
            else DocumentosProcesso = null;

            tableDocumentos.Rows.Clear();
            if (DocumentosProcesso != null)
            {
                int nDoc = 1;
                foreach (DocumentoCDL doc in DocumentosProcesso)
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


        public void preencheTabelaDocumentos(int IdProcesso, bool somenteFisico)
        {
            IList<GnDocProcessoCDL> documentos = Singleton<GnDocProcessoBLL>.Instance.GetDocumentoByProcesso(IdProcesso);

            tableDocumentos.Rows.Clear();

            if (documentos != null)
            {
                int i = 1;
                foreach (GnDocProcessoCDL docProcesso in documentos)
                {
                    DocumentoCDL doc = docProcesso.Documento;

                    bool imprime = true;
                    if (somenteFisico && !doc.Fisico)
                        imprime = false;

                    if (imprime)
                    {
                        TableRow row = new TableRow();
                        TableCell cell = new TableCell();

                        ASPxLabel lblDoc = new ASPxLabel();
                        lblDoc.Text = i.ToString() + " - " + doc.Descricao;
                        cell.Controls.Add(lblDoc);
                        row.Cells.Add(cell);
                        tableDocumentos.Rows.Add(row);
                        i++;
                    }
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
    }
}