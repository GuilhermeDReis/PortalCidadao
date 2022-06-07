using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Componentes;
using System.Data;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using DevExpress.Web;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.DynamicFactory.Mensagens;
using NHibernate;
using FEESC.Componentes.Log.Token;

namespace FEESC.View.Faema.Selecao
{
    public partial class UploadArquivosFaema : System.Web.UI.UserControl
    {
        /// <summary>
        /// ID_GN_PROCESSO
        /// </summary>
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

        public int IdUsuarioLogado { get; set; }

        public ArquivoCDL ArquivoEnviado
        {
            get { return Session["ArquivoEnviado"] == null ? null : (ArquivoCDL)Session["ArquivoEnviado"]; }
            set { Session["ArquivoEnviado"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            CarregarArquivos();
        }

        private void CarregarArquivos()
        {
                      
                FsqlDsdocumentos.SelectCommand = Singleton<DocumentoBLL>.Instance.RetornaSqlDocNaoFisicosGnProcesso(IdGnProcesso);

            Session["DOCUMENTOS"] = (DataView)FsqlDsdocumentos.Select(DataSourceSelectArguments.Empty);
            gridDocumentos.DataSource = Session["DOCUMENTOS"];
            gridDocumentos.DataBind();
            HabilitaDocAdicionais();
        }


        private void HabilitaDocAdicionais()
        {
            hlEnviaDoc.ClientVisible = true;
            bool habilita = (!Singleton<GnDocProcessoBLL>.Instance.DocUltimaAnaliseJaEnviada(IdGnProcesso));
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(IdGnProcesso);
            if (processo == null)
            {
                habilita = false;
            }
            else if (!processo.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardandoUpload) &&
              !processo.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardCompleUsuario))
            {
                habilita = false;
            }
            hlEnviaDoc.ClientVisible = habilita;

            uploadAdicionais.ValidationSettings.MaxFileSize =
                Singleton<DocumentoBLL>.Instance.SelectByKey(454).TamanhoMaximoUploadBytes; //OUTROS

        }

        protected void gridDocumentos_HtmlRowCreated(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (e.RowType != GridViewRowType.Data) return;

            ASPxCallbackPanel cbpEnviar =
                gridDocumentos.FindRowCellTemplateControl(e.VisibleIndex, null, "cbpEnviar") as ASPxCallbackPanel;
            ASPxLabel lblIdGnDocProcesso =
                gridDocumentos.FindRowCellTemplateControl(e.VisibleIndex, null, "lblIdGnDocProcesso") as ASPxLabel;
            ASPxUploadControl up = cbpEnviar.FindControl("uploadControl") as ASPxUploadControl;
            ASPxLabel lbl = cbpEnviar.FindControl("lblDataEnvio") as ASPxLabel;
            ASPxButton btnRequerido =
                gridDocumentos.FindRowCellTemplateControl(e.VisibleIndex, null, "btnNaoRequerido") as ASPxButton;
            ASPxHyperLink lnkReenviar = (ASPxHyperLink)cbpEnviar.FindControl("lnkReenviar");
            ASPxHyperLink lnkArquivoEnviado = (ASPxHyperLink)cbpEnviar.FindControl("lnkArquivoEnviado");

            string idGndocProcesso = gridDocumentos.GetRowValues(Convert.ToInt32(e.VisibleIndex), "ID").ToString();
            string dataRecebimento = gridDocumentos.GetRowValues(Convert.ToInt32(e.VisibleIndex), "DATA_RECEBIMENTO").ToString();
            string Requerido = gridDocumentos.GetRowValues(Convert.ToInt32(e.VisibleIndex), "OBRIGATORIO").ToString();
            btnRequerido.ID = e.VisibleIndex.ToString();
            lblIdGnDocProcesso.ClientInstanceName = "lblIdDocProcesso" + e.VisibleIndex;
            cbpEnviar.ClientInstanceName = "cbpEnviar" + e.VisibleIndex;
            btnRequerido.ClientInstanceName = "btnRequerido" + e.VisibleIndex;
            lnkReenviar.ClientInstanceName = "lnkReenviar" + e.VisibleIndex;
            lnkArquivoEnviado.ClientInstanceName = "lnkArquivoEnviado" + e.VisibleIndex;

            GnDocProcessoCDL docProcesso = Singleton<GnDocProcessoBLL>.Instance.SelectByKey(int.Parse(idGndocProcesso));
            up.ValidationSettings.MaxFileSize = docProcesso.Documento.TamanhoMaximoUploadBytes;
            up.ValidationSettings.MaxFileSizeErrorText =
                string.Format("Tamanho máximo de arquivo excedido, máx {0}MB", docProcesso.Documento.TamanhoMaximoUpload);

            up.ClientSideEvents.FilesUploadStart =
                string.Format(@"function(s, e){{        
                                        //{0}.SetEnabled(false);
                                        setTimeout(function() {{ {1}.SetEnabled(false); }}, 1);
                                        //{1}.SetEnabled(false);
                                }}", btnRequerido.ClientInstanceName, gridDocumentos.ClientInstanceName);

            up.ClientSideEvents.FileUploadComplete =
                string.Format(@"function(s, e){{        
                                    if (e.isValid){{                              
                                        {0}.PerformCallback({1}.GetText());                                      
                                    }} else {{
                                        //{3}.SetEnabled(true);
                                        setTimeout(function() {{ {3}.SetEnabled(true); }}, 1);
                                        //{2}.SetEnabled(true);
                                    }}
                                }}", cbpEnviar.ClientInstanceName, lblIdGnDocProcesso.ClientInstanceName, btnRequerido.ClientInstanceName, gridDocumentos.ClientInstanceName);

            cbpEnviar.ClientSideEvents.EndCallback =
                string.Format(@"function(s, e){{    
                                    //{1}.SetEnabled(true);
                                    {0}.SetEnabled(s.cpRequeridoEnabled);
                                    if (s.cpDocRecebida){{
                                        //{1}.PerformCallback();
                                        window.location.reload();
                                    }}
                                    setTimeout(function() {{ {1}.SetEnabled(true); }}, 1);
                                }}", btnRequerido.ClientInstanceName, gridDocumentos.ClientInstanceName);

            btnRequerido.ClientSideEvents.Click =
                string.Format(@"function(s, e){{    
                                    {0}.PerformCallback({1}.GetText()+', naoRequerido');
                                    //{2}.SetEnabled(false);
                                    //{3}.SetEnabled(false);
                                    setTimeout(function() {{ {3}.SetEnabled(false); }}, 1);
                                }}", cbpEnviar.ClientInstanceName, lblIdGnDocProcesso.ClientInstanceName, btnRequerido.ClientInstanceName, gridDocumentos.ClientInstanceName);

            lnkReenviar.ClientSideEvents.Click =
                string.Format(@"function(s, e){{
                                    if (confirm('ATENÇÃO!: Se você reenviar o arquivo, o arquivo atual será excluído e será '+
                                'necessário enviar o arquivo novamente!\n\nTem certeza que deseja continuar?')){{
                                        {0}.PerformCallback({1}.GetText()+', reenviar');
                                        //{2}.SetEnabled(false);
                                        setTimeout(function() {{ {2}.SetEnabled(false); }}, 1);
                                    }}
                                }}", cbpEnviar.ClientInstanceName, lblIdGnDocProcesso.ClientInstanceName, gridDocumentos.ClientInstanceName);

            lnkArquivoEnviado.ClientSideEvents.Click =
                string.Format(@"
                                    function(s, e) {{ 
                                        window.open('ViewArqPDF.aspx?Arquivo={0}', '_blank'); 
                                    }}",
                                    docProcesso.Arquivo);

            if (!string.IsNullOrEmpty(dataRecebimento))
            {
                lbl.Text = dataRecebimento;
                lbl.ClientVisible = true;
                up.ClientVisible = false;
                btnRequerido.Enabled = false;
                lnkArquivoEnviado.ClientVisible = docProcesso.Arquivo > 0;

                GnOcorrenciaProcessoCDL ultimaOcorrencia = Singleton<GnOcorrenciaProcessoBLL>.Instance.GetUltimaOcorrencia(docProcesso.GnProcesso);

                if (ultimaOcorrencia != null && ultimaOcorrencia.FiscStatusFicalizacao.Id.Equals((int)TipoOcorrenciaProcesso.DocRecebidaWeb))
                {
                    lnkReenviar.ClientVisible = false;
                }
                else if ((docProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardandoUpload) ||
                    docProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardCompleUsuario)) &&
                    docProcesso.FmAnalise == null)
                {
                    lnkReenviar.ClientVisible = docProcesso.DataRecebimento.HasValue;
                }
                else
                {
                    lnkReenviar.ClientVisible = false;
                }
            }
            else
            {
                up.ClientVisible = true;
                lbl.ClientVisible = false;
                lnkReenviar.ClientVisible = false;
                lnkArquivoEnviado.ClientVisible = false;
                if (string.IsNullOrEmpty(Requerido))
                    btnRequerido.Enabled = false;
                else if (Requerido.Equals("S"))
                    btnRequerido.Enabled = false;
                else btnRequerido.Enabled = true;
            }
            if (docProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.ProcessoFinalizado) ||
                docProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.ProcCancelado) ||
                docProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.CanceladoDecursoPrazo) ||
                docProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.Arquivado) ||
                docProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardandoArquivamento))
            {
                lnkReenviar.ClientEnabled = up.Enabled = btnRequerido.ClientEnabled = false;
            }
            mostraLinkArquivo = lnkArquivoEnviado.ClientVisible;
            enableBtnRequerido = btnRequerido.Enabled;
        }


        protected void uploadControl_FileUploadComplete(object sender, FileUploadCompleteEventArgs e)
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
        }

        private void UploadArquivosRefactory(ArquivoCDL arquivo, int idGnDocProcesso)
        {
            GnDocProcessoCDL gnDocProcesso = new GnDocProcessoCDL();
            if (arquivo != null)
            {
                //gravar o documento para processos derivados ou de origem, caso estes existam
                gravaArquivo(idGnDocProcesso, arquivo, out gnDocProcesso);
                //caso possua processos derivados, verifica se a documentação é compatível
                IList<GnProcessoDerivadoCDL> processos =
                    Singleton<GnProcessoDerivadoBLL>.Instance.listaProcessosDerivadoProcesso(IdGnProcesso);

                if (processos != null)
                {
                    foreach (GnProcessoDerivadoCDL processoDerivado in processos)
                    {
                        if (processoDerivado.GnProcessoDerivado != null)
                        {
                            GnDocProcessoCDL docProcesso =
                                Singleton<GnDocProcessoBLL>.Instance.SelectByProcessoDocumento(
                                    processoDerivado.GnProcessoDerivado,
                                    gnDocProcesso.Documento
                                );
                            if (docProcesso != null)
                            {
                                docProcesso.Arquivo = gnDocProcesso.Arquivo;
                                docProcesso.DataRecebimento = DateTime.Now;
                                Singleton<GnDocProcessoBLL>.Instance.Update(docProcesso);
                            }
                        }
                    }
                }
                //Caso for derivado de algum processo, verifica se o documento é compatível
                GnProcessoDerivadoCDL processoOrigem =
                    Singleton<GnProcessoDerivadoBLL>.Instance.getProcessoOrigem(IdGnProcesso);
                if (processoOrigem != null)
                {
                    GnDocProcessoCDL docProcesso =
                                Singleton<GnDocProcessoBLL>.Instance.SelectByProcessoDocumento(
                                    processoOrigem.GnProcessoOrigem,
                                    gnDocProcesso.Documento
                                );
                    if (docProcesso != null)
                    {
                        docProcesso.Arquivo = gnDocProcesso.Arquivo;
                        docProcesso.DataRecebimento = DateTime.Now;
                        Singleton<GnDocProcessoBLL>.Instance.Update(docProcesso);
                    }
                }
            }
            //Verifica se todos os arquivos foram upados
            Singleton<GnProcessoBLL>.Instance.AtualizaStatusProcessoAposUpload(gnDocProcesso.GnProcesso, GnProcessoBLL.TipoDocumento.Virtual, IdUsuarioLogado);
        }
        /// <summary>
        /// idDocumento = ID_GN_DOC_PROCESSO
        /// </summary>
        /// <param name="idDocumento"></param>
        /// <param name="bytes"></param>
        /// <param name="formato"></param>
        /// <param name="descricao"></param>
        /// <param name="gnDocProcessoOut"></param>
        protected void gravaArquivo(int? idDocumento, ArquivoCDL arquivo, out GnDocProcessoCDL gnDocProcessoOut)
        {
            DocumentoCDL documento = null;
            GnDocProcessoCDL docProcesso;
            try
            {
                if (idDocumento.HasValue)
                {
                    docProcesso = Singleton<GnDocProcessoBLL>.Instance.SelectByKey(idDocumento);
                    if (docProcesso.Documento == null)
                    {
                        throw new Exception("Documento com arquivo vinculado.");
                    }
                    else documento = docProcesso.Documento;
                }
                else
                {
                    //TODO: OUTROS - Alterar para o ID de acordo com o ORABLU
                    documento = Singleton<DocumentoBLL>.Instance.SelectByKey(454);

                    docProcesso = new GnDocProcessoCDL();
                    docProcesso.GnProcesso = Singleton<GnProcessoBLL>.Instance.SelectByKey(IdGnProcesso);
                    docProcesso.DescricaoDocumento = txtDescricaoDocumento.Text;
                    docProcesso.Documento = documento;
                    docProcesso.SolicitadoPortal = true;
                }
                //if (documento.TipoDocumento == null)
                //    throw new Exception(String.Concat("Documento sem tipo definido para upload do arquivo:", documento.Descricao));

                //ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);                                
                Singleton<ArquivoBLL>.Instance.Insert(arquivo);
                docProcesso.Arquivo = arquivo.Id;
                docProcesso.DataRecebimento = DateTime.Now;
                docProcesso.Situacao = '1';
                if (docProcesso.Setor == null)
                {
                    IList<GnProcessoSetorCDL> setores = Singleton<GnProcessoSetorBLL>.Instance.SetoresAguardandoDocumentacaoPorProcesso(IdGnProcesso);
                    if (setores != null && setores.Any())
                    {
                        docProcesso.Setor = setores.First().Setor;
                    }
                }
                Singleton<GnDocProcessoBLL>.Instance.InsertOrUpdate(docProcesso);
                gnDocProcessoOut = docProcesso;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        //protected void lnkDocsAdicionais_Click(object sender, EventArgs e)
        //{

        //    if (pnlDocsAdicionais.Visible)
        //    {
        //        pnlDocsAdicionais.Visible = false;
        //        lnkDocsAdicionais.Text = "Clique aqui para enviar documentos adicionais";
        //        txtDescricaoDocumento.Text = "";
        //    }
        //    else
        //    {
        //        pnlDocsAdicionais.Visible = true;
        //        lnkDocsAdicionais.Text = "Clique aqui para não enviar documentos adicionais";
        //        txtDescricaoDocumento.Text = "";
        //    }
        //}

        private void UploadArquivoAdicional(ArquivoCDL arquivo)
        {

            GnDocProcessoCDL gnDocProcesso = new GnDocProcessoCDL();
            if (arquivo != null)
            {
                gravaArquivo(null, arquivo, out gnDocProcesso);
            }

            txtDescricaoDocumento.Text = String.Empty;
            txtDescricaoDocumento.Text = "";

        }


        protected void uploadAdicionais_FileUploadComplete(object sender, FileUploadCompleteEventArgs e)
        {
            if (txtDescricaoDocumento.Text.Length <= 0)
            {
                e.IsValid = false;
                e.ErrorText = "A descrição do documento deve ser preenchida. Verifique";
            }
            else
            {
                if (txtDescricaoDocumento.Text.Length <= 6)
                {
                    e.IsValid = false;
                    e.ErrorText = "A descrição do documento deve conter mais de 6 caractéres. Verifique";

                }
                else
                {
                    if (e.IsValid)
                    {
                        ArquivoCDL arquivo = new ArquivoCDL();
                        arquivo.Arquivo = e.UploadedFile.FileBytes;
                        arquivo.DataInclusao = DateTime.Now;
                        arquivo.Descricao = e.UploadedFile.FileName;
                        arquivo.Formato = "PDF";
                        UploadArquivoAdicional(arquivo);
                    }
                }
            }

        }

        protected void cbpEnviar_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (!string.IsNullOrEmpty(e.Parameter))
            {
                ASPxCallbackPanel cbpEnviar = sender as ASPxCallbackPanel;

                ASPxUploadControl up = cbpEnviar.FindControl("uploadControl") as ASPxUploadControl;
                ASPxLabel lbl = cbpEnviar.FindControl("lblDataEnvio") as ASPxLabel;
                ASPxHyperLink lnkReenviar = (ASPxHyperLink)cbpEnviar.FindControl("lnkReenviar");
                ASPxHyperLink lnkArquivoEnviado = (ASPxHyperLink)cbpEnviar.FindControl("lnkArquivoEnviado");
                GnDocProcessoCDL docProcesso = null;

                if (e.Parameter.Contains("reenviar"))
                {
                    docProcesso = Singleton<GnDocProcessoBLL>.Instance.SelectByKey(
                        int.Parse(e.Parameter.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)[0]));

                    docProcesso.DataRecebimento = null;

                    ITransaction trans = Singleton<GnDocProcessoBLL>.Instance.CurrentSession.BeginTransaction();
                    try
                    {
                        if (docProcesso.Arquivo > 0)
                        {
                            ArquivoCDL arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(docProcesso.Arquivo);
                            Singleton<ArquivoBLL>.Instance.Delete(arquivo);
                        }
                        docProcesso.Arquivo = 0;
                        Singleton<GnDocProcessoBLL>.Instance.Update(docProcesso);
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw new Exception("Houve um erro ao tentar reenviar o arquivo: " + ex.Message);
                    }

                }
                else if (e.Parameter.Contains("naoRequerido"))
                {
                    docProcesso = Singleton<GnDocProcessoBLL>.Instance.SelectByKey(
                        int.Parse(e.Parameter.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)[0]));

                    docProcesso.DataRecebimento = DateTime.Now;
                    docProcesso.Arquivo = 0;
                    docProcesso.Observacao = "Arquivo não enviado por opção do requerente.";
                    Singleton<GnDocProcessoBLL>.Instance.Update(docProcesso);
                    Singleton<GnProcessoBLL>.Instance.AtualizaStatusProcessoAposUpload(docProcesso.GnProcesso, GnProcessoBLL.TipoDocumento.Virtual, IdUsuarioLogado);
                }
                else
                {
                    UploadArquivosRefactory(ArquivoEnviado, int.Parse(e.Parameter));
                    docProcesso = Singleton<GnDocProcessoBLL>.Instance.SelectByKey(int.Parse(e.Parameter));
                }
                if (docProcesso != null)
                {
                    lbl.Text = docProcesso.DataRecebimento != null ? docProcesso.DataRecebimento.ToString() : string.Empty;
                    lbl.ClientVisible = docProcesso.DataRecebimento != null;
                    up.ClientVisible = docProcesso.DataRecebimento == null;
                    lnkArquivoEnviado.ClientVisible = docProcesso.Arquivo > 0 && docProcesso.DataRecebimento.HasValue;
                    lnkArquivoEnviado.ClientSideEvents.Click =
                                    string.Format(@"
                                    function(s, e) {{ 
                                        window.open('ViewArqPDF.aspx?Arquivo={0}', '_blank'); 
                                    }}",
                                    docProcesso.Arquivo);

                    GnOcorrenciaProcessoCDL ultimaOcorrencia = Singleton<GnOcorrenciaProcessoBLL>.Instance.GetUltimaOcorrencia(docProcesso.GnProcesso);
                    if (ultimaOcorrencia != null && ultimaOcorrencia.FiscStatusFicalizacao.Id == (int)TipoOcorrenciaProcesso.DocRecebidaWeb)
                    {
                        docRecebidaWeb = true;
                        lnkReenviar.ClientVisible = false;
                    }
                    else if ((docProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardandoUpload) ||
                            docProcesso.GnProcesso.StatusProcesso.Id.Equals((int)TipoOcorrenciaProcesso.AguardCompleUsuario)) &&
                            docProcesso.FmAnalise == null)
                    {
                        lnkReenviar.ClientVisible = docProcesso.DataRecebimento.HasValue;
                    }
                    else
                    {
                        lnkReenviar.ClientVisible = docProcesso.DataRecebimento != null;
                    }

                    string requerido =
                        gridDocumentos.GetRowValues(GetVisibleIndexFromClientInstanceName(lnkReenviar.ClientInstanceName), "OBRIGATORIO").ToString();

                    enableBtnRequerido = !string.IsNullOrEmpty(requerido) && docProcesso.DataRecebimento == null;
                }
                Session.Remove("ArquivoEnviado");
                CarregarArquivos();
            }
        }

        bool enableBtnRequerido = false, docRecebidaWeb = false, mostraLinkArquivo = false;
        protected void cbpEnviar_CustomJSProperties(object sender, DevExpress.Web.CustomJSPropertiesEventArgs e)
        {
            e.Properties["cpRequeridoEnabled"] = enableBtnRequerido;
            e.Properties["cpDocRecebida"] = docRecebidaWeb;
            ASPxCallbackPanel cbpEnviar = (ASPxCallbackPanel)sender;
            if (cbpEnviar.IsCallback)
            {
                string requerido =
                        gridDocumentos.GetRowValues(GetVisibleIndexFromClientInstanceName(cbpEnviar.ClientInstanceName), "OBRIGATORIO").ToString();
                ASPxButton btnRequerido =
                gridDocumentos.FindRowCellTemplateControl(GetVisibleIndexFromClientInstanceName(cbpEnviar.ClientInstanceName), null, "btnNaoRequerido") as ASPxButton;
                ASPxLabel lbl = cbpEnviar.FindControl("lblDataEnvio") as ASPxLabel;

                e.Properties["cpRequeridoEnabled"] = !string.IsNullOrEmpty(requerido) && string.IsNullOrEmpty(lbl.Text.Trim());
            }
        }

        int GetVisibleIndexFromClientInstanceName(string clientInstanceName)
        {
            if (string.IsNullOrEmpty(clientInstanceName))
            {
                return -1;
            }
            int visibleIndex = -1;
            string visibleIndexExtracted = string.Empty;
            for (int i = 0; i < clientInstanceName.Length; i++)
            {
                if (char.IsDigit(clientInstanceName[i]))
                {
                    visibleIndexExtracted += clientInstanceName[i].ToString();
                }
            }
            if (!string.IsNullOrEmpty(visibleIndexExtracted))
            {
                visibleIndex = int.Parse(visibleIndexExtracted);
            }
            return visibleIndex;
        }

    }
}