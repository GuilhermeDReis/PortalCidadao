using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using DevExpress.Web;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Framework.CDL;
using System.Drawing;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.CDL.Fluxo;
using FEESC.Componentes.Log.Token;
using UCrypt.vb.ClassUCrypt;


namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class EnvioArquivo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.Processo == null)
            {
                Response.Redirect("~/Default.aspx");
            }
            else
            {
                ListaDocumentos();
                PopupEnvioArquivos1.DelegateEnvioConcluido += EnvioConcluido;
            }
        }

        private void ListaDocumentos()
        {
            //var processos = Singleton<ViDocumentoProcessoBLL>.Instance.GetDocumentosProcesso(Master.Processo.Id);

            FSqlDataSource1.SelectCommand = @"select dp.id id,
                                               dp.id_processo,
                                               dp.data_geracao,
                                               d.descricao || ' ' || dp.descricao descricao,
                                               up.data_recebimento data_envio,
                                               up.descricao_deferido deferimento
                                          from vs_doc_processo dp
                                         inner join vs_documento d
                                            on d.id = dp.id_documento
                                          left join vs_doc_processo_upload up
                                            on up.id_doc_processo = dp.id
                                         where dp.id_processo in (" + Master.Processo.Id + @")
                                           and nvl(up.id, 0) = (case
                                                 when up.id is not null then
                                                  (select max(id)
                                                     from vs_doc_processo_upload upo
                                                    where upo.id_doc_processo = dp.id)
                                                 else
                                                  0
                                               end)
                                         order by d.descricao desc";
            gvDocumentos.DetailRows.CollapseAllRows();
            gvDocumentos.DataBind();

            PopupEnvioArquivos1.ExtensoesPermitidas = new[] { ".pdf" };
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            PopupEnvioArquivos1.Processamento();
        }

        public void EnvioConcluido(UploadedFile[] arquivos)
        {
            if (arquivos == null || !arquivos[0].IsValid || arquivos[0].ContentLength <= 0) return;//|| !btnSolicitar.ClientEnabled) return;

            GravarArquivo(arquivos[0]);

            ListaDocumentos();

            btnSolicitar.ClientEnabled = true;
            //Response.Redirect(HttpContext.Current.Request.Url.AbsoluteUri);
        }

        private void GravarArquivo(UploadedFile arquivo)
        {
            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                ProcessoCDL processo = Master.Processo;
                DocumentoCDL dc = null;
                VsDocProcessoCDL docprocesso = null;

                if (!idHidden.Contains("id") || String.IsNullOrEmpty(idHidden.Get("id").ToString()))
                    return;
                var documentoProcesso = Singleton<ViDocumentoProcessoBLL>.Instance.SelectByKey(int.Parse(idHidden["id"].ToString()));
                int? idDocumento = documentoProcesso.IdDocumento;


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
                    docprocesso.DataGeracao = DateTime.Now;
                    docprocesso.Descricao = arquivo.FileName;
                    Singleton<VsDocProcessoBLL>.Instance.Insert(docprocesso);
                }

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
                    docprocesso = Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso(processo.Id, dc.Id, documentoProcesso.IdDocProcesso);

                Singleton<VsDocProcessoUploadBLL>.Instance.GravaDocumentoProcessoUpload(idPessoaLogada, idUsuarioLogado, arquivo.FileBytes, docprocesso, arquivo.FileName);

                //Alvará Sanitário anterior (CÓPIA) = 86
                if (dc.Id == 86)
                {
                    //Declaração de que o Alvará Sanitário foi Extraviado (caso não possuir a cópia do Alvará) = 87
                    VsDocProcessoCDL doc = Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso(processo.Id, 87, 0);
                    if (doc != null)
                        Singleton<VsDocProcessoBLL>.Instance.DeletaDocProcesso(doc);
                }

                byte[] arq = null;
                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaDocProcUploadPorIdDocProcesso(docprocesso.Id);
                if (procFile.Arquivo != null)
                    arq = procFile.Arquivo.Arquivo;
                if (arq == null)
                {
                    trans.Rollback();
                    Master.Master.MostrarAvisoCallback("Ocorreu um erro ao adicionar o arquivo. Favor tentar novamente.", gvDocumentos);

                }
                else if (!arquivo.FileBytes.Equals(arq))
                {
                    trans.Rollback();
                    Master.Master.MostrarAvisoCallback("Ocorreu um erro ao adicionar o arquivo. Favor tentar novamente.", gvDocumentos);
                }
                else
                {
                    trans.Commit();
                }
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                Master.Master.MostrarAvisoCallback("Ocorreu um erro ao adicionar o arquivo. Erro: " + token, gvDocumentos);
            }
        }

        private void GravarArquivo(Arquivo arquivo, int index)
        {
            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                ProcessoCDL processo = Master.Processo;
                DocumentoCDL dc = null;
                VsDocProcessoCDL docprocesso = null;

                var documentoProcesso = Singleton<ViDocumentoProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(gvDocumentos.GetRowValues(index, "ID")));
                int? idDocumento = documentoProcesso.IdDocumento;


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
                    docprocesso.DataGeracao = DateTime.Now;
                    docprocesso.Descricao = arquivo.FileName;
                    Singleton<VsDocProcessoBLL>.Instance.Insert(docprocesso);
                }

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
                    docprocesso = Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso(processo.Id, dc.Id, documentoProcesso.IdDocProcesso);

                Singleton<VsDocProcessoUploadBLL>.Instance.GravaDocumentoProcessoUpload(idPessoaLogada, idUsuarioLogado, arquivo.Bytes, docprocesso, arquivo.FileName);

                //Alvará Sanitário anterior (CÓPIA) = 86
                if (dc.Id == 86)
                {
                    //Declaração de que o Alvará Sanitário foi Extraviado (caso não possuir a cópia do Alvará) = 87
                    VsDocProcessoCDL doc = Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso(processo.Id, 87, 0);
                    if (doc != null)
                        Singleton<VsDocProcessoBLL>.Instance.DeletaDocProcesso(doc);
                }

                byte[] arq = null;
                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaDocProcUploadPorIdDocProcesso(docprocesso.Id);
                if (procFile.Arquivo != null)
                    arq = procFile.Arquivo.Arquivo;
                if (arq == null)
                {
                    trans.Rollback();
                    Master.Master.MostrarAvisoCallback("Ocorreu um erro ao adicionar o arquivo. Favor tentar novamente.", gvDocumentos);

                }
                else if (!arquivo.Bytes.Equals(arq))
                {
                    trans.Rollback();
                    Master.Master.MostrarAvisoCallback("Ocorreu um erro ao adicionar o arquivo. Favor tentar novamente.", gvDocumentos);
                }
                else
                {
                    trans.Commit();
                }
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                Master.Master.MostrarAvisoCallback("Ocorreu um erro ao adicionar o arquivo. Erro: " + token, gvDocumentos);
            }
        }

        protected void gvDocumentos_HtmlDataCellPrepared(object sender, ASPxGridViewTableDataCellEventArgs e)
        {
            var processo = Master.Processo;
            bool emAnalise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(processo.Id);

            if (e.DataColumn.FieldName.Equals("Situacao") && e.CellValue != null)
            {
                switch (e.CellValue.ToString())
                {
                    case "Arquivo não Enviado":
                        {
                            e.Cell.ForeColor = Color.Red;
                            break;
                        }
                    case "Arquivo enviado":
                        {
                            e.Cell.ForeColor = Color.DarkBlue;
                            break;
                        }
                    case "Deferido":
                        {
                            e.Cell.ForeColor = Color.Green;
                            break;
                        }
                }

                if (e.CellValue.ToString().StartsWith("Indeferido"))
                {
                    e.Cell.ForeColor = Color.Brown;
                }
            }
            //else if (e.DataColumn.FieldName.Equals("Arquivo"))
            //{
            //    var cbpEnviar = e.Cell.FindControl("cbpEnviar") as ASPxCallbackPanel;
            //    var cbpEnviado = e.Cell.FindControl("cbpEnviado") as ASPxCallbackPanel;

            //    var dataEnvio = gvDocumentos.GetRowValues(e.VisibleIndex, "DATA_ENVIO");
            //    cbpEnviar.ClientVisible = dataEnvio == null;
            //    cbpEnviado.ClientVisible = !cbpEnviar.ClientVisible;

            //    if(dataEnvio != null)
            //    {
            //        var lbDataEnvio = cbpEnviado.FindControl("lbDataEnvio") as ASPxLabel;
            //        lbDataEnvio.Text = "Documento enviado em: " + dataEnvio;
            //    }
            //}
        }

        protected void gvDocumentos_DetailRowGetButtonVisibility(object sender, ASPxGridViewDetailRowButtonEventArgs e)
        {
            if (gvDocumentos.GetRowValues(e.VisibleIndex, "Situacao") == null)
            {
                e.ButtonState = GridViewDetailRowButtonState.Visible;
                return;
            }
            var situacao = gvDocumentos.GetRowValues(e.VisibleIndex, "Situacao").ToString();
            e.ButtonState = situacao == "Indeferido" ? GridViewDetailRowButtonState.Visible : GridViewDetailRowButtonState.Hidden;
        }

        protected void gvDocumentos_DetailRowExpandedChanged(object sender, ASPxGridViewDetailRowEventArgs e)
        {
            if (!e.Expanded)
                return;

            var index = int.Parse(idHiddenExpanded["index"].ToString());
            var idDoc = int.Parse(gvDocumentos.GetRowValues(index, "ID").ToString());

            var docProcesso = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(idDoc);
            var memo = gvDocumentos.FindDetailRowTemplateControl(index, "memoMotivoIndeferimento") as ASPxMemo;
            if (memo != null && docProcesso != null)
            {
                memo.Text = docProcesso.Descricao_deferido;
            }
        }

        protected void gvEnviosAnt_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            var index = int.Parse(idHiddenExpanded["index"].ToString());
            var idDoc = int.Parse(gvDocumentos.GetRowValues(index, "ID").ToString());

            gvEnviosAnt.DataSource = Singleton<VsDocProcessoUploadSemArquivoBLL>.Instance.RetornaListaArquivoAprovadoHist(idDoc);
            gvEnviosAnt.DataBind();
        }

        protected void gvEnviosAnt_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName != "Pessoa")
                return;

            var doc = ((ASPxGridView)sender).GetRow(e.ListSourceRowIndex) as VsDocProcessoUploadSemArquivoCDL;
            if (doc == null)
                return;

            if (doc.Id_pessoa_upload > 0)
            {
                var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(doc.Id_pessoa_upload);
                if (pessoa != null)
                    e.Value = pessoa.Nome;
                else
                    e.Value = doc.Id_pessoa_upload;
            }
            else if (doc.Id_usuario_upload > 0)
            {
                var usuario = Singleton<UsuarioBLL>.Instance.SelectByKey(doc.Id_usuario_upload);
                if (usuario != null)
                    e.Value = usuario.Nome;
                else
                    e.Value = doc.Id_usuario_upload;
            }
        }

        protected void gvEnviosAnt_CustomButtonCallback(object sender, ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            var proc = (int)((ASPxGridView)sender).GetRowValues(e.VisibleIndex, "ID");
            ASPxWebControl.RedirectOnCallback("EnvioArquivoDownload.aspx?id=" + proc);
        }

        protected void cbSolicitarAnalise_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var processo = Master.Processo;

            AlvaraSanitarioCDL alvSan = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
            VsAlvaraSanitIncRtCDL inclusaoRT = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(processo.Id);
            VsAlvaraSanitBaixaRtCDL baixaRT = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(processo.Id);
            LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);

            if (alvSan != null)
            {
                Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(alvSan);
            }
            else if (inclusaoRT != null)
            {
                IList<SwFiscSetorCDL> lista = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresAlvara(inclusaoRT.AlvaraSanitario.Id);
                IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                setores.Add(lista[0]);
                Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(inclusaoRT.Processo, setores);
            }
            else if (baixaRT != null)
            {
                IList<SwFiscSetorCDL> lista = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresAlvara(baixaRT.AlvaraSanitario.Id);
                IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                setores.Add(lista[0]);
                Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(baixaRT.Processo, setores);
            }
            else if (licenca != null)
            {
                IList<SwFiscSetorCDL> lista = Singleton<LicencaTransporteBLL>.Instance.RetornaSetoresLicenca(licenca.Id);
                IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                setores.Add(lista[0]);
                Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(licenca.Processo, setores);
            }

            int idUsuarioLogado = 0;

            if (Session["USUARIO_PRACA"] != null)
            {
                idUsuarioLogado = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
            }

            ViProcessoERPCDL procERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(processo.ChaveErpProtocolo);

            if (procERP != null)
            {
                SwFiscFiscalizacaoBLL proc = new SwFiscFiscalizacaoBLL();
                proc.CriaAndamentoERP(procERP.Exercicio.ToString(),
                                 procERP.Numero,
                                 int.Parse(procERP.TipoProtocolo),
                                 int.Parse(procERP.DepartamentoOrigem),
                                 int.Parse(procERP.DepartamentoDestino),
                                 0, 0, 0, DateTime.Today, "14", 0, DateTime.Today, "Aguardando análise de documentação", DateTime.Today, idUsuarioLogado);

            }
        }

        protected void lbEmAnalise_Init(object sender, EventArgs e)
        {
            var processo = Master.Processo;
            bool emAnalise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(processo.Id);
            lbEmAnalise.ClientVisible = emAnalise;
        }

        protected void gvDocumentos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvDocumentos.DataBind();
        }

        protected void lbMotivoIndef_Init(object sender, EventArgs e)
        {
            var processo = Master.Processo;

            bool emAnalise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(processo.Id);
            if (!emAnalise)
            {
                var analise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaUltimaAnalisePorProcesso(processo.Id);
                if (analise != null && !analise.Aprovado && analise.DataConclusao != null)
                {
                    lbMotivoIndef.Text = analise.Observacao;
                    lbMotivoIndef.ClientVisible = true;
                }
            }
        }

        protected void gvDocumentos_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("Situacao"))
            {
                var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(int.Parse(gvDocumentos.GetRowValues(e.ListSourceRowIndex, "ID").ToString()));
                if (doc == null)
                    e.Value = "Arquivo não Enviado";
                else if (!doc.Deferido && String.IsNullOrEmpty(doc.Descricao_deferido))
                    e.Value = "Arquivo enviado";
                else if (!doc.Deferido && !String.IsNullOrEmpty(doc.Descricao_deferido))
                    e.Value = "Indeferido";
                else if (doc.Deferido)
                    e.Value = "Deferido";
            }
        }

        protected void btnSolicitar_Click(object sender, EventArgs e)
        {
            var processo = Master.Processo;

            var existe = Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(processo.Id);
            string redirec = "";

            if (existe)
                return;

            var transaction = Singleton<VsAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                AlvaraSanitarioCDL alvSan = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                VsAlvaraSanitIncRtCDL inclusaoRT = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(processo.Id);
                VsAlvaraSanitBaixaRtCDL baixaRT = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(processo.Id);
                LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);
                VsAlvaraInclusaoAtividadeCDL inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(processo.Id);

                if (inclusao != null)
                {
                    List<VsAtoSetorFiscalizacaoCDL> lista = new List<VsAtoSetorFiscalizacaoCDL>();
                    var atosInc = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inclusao.Id);
                    var listIdsAtos = new List<int>();
                    foreach (var item in atosInc)
                        listIdsAtos.Add(item.Ato.Id);
                    lista = (List<VsAtoSetorFiscalizacaoCDL>)Singleton<VsAtoSetorFiscalizacaoBLL>.Instance.RetornaListaPorListaDeAtos(listIdsAtos);

                    if (lista == null || lista.Count == 0)
                    {
                        transaction.Rollback();
                        Master.Master.MostrarAviso("O Ato não está vinculado a nenhum setor, entrar em contato com a VISA na Coordenação De Fiscalização de Processos");
                        return;
                    }

                    var setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(lista[0].Id_Setor);
                    IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                    setores.Add(setor);
                    Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(inclusao.Processo, setores);
                    redirec = "~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.aspx";
                }
                else if (alvSan != null)
                {

                    var lista = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresAlvara(alvSan.Id);
                    if (lista == null || lista.Count == 0)
                    {
                        transaction.Rollback();
                        Master.Master.MostrarAviso("O Ato não está vinculado a nenhum setor, entrar em contato com a VISA na Coordenação De Fiscalização de Processos");
                        return;
                    }
                    var setorEncaminhado = lista[0];
                    IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                    setores.Add(setorEncaminhado);
                    Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(alvSan.Processo, setores);
                    redirec = "~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.aspx";
                }
                else if (inclusaoRT != null)
                {
                    IList<SwFiscSetorCDL> lista = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresAlvara(inclusaoRT.AlvaraSanitario.Id);
                    if (lista == null || lista.Count == 0)
                    {
                        transaction.Rollback();
                        Master.Master.MostrarAviso("O Ato não está vinculado a nenhum setor, entrar em contato com a VISA na Coordenação De Fiscalização de Processos");
                        return;
                    }
                    IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                    setores.Add(lista[0]);
                    Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(inclusaoRT.Processo, setores);
                    redirec = "~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.aspx";

                }
                else if (baixaRT != null)
                {
                    IList<SwFiscSetorCDL> lista = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresAlvara(baixaRT.AlvaraSanitario.Id);
                    if (lista == null || lista.Count == 0)
                    {
                        transaction.Rollback();
                        Master.Master.MostrarAviso("O Ato não está vinculado a nenhum setor, entrar em contato com a VISA na Coordenação De Fiscalização de Processos");
                        return;
                    }
                    IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                    setores.Add(lista[0]);
                    Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(baixaRT.Processo, setores);
                    redirec = "~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.aspx";

                }
                else if (licenca != null)
                {
                    IList<SwFiscSetorCDL> lista = Singleton<LicencaTransporteBLL>.Instance.RetornaSetoresLicenca(licenca.Id);
                    if (lista == null || lista.Count == 0)
                    {
                        transaction.Rollback();
                        Master.Master.MostrarAviso("O Ato não está vinculado a nenhum setor, entrar em contato com a VISA na Coordenação De Fiscalização de Processos");
                        return;
                    }
                    IList<SwFiscSetorCDL> setores = new List<SwFiscSetorCDL>();
                    setores.Add(lista[0]);
                    Singleton<VsAnaliseDocumentacaoBLL>.Instance.GravarAnaliseDocumentacao(licenca.Processo, setores);
                    redirec = "~/Pages/Visa/Peticoes/LicencaTransporte/Licenca.aspx";

                }

                int idUsuarioLogado = 0;

                if (Session["USUARIO_PRACA"] != null)
                {
                    idUsuarioLogado = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
                }

                ViProcessoERPCDL procERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(processo.ChaveErpProtocolo);

                if (procERP != null)
                {
                    SwFiscFiscalizacaoBLL proc = new SwFiscFiscalizacaoBLL();
                    proc.CriaAndamentoERP(procERP.Exercicio.ToString(),
                                     procERP.Numero,
                                     int.Parse(procERP.TipoProtocolo),
                                     int.Parse(procERP.DepartamentoOrigem),
                                     int.Parse(procERP.DepartamentoDestino),
                                     0, 0, 0, DateTime.Today, "14", 0, DateTime.Today, "Aguardando análise de documentação", DateTime.Today, idUsuarioLogado);

                }

                transaction.Commit();
                Response.Redirect(redirec);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                var token = Global.Log(ex);
                Master.Master.MostrarAviso("Ocorreu um erro ao tentar solicitar análise de documentos. Erro:" + token);
            }
        }

        protected void btnSolicitar_Load(object sender, EventArgs e)
        {
            bool emAnalise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(Master.Processo.Id);
            bool docEmAnalise = Singleton<ViDocumentoProcessoBLL>.Instance.ExisteDocEmAnalise(Master.Processo.Id);
            if (emAnalise)
            {
                btnSolicitar.ClientEnabled = false;
            }
            else if (docEmAnalise && !emAnalise)
            {
                btnSolicitar.ClientEnabled = true;
            }
            else if (!docEmAnalise && !emAnalise)
            {
                btnSolicitar.ClientEnabled = false;
            }
        }

        protected void btnAddOutros_Click(object sender, EventArgs e)
        {
            var trans = Singleton<VsDocProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {

                var docprocesso = new VsDocProcessoCDL();
                docprocesso.Descricao = "(" + tbNomeDoc.Text + ")";
                docprocesso.DataGeracao = DateTime.Now;
                docprocesso.IdProcesso = Master.Processo.Id;
                docprocesso.IdDocumento = 459;

                Singleton<VsDocProcessoBLL>.Instance.Insert(docprocesso);

                UploadedFile[] arquivos = upItem.UploadedFiles;

                if (arquivos == null || !arquivos[0].IsValid || arquivos[0].ContentLength <= 0) return;//|| !btnSolicitar.ClientEnabled) return;

                ProcessoCDL processo = Master.Processo;
                DocumentoCDL dc = null;
                int? idDocumento = 459;

                if (idDocumento.HasValue)
                {
                    dc = Singleton<DocumentoBLL>.Instance.SelectByKey(idDocumento);
                }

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
                    docprocesso = Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso(processo.Id, dc.Id, docprocesso.Id);

                Singleton<VsDocProcessoUploadBLL>.Instance.GravaDocumentoProcessoUpload(idPessoaLogada, idUsuarioLogado, arquivos[0].FileBytes, docprocesso, arquivos[0].FileName);

                //Alvará Sanitário anterior (CÓPIA) = 86
                if (dc.Id == 86)
                {
                    //Declaração de que o Alvará Sanitário foi Extraviado (caso não possuir a cópia do Alvará) = 87
                    VsDocProcessoCDL doc = Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso(processo.Id, 87, 0);
                    if (doc != null)
                        Singleton<VsDocProcessoBLL>.Instance.DeletaDocProcesso(doc);
                }

                ListaDocumentos();

                btnSolicitar.ClientEnabled = true;
                popupEnviaOutro.ShowOnPageLoad = false;

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um erro ao adicionar o arquivo. Erro: " + token);
            }
        }

        protected void lbIndef_Init(object sender, EventArgs e)
        {
            var processo = Master.Processo;

            bool emAnalise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(processo.Id);
            if (!emAnalise)
            {
                var analise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaUltimaAnalisePorProcesso(processo.Id);
                if (analise != null && !analise.Aprovado && analise.DataConclusao != null)
                {
                    lbIndef.Text = "A análise foi indeferida no dia " + analise.DataConclusao + ", abaixo você pode ver o motivo do indeferimento:";
                    lbIndef.ClientVisible = true;
                }
            }
        }

        protected void lbTitulo_Init(object sender, EventArgs e)
        {
            var processo = Master.Processo;

            lbTitulo.Text = "Análise do processo " + processo.ToString();
        }

        protected void ucAnexo_FileUploadComplete(object sender, FileUploadCompleteEventArgs e)
        {
            if (Session["vis_oc_arquivos"] == null)
                Session["vis_oc_arquivos"] = new List<Arquivo>();
            (Session["vis_oc_arquivos"] as List<Arquivo>).Add(new Arquivo
            {
                FileName = e.UploadedFile.FileName,
                Bytes = e.UploadedFile.FileBytes
            });
        }

        protected void ASPxCallback1_Callback(object source, CallbackEventArgs e)
        {
            if (Session["vis_oc_arquivos"] == null)
                return;

            var arquivos = Session["vis_oc_arquivos"] as List<Arquivo>;
            foreach (var arquivo in arquivos)
            {
                GravarArquivo(arquivo, Convert.ToInt32(e.Parameter));
            }

            Session["vis_oc_arquivos"] = null;
        }

        class Arquivo
        {
            public string FileName { get; set; }
            public byte[] Bytes { get; set; }
        }

        protected void cbpEnviar_Init(object sender, EventArgs e)
        {
            var cbpEnviar = sender as ASPxCallbackPanel;
            var container = cbpEnviar.NamingContainer as GridViewDataItemTemplateContainer;

            var dataEnvio = gvDocumentos.GetRowValues(container.VisibleIndex, "DATA_ENVIO");
            cbpEnviar.ClientVisible = String.IsNullOrEmpty(Convert.ToString(dataEnvio));

            var ucAnexo = cbpEnviar.FindControl("ucAnexo") as ASPxUploadControl;
            var btnEnvia = cbpEnviar.FindControl("btAdicionarAnexo") as ASPxButton;
            cbpEnviar.ClientInstanceName = "cbpEnviar" + container.VisibleIndex;
            ucAnexo.ClientInstanceName = "ucAnexo" + container.VisibleIndex;
            ucAnexo.ClientSideEvents.FilesUploadComplete = "function(s,e){ASPxCallback1.PerformCallback('" + container.VisibleIndex + "');}";
            btnEnvia.ClientSideEvents.Click = @"function(s,e){
                    if (" + ucAnexo.ClientInstanceName + @".GetText() == '') {
                        MostrarAvisoPopup('Nenhum arquivo para enviar!');
                        return;
                    }
                    MostrarFLoadingPanel();
                    " + ucAnexo.ClientInstanceName + @".Upload();
                    }";
        }

        protected void cbpEnviado_Init(object sender, EventArgs e)
        {
            var cbpEnviado = sender as ASPxCallbackPanel;
            var container = cbpEnviado.NamingContainer as GridViewDataItemTemplateContainer;
            cbpEnviado.ClientInstanceName = "cbpEnviado" + container.VisibleIndex;
            var dataEnvio = gvDocumentos.GetRowValues(container.VisibleIndex, "DATA_ENVIO");
            var lbData = cbpEnviado.FindControl("lbDataEnvio") as ASPxLabel;
            var btnVisualizar = cbpEnviado.FindControl("btnVisualizarArq") as ASPxButton;
            var btnReenviar = cbpEnviado.FindControl("btnReenviar") as ASPxButton;
            cbpEnviado.ClientVisible = !String.IsNullOrEmpty(Convert.ToString(dataEnvio));
            btnVisualizar.ClientSideEvents.Click = "function(s,e){ window.open('../../VisualizarDoc.aspx?idDoc=" + Singleton<ClassUCrypt>.Instance.Encrypt(Convert.ToString(gvDocumentos.GetRowValues(container.VisibleIndex, "ID"))) + "'); }";
            lbData.Text = "Documento enviado em:" + Convert.ToString(dataEnvio);

            btnReenviar.ClientSideEvents.Click = @"
            function(s, e) {
                cbpEnviar" + container.VisibleIndex + @".SetVisible(true);
                cbpEnviado" + container.VisibleIndex + @".SetVisible(false);

                if (hfReenviarArquivo.Contains('index')) {
                    eval('cbpEnviar' + hfReenviarArquivo.Get('index') + '.SetVisible(false)');
                    eval('cbpEnviado' + hfReenviarArquivo.Get('index') + '.SetVisible(true)');
                }

                hfReenviarArquivo.Set('index', '" + container.VisibleIndex + @"');
            }";
        }

        //protected void cbReenviar_Callback(object source, CallbackEventArgs e)
        //{
        //    if (String.IsNullOrEmpty(Convert.ToString(e.Parameter)))
        //        return;

        //    var docUp = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(Convert.ToInt32(e.Parameter));
        //    Singleton<VsDocProcessoUploadBLL>.Instance.Delete(docUp);
        //}
    }
}