using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using System.Collections;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using DevExpress.Web;
using System.IO;
using NHibernate.Mapping;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Model.BLL.Erp;
using FEESC.Framework.CDL;
using System.Drawing;
using FEESC.Framework.CooliteTool.MessageFactory;
using Coolite.Ext.Web;

namespace FEESC.Web.App.WebUserControls
{
    public partial class UploadArquivosCMSDK : System.Web.UI.UserControl
    {

        public int Processo
        {
            set
            {
                Session["UploadArquivosCMSDK_idProcesso"] = value;
                //força a atualização da listagem de documentos na troca do processo
                listaDocumentos();

            }
            get { return int.Parse(Session["UploadArquivosCMSDK_idProcesso"].ToString()); }
        }

        protected ProcessoCDL getProcesso()
        {
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Processo);
            return processo;
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        /*  public void listaDocumentos()
          {
              ProcessoCDL processo = getProcesso();
              if (processo != null)
              {
                  IList<VsDocProcessoCDL> docprocesso = Singleton<VsDocProcessoBLL>.Instance.GetListaDocProcesso(processo.Id);
                  IList<DocumentoCDL> docs = new List<DocumentoCDL>();
                  if (docprocesso.Count > 0)
                  {
                      foreach (VsDocProcessoCDL docproc in docprocesso)
                      {
                          bool Insert = true;
                          VsDocProcessoUploadCDL dpu = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(docproc.Id);
                          if (dpu != null)
                              if (dpu.Deferido)
                              {
                                  Insert = false;
                              }
                          if (Insert)
                          {
                              DocumentoCDL doc = Singleton<DocumentoBLL>.Instance.SelectByKey(docproc.IdDocumento);
                              if (!docs.Contains(doc))
                                  docs.Add(doc);
                          }
                      }
                  }

                  gridDocumentos.DataSource = docs;
                  gridDocumentos.DataBind();

                  ASPxButton1.Enabled = (docs.Count > 0);

                  pnlDocumentosAdicionais.Visible = false;
                  btnMostrarDocumentosAdicionais.Visible = true;
              }
          }
          */

        public void listaDocumentos()
        {
            var processo = getProcesso();
            if (processo != null)
            {
                //var docprocesso = Singleton<ViDocumentoProcessoBLL>.Instance.GetDocumentosProcesso(processo.Id);
                var docprocesso = Singleton<ViDocumentoProcessoBLL>.Instance.RetornaDocumentosProcessoNovo(processo.Id);

                gridDocumentos.DataSource = docprocesso;
                gridDocumentos.DataBind();

                //ASPxButton1.Enabled = true;

                pnlDocumentosAdicionais.Visible = false;
                btnMostrarDocumentosAdicionais.Visible = true;
            }
        }
        protected void gridDocumentos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField idDocumento = (HiddenField)e.Row.FindControl("hfIdDocumento");
                idDocumento.Value = ((ViDocumentoProcessoCDL)e.Row.DataItem).IdDocumento.ToString();
                HiddenField idDocumentoProc = (HiddenField)e.Row.FindControl("hfIdDocumentoProc");
                idDocumentoProc.Value = ((ViDocumentoProcessoCDL)e.Row.DataItem).IdDocProcesso.ToString();

                if (e.Row.RowIndex != -1)
                {
                    if (((ViDocumentoProcessoCDL)e.Row.DataItem).Situacao.ToString() == "Arquivo não Enviado")
                    {
                        e.Row.Cells[1].ForeColor = Color.Red;
                        e.Row.Cells[1].BackColor = Color.White;
                    }
                    else
                        if (((ViDocumentoProcessoCDL)e.Row.DataItem).Situacao.ToString() == "Em Análise")
                        {
                            e.Row.Cells[1].ForeColor = Color.DarkBlue;
                            e.Row.Cells[1].BackColor = Color.White;
                            //e.Row.Enabled = false;
                        }
                        else if (((ViDocumentoProcessoCDL)e.Row.DataItem).Situacao.ToString() == "Indeferido")
                        {
                            e.Row.Cells[1].ForeColor = Color.Brown;
                            e.Row.Cells[1].BackColor = Color.White;
                        }
                }
            }

            /*   ProcessoCDL processo = getProcesso();
               if (e.Row.RowType == DataControlRowType.DataRow)
               {
                   VsDocProcessoUploadCDL dpu = null;
                   HiddenField idDocumento = (HiddenField)e.Row.FindControl("hfIdDocumento");
                   idDocumento.Value = ((DocumentoCDL)e.Row.DataItem).Id.ToString();

                   e.Row.Enabled = true;

                   if (e.Row.RowIndex != -1)
                   {
                       DocumentoCDL dd = Singleton<DocumentoBLL>.Instance.GetTipoDocumentoAdicionalVisa();
                       if (dd.Id != int.Parse(idDocumento.Value))
                       {
                           VsDocProcessoCDL dp = Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso(Processo,
                                                                      int.Parse(idDocumento.Value));

                           dpu = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(dp.Id);

                           if (dpu == null)
                           {
                               e.Row.Cells[0].Text = "Arquivo não Enviado";
                               e.Row.Cells[0].ForeColor = Color.Red;
                               e.Row.Cells[0].BackColor = Color.White;
                           }
                           else
                               if ((!dpu.Deferido) && (dpu.Descricao_deferido == null))
                               {
                                   e.Row.Cells[0].Text = "Em Análise";
                                   e.Row.Cells[0].ForeColor = Color.DarkBlue;
                                   e.Row.Cells[0].BackColor = Color.White;
                                   //e.Row.Enabled = false;
                               }
                               else if ((!dpu.Deferido) && (dpu.Descricao_deferido != null))
                               {
                                   e.Row.Cells[0].Text = "Indeferido";
                                   e.Row.Cells[0].ForeColor = Color.Brown;
                                   e.Row.Cells[0].BackColor = Color.White;
                               }
                       }
                       else
                       {
                           e.Row.Cells[0].Text = "Em Análise";
                           e.Row.Cells[0].ForeColor = Color.DarkBlue;
                           e.Row.Cells[0].BackColor = Color.White;
                       }
                   }
               }*/
        }


        private bool VerificaExtensao(string arquivo)
        {
            bool valido = false;
            string fileExtension = System.IO.Path.GetExtension(arquivo).ToLower();
            foreach (string ext in new string[] { ".pdf" })
            {
                if (fileExtension == ext)
                    valido = true;
            }
            return valido;
        }

        private void uploadArquivos()
        {

            foreach (GridViewRow row in gridDocumentos.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    FileUpload u = (FileUpload)row.FindControl("FileUpload");
                    HiddenField idDocumento = (HiddenField)row.FindControl("hfIdDocumento");
                    HiddenField idDocumentoProc = (HiddenField)row.FindControl("hfIdDocumentoProc");
                    byte[] bytes = new byte[u.FileContent.Length];
                    bytes = u.FileBytes;
                    if (u.HasFile)
                    {
                        if (VerificaExtensao(u.FileName))
                        {
                            string tipoArquivo = u.FileName;
                            tipoArquivo = tipoArquivo.Substring(tipoArquivo.LastIndexOf(".") + 1).ToUpper();
                            if (bytes.Length > 0)
                                gravaArquivo(int.Parse(idDocumento.Value), bytes, u.FileName, int.Parse(idDocumentoProc.Value));
                        }
                        else
                        {
                            CooliteMsg.ShowMessageErro("Arquivo inválido: " + u.FileName + " . Somente Arquivos formato PDF!");
                        }
                    }
                }
            }

            //Documentos adicionais
            foreach (GridViewRow row in gridDocumentosAdicionais.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    TextBox txtDescricao = (TextBox)row.FindControl("txtDescricao");
                    FileUpload u = (FileUpload)row.FindControl("FileUpload");
                    byte[] bytes = new byte[u.FileContent.Length];
                    bytes = u.FileBytes;
                    if (u.HasFile)
                    {
                        if (VerificaExtensao(u.FileName))
                        {
                            string tipoArquivo = u.FileName;
                            tipoArquivo = tipoArquivo.Substring(tipoArquivo.LastIndexOf(".") + 1).ToUpper();
                            if (bytes.Length > 0)
                                gravaArquivo(null, bytes, txtDescricao.Text.ToUpper(), 0);
                            txtDescricao.Text = "";
                        }
                        else
                        {
                            CooliteMsg.ShowMessageErro("Arquivo inválido: " + u.FileName + " . Somente Arquivos formato PDF!");
                        }
                    }
                }
            }
        }

        protected void gravaArquivo(int? idDocumento, byte[] bytes, string descricao, int idDocumentoProc)
        {
            ProcessoCDL processo = getProcesso();
            DocumentoCDL dc = null;
            VsDocProcessoCDL docprocesso = null;
            try
            {
                if (idDocumento.HasValue)
                {
                    dc = Singleton<DocumentoBLL>.Instance.SelectByKey(idDocumento);
                }
                else
                {
                    dc = Singleton<DocumentoBLL>.Instance.GetTipoDocumentoAdicionalVisa();

                    docprocesso = new VsDocProcessoCDL();
                    docprocesso.IdDocumento = dc.Id;
                    docprocesso.IdProcesso = processo.Id;
                    docprocesso.DataGeracao = DateTime.Now.Date;
                    docprocesso.Descricao = descricao;
                    Singleton<VsDocProcessoBLL>.Instance.Insert(docprocesso);
                }

                //int idDoc = Singleton<DocumentoERPBLL>.Instance.GravaArquivoCMSDK(bytes,
                //                                                                  descricao,
                //                                                                  processo,
                //                                                                  dc.Id);

                //if (idDoc > 0)
                //{
                int idPessoaLogada = 0;
                int idUsuarioLogado = 0;
                if (Session["USUARIO_PRACA"] != null)
                {
                    idUsuarioLogado = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
                }
                else
                {
                    ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                    if (Session["Contador"] != null)
                    {
                        idPessoaLogada = ((ViPessoaTodasCDL)Session["Contador"]).Id;
                    }
                    else
                    {
                        if (pessoa != null)
                            idPessoaLogada = pessoa.Id;
                    }
                }

                if (idDocumento.HasValue)
                    docprocesso = Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso(Processo, dc.Id, idDocumentoProc);

                Singleton<VsDocProcessoUploadBLL>.Instance.GravaDocumentoProcessoUpload(idPessoaLogada, idUsuarioLogado, bytes, docprocesso);

                //Alvará Sanitário anterior (CÓPIA) = 86
                if (dc.Id == 86)
                {//Declaração de que o Alvará Sanitário foi Extraviado (caso não possuir a cópia do Alvará) = 87
                    VsDocProcessoCDL doc = Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso(Processo, 87, 0);
                    if (doc != null)
                        Singleton<VsDocProcessoBLL>.Instance.DeletaDocProcesso(doc);
                }
                //}
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {

        }

        protected void gridDocumentos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Documento")
            {

            }
        }

        protected void gridDocumentos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ASPxButton1_Click(object sender, EventArgs e)
        {
            Session["docsAdicionais"] = null;
            uploadArquivos();

            listaDocumentos();
        }

        protected void btnMostrarDocumentosAdicionais_Click(object sender, EventArgs e)
        {
            IList lista;
            bool novo;

            if (Session["docsAdicionais"] == null)
            {
                lista = new System.Collections.ArrayList();
                novo = true;
            }
            else
            {
                lista = (ArrayList)Session["docsAdicionais"];
                novo = false;
            }

            if (novo)
            {
                for (int i = 0; i < 1; i++)
                {
                    lista.Add(i);
                }
            }
            else
            {
                lista.Add(1);
            }

            gridDocumentosAdicionais.DataSource = lista;
            gridDocumentosAdicionais.DataBind();

            pnlDocumentosAdicionais.Visible = true;

            Session["docsAdicionais"] = lista;
        }
    }
}