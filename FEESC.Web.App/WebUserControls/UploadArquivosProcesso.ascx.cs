using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using System.Collections;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using DevExpress.Web;
using FEESC.Framework.DynamicFactory.Mensagens;
using System.Web.UI;
using System.Web;
using System.IO;
using System.Web.UI.HtmlControls;

namespace FEESC.Web.App.WebUserControls
{
    public partial class UploadArquivosProcesso : System.Web.UI.UserControl
    {

        private const int TIPO_PROCESSO_CORTE_VEGETACAO = 168;

        public int Processo
        {
            set
            {
                Session["uploadArquivos_idProcesso"] = value;
                //força a atualização da listagem de documentos na troca do processo
                //listaDocumentos();
            }
            get { return int.Parse(Session["uploadArquivos_idProcesso"].ToString()); }
        }

        public bool PermitirUploadDeArquivos
        {
            set
            {
                Session["uploadArquivos_permitirUpload"] = value;
                lnkDocsAdicionais.Enabled = value;            
            }
            get
            {
                if (Session["uploadArquivos_permitirUpload"] == null)
                    Session["uploadArquivos_permitirUpload"] = true;
                
                return (bool)Session["uploadArquivos_permitirUpload"];
            }
        }

        protected GnProcessoCDL getProcesso()
        {
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(Processo);
            return processo;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            listaDocumentos();
        }

        public void listaDocumentos()
        {
            GnProcessoCDL processo = getProcesso();
            if (processo != null)
            {
                IList<GnDocProcessoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentosProcesso(processo);

                gridDocumentos.DataSource = docs;
                gridDocumentos.DataBind();
                bool habilita = true;
                if (processo.StatusProcesso.Id == 112)//FINALIZADO
                    habilita = false;
                else
                {
                    if (docs != null)
                    {
                        foreach (GnDocProcessoCDL g in docs)
                        {
                            if (g.DataRecebimento == null)
                            {
                                habilita = true;
                                break;
                            }
                            else habilita = false;
                        }
                    }
                    else habilita = false;
                }
                lnkDocsAdicionais.Enabled = habilita;
            }
            lnkDocsAdicionais.Visible = true;
        }

        protected void gridDocumentos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            GnProcessoCDL processo = getProcesso();
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField idDocumento = (HiddenField)e.Row.FindControl("hfIdDocumento");               
                ASPxUploadControl uploadControl = (ASPxUploadControl)e.Row.FindControl("uploadControl");
                ASPxLabel lblDataUpload = (ASPxLabel)e.Row.FindControl("lblDataUpload");
                Label lblDeferido = (Label)e.Row.FindControl("lblDeferido");
                Label lblParecer = (Label)e.Row.FindControl("lblParecer");

                GnDocProcessoCDL docProcesso = Singleton<GnDocProcessoBLL>.Instance.SelectByKey(int.Parse(idDocumento.Value));
                if (docProcesso.FmAnalise == null)
                    lblDeferido.Text = "n/a";
                else
                    if (!docProcesso.FmAnalise.Concluido)
                        lblDeferido.Text = "n/a";
                    else
                        lblDeferido.Text = docProcesso.Deferido.Value == 'S' ? "Sim" : "Não";

                if (docProcesso.DataRecebimento.HasValue)
                {
                    lblDataUpload.Text = docProcesso.DataRecebimento.Value.ToString();
                    lblDataUpload.Visible = true;
                    uploadControl.Visible = false;
                }
                else
                {
                    lblDataUpload.Visible = false;
                    uploadControl.Visible = true;
                }              
            }
        }

        protected void uploadControl_FileUploadComplete(object sender, FileUploadCompleteEventArgs e)
        {
            if (e.IsValid)
            {
                ASPxUploadControl u = (ASPxUploadControl)sender;
                HiddenField hf = (HiddenField)u.NamingContainer.FindControl("hfIdDocumento");
                UploadArquivosRefactory(e.UploadedFile, int.Parse(hf.Value));
            }
        }

        private void UploadArquivosRefactory(UploadedFile arquivo, int idDocumento)
        {
            byte[] bytes = new byte[arquivo.ContentLength];
            bytes = arquivo.FileBytes;

            string tipoArquivo = arquivo.FileName;
            tipoArquivo = tipoArquivo.Substring(tipoArquivo.LastIndexOf(".") + 1).ToUpper();

            GnDocProcessoCDL gnDocProcesso = new GnDocProcessoCDL();

            if (bytes.Length > 0)
            {
                //gravar o documento para processos derivados ou de origem, caso estes existam
                gravaArquivo(idDocumento, bytes, tipoArquivo, arquivo.FileName, out gnDocProcesso);

                GnProcessoCDL processo = getProcesso();

                //caso possua processos derivados, verifica se a documentação é compatível
                IList<GnProcessoDerivadoCDL> processos =
                    Singleton<GnProcessoDerivadoBLL>.Instance.listaProcessosDerivadoProcesso(processo.Id);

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
                    Singleton<GnProcessoDerivadoBLL>.Instance.getProcessoOrigem(processo.Id);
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
            //Singleton<GnProcessoBLL>.Instance.AtualizaStatusProcessoAposUpload(gnDocProcesso.GnProcesso, GnProcessoBLL.TipoDocumento.Virtual);
        }

        private void UploadArquivoAdicional(UploadedFile arquivo)
        {
            GnDocProcessoCDL gnDocProcesso = new GnDocProcessoCDL();
            byte[] bytes = new byte[arquivo.FileContent.Length];
            bytes = arquivo.FileBytes;
            string tipoArquivo = arquivo.FileName;
            tipoArquivo = tipoArquivo.Substring(tipoArquivo.LastIndexOf(".") + 1).ToUpper();
            if (bytes.Length > 0)
                gravaArquivo(null, bytes, tipoArquivo, arquivo.FileName, out gnDocProcesso);

            //APOS ENVIAR TODOS ARQUIVOS ATUALIUZAR STATUS DO PROCESSO E GERAS OCORRENCIA
            //Singleton<GnProcessoBLL>.Instance.AtualizaStatusProcessoAposUpload(gnDocProcesso.GnProcesso, GnProcessoBLL.TipoDocumento.Virtual);
        }

        private static GnProcessoCDL GetGnProcesso(HiddenField idDocumento)
        {
            GnDocProcessoCDL docProcesso = Singleton<GnDocProcessoBLL>.Instance.SelectByKey(int.Parse(idDocumento.Value));
            return docProcesso.GnProcesso;
        }

        protected void gravaArquivo(int? idDocumento, byte[] bytes, string formato,
            string descricao, out GnDocProcessoCDL gnDocProcessoOut)
        {
            GnProcessoCDL processo;
            DocumentoCDL documento = null;
            GnDocProcessoCDL docProcesso;
            try
            {
                processo = getProcesso();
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
                    docProcesso.GnProcesso = processo;
                    docProcesso.Documento = documento;
                    docProcesso.SolicitadoPortal = true;
                }

                if (documento.TipoDocumento == null)
                    throw new Exception(String.Concat("Documento sem tipo defenido para upload do arquivo:", documento.Descricao));

                //ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);                                
                ArquivoCDL arquivo = new ArquivoCDL();
                arquivo.Arquivo = bytes;
                arquivo.DataInclusao = DateTime.Now.Date;
                if (documento.Descricao.Length > 100)
                    arquivo.Descricao = documento.Descricao.Substring(0, 99);
                else arquivo.Descricao = documento.Descricao;
                if (formato != null)
                    arquivo.Formato = formato;
                Singleton<ArquivoBLL>.Instance.Insert(arquivo);
                /* int idDoc = Singleton<DocumentoERPBLL>.Instance.GravaArquivoCMSDK(bytes,
                                                                                  descricao.ToUpper(),
                                                                                  proc,
                                                                                  documento.Id);*/
                docProcesso.Arquivo = arquivo.Id;
                docProcesso.DataRecebimento = DateTime.Now;
                docProcesso.Situacao = '1';
                Singleton<GnDocProcessoBLL>.Instance.InsertOrUpdate(docProcesso);
                gnDocProcessoOut = docProcesso;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        //protected void btnUpload_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        uploadArquivos();
        //        listaDocumentos();
        //        Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx/dadosLicenca.aspx");
        //    }
        //    catch (Exception ex)
        //    {
        //        DevExpressMessage.ShowMessage("Erro ao tentar fazer upload, verifique se:\n\rvocê selecionou algum arquivo,\n\ro arquivo está em um formato válido (PDF),\n\ro tamanho do arquivo é menor que 2Mb.\nDetalhes: " + ex.Message);
        //    }
        //}

        protected void uploadAdicionais_FileUploadComplete(object sender, FileUploadCompleteEventArgs e)
        {
            if (e.IsValid)
            {
                UploadArquivoAdicional(e.UploadedFile);
            }
        }

        protected void lnkDocsAdicionais_Click(object sender, EventArgs e)
        {
            if (pnlDocsAdicionais.Visible)
            {
                pnlDocsAdicionais.Visible = false;
                lnkDocsAdicionais.Text = "Clique aqui para enviar documentos adicionais";
            }
            else
            {
                pnlDocsAdicionais.Visible = true;
                lnkDocsAdicionais.Text = "Clique aqui para não enviar documentos adicionais";
            }
        }
    }
}