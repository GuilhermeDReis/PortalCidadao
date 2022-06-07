using DevExpress.Web;
using FEESC.Framework;
using FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls;
using FEESC.Componentes.Generico;
using FEESC.Model;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;


namespace FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa
{
    public partial class PracaEmpreendedorDocumentosBaixa : System.Web.UI.Page
    {
        private string sessionDocumentos = "_PRACA_EMP_BAIXA_LIST_DOCS";
        private string sessionBoletim = "_PRACA_EMP_BAIXA_ID_BOLETIM";

        protected void Page_Load(object sender, EventArgs e)
        {
            var idBoletim = string.Empty;

            btTaxasDiversas.Visible = false;
            btMulta.Visible = false;

            if (Request.Params["b"] == null)
            {
                Response.Redirect("~/Default.aspx");
            }
            else
            {
                idBoletim = new ClassUCrypt().Decrypt(Request.Params["b"]);

                Session[sessionBoletim] = idBoletim;
            }

            var idPessoaPjContribuinte = Request.Params["idPjContrib"];

            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Convert.ToInt32(Session[sessionBoletim]));

            var lancamentosTaxa = Singleton<BcBoletimLancamentoTaxaBLL>.Instance.RetornarBcBoletimLancamentoTaxaPorBoletim(boletim.Id);

            var url = "'DownloadBoletoBaixa.aspx?n={0}&idl={1}&idp={2}&b={3}'";

            foreach (var l in lancamentosTaxa)
            {
                var idl = new ClassUCrypt().Encrypt(l.IdLancamento.ToString());
                var idp = new ClassUCrypt().Encrypt(l.IdPessoaPjContribuinte.ToString());
                var idb = new ClassUCrypt().Encrypt(l.IdBoletimInformacao.ToString());
                var nome = string.Empty;
                var evento = string.Empty;

                switch (l.IdTaxa)
                {
                    case 11:
                        btTaxasDiversas.Visible = true;
                        nome = new ClassUCrypt().Encrypt("Boleto_Baixa_Taxa.pdf");
                        evento = string.Format(url, nome, idl, idp, idb);

                        btTaxasDiversas.ClientSideEvents.Click = "function(s, e){ window.open(" + evento + ",'_blank');}";
                        break;

                    case 1964:
                        btMulta.Visible = true;
                        nome = new ClassUCrypt().Encrypt("Boleto_Baixa_MultaME.pdf");
                        evento = string.Format(url, nome, idl, idp, idb);

                        btMulta.ClientSideEvents.Click = "function(s, e){ window.open(" + evento + ",'_blank');}";
                        break;

                    case 1963:
                        btMulta.Visible = true;
                        nome = new ClassUCrypt().Encrypt("Boleto_Baixa_MultaMEI.pdf");
                        evento = string.Format(url, nome, idl, idp, idb);

                        btMulta.ClientSideEvents.Click = "function(s, e){ window.open(" + evento + ",'_blank');}";
                        break;

                    case 8:
                        btMulta.Visible = true;
                        nome = new ClassUCrypt().Encrypt("Boleto_Baixa_MultaEMPRESA.pdf");
                        evento = string.Format(url, nome, idl, idp, idb);

                        btMulta.ClientSideEvents.Click = "function(s, e){ window.open(" + evento + ",'_blank');}";
                        break;
                }
            }

            btDownloadRelatorio.ClientSideEvents.Click = "function(s, e) { window.open('../DownloadRelatorioComprovacaoBicim.aspx?id=' + " + Session[sessionBoletim] + "); }";

            ASPxTrackBar1.Position = ((int)boletim.Status - 1);
            //  CriarFormularioEnvio(boletim);

            VerificarParecer(boletim);

            HabilitaLabelsDeAcordoComTipoDeBaixa(boletim.TipoServico);

        }

        public void HabilitaLabelsDeAcordoComTipoDeBaixa(BcBoletimTipoServico tipoServico)
        {
            lbldocInativacao.Visible = false;
            lbldeclImposto.Visible = false;
            lblBICIM.Visible = false;

            switch (tipoServico)
            {
                case BcBoletimTipoServico.Inclusao:
                    break;
                case BcBoletimTipoServico.Alteracao:
                    break;
                case BcBoletimTipoServico.Exclusao:
                    break;
                case BcBoletimTipoServico.AlterEnderecoEAtividade:
                    break;
                case BcBoletimTipoServico.AlterRazaoSocialESocio:
                    break;
                case BcBoletimTipoServico.Reativacao:
                    break;
                case BcBoletimTipoServico.BaixaNormal:
                    lbldocInativacao.Visible = false;
                    lbldeclImposto.Visible = false;
                    lblBICIM.Visible = true;
                    break;
                case BcBoletimTipoServico.BaixaRetroativa:
                    lbldocInativacao.Visible = true;
                    lbldeclImposto.Visible = true;
                    lblBICIM.Visible = true;
                    break;
                case BcBoletimTipoServico.Metragem:
                    break;
                default:
                    break;
            }

        }

        /// <summary>
        /// Verifica se o roundpanel do parecer deve ficar visível ou não. Somente quando for retificação deve ficar.
        /// </summary>
        /// <param name="boletim"></param>
        private void VerificarParecer(BcBoletimInformacaoCDL boletim)
        {
            rpParecer.ClientVisible = boletim.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos;
            if (boletim.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos)
            {
                var analise = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(boletim.Id);
                labelParecer.Text = analise.Parecer;
            }
        }

        protected void uploadControlDocumentos_FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            try
            {
                //Adiciona na lista de arquivos da Session, o arquivo que foi uploadzado
                if (Session[sessionDocumentos] == null)
                    Session[sessionDocumentos] = new List<Arquivo>();

                (Session[sessionDocumentos] as List<Arquivo>).Add(new Arquivo()
                {
                    Nome = e.UploadedFile.FileName,
                    Bytes = e.UploadedFile.FileBytes
                });
            }
            catch (Exception ex)
            {
                var tk = Global.Log("Erro ao tentar enviar documentos para um boletim de baixa", ex);
                //e.ErrorText("Erro ao tentar enviar documentos para um boletim de baixa, TOKEN: " + tk.Token);
            }

        }

        protected void callbackEnviarParaAnalise_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var idBoletim = 0;

            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                idBoletim = Session[sessionBoletim] != null ? Convert.ToInt32(Session[sessionBoletim]) : 0;

                var ListaboletimDocumentoDoBanco = Singleton<BcBoletimDocumentoBLL>.Instance.RetornaDocsAguardEnvioPorIdBoletim(idBoletim);

                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

                //Pega os documentos na Session e limpa a mesma
                var arquivos = Session[sessionDocumentos] as List<Arquivo>;
                Session[sessionDocumentos] = null;

                if (boletim.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos)
                {
                    //verifica se ultima analise é retificação de documentos para alterar status desta para "enviado".
                    var ultimaAnalise = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(boletim.Id);

                    ultimaAnalise.Deferido = ultimaAnalise.Deferido == BcAnaliseDocumentacaoDeferido.Indeferido ? BcAnaliseDocumentacaoDeferido.DocumentacaoRetificada : ultimaAnalise.Deferido;

                    Singleton<BcAnaliseDocumentacaoBLL>.Instance.Update(ultimaAnalise);
                }

                //Coloca o boletim para aguardando análise de documentos                
                boletim.Status = EnumBcBoletimStatus.AguardandoAnaliseDocumentos;
                Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);

                //Cria a análise
                var analise = new BcAnaliseDocumentacaoCDL
                {
                    BoletimInformacao = boletim,
                    DataSolicitacao = DateTime.Now,
                    Deferido = BcAnaliseDocumentacaoDeferido.AguardandoAnalise
                };
                Singleton<BcAnaliseDocumentacaoBLL>.Instance.Insert(analise);

                //Pega os ID's dos ASPxMemo onde são descritas as observações dos documentos
                var listIdsTextsMemos = e.Parameter.Split('|');

                //Cria os BcBoletimDocumentoCDL, ArquivoCDL e BcBoletimDocumentoUploadCDL
                foreach (var indice in arquivos.OfType<object>().Select((x, i) => new { x, i }))
                {
                    //foreach (var docDobanco in ListaboletimDocumentoDoBanco)
                    //{
                        //var boletimDocumento = ListaboletimDocumentoDoBanco[indice.i];//new BcBoletimDocumentoCDL();
                        var tipodocumento = listIdsTextsMemos.Where(item => item.Contains("memo_docs_env_analise_" + indice.i)).ToList()[0].Split(',')[2];
                        var documento = Singleton<DocumentoBLL>.Instance.SelectByKey(Convert.ToInt32(tipodocumento));

                        //if (docDobanco.Documento.Id == documento.Id)
                        //{
                            //cria novo boletim documento para cada documento upload
                        BcBoletimDocumentoCDL boletimDocumento = new BcBoletimDocumentoCDL();
                        boletimDocumento.BoletimInformacao = boletim;
                        boletimDocumento.Deferido = EnumDeferidoBcBoletimDocumento.AguardandoAnalise;
                        boletimDocumento.Documento = documento;
                        boletimDocumento.DataCriacao = DateTime.Now;

                            Singleton<BcBoletimDocumentoBLL>.Instance.Insert(boletimDocumento);

                    //NOVO ARQUIVO
                            var arquivoCdl = new ArquivoCDL();
                            arquivoCdl.Arquivo = arquivos[indice.i].Bytes;
                            arquivoCdl.DataInclusao = DateTime.Now;
                            arquivoCdl.Formato = "PDF";

                            if (arquivos[indice.i].Nome.Length > 100)
                                arquivoCdl.Descricao = arquivos[indice.i].Nome.Substring(0, 96) + ".pdf";
                            else
                                arquivoCdl.Descricao = arquivos[indice.i].Nome;

                            Singleton<ArquivoBLL>.Instance.Insert(arquivoCdl);

                    //NOVO ARQUIVO UPLOAD
                            var documentoUpload = new BcBoletimDocumentoUploadCDL();
                            documentoUpload.DataEnvio = DateTime.Now;
                            documentoUpload.BoletimDocumento = boletimDocumento;
                            documentoUpload.IdArquivo = arquivoCdl.Id;
                            documentoUpload.Deferido = EnumDeferidoBcBoletimDocumentoUpload.AguardandoAnalise;

                            var textMemo = listIdsTextsMemos.Where(item => item.Contains("memo_docs_env_analise_" + indice.i)).ToList()[0].Split(',')[1];
                            documentoUpload.Observacao = textMemo;

                            Singleton<BcBoletimDocumentoUploadBLL>.Instance.Insert(documentoUpload);

                            boletimDocumento.IdUltimoUpload = documentoUpload.Id;


                            //INSTANCIAR E UPDATE BOLETIM DOCUMENTO
                            Singleton<BcBoletimDocumentoBLL>.Instance.Update(boletimDocumento);
                        //}
                    //}
                }
                
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log("Erro ao tentar enviar documentos para um boletim de baixa, ID do boletim: " + idBoletim, ex);
                
                //e.Result = "Ops! Desculpe, algo inesperado aconteceu, favor enviar os documentos novamente ou comunicar a Praça do Empreendedor. Código: " + tk.Token;

                e.Result = string.Format("{0} {1}", (Notification.BICIM_Erro_Envio_Documentos_Analise).Mensagem, tk.Token);
 
            }
        }

        protected void callbackPanelDocumentos_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            try
            {
                var idBoletim = Session[sessionBoletim] != null ? Convert.ToInt32(Session[sessionBoletim]) : 0;

                //Cria o conteúdo da Popup para preenchimento das observações dos documentos
                var arquivos = Session[sessionDocumentos] as List<Arquivo>;
                var documentosRequeridos = Singleton<BcDocumentoRequeridoBLL>.Instance.RetornaDocumentosRequeridosParaBoletimBaixaCombo(idBoletim);

                var table = new HtmlGenericControl("table");
                table.Style.Add("width", "100%");
                HtmlGenericControl tr = null;
                HtmlGenericControl td = null;
                HtmlGenericControl br = null;

                var idsAspxMemo = string.Empty;
                var idsAspxCombo = string.Empty;
                var nomedoarquivo = string.Empty;

                for (int i = 0; i < arquivos.Count; i++)
                {
                    tr = new HtmlGenericControl("tr");
                    td = new HtmlGenericControl("td");
                    br = new HtmlGenericControl("br");

                    td.Style.Add("width", "250");

                    var x = arquivos[i].Nome.IndexOf(" ");

                    nomedoarquivo = arquivos[i].Nome;

                    if (x == -1)
                        nomedoarquivo = arquivos[i].Nome.Length >= 20 ? string.Format("{0}... .PDF", arquivos[i].Nome.Substring(0, 20)) : arquivos[i].Nome;

                    var labelDocumento = new ASPxLabel();
                    labelDocumento.ID = "label_docs_env_analise_" + i;
                    labelDocumento.Text = nomedoarquivo;
                    labelDocumento.Font.Bold = true;
                    labelDocumento.Theme = "MetropolisBlue";
                    labelDocumento.Width = Unit.Pixel(150);
                    labelDocumento.Wrap = DevExpress.Utils.DefaultBoolean.True;

                    var cbTipoDocumento = new ASPxComboBox();
                    cbTipoDocumento.ID = "cbTipoDoc_" + i;
                    cbTipoDocumento.ClientInstanceName = "cbTipoDoc_" + i;
                    cbTipoDocumento.ValueField = "Documento.Id";
                    cbTipoDocumento.TextField = "Documento.Descricao";
                    cbTipoDocumento.Theme = "MetropolisBlue";
                    cbTipoDocumento.NullText = "Selecione o tipo de Documento";
                    cbTipoDocumento.Width = 200;
                    cbTipoDocumento.Height = 30;
                    //cbTipoDocumento.ValueType = typeof(Int32);
                    cbTipoDocumento.ValidationSettings.ValidationGroup = "docUpload";
                    cbTipoDocumento.ValidationSettings.RequiredField.IsRequired = true;
                    cbTipoDocumento.ValidationSettings.RequiredField.ErrorText = "Escolha um tipo de Documento(obrigatório!)";
                    cbTipoDocumento.ValidationSettings.ErrorDisplayMode = ErrorDisplayMode.ImageWithText;
                    cbTipoDocumento.ClientSideEvents.Validation = "function(s, e) { e.isValid = (s.GetValue() != null);}";
                    cbTipoDocumento.DataSource = documentosRequeridos;
                    cbTipoDocumento.DataBind();

                    td.Controls.Add(labelDocumento);
                    //td.Controls.Add(br);
                    tr.Controls.Add(td);

                    td = new HtmlGenericControl("td");

                    var memo = new ASPxMemo();
                    memo.ID = "memo_docs_env_analise_" + i;
                    memo.ClientInstanceName = memo.ID;
                    memo.NullText = "Escreva aqui a observação para o documento (NÃO OBRIGATÓRIO): '" + arquivos[i].Nome + "'";
                    memo.Width = Unit.Pixel(450);
                    memo.Height = Unit.Pixel(60);
                    memo.MaxLength = 4000;
                    memo.Theme = "MetropolisBlue";

                    idsAspxMemo += memo.ID + "|";
                    idsAspxCombo += cbTipoDocumento.ID + "|";

                    td.Controls.Add(memo);
                    tr.Controls.Add(td);

                    td.Controls.Add(cbTipoDocumento);


                    table.Controls.Add(tr);

                    if (i < arquivos.Count - 1)
                    {
                        tr = new HtmlGenericControl("tr");
                        td = new HtmlGenericControl("td");
                        td.Attributes.Add("colspan", "2");
                        td.Style.Add("padding-top", "5px");
                        var hr = new HtmlGenericControl("hr");
                        td.Controls.Add(hr);
                        tr.Controls.Add(td);
                        table.Controls.Add(tr);
                    }
                }

                idsAspxMemo = idsAspxMemo.Remove(idsAspxMemo.Length - 1);

                hiddenFieldMemoObservacoes.Set("ids", idsAspxMemo);
                hiddenFieldMemoObservacoes.Set("idsCombos", idsAspxCombo);

                callbackPanelDocumentos.Controls.Add(table);
            }
            catch (Exception ex)
            {
                var tk = Global.Log("Erro ao tentar criar formulário de documentos para um boletim de baixa (callbackPanelDocumentos_Callback)" , ex);

                Master.FPopupMensagem1.ApresentarMensagemCallback(string.Format("{0} {1}", (Notification.BICIM_Erro_Generico).Mensagem, tk.Token), "Aviso", 520, FPopupMensagem.TipoMensagemFPopup.Aviso, callbackPanelDocumentos);
            }
        }

        private class Arquivo
        {
            public string Nome { get; set; }
            public byte[] Bytes { get; set; }
        }

        protected void callbackLimparDocumentos_Callback(object source, CallbackEventArgs e)
        {
            Session[sessionDocumentos] = null;
            callbackPanelDocumentos.Controls.Clear();
        }
    }
}