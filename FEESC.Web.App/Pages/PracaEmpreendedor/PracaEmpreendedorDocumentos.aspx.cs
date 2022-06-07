using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.Commands.Input.IntegracaoRegin;
using FEESC.Model.Handlers;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedorDocumentos : System.Web.UI.Page
    {
        private ASPxUploadControl UpControl;

        protected void Page_Load(object sender, EventArgs e)
        {
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(RetornarIdBoletimParam());

            if (boletim == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            if (EmiteNotaBlu() && !IsCallback && !IsPostBack)
            {
                //chamado 2995 -  retirar notablu 

                //boletim.EmiteNotaBlu = true;
                //Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);
                //Singleton<BcBoletimDocumentoBLL>.Instance.InserirDocumentoNotaBluSeNaoHouver(boletim);
            }

            btDownloadRelatorio.ClientSideEvents.Click = "function(s, e) { window.open('DownloadRelatorioComprovacaoBicim.aspx?id=' + " + boletim.Id + "); }";

            if (boletim.Consulta != null)
            {
                btDownloadRelConsulta.ClientVisible = true;
                btDownloadRelConsulta.ClientSideEvents.Click = "function(s, e) { window.open('DownloadRelatorioConsulta.aspx?numConsulta=" + boletim.Consulta.NumeroConsulta + "'); }";
            }
            else
                btDownloadRelConsulta.ClientVisible = false;

            ASPxTrackBar1.PositionStart = ((int)boletim.Status) == 8 ? 3 : (int)boletim.Status - 1;
            ASPxTrackBar1.Position = ASPxTrackBar1.PositionStart;

            if (boletim.Status != EnumBcBoletimStatus.AguardandoEnvioDocumentos && boletim.Status != EnumBcBoletimStatus.AguardandoRetificacaoDocumentos)
                btSolicitarAnalise.ClientVisible = false;

            CriarFormularioEnvio(boletim);
            VerificarParecer(boletim);
        }

        private int RetornarIdBoletimParam()
        {
            if (Request.Params["b"] == null)
            {
                Response.Redirect("~/Default.aspx");
                return -1;
            }

            int idBoletim;
            var idBoletimParam = new ClassUCrypt().Decrypt(Request.Params["b"]);
            if (!int.TryParse(idBoletimParam, out idBoletim))
            {
                Response.Redirect("~/Default.aspx");
                return -1;
            }
            return idBoletim;
        }

        private bool EmiteNotaBlu()
        {
            return false;
            //if (Request.Params["nb"] == null)
            //    return false;

            //return Convert.ToBoolean(Convert.ToInt32(Request.Params["nb"]));
        }

        /// <summary>
        /// Cria um formulário dinâmico para fazer o upload dos arquivos
        /// </summary>
        /// <param name="boletim"></param>
        private void CriarFormularioEnvio(BcBoletimInformacaoCDL boletim)
        {
            var documentos = Singleton<BcBoletimDocumentoBLL>.Instance.RetornarDocumentosBoletimOrdenadosDescricao(boletim.Id);

            var temAlgumDocAnexo = documentos.Select(item => item.Deferido == EnumDeferidoBcBoletimDocumento.AguardandoAnalise && item.IdUltimoUpload.HasValue).ToList().Count > 0;

            btSolicitarAnalise.ClientEnabled = temAlgumDocAnexo;

            var tabela = new HtmlGenericControl("table");
            tabela.Style.Add("width", "100%");

            string scriptJsOnClickBtSolicitarAnalise = @"function(s, e) { if (";//Não alterar nenhum espaço desta string, por que ela é verificada após este foreach

            foreach (var documento in documentos)
            {
                var linha = new HtmlGenericControl("tr");

                var col = new HtmlGenericControl("td");
                col.Attributes.Add("colspan", "3");

                var label = new ASPxLabel { Text = "Documento: ", Theme = "MetropolisBlue" };
                label.Font.Bold = true;
                col.Controls.Add(label);

                label = CriarLabelDescDocumento(documento);
                col.Controls.Add(label);

                linha.Controls.Add(col);

                tabela.Controls.Add(linha);

                linha = new HtmlGenericControl("tr");
                col = new HtmlGenericControl("td");
                col.Attributes.Add("colspan", "2");

                label = new ASPxLabel { Text = "Situação: ", Theme = "MetropolisBlue" };
                label.Font.Bold = true;
                col.Controls.Add(label);

                label = new ASPxLabel { Text = documento.DeferidoStr, Theme = "MetropolisBlue" };
                col.Controls.Add(label);

                linha.Controls.Add(col);
                tabela.Controls.Add(linha);

                BcBoletimDocumentoUploadCDL docUpload = null;

                if ((documento.Deferido == EnumDeferidoBcBoletimDocumento.Deferido || documento.Deferido == EnumDeferidoBcBoletimDocumento.Indeferido) && documento.IdUltimoUpload.HasValue)
                {
                    docUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(documento.IdUltimoUpload.Value);
                    if (docUpload != null && !string.IsNullOrEmpty(docUpload.Parecer))
                    {
                        linha = new HtmlGenericControl("tr");

                        col = new HtmlGenericControl("td");
                        col.Attributes.Add("colspan", "4");

                        label = new ASPxLabel { Text = "Parecer: ", Theme = "MetropolisBlue" };
                        label.Font.Bold = true;
                        col.Controls.Add(label);

                        label = new ASPxLabel { Text = docUpload.Parecer, Theme = "MetropolisBlue" };
                        col.Style.Add("width", "375px");
                        col.Style.Add("word-wrap", "break-word");
                        col.Style.Add("display", "block");
                        col.Controls.Add(label);

                        linha.Controls.Add(col);
                        tabela.Controls.Add(linha);
                        ASPxPanel1.Controls.Add(tabela);

                        tabela = new HtmlGenericControl("table");
                        tabela.Style.Add("width", "100%");
                    }
                }

                linha = new HtmlGenericControl("tr");

                col = new HtmlGenericControl("td");
                col.Attributes.Add("valign", "top");

                HtmlGenericControl colDocAnexoOuBotoes = null;

                bool foiCriadoUploadCtrl = false;

                bool docAnexado = documento.Deferido == EnumDeferidoBcBoletimDocumento.AguardandoAnalise;
                if (boletim.Status != EnumBcBoletimStatus.AguardandoAnaliseDocumentos && boletim.Status != EnumBcBoletimStatus.EmpreendimentoInscrito)
                {
                    if (documento.Deferido == EnumDeferidoBcBoletimDocumento.AguardandoEnvio || documento.Deferido == EnumDeferidoBcBoletimDocumento.Indeferido)
                    {
                        col.Style.Add("width", "50%");
                        var upload = CriarUploadControl(documento);
                        col.Controls.Add(upload);

                        foiCriadoUploadCtrl = true;

                        if (documento.Deferido == EnumDeferidoBcBoletimDocumento.Indeferido)
                            scriptJsOnClickBtSolicitarAnalise += upload.ClientInstanceName + ".GetVisible() || ";
                    }
                    else if (documento.Deferido == EnumDeferidoBcBoletimDocumento.Deferido)
                    {
                        var labelDeferido = CriarLabelArquivoDeferido();
                        col.Controls.Add(labelDeferido);
                    }
                    else if (docAnexado)
                    {
                        var labelDocAnexado = CriarLabelDocAnexado();
                        col.Controls.Add(labelDocAnexado);
                    }

                    linha.Controls.Add(col);

                    if (docAnexado)
                    {
                        colDocAnexoOuBotoes = new HtmlGenericControl("td");
                        colDocAnexoOuBotoes.Attributes.Add("rowspan", "2");
                        colDocAnexoOuBotoes.Style.Add("width", "50%");
                        linha.Controls.Add(colDocAnexoOuBotoes);
                    }
                }

                tabela.Controls.Add(linha);

                if (docAnexado || documento.Deferido == EnumDeferidoBcBoletimDocumento.Deferido || documento.Deferido == EnumDeferidoBcBoletimDocumento.Indeferido)
                    linha = new HtmlGenericControl("tr");

                #region botões download/excluir

                var tabela2 = new HtmlGenericControl("table");

                bool foiCriadoBotaoExcluir = false;
                bool foiCriadoBotaoDownload = false;
                //Botão para exclusão do doc
                if (boletim.Status != EnumBcBoletimStatus.AguardandoAnaliseDocumentos && documento.IdUltimoUpload.HasValue && Singleton<BcBoletimDocumentoBLL>.Instance.VerificaSeDocPodeSerExcluido(documento.IdUltimoUpload.Value))
                {
                    if (!foiCriadoUploadCtrl)
                        col = new HtmlGenericControl("td");
                    col.Style.Add(HtmlTextWriterStyle.Width, "50px");

                    var btExcluirArquivo = new ASPxButton();
                    btExcluirArquivo.Text = "Excluir";
                    btExcluirArquivo.RenderMode = ButtonRenderMode.Link;
                    btExcluirArquivo.AutoPostBack = false;
                    btExcluirArquivo.ClientSideEvents.Click = @"function(s, e) {
                                                                    if (confirm('Deseja excluir o arquivo?'))
                                                                        callbackExcluirDoc.PerformCallback('" + documento.IdUltimoUpload.Value + @"');
                                                                }";
                    btExcluirArquivo.Font.Size = new FontUnit(10);

                    col.Controls.Add(btExcluirArquivo);

                    linha.Controls.Add(col);

                    foiCriadoBotaoExcluir = true;
                }

                //Botão para download do doc
                if (documento.IdUltimoUpload.HasValue)
                {
                    if (!foiCriadoUploadCtrl)
                        col = new HtmlGenericControl("td");

                    var btDownloadArquivo = new ASPxButton();
                    btDownloadArquivo.Text = "Download";
                    btDownloadArquivo.RenderMode = ButtonRenderMode.Link;
                    btDownloadArquivo.AutoPostBack = false;
                    btDownloadArquivo.ClientSideEvents.Click = "function(s, e) {window.open('DownloadDocumentoAnexo.aspx?idBcDocUpload=' + " + documento.IdUltimoUpload.Value + ");}";
                    btDownloadArquivo.Font.Size = new FontUnit(10);

                    col.Controls.Add(btDownloadArquivo);

                    linha.Controls.Add(col);

                    foiCriadoBotaoDownload = true;
                }

                if (foiCriadoBotaoDownload || foiCriadoBotaoExcluir)
                {
                    tabela2.Controls.Add(linha);
                    linha = new HtmlGenericControl("tr");
                    col = new HtmlGenericControl("td");

                    if (!foiCriadoBotaoExcluir && !temAlgumDocAnexo)
                        col.Attributes.Add("colspan", "2");

                    col.Attributes.Add("valign", "top");
                    col.Controls.Add(tabela2);
                    linha.Controls.Add(col);
                    tabela.Controls.Add(linha);
                }

                #endregion botões download/excluir

                col = new HtmlGenericControl("td");
                col.Attributes.Add("valign", "top");

                if (documento.Deferido != EnumDeferidoBcBoletimDocumento.Deferido
                    && boletim.Status != EnumBcBoletimStatus.AguardandoAnaliseDocumentos
                    && boletim.Status != EnumBcBoletimStatus.EmpreendimentoInscrito
                    && documento.Deferido != EnumDeferidoBcBoletimDocumento.AguardandoAnalise)
                {
                    col.Style.Add("width", "50%");
                    var memoObservacao = CriarObservacao(documento);

                    if (colDocAnexoOuBotoes != null)
                        colDocAnexoOuBotoes.Controls.Add(memoObservacao);
                    else
                    {
                        col.Controls.Add(memoObservacao);
                        linha.Controls.Add(col);
                    }
                }

                tabela.Controls.Add(linha);

                linha = new HtmlGenericControl("tr");
                col = new HtmlGenericControl("td");
                col.Attributes.Add("colspan", "3");
                col.Style.Add("padding-bottom", "5px");
                col.Style.Add("padding-top", "5px");

                var hr = new HtmlGenericControl("hr");
                hr.Style.Add("color", "#DDD");
                hr.Style.Add("border", "solid 1px");
                col.Controls.Add(hr);
                linha.Controls.Add(col);
                tabela.Controls.Add(linha);
            }

            if (scriptJsOnClickBtSolicitarAnalise.Equals("function(s, e) { if ("))
                scriptJsOnClickBtSolicitarAnalise += "false";
            else
                scriptJsOnClickBtSolicitarAnalise = scriptJsOnClickBtSolicitarAnalise.Substring(0, scriptJsOnClickBtSolicitarAnalise.Length - 3);

            scriptJsOnClickBtSolicitarAnalise += ") {e.processOnServer = false;MostrarAvisoPopup('Para solicitar a análise, envie todos os documentos indeferidos.');} else {e.processOnServer = true;btSolicitarAnalise.SetEnabled(true);}}";

            btSolicitarAnalise.ClientSideEvents.Click = scriptJsOnClickBtSolicitarAnalise;

            var linhaBotao = new HtmlGenericControl("tr");

            var colBotao = new HtmlGenericControl("td");
            colBotao.Attributes.Add("colspan", "3");
            colBotao.Attributes.Add("align", "right");

            var botao = CriarBotaoEnviar(boletim);
            colBotao.Controls.Add(botao);

            linhaBotao.Controls.Add(colBotao);
            tabela.Controls.Add(linhaBotao);

            ASPxPanel1.Controls.Add(tabela);
        }

        /// <summary>
        /// Verifica se o roundpanel do parecer deve ficar visível ou não. Somente quando for retificação deve ficar.
        /// </summary>
        /// <param name="boletim"></param>
        private void VerificarParecer(BcBoletimInformacaoCDL boletim)
        {
            rpParecer.ClientVisible = boletim.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos && boletim.TipoServico != BcBoletimTipoServico.BaixaNormal && boletim.TipoServico != BcBoletimTipoServico.BaixaRetroativa;
            if (boletim.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos)
            {
                var analise = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(boletim.Id);
                labelParecer.Text = analise.Parecer;
            }
        }

        private ASPxLabel CriarLabelDescDocumento(BcBoletimDocumentoCDL documento)
        {
            var label = new ASPxLabel
            {
                Theme = "MetropolisBlue",
                Text = documento.Documento.Descricao
            };
            return label;
        }

        private ASPxUploadControl CriarUploadControl(BcBoletimDocumentoCDL documento)
        {
            //var upload = new ASPxUploadControl
            //{
            //    UploadMode = UploadControlUploadMode.Standard,
            //    ShowProgressPanel = true,
            //    Theme = "MetropolisBlue",
            //    Width = Unit.Percentage(100)
            //};

            UpControl = new ASPxUploadControl
            {
                UploadMode = UploadControlUploadMode.Standard,
                ShowProgressPanel = true,
                Theme = "MetropolisBlue",
                Width = Unit.Percentage(100)
            };
            UpControl.ValidationSettings.AllowedFileExtensions = new[] { ".pdf" };
            UpControl.ClientInstanceName = "pracaEmpreUploadControl_" + documento.Id;
            UpControl.ClientSideEvents.FileUploadComplete = @"function(s, e){
                                                         FazerUploadArquivo();
                                                         EnvioCompleto(" + documento.Id + @", s);
                                                     }";
            UpControl.ClientSideEvents.TextChanged = "function(s, e){AdicionarFilaUpload(s);}";
            UpControl.FileUploadComplete += upload_FileUploadComplete;
            UpControl.ID = "pracaEmpreUploadControl_" + documento.Id;
            UpControl.Enabled =
                            documento.BoletimInformacao.Status == EnumBcBoletimStatus.AguardandoEnvioDocumentos
                            || (documento.BoletimInformacao.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos
                                && (documento.Deferido == EnumDeferidoBcBoletimDocumento.Indeferido
                                || documento.Deferido == EnumDeferidoBcBoletimDocumento.AguardandoEnvio));

            return UpControl;
        }

        void upload_FileUploadComplete(object sender, FileUploadCompleteEventArgs e)
        {
            //pega o nome do upload control e pega a segunda parte do nome dele, que é o id do bc_boletim_documento
            var instanceName = (sender as ASPxUploadControl).ClientInstanceName;
            var idDoc = Convert.ToInt32(instanceName.Split('_')[1]);

            var arquivo = new ArquivoCDL();
            arquivo.Arquivo = e.UploadedFile.FileBytes;
            arquivo.DataInclusao = DateTime.Now;

            if (e.UploadedFile.ContentType != null && e.UploadedFile.ContentType.Split('/').Length > 1)
                arquivo.Formato = e.UploadedFile.ContentType.Split('/')[1].ToUpper();

            arquivo.Descricao = e.UploadedFile.FileName;

            var trans = Singleton<ArquivoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                Singleton<ArquivoBLL>.Instance.Insert(arquivo);

                var bcBoletimDocumento = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(idDoc);

                var uploadBoletim = new BcBoletimDocumentoUploadCDL();
                uploadBoletim.IdArquivo = arquivo.Id;
                uploadBoletim.BoletimDocumento = bcBoletimDocumento;
                uploadBoletim.DataEnvio = DateTime.Now;
                uploadBoletim.Observacao = "";
                uploadBoletim.Deferido = EnumDeferidoBcBoletimDocumentoUpload.AguardandoAnalise;

                Singleton<BcBoletimDocumentoUploadBLL>.Instance.Insert(uploadBoletim);

                bcBoletimDocumento.IdUltimoUpload = uploadBoletim.Id;
                bcBoletimDocumento.Deferido = EnumDeferidoBcBoletimDocumento.AguardandoAnalise;

                Singleton<BcBoletimDocumentoBLL>.Instance.Update(bcBoletimDocumento);

                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();

                var mensagem = "Erro ao anexar documento no processo, tamanho do arquivo do upload: " + e.UploadedFile.ContentLength;

                var tk = Global.Log(mensagem, ex);

                Master.MostrarAvisoCallback("Ops! Algo inesperado aconteceu, tente novamente ou informe a praça do cidadão. Código: " + tk.Token, sender as ASPxUploadControl);
            }
        }

        private ASPxButton CriarBotaoEnviar(BcBoletimInformacaoCDL boletim)
        {
            var botao = new ASPxButton
            {
                Text = "Anexar documentos no processo",
                Theme = "MetropolisBlue",
                AutoPostBack = false,
                Width = Unit.Pixel(200)
            };

            botao.Image.IconID = "arrows_moveup_16x16";
            botao.ClientInstanceName = "btEnviarArquivos";
            botao.ClientSideEvents.Click = @"function(s, e){
                                                 if (fila.length > 0) {
                                                     loadingEnviandoArquivos.Show();
                                                     FazerUploadArquivo();
                                                 } else {
                                                     MostrarAvisoPopup('É necessário que você escolha pelo menos um arquivo para anexá-lo no processo');
                                                 }
                                             }";

            botao.ClientVisible = boletim.Status == EnumBcBoletimStatus.AguardandoEnvioDocumentos || boletim.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos;
            return botao;
        }

        private ASPxLabel CriarLabelDocAnexado()
        {
            var label = new ASPxLabel
            {
                Text = "Documento anexado",
                Theme = "MetropolisBlue",
            };
            label.Font.Bold = true;
            return label;
        }

        private ASPxLabel CriarLabelArquivoDeferido()
        {
            var label = new ASPxLabel
            {
                Text = "Arquivo deferido",
                Theme = "MetropolisBlue",
            };
            label.Font.Bold = true;
            return label;
        }

        private ASPxMemo CriarObservacao(BcBoletimDocumentoCDL documento)
        {
            var textbox = new ASPxMemo
            {
                ID = "textboxObservacao_" + documento.Id,
                ClientInstanceName = "textboxObservacao_" + documento.Id,
                Theme = "MetropolisBlue",
                Width = Unit.Percentage(100),
                Rows = 3,
                NullText = "Observação..."
            };
            textbox.Enabled =
                documento.BoletimInformacao.Status == EnumBcBoletimStatus.AguardandoEnvioDocumentos
                            || (documento.BoletimInformacao.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos
                                && (documento.Deferido == EnumDeferidoBcBoletimDocumento.Indeferido
                                || documento.Deferido == EnumDeferidoBcBoletimDocumento.AguardandoEnvio));
            return textbox;
        }

        protected void callbackAtualizarObservacao_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var parametro = e.Parameter.Split('|');

            var controlName = parametro[0];
            var controlText = parametro[1];

            var documento = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(Convert.ToInt32(controlName.Split('_')[1]));
            if (!documento.IdUltimoUpload.HasValue)
                return;

            var ultimoUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(documento.IdUltimoUpload.Value);

            ultimoUpload.Observacao = controlText;
            ultimoUpload.Deferido = EnumDeferidoBcBoletimDocumentoUpload.AguardandoAnalise;

            Singleton<BcBoletimDocumentoUploadBLL>.Instance.Update(ultimoUpload);
        }

        protected void btSolicitarAnalise_Click(object sender, EventArgs e)
        {
            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(RetornarIdBoletimParam());
            try
            {

                //2995 - retirar formulario notablu do bicim
                //var docsFaltando = VerificarSeEnviouDocumentosNecessarios(boletim.Id);

                //if (docsFaltando.Count > 0)
                //{
                //    Master.MostrarAviso("Faltou enviar o(s) documento(s): " + String.Join(", ", docsFaltando.Select(item => item.Documento.Descricao)));
                //    trans.Rollback(); 
                //    return;
                //}

                boletim.Status = EnumBcBoletimStatus.AguardandoAnaliseDocumentos;

                Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);

                var analise = new BcAnaliseDocumentacaoCDL
                {
                    BoletimInformacao = boletim,
                    DataSolicitacao = DateTime.Now,
                    Deferido = BcAnaliseDocumentacaoDeferido.AguardandoAnalise
                };

                Singleton<BcAnaliseDocumentacaoBLL>.Instance.Insert(analise);

                trans.Commit();

                //Enviar email para o contador e para o requerente
                if (boletim.TipoServico == BcBoletimTipoServico.BaixaNormal || boletim.TipoServico == BcBoletimTipoServico.BaixaRetroativa)
                    new EmailPracaEmpreendedorBaixa(boletim).EnviaEmailAoEnviarBoletimParaAnalise();
                else
                    new EmailPracaEmpreendedor(boletim).EnviaEmailAoSolicitarAnaliseDocumentacao();

                Response.Redirect("PracaEmpreendedorDocumentos.aspx?b=" + new ClassUCrypt().Encrypt(boletim.Id + ""));
            }
            catch (System.Threading.ThreadAbortException)
            {
                //ignorar
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);

                if (!trans.WasCommitted)
                    trans.Rollback();

                Master.MostrarAviso("Ops! Algo inesperado aconteceu, tente novamente ou informe a praça do cidadão. Código: " + token.Token);
            }
        }

        public ICommandResult AtualizaRegistroAnaliseRegin(int consultaId, int situacao, string parecer)
        {
            var handler = Singleton<RegistraAnaliseReginHandler>.Instance;
            //var pedidoViabilidade = Singleton<PedidoViabilidadeReginBLL>.Instance.RetornaPorIdConsulta(consultaId);
            //var codigo = pedidoViabilidade != null ? pedidoViabilidade.CodigoCriacaoConsulta : "";

            //// fazer metodo que reconhec interferencia pelo parametro da tela da analise
            //string interferencia = Request.Params["i"];

            var command = new RegistraAnaliseReginCommand("");
            //command.CodigoArea = 89;
            //command.TipoAnalise = RetornaTipoAnalise(interferencia);
            //command.StatusAnalise = situacao != (Int32)CartografiaConstantes.SituacaoConsulta.Inadequada ?
            //                                                Model.CDL.Regin.Retorno.EnumStatusAnalise.Deferido :
            //                                                Model.CDL.Regin.Retorno.EnumStatusAnalise.Indeferido;
            //command.Justificativa = parecer;

            var resultado = handler.HandleAtualizaAnalise(command);

            //if (!resultado.Sucesso)
            //    throw new Exception(resultado.MensagemErro);

            return resultado;
        }

        private List<BcBoletimDocumentoCDL> VerificarSeEnviouDocumentosNecessarios(int idBoletimInformacao)
        {
            var documentosEnviados = Singleton<BcBoletimDocumentoBLL>.Instance.RetornarDocumentosBoletim(idBoletimInformacao);

            var listCodDocsNecessarios = new List<int>();

            listCodDocsNecessarios.Add(17091993);

            var docsFaltando = new List<BcBoletimDocumentoCDL>();

            for (int i = 0; i < listCodDocsNecessarios.Count; i++)
                if (documentosEnviados.Where(item => item.Documento.CodigoIdentificacao == listCodDocsNecessarios[i] &&
                    (item.Deferido == EnumDeferidoBcBoletimDocumento.AguardandoAnalise || item.Deferido == EnumDeferidoBcBoletimDocumento.Deferido)).ToList().Count == 0)
                    docsFaltando.AddRange(documentosEnviados.Where(item => item.Documento.CodigoIdentificacao == listCodDocsNecessarios[i]));

            return docsFaltando;
        }

        protected void callbackExcluirDoc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (e.Parameter.Equals(""))
                return;

            var idDocUltimoUpload = Convert.ToInt32(e.Parameter);

            var docUltimoUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(idDocUltimoUpload);

            var trans = Singleton<ArquivoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var boletimDocumento = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(docUltimoUpload.BoletimDocumento.Id);

                boletimDocumento.Deferido = EnumDeferidoBcBoletimDocumento.AguardandoEnvio;
                boletimDocumento.IdUltimoUpload = null;

                Singleton<BcBoletimDocumentoBLL>.Instance.Update(boletimDocumento);

                Singleton<BcBoletimDocumentoUploadBLL>.Instance.Delete(docUltimoUpload.Id);

                Singleton<ArquivoBLL>.Instance.Delete(docUltimoUpload.IdArquivo);

                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                Master.MostrarAvisoCallback("Ops! Algo inesperado aconteceu, tente novamente ou informe a praça do cidadão. Código: " + tk.Token, callbackExcluirDoc);
            }
        }
    }
}