using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Fluxo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.View.Faema.Selecao.LicenciamentoAmbiental
{
    public partial class DocumentosFisicosProcesso : System.Web.UI.UserControl
    {
        private int _idGnProcesso;

        public int IdGnProcesso
        {
            get
            {
                if (hfIdGnProcesso.Contains("idGnProcesso"))
                {
                    return int.Parse(hfIdGnProcesso["idGnProcesso"].ToString());
                }
                return _idGnProcesso;
            }
            set { _idGnProcesso = value; }
        }

        public int IdPessoaLogada { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                hfIdGnProcesso.Set("idGnProcesso", IdGnProcesso);
            }
        }

        protected void odsDocumentosFisicosProcesso_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idGnProcesso"] = IdGnProcesso;
        }

        protected void gdvDocsFisicos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("DocDeferido"))
            {
                GnDocProcessoCDL doc = (GnDocProcessoCDL)gdvDocsFisicos.GetRow(e.ListSourceRowIndex);
                e.Value = doc.Deferido == 'S' ? "Sim" : doc.Deferido == 'N' ? "Não" : null;
            }
        }

        protected void btnNaoRequerido_Init(object sender, EventArgs e)
        {
            ASPxButton btnNaoRequerido = (ASPxButton)sender;
            GridViewDataItemTemplateContainer cont = (GridViewDataItemTemplateContainer)btnNaoRequerido.NamingContainer;
            btnNaoRequerido.ClientEnabled = false;
           
            
            GnDocProcessoCDL doc = (GnDocProcessoCDL)gdvDocsFisicos.GetRow(cont.VisibleIndex);
            SwFiscDocTipoProcessoCDL docTipoProcesso =
                Singleton<SwFiscDocTipoProcessoBLL>.Instance.GetFiscTipoDocumentoTipoProcesso(
                doc.Documento.Id, doc.GnProcesso.TipoProcesso.Id, doc.GnProcesso.EquivaleLI.ToUpper().Equals("S"), doc.GnProcesso.EquivaleLP.ToUpper().Equals("S")); //realizar testes  A VARIAVEL 232 FOI ADICIONADO PARA TESTES 

            if (docTipoProcesso != null)
            {
                if (!doc.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.Arquivado) &&
                    !doc.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardandoArquivamento) &&
                    !doc.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.ProcCancelado) &&
                    !doc.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.CanceladoDecursoPrazo) &&
                    !doc.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.ProcessoFinalizado))
                {
                    if (docTipoProcesso.Obrigatorio.Equals('N') && doc.DataRecebimento == null)
                    {
                        btnNaoRequerido.ClientEnabled = true;
                        btnNaoRequerido.ClientSideEvents.Click =
                            string.Format(@"function(s, e){{ 
                                        gdvDocsFisicos.PerformCallback({0});
                                        }}", cont.VisibleIndex);
                    }
                }
            }
        }

        protected void gdvDocsFisicos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Parameters))
            {
                return;
            }

            GnDocProcessoCDL doc = (GnDocProcessoCDL)gdvDocsFisicos.GetRow(int.Parse(e.Parameters));
            doc.DataRecebimento = DateTime.Now;
            doc.Observacao = "Este documento não será entregue por opção do requerente.";

            Singleton<GnDocProcessoBLL>.Instance.Update(doc);
            Singleton<GnProcessoBLL>.Instance.AtualizaStatusProcessoAposUpload(
                doc.GnProcesso, GnProcessoBLL.TipoDocumento.Fisico, IdPessoaLogada);
            gdvDocsFisicos.DataBind();
        }
    }
}