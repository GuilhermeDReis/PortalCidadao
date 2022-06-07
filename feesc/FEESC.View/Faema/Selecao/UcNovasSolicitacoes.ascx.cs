using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.View.Faema.Selecao
{
    public partial class UcNovasSolicitacoes : System.Web.UI.UserControl
    {
        public int IdGnProcesso
        {
            get
            {
                if (hfId.Contains("idGnProcesso"))
                {
                    return int.Parse(hfId["idGnProcesso"].ToString());
                }
                return 0;
            }
            set { hfId.Set("idGnProcesso", value); }
        }

        public ArquivoCDL ArquivoEnviado
        {
            get { return Session["ArquivoEnviado"] == null ? null : (ArquivoCDL)Session["ArquivoEnviado"]; }
            set { Session["ArquivoEnviado"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            CarregarSolicitacoes();
        }

        public void CarregarUserControl()
        {
            CarregarSolicitacoes();
        }

        private void CarregarSolicitacoes()
        {
            IList<FmItemAnaliseCDL> itens = Singleton<FmItemAnaliseBLL>.Instance.ItensAnaliseSolicitacao(IdGnProcesso);
            if (itens != null)
            {
                gdvItensNovaSolicitacao.DataSource = itens;
            }
            gdvItensNovaSolicitacao.DataBind();
        }

        protected void upcArquivoSolicitacao_FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            if (e.IsValid && e.UploadedFile != null)
            {
                ArquivoCDL arquivo = new ArquivoCDL();
                arquivo.Arquivo = e.UploadedFile.FileBytes;
                arquivo.DataInclusao = DateTime.Now;
                arquivo.Descricao = e.UploadedFile.FileName;
                arquivo.Formato = "PDF";
                ArquivoEnviado = arquivo;
            }
            else
            {
                ArquivoEnviado = null;
            }
        }

        protected void cbpAtendida_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (e.Parameter != null)
            {
                int idItemAnalise = int.Parse(e.Parameter.Trim());
                FmItemAnaliseCDL itemAnalise = Singleton<FmItemAnaliseBLL>.Instance.SelectByKey(idItemAnalise);
                ASPxCallbackPanel cbpAtendida = (ASPxCallbackPanel)sender;
                ASPxLabel lblAtendida = cbpAtendida.FindControl("lblAtendida") as ASPxLabel;
                ASPxHyperLink lnkAtendida = cbpAtendida.FindControl("lnkAtendida") as ASPxHyperLink;
                ASPxUploadControl upcArquivo = cbpAtendida.FindControl("upcArquivo") as ASPxUploadControl;

                Singleton<FmItemAnaliseBLL>.Instance.ItemAtendido(itemAnalise, ArquivoEnviado);

                lblAtendida.Text = "Atendida em: " + itemAnalise.DataEnvioUsuPortal.ToString();
                lblAtendida.ClientVisible = itemAnalise.DataEnvioUsuPortal != null;
                lnkAtendida.ClientVisible = itemAnalise.DataEnvioUsuPortal == null;
                upcArquivo.ClientVisible = itemAnalise.DataEnvioUsuPortal == null;
                Session.Remove("ArquivoEnviado");
                CarregarSolicitacoes();
            }
        }

        protected void gdvItensNovaSolicitacao_HtmlRowCreated(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (e.RowType != GridViewRowType.Data) { return; }

            ASPxCallbackPanel cbpAtendida = gdvItensNovaSolicitacao.FindRowCellTemplateControl(e.VisibleIndex, null, "cbpAtendida") as ASPxCallbackPanel;
            ASPxLabel lblidItem = gdvItensNovaSolicitacao.FindRowCellTemplateControl(e.VisibleIndex, null, "idItem") as ASPxLabel;
            ASPxLabel lblAtendida = cbpAtendida.FindControl("lblAtendida") as ASPxLabel;
            ASPxHyperLink lnkAtendida = cbpAtendida.FindControl("lnkAtendida") as ASPxHyperLink;
            ASPxUploadControl upcArquivo = cbpAtendida.FindControl("upcArquivo") as ASPxUploadControl;

            FmItemAnaliseCDL itemAnalise = (FmItemAnaliseCDL)gdvItensNovaSolicitacao.GetRow(e.VisibleIndex);
            if (itemAnalise != null)
            {
                upcArquivo.ValidationSettings.MaxFileSize = itemAnalise.GnDocProcesso.Documento.TamanhoMaximoUploadBytes;
                upcArquivo.ValidationSettings.MaxFileSizeErrorText =
                    string.Format("Tamanho máximo de arquivo excedido, máx {0}MB",
                                    itemAnalise.GnDocProcesso.Documento.TamanhoMaximoUpload);
            }
            else
            {
                upcArquivo.ValidationSettings.MaxFileSize = 2000000; // default é 2MB
                upcArquivo.ValidationSettings.MaxFileSizeErrorText =
                    string.Format("Tamanho máximo de arquivo excedido, máx 2MB");
            }
            lblidItem.ClientInstanceName = "idItem" + e.VisibleIndex;
            cbpAtendida.ClientInstanceName = "cbpAtendida" + e.VisibleIndex;
            upcArquivo.ClientInstanceName = "upcArquivo" + e.VisibleIndex;
            lnkAtendida.ClientSideEvents.Click = string.Format(@"function(s, e){{
                            if ({0}.GetText() == ''){{
                                if (confirm('Você não escolheu nenhum arquivo para anexar à solicitação.\nSe deseja continuar sem anexar, clique em OK. Se deseja anexar um arquivo, clique em Cancelar,\nescolha o arquivo e, em seguida, clique em Atendida.\n\nDeseja continuar sem anexar um arquivo?')){{
                                        setTimeout(function() {{ {3}.SetEnabled(false); }}, 1);
                                        {2}.PerformCallback({1}.GetText());
                                }}
                            }} else {{
                                setTimeout(function() {{ {3}.SetEnabled(false); }}, 1);
                                {0}.Upload();
                            }}
                        }}", upcArquivo.ClientInstanceName, lblidItem.ClientInstanceName, cbpAtendida.ClientInstanceName, gdvItensNovaSolicitacao.ClientInstanceName);

            upcArquivo.ClientSideEvents.FileUploadComplete =
                string.Format(@"function(s, e){{
                                        {0}.PerformCallback({1}.GetText());
                                    }}", cbpAtendida.ClientInstanceName, lblidItem.ClientInstanceName);
            if (itemAnalise != null)
            {
                if (itemAnalise.DataEnvioUsuPortal != null)
                {
                    lblAtendida.Text = "Atendida em: " + itemAnalise.DataEnvioUsuPortal.ToString();
                }

                if (itemAnalise.GnDocProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.Arquivado) ||
                    itemAnalise.GnDocProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardandoArquivamento) ||
                    itemAnalise.GnDocProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.ProcCancelado) ||
                    itemAnalise.GnDocProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.CanceladoDecursoPrazo) ||
                    itemAnalise.GnDocProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.ProcessoFinalizado))
                {
                    lnkAtendida.ClientVisible = upcArquivo.ClientVisible = false;
                }
                else
                {
                    lnkAtendida.ClientVisible = itemAnalise.DataEnvioUsuPortal == null;
                    upcArquivo.ClientVisible = itemAnalise.DataEnvioUsuPortal == null;
                }
                lblAtendida.ClientVisible = itemAnalise.DataEnvioUsuPortal != null;
            }
        }
    }
}