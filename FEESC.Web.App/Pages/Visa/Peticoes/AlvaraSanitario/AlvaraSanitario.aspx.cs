using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using DevExpress.Web;
using FEESC.Model.CDL.Siatu;
using System.Globalization;
using FEESC.Framework.DynamicFactory.Mensagens;
using System.Drawing;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Model.BLL;
using FEESC.View.Generico.Display;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.Web.Report;
using Microsoft.ReportingServices.ReportRendering;
using Microsoft.Reporting.WebForms;
using FEESC.Model.BLL.ERP;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class AlvaraSanitario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("http://www.blumenau.sc.gov.br/visa");
            if (!string.IsNullOrEmpty(Request.Params["loginAlvara"]))
            {
                popupAviso.ShowOnPageLoad = true;
            }
            else
            {
                popupAviso.ShowOnPageLoad = false;
            }

            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
            {
                Response.Redirect("~/Default.aspx");
            }

            IList<AlvaraSanitarioCDL> listaAlvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaListaAlvarasPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);

            if (listaAlvara.Count > 0 && listaAlvara.All(item => !item.AlvaraSanitarioAtual))
            {
                Response.Redirect("AlvaraSanitarioSelecao.aspx");
                return;
            }

            var datasource = listaAlvara.Where(item => item.AlvaraSanitarioAtual);
            gvAlvara.DataSource = datasource;
            gvAlvara.DataBind();

            //if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            //{
            //    FSqlDataSource1.SelectCommand = Singleton<ProcessoBLL>.Instance.RetornaSqlHistoricoProcessoPorIdProcesso(int.Parse(gvAlvara.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "Processo.Id").ToString()));
            //    gvHistProc.DataBind();
            //}

            var idsAlv = "";
            foreach (var item in datasource)
            {
                if (idsAlv == "")
                    idsAlv += item.Id;
                else
                    idsAlv += "," + item.Id;
            }
            sqlRespTec.SelectCommand = @"select null id_baixa,
                                               inc.id id_inc,
                                               inc.id_alvara_sanitario id_alvara,
                                               inc.id_processo,
                                               'Inclusão de responsável técnico' tp_proc
                                          from vs_alvara_sanit_inc_rt inc
                                         inner join siatublu.processo p
                                            on p.id_processo = inc.id_processo
                                         where inc.data_emissao is null
                                           and inc.ativo = 1
                                           and p.id_pessoa = " + Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id + @"

                                        union

                                        select baixa.id id_baixa,
                                               null id_inc,
                                               baixa.id_alvara_sanitario id_alvara,
                                               baixa.id_processo,
                                               'Baixa de responsável técnico' tp_proc
                                          from vs_alvara_sanit_baixa_rt baixa
                                         inner join siatublu.processo p
                                            on p.id_processo = baixa.id_processo
                                         where baixa.data_emissao is null
                                           and baixa.ativo = 1
                                           and p.id_pessoa = " + Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
        }

        protected void ASPxGridView2_BeforePerformDataSelect(object sender, EventArgs e)
        {
            try
            {
                int idAlvaraSanitario = Convert.ToInt32((sender as ASPxGridView).GetMasterRowKeyValue());
                IList<AlvaraSanitarioAtoCDL> list = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAlvarasSanitariosAtos(idAlvaraSanitario);
                (sender as ASPxGridView).DataSource = list;
            }
            catch { }
        }

        protected void gvAlvara_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            switch (e.Column.FieldName)
            {
                case "Tipo":
                    {
                        TipoProcessoCDL tipoProcesso = (TipoProcessoCDL)e.GetListSourceFieldValue("TipoProcesso");
                        e.Value = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(tipoProcesso.Nome.ToLower());
                        break;
                    }
                case "NumeroProcesso":
                    {
                        ProcessoCDL processo = (ProcessoCDL)e.GetListSourceFieldValue("Processo");
                        if (processo != null)
                            e.Value = processo.Numero + "/" + processo.Exercicio;
                        break;
                    }
                case "Situacao":
                    {
                        var id = Convert.ToInt32(e.GetListSourceFieldValue("Id"));
                        var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(id);
                        ProcessoCDL processo = (ProcessoCDL)e.GetListSourceFieldValue("Processo");

                        var AndamentoProcesso = GerenciaMensagemSituacaoAndamento(processo, alvaraSanitario);

                        e.Value = AndamentoProcesso.Item1;
                        e.Column.CellStyle.ForeColor = AndamentoProcesso.Item2;
                        break;
                    }
            }
        }

        private Tuple<string, Color> GerenciaMensagemSituacaoAndamento(ProcessoCDL processo, AlvaraSanitarioCDL alvara)
        {
            string msg = null;

            var response = new Tuple<string, Color>(string.Empty, Color.Empty);

            if (processo == null)
            {
                return new Tuple<string, Color>(StatusAndamento.SemProcesso.Mensagem, StatusAndamento.SemProcesso.Color);
            }

            var temLancEmAberto = Singleton<LancamentoBLL>.Instance.VerificaSeTemLancamentoEmAbertoPorIdProcesso(processo.Id);


            if (!Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaSeJaSolicitouAnaliseDocumentacao(processo.Id))//se não solicitou análise
            {
                response = new Tuple<string, Color>(StatusAndamento.AguardandoSolicitarAnalise.Mensagem, StatusAndamento.AguardandoSolicitarAnalise.Color);
            }


            var situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(processo.Id, out msg);

            if (alvara.Status == EnumStatusAlvara.Indeferido)
            {
                response = new Tuple<string, Color>(StatusAndamento.Indeferida.Mensagem, StatusAndamento.Indeferida.Color);
            }
            else if (alvara.AlvaraVencido())
            {
                response = new Tuple<string, Color>(StatusAndamento.Vencido.Mensagem, StatusAndamento.Vencido.Color);
            }
            else if (alvara.AlvaraBaixado())
            {
                response = new Tuple<string, Color>(StatusAndamento.Baixado.Mensagem, StatusAndamento.Baixado.Color);
            }
            else if (Singleton<VsControleEntregaAlvaraBLL>.Instance.VerificaSeEstaAguardandoRetirada(processo.Id))
            {
                response = new Tuple<string, Color>(StatusAndamento.AguardandoRetirada.Mensagem, StatusAndamento.AguardandoRetirada.Color);
            }
            else if (alvara.AlvaraEmitido())
            {
                response = new Tuple<string, Color>(StatusAndamento.Emitido.Mensagem, StatusAndamento.Emitido.Color);
            }
            else if (alvara.AlvaraEmAndamento())
            {
                if (alvara.TipoProcesso.Id == 125)
                {
                    response = new Tuple<string, Color>(StatusAndamento.Incompleto.Mensagem, StatusAndamento.Incompleto.Color);
                }
                else if (!situacao)
                {
                    if (temLancEmAberto && !String.IsNullOrEmpty(msg) && msg.Equals("Documentos Pendentes"))
                    {
                        response = new Tuple<string, Color>(StatusAndamento.AguardandoPagarTaxasEEnvioDeDocs.Mensagem, StatusAndamento.AguardandoPagarTaxasEEnvioDeDocs.Color);
                    }
                    else if (temLancEmAberto)
                    {
                        response = new Tuple<string, Color>(StatusAndamento.AguardandoPagamentoDeTaxas.Mensagem, StatusAndamento.AguardandoPagamentoDeTaxas.Color);
                    }
                    else
                    {
                        response = new Tuple<string, Color>(msg, StatusAndamento.SemSituacao.Color);
                    }
                }
                else
                {
                    response = new Tuple<string, Color>(StatusAndamento.EmAndamento.Mensagem, StatusAndamento.EmAndamento.Color);
                }
            }
            else if (!situacao)
            {
                response = new Tuple<string, Color>(StatusAndamento.SemSituacao.Mensagem, StatusAndamento.SemSituacao.Color);
            }

            return response;
        }

        protected void lkRevalidar_DataBound(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var alvara = gvAlvara.GetRow(container.VisibleIndex) as AlvaraSanitarioCDL;
            if (alvara == null) return;

            IList<ItemAlerta> alertas = new List<ItemAlerta>();

            var msg = "";
            var lkRevalida = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkRevalidar") as ASPxHyperLink;
            var lkBaixar = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkBaixar") as ASPxHyperLink;
            var lkEnviar = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkEnviar") as ASPxHyperLink;
            var lkAddAtiv = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkAddAtiv") as ASPxHyperLink;
            var lkIncTecnico = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkIncTecnico") as ASPxHyperLink;
            var lkBaixarTecnico = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkBaixarTecnico") as ASPxHyperLink;
            var lkVisualizarIncTec = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkVisualizarIncTec") as ASPxHyperLink;
            var lkVisualizarBaixaTec = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkVisualizarBaixaTec") as ASPxHyperLink;
            var labelEndereco = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "labelEndereco") as ASPxLabel;
            var lkImprimir = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkImprimir") as ASPxHyperLink;
            var lkImpFormPet = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkImpFormPet") as ASPxHyperLink;
            var lkSegundaVia = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkSegundaVia") as ASPxHyperLink;
            var lkRespTec = container.Grid.FindDetailRowTemplateControl(container.VisibleIndex, "lkRespTec") as ASPxHyperLink;

            var situacao = false;
            lkSegundaVia.ClientEnabled = alvara.AlvaraEmitido();
            if (alvara.Processo != null)
                situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(alvara.Processo.Id, out msg);
            var habilitaRevalidacao = alvara.TipoProcesso.Id.Equals(2) || alvara.TipoProcesso.Id.Equals(3) || alvara.TipoProcesso.Id.Equals(125);
            if (alvara.AlvaraVencido())
            {
                lkRevalida.ClientEnabled = habilitaRevalidacao && alvara.DataEmissao != null;
                lkIncTecnico.ClientEnabled = false;
                lkEnviar.ClientEnabled = (alvara.DataEmissao == null &&
                        !Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcesso(alvara.Processo.Id) &&
                        !Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(alvara.Processo.Id) &&
                        alvara.Status != EnumStatusAlvara.Indeferido);
                alertas.Add(new ItemAlerta("Este alvará está vencido."));
            }
            else if (alvara.AlvaraBaixado())
            {
                lkRevalida.ClientEnabled = false;
                lkBaixar.ClientEnabled = false;
                lkIncTecnico.ClientEnabled = false;
            }
            else if (alvara.AlvaraEmAndamento())
            {
                lkRevalida.ClientEnabled = false;
                lkBaixar.ClientEnabled = false;
                lkEnviar.ClientEnabled = true;
                lkIncTecnico.ClientEnabled = alvara.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao && alvara.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa;

                if (alvara.TipoProcesso.Id == 125)
                {
                    lkRevalida.ClientEnabled = true;
                    lkBaixar.ClientEnabled = true;
                }
                else if (!situacao)
                {
                    lkRevalida.ClientEnabled = false;
                    lkBaixar.ClientEnabled = false;
                }
                else
                {
                    lkRevalida.ClientEnabled = false;
                    lkBaixar.ClientEnabled = true;
                }
            }
            else if (alvara.AlvaraEmitido())
            {
                lkBaixar.ClientEnabled = true;
                lkRevalida.ClientEnabled = alvara.PermiteRevalidacao() && habilitaRevalidacao;
                lkEnviar.ClientEnabled = false;
                lkSegundaVia.ClientEnabled = true;
                //lkIncTecnico.ClientEnabled = alvara.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao && alvara.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa;
            }
            else if (!situacao)
            {
                lkRevalida.ClientEnabled = false;
                lkBaixar.ClientEnabled = false;
                lkSegundaVia.ClientEnabled = false;
                lkIncTecnico.ClientEnabled = alvara.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao && alvara.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa;
            }

            if (alvara.TipoProcesso.Id == 125)
            {
                lkEnviar.ClientEnabled = false;
                lkIncTecnico.ClientEnabled = true;
            }

            if (!Singleton<AlvaraSanitarioBLL>.Instance.IsUnidadeImovelAlvaraOk(alvara))
            {
                lkRevalida.ClientEnabled = false;
                alertas.Add(new ItemAlerta("Este alvará não pode ser revalidado pois o imóvel deste alvará não está mais vinculado ao requerente. É necessário que seja solicitada a baixa deste alvará e em seguida seja solicitado um novo alvará inicial. Em caso de problemas, favor entrar em contato com a Vigilância Sanitária."));
            }

            if (alvara.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa)
            {
                lkEnviar.ClientEnabled = false;
                lkRevalida.ClientEnabled = false;
                lkBaixar.ClientEnabled = false;
                lkEnviar.ClientEnabled = false;
                lkIncTecnico.ClientEnabled = false;
                lkBaixarTecnico.ClientEnabled = false;
            }

            //lkImprimir.ClientEnabled = false;

            if (alvara.ImovelUnidade != null && alvara.ImovelUnidade.Imovel != null)
            {
                var imovel = alvara.ImovelUnidade.Imovel;
                string str = imovel.LogradouroImovel;

                if (!string.IsNullOrEmpty(imovel.NumeroImovel))
                    str += ", Nº " + imovel.NumeroImovel;

                if (!string.IsNullOrEmpty(imovel.ComplementoImovel))
                    str += ", " + imovel.ComplementoImovel;

                if (!string.IsNullOrEmpty(imovel.BairroImovel))
                    str += " - Bairro: " + imovel.BairroImovel;

                labelEndereco.Text = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(str.ToLower());
            }
            else
            {
                labelEndereco.Text = "Não informado.";
            }

            lkRespTec.ClientVisible = (alvara.TipoProcesso.Id == 2 || alvara.TipoProcesso.Id == 3) && !Singleton<VsFiscalizacaoBLL>.Instance.RetornaListaFiscPorProc(alvara.Processo.Id).Any();

            string idAlvaraCript = Singleton<ClassUCrypt>.Instance.Encrypt(alvara.Id.ToString());
            string idProcesso = Singleton<ClassUCrypt>.Instance.Encrypt(alvara.Processo.Id.ToString());
            //string urlEnviar = "#";

            //if (lkEnviar.ClientEnabled)
            //{
            //    urlEnviar = 
            //}

            lkEnviar.NavigateUrl = "EnvioArquivo.aspx?idProcesso=" + Singleton<ClassUCrypt>.Instance.Encrypt(alvara.Processo.Id.ToString());
            lkRevalida.NavigateUrl = "ProcRevalidar.aspx?id=" + idAlvaraCript;
            lkBaixar.NavigateUrl = "ProcBaixarAlvara.aspx?id=" + idAlvaraCript;
            lkIncTecnico.NavigateUrl = "ProcIncTecnico.aspx?id=" + idAlvaraCript;
            lkBaixarTecnico.NavigateUrl = "ProcBaixarTecnico.aspx?id=" + idAlvaraCript;
            lkAddAtiv.NavigateUrl = "InclusaoAtiv.aspx?id=" + idAlvaraCript + "&idProcesso=" + idProcesso;
            lkSegundaVia.NavigateUrl = "ProcSegundaVia.aspx?id=" + idAlvaraCript;
            lkImpFormPet.NavigateUrl = "~/Pages/visa/relatorio/formulariopeticao.aspx?id=" + idAlvaraCript + "&tpProc=" + alvara.TipoProcesso.Id;
            lkVisualizarIncTec.Cursor = "hand";
            lkVisualizarIncTec.ClientSideEvents.Click = "function(s,e){gvAlvaraSanitarioIncRt.PerformCallback('" + idAlvaraCript + "'); popupIncTec.Show();}";
            lkVisualizarBaixaTec.Cursor = "hand";
            lkVisualizarBaixaTec.ClientSideEvents.Click = "function(s,e){gvAlvaraSanitarioBaixaRt.PerformCallback('" + idAlvaraCript + "'); popupBaixaTec.Show();}";

            var alerta = gvAlvara.FindDetailRowTemplateControl(container.VisibleIndex, "UcAlerta") as UcAlerta;
            if (alerta != null)
            {
                alerta.ListaEntrada = alertas;
                alerta.Processamento();
            }

            if (alvara.DataEmissao == null && !Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcesso(alvara.Processo.Id))

                lkEnviar.ClientEnabled = (alvara.DataEmissao == null &&
                        !Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcesso(alvara.Processo.Id) &&
                        !Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(alvara.Processo.Id) &&
                        alvara.Status != EnumStatusAlvara.Indeferido);
        }

        protected void gvAlvaraSanitarioIncRt_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            var idAlvara = int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(e.Parameters));
            gvAlvaraSanitarioIncRt.DataSource = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaInclusoesPeticaoAtivos(idAlvara);
            gvAlvaraSanitarioIncRt.DataBind();
        }

        protected void gvAlvaraSanitarioIncRt_DetailRowExpandedChanged(object sender, ASPxGridViewDetailRowEventArgs e)
        {
            var gridResponsavel = gvAlvaraSanitarioIncRt.FindDetailRowTemplateControl(e.VisibleIndex, "gridResponsavelTecnico")
                        as ASPxGridView;
            var lkImpFormPetInc = gvAlvaraSanitarioIncRt.FindDetailRowTemplateControl(e.VisibleIndex, "lkImpFormPetInc")
                        as ASPxHyperLink;
            int id = (int)gvAlvaraSanitarioIncRt.GetRowValues(e.VisibleIndex, "Id");

            if (lkImpFormPetInc != null)
                lkImpFormPetInc.NavigateUrl = "~/Pages/visa/relatorio/formulariopeticaoincrt.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(id.ToString());
            if (gridResponsavel != null)
            {
                gridResponsavel.DataSource = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(id);
                gridResponsavel.DataBind();
            }
        }

        protected void gvAlvaraSanitarioBaixaRt_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            var idAlvara = int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(e.Parameters));
            gvAlvaraSanitarioBaixaRt.DataSource = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaBaixasPedicaoesAtivos(idAlvara);
            gvAlvaraSanitarioBaixaRt.DataBind();
        }

        protected void gvAlvaraSanitarioBaixaRt_DetailRowExpandedChanged(object sender, ASPxGridViewDetailRowEventArgs e)
        {
            var gridResponsavelBaixa = gvAlvaraSanitarioBaixaRt.FindDetailRowTemplateControl(e.VisibleIndex, "gridResponsavelTecnicoBaixa")
                        as ASPxGridView;
            var lkImpFormPetBaixa = gvAlvaraSanitarioBaixaRt.FindDetailRowTemplateControl(e.VisibleIndex, "lkImpFormPetBaixa")
                        as ASPxHyperLink;
            int id = (int)gvAlvaraSanitarioBaixaRt.GetRowValues(e.VisibleIndex, "Id");

            lkImpFormPetBaixa.NavigateUrl = "~/Pages/visa/relatorio/formulariopeticaobaixart.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(id.ToString());
            if (gridResponsavelBaixa == null)
                return;
            gridResponsavelBaixa.DataSource = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosResponsaveis(id);
            gridResponsavelBaixa.DataBind();
        }

        protected void gvAlvaraSanitarioIncRt_CustomButtonCallback(object sender, ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID == "enviarInc")
            {
                ProcessoCDL processo = (ProcessoCDL)gvAlvaraSanitarioIncRt.GetRowValues(e.VisibleIndex, "Processo");

                var url = "EnvioArquivo.aspx?idProcesso=" + Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
                ASPxWebControl.RedirectOnCallback(url);
            }
        }

        protected void gvAlvaraSanitarioBaixaRt_CustomButtonCallback(object sender, ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID == "enviarBaixa")
            {
                ProcessoCDL processo = (ProcessoCDL)gvAlvaraSanitarioBaixaRt.GetRowValues(e.VisibleIndex, "Processo");

                var url = "EnvioArquivo.aspx?idProcesso=" + Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
                ASPxWebControl.RedirectOnCallback(url);
            }
        }

        protected void gvHistProc_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            int idProc = Convert.ToInt32(e.Parameters);
            FSqlDataSource1.SelectCommand = Singleton<ProcessoBLL>.Instance.RetornaSqlHistoricoProcessoPorIdProcesso(idProc);
            gvHistProc.DataBind();
        }

        protected void gvAlvara_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAlvara.DataBind();
        }

        protected void gvAlvara_HtmlDataCellPrepared(object sender, ASPxGridViewTableDataCellEventArgs e)
        {
            if (e.DataColumn.FieldName == "Situacao")
            {
                string msg = null;

                ProcessoCDL processo = (ProcessoCDL)e.GetValue("Processo");
                if (processo == null)
                {
                    return;
                }
                var situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(processo.Id, out msg);

                var row = gvAlvara.GetRow(e.VisibleIndex);
                if (row is AlvaraSanitarioCDL)
                {
                    AlvaraSanitarioCDL alvara = row as AlvaraSanitarioCDL;
                    if (alvara.AlvaraVencido())
                    {
                        e.Cell.ForeColor = Color.Red;
                    }
                    else if (alvara.AlvaraEmAndamento())
                    {
                        if (alvara.TipoProcesso.Id == 125)
                        {
                            e.Cell.ForeColor = Color.Red;
                        }
                        else if (!situacao)
                        {
                            e.Cell.ForeColor = Color.Red;
                        }
                        else
                        {
                            e.Cell.ForeColor = Color.DarkBlue;
                        }
                    }
                    else if (alvara.AlvaraBaixado())
                    {
                        e.Cell.ForeColor = Color.Brown;
                    }
                    else if (alvara.AlvaraEmitido())
                    {
                        e.Cell.ForeColor = Color.Green;
                    }
                    else if (!situacao)
                    {
                        e.Cell.ForeColor = Color.Red;
                    }
                }

            }
        }

        protected void lkEnviar_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var index = int.Parse(hfId.Get("visibleIndex").ToString());
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(gvAlvara.GetRowValues(index, "Id"));
                var hlEnvioArq = sender as ASPxHyperLink;

                if (alvara.DataEmissao == null &&
                    !Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcesso(alvara.Processo.Id) &&
                    !Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(alvara.Processo.Id) &&
                    alvara.Status != EnumStatusAlvara.Indeferido)
                {
                    hlEnvioArq.ForeColor = System.Drawing.ColorTranslator.FromHtml("#467AA7");
                    hlEnvioArq.ClientEnabled = true;
                    hlEnvioArq.NavigateUrl = "~/Pages/Visa/Peticoes/AlvaraSanitario/EnvioArquivo.aspx?idProcesso=" + Singleton<ClassUCrypt>.Instance.Encrypt(alvara.Processo.Id.ToString());
                }
                else
                {
                    hlEnvioArq.ForeColor = System.Drawing.Color.Gray;
                    hlEnvioArq.ClientEnabled = false;
                }
            }
        }

        protected void cbImpResumo_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {

        }

        private static void SetDataSouce(AlvaraSanitarioCDL UltimoAlvara, ResponseReport Relatorio)
        {
            Relatorio.Report.DataSources.Clear();
            ReportDataSource dsAlvara = new ReportDataSource();
            ReportDataSource dsImovelunidade = new ReportDataSource();
            ReportDataSource dsAtosAlvara = new ReportDataSource();
            ReportDataSource dsDocumentos = new ReportDataSource();
            ReportDataSource dsHistorico = new ReportDataSource();
            ReportDataSource dsRespTecnico = new ReportDataSource();

            List<AlvaraSanitarioCDL> alvara = new List<AlvaraSanitarioCDL>();
            List<ViImovelUnidadeCDL> imovelUnidade = new List<ViImovelUnidadeCDL>();
            List<AtoCDL> atoAlvara = new List<AtoCDL>();
            List<DocumentoCDL> documentos = new List<DocumentoCDL>();
            TipoProcessoCDL proc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(UltimoAlvara.TipoProcesso.Id);
            //IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(proc.Documentos, UltimoAlvara.Atos);

            IList<DocumentoCDL> docs = new List<DocumentoCDL>();
            IList<ViDocumentoProcessoCDL> docprocesso = Singleton<ViDocumentoProcessoBLL>.Instance.GetDocumentosProcesso(UltimoAlvara.Processo.Id);
            if (docprocesso != null)
                foreach (var item in docprocesso)
                {
                    docs.Add(Singleton<DocumentoBLL>.Instance.SelectByKey(item.IdDocumento));
                }

            IList<HistoricoCDL> historico = Singleton<HistoricoBLL>.Instance.GetHistoricoProcesso(UltimoAlvara.Processo.Id);

            //IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(UltimoAlvara.TipoProcesso.Documentos, UltimoAlvara.Atos);
            AlvaraSanitarioCDL alvara1 = UltimoAlvara;
            alvara.Add(UltimoAlvara);
            dsRespTecnico.Name = "ResponsavelTecnicoCDL";
            //Se for baixa, mostra no relatório o responsável baixado
            if (UltimoAlvara.TipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_baixa)
            {
                dsRespTecnico.Value = Singleton<AlvaraSanitarioBLL>.Instance.BuscaResponsavelTecnicoBaixado(UltimoAlvara.Id);
            }
            else
            {
                IList<ResponsavelTecnicoCDL> tecnicos = new List<ResponsavelTecnicoCDL>();
                foreach (ResponsavelTecnicoCDL tecnico in Singleton<AlvaraSanitarioBLL>.Instance.BuscaResponsavelTecnico(UltimoAlvara.Id))
                {
                    bool RespSemBaixa = Singleton<AlvaraSanitarioBLL>.Instance.ProcessoBaixaRT(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, tecnico.Id);
                    if (!RespSemBaixa)
                        tecnicos.Add(tecnico);
                }
                dsRespTecnico.Value = tecnicos;
            }
            dsDocumentos.Name = "DocumentoCDL";
            dsDocumentos.Value = docs;

            dsHistorico.Name = "HistoricoCDL";
            dsHistorico.Value = historico;

            dsImovelunidade.Name = "ViImovelUnidadeCDL";
            List<ViImovelUnidadeCDL> list = new List<ViImovelUnidadeCDL>();
            if (alvara[0].ImovelUnidade != null)
                alvara[0].ImovelUnidade.Imovel.CpfCnpjProprietarioDireito = FEESC.Framework.Util.FormatacaoUtil.FormataCpfCnpj(alvara[0].ImovelUnidade.Imovel.CpfCnpjProprietarioDireito);
            else
                alvara[0].ImovelUnidade = null;

            list.Add(alvara[0].ImovelUnidade);
            dsAtosAlvara.Name = "AtoCDL";
            dsAtosAlvara.Value = alvara[0].Atos;
            dsImovelunidade.Name = "ViImovelUnidadeCDL";
            dsImovelunidade.Value = list;
            dsAlvara.Name = "AlvaraSanitarioCDL";
            dsAlvara.Value = alvara;

            Relatorio.Report.DataSources.Add(dsAtosAlvara);
            Relatorio.Report.DataSources.Add(dsAlvara);
            Relatorio.Report.DataSources.Add(dsImovelunidade);
            Relatorio.Report.DataSources.Add(dsDocumentos);
            Relatorio.Report.DataSources.Add(dsHistorico);
            Relatorio.Report.DataSources.Add(dsRespTecnico);
        }

        private void CriaRelatorio(AlvaraSanitarioCDL UltimoAlvara)
        {
            ResponseReport Relatorio = CriaRelatorio("~/Reports/InfoProcesso.rdlc");
            Microsoft.Reporting.WebForms.ReportParameter[] RptParameters = SetParameters();
            SetDataSouce(UltimoAlvara, Relatorio);
            Relatorio.Render(ResponseReport.ReportFormat.PDF, RptParameters);
        }

        private static ResponseReport CriaRelatorio(string pRelatorio)
        {
            ResponseReport Relatorio = new ResponseReport(pRelatorio);
            return Relatorio;
        }

        private static Microsoft.Reporting.WebForms.ReportParameter[] SetParameters()
        {
            Microsoft.Reporting.WebForms.ReportParameter[] RptParameters = new Microsoft.Reporting.WebForms.ReportParameter[1];

            RptParameters[0] = new Microsoft.Reporting.WebForms.ReportParameter("USUARIO_LOGADO", Singleton<PessoaLogada>.Instance.GetPessoaLogada().Nome.ToString());
            return RptParameters;
        }

        protected void ASPxButton1_Click(object sender, EventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var index = int.Parse(hfId.Get("visibleIndex").ToString());
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(gvAlvara.GetRowValues(index, "Id"));
                CriaRelatorio(alvara);
            }
        }

        protected void gvResp_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(gvResp.GetRowValues(e.ListSourceRowIndex, "ID_ALVARA")));
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(gvResp.GetRowValues(e.ListSourceRowIndex, "ID_PROCESSO")));
            var baixa = gvResp.GetRowValues(e.ListSourceRowIndex, "ID_BAIXA").ToString();
            var inclusao = gvResp.GetRowValues(e.ListSourceRowIndex, "ID_INC").ToString();

            if (e.Column.FieldName == "NrAlv")
            {
                e.Value = alvara.NumeroAlvara + "/" + alvara.Exercicio;
            }
            else if (e.Column.FieldName == "Processo")
            {
                e.Value = processo.Numero + "/" + processo.Exercicio;
            }
            else if (e.Column.FieldName == "Situacao")
            {
                string msg = "";
                Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(processo.Id, out msg);
                e.Value = msg;
            }
        }

        protected void gvResponsaveis_Load(object sender, EventArgs e)
        {
            ASPxGridView grid = (sender as ASPxGridView);
            GridViewDetailRowTemplateContainer container = grid.NamingContainer as GridViewDetailRowTemplateContainer;

            var baixa = gvResp.GetRowValues(container.VisibleIndex, "ID_BAIXA").ToString();
            var inclusao = gvResp.GetRowValues(container.VisibleIndex, "ID_INC").ToString();
            if (!String.IsNullOrEmpty(baixa))
            {
                grid.DataSource = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosBaixa(Convert.ToInt32(baixa));
            }
            else if (!String.IsNullOrEmpty(inclusao))
            {
                grid.DataSource = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(Convert.ToInt32(inclusao));
            }
        }

        protected void gvResp_CustomButtonCallback(object sender, ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID == "enviaArquivo")
            {
                var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(gvResp.GetRowValues(e.VisibleIndex, "ID_PROCESSO")));

                var url = "EnvioArquivo.aspx?idProcesso=" + Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
                ASPxWebControl.RedirectOnCallback(url);
            }
        }

        protected void gvResp_HtmlDataCellPrepared(object sender, ASPxGridViewTableDataCellEventArgs e)
        {
            if (e.DataColumn.FieldName == "Situacao")
            {
                string msg = null;

                var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(gvResp.GetRowValues(e.VisibleIndex, "ID_PROCESSO")));
                if (processo == null)
                {
                    return;
                }
                var situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(processo.Id, out msg);

                var row = e.CellValue;
                switch (row as string)
                {
                    case "Documentos em Análise": e.Cell.ForeColor = Color.Red;
                        break;
                    case "Sem Documentos": e.Cell.ForeColor = Color.Red;
                        break;
                    case "Documentos Pendentes": e.Cell.ForeColor = Color.Red;
                        break;
                    case "Documentos Deferidos": e.Cell.ForeColor = Color.Green;
                        break;
                    case "Emitido": e.Cell.ForeColor = Color.Green;
                        break;
                    case "Em Fiscalização": e.Cell.ForeColor = Color.Red;
                        break;
                }

            }
        }

        protected void lkImpFormPet_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var baixa = gvResp.GetRowValues(container.VisibleIndex, "ID_BAIXA").ToString();
            var inclusao = gvResp.GetRowValues(container.VisibleIndex, "ID_INC").ToString();
            if (!String.IsNullOrEmpty(baixa))
            {
                link.NavigateUrl = "~/Pages/visa/relatorio/formulariopeticaobaixart.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(baixa.ToString());
            }
            else if (!String.IsNullOrEmpty(inclusao))
            {
                link.NavigateUrl = "~/Pages/visa/relatorio/formulariopeticaoincrt.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(inclusao.ToString());
            }
        }

        protected void lkEnviarArq_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(gvResp.GetRowValues(container.VisibleIndex, "ID_PROCESSO")));
            link.NavigateUrl = "EnvioArquivo.aspx?idProcesso=" + Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
        }

        protected void gvResponsaveis_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            ASPxGridView grid = (sender as ASPxGridView);
            GridViewDetailRowTemplateContainer container = grid.NamingContainer as GridViewDetailRowTemplateContainer;

            var responsavel = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(grid.GetRowValues(e.ListSourceRowIndex, "ResponsavelTecnico.Id"));
            if (e.Column.FieldName == "Conselho")
            {
                if (responsavel.ConselhoTecnico == null)
                    return;

                e.Value = responsavel.ConselhoTecnico.Sigla + " " + responsavel.NroConselho;
            }
        }

        protected void lkVisualizaHist_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            link.ClientSideEvents.Click = "function(s,e){ gvResp.GetRowValues(" + container.VisibleIndex + ", 'ID_PROCESSO', HistProc); }";
        }

        protected void lkVisualizarBaixaTec0_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            link.ClientSideEvents.Click = "function(s,e){ gvAlvara.GetRowValues(" + container.VisibleIndex + ", 'Processo.Id', HistProc); }";
        }

        protected void odsInclusao_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idPessoa"] = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
        }

        protected void gvInclusoes_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            var idInclusao = Convert.ToInt32(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"));
            var inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(idInclusao);

            switch (e.Column.FieldName)
            {
                case "OrigemProcesso": e.Value = inclusao.ProcessoOriginal.ToString();
                    break;

                case "NumeroProcesso": e.Value = inclusao.Processo.ToString();
                    break;

                case "SituacaoTxt": e.Value = inclusao.Situacao.ToString();
                    break;
            }
        }

        protected void gvIncAtos_Load(object sender, EventArgs e)
        {
            var grid = sender as ASPxGridView;
            grid.DataBind();
        }

        protected void odsIncAtos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("indexInc") && hfId.Get("indexInc") != null)
            {
                int index = Convert.ToInt32(hfId.Get("indexInc"));
                e.InputParameters["idInclusao"] = gvInclusoes.GetRowValues(index, "Id");
            }
        }

        protected void lkEnviarArqInc_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(gvInclusoes.GetRowValues(container.VisibleIndex, "Processo.Id")));
            link.ClientEnabled = (!Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcesso(processo.Id) &&
                        !Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(processo.Id));

            link.NavigateUrl = "EnvioArquivo.aspx?idProcesso=" + Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
        }

        protected void lkImpFormPetIncAtiv_Load(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;
            var id = gvInclusoes.GetRowValues(container.VisibleIndex, "Id").ToString();
            if (!String.IsNullOrEmpty(id))
            {
                var inclusao = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(Convert.ToInt32(id));
                var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(inclusao.ProcessoOriginal.Id);
                link.NavigateUrl = "~/Pages/visa/relatorio/formulariopeticao.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(alv.Id.ToString()) + "&tpProc=61";
            }

        }

        protected void odsSegundaVias_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idPessoa"] = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
        }

        protected void lkAddAtiv_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var index = int.Parse(hfId.Get("visibleIndex").ToString());
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(gvAlvara.GetRowValues(index, "Id"));
                var lkAddAtiv = sender as ASPxHyperLink;

                if (alvara.TipoProcesso.Id == 7)
                    lkAddAtiv.ClientEnabled = false;


            }
        }

        protected void odsRespTecAlv_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("idAlvara") && hfId.Get("idAlvara") != null)
                e.InputParameters["idAlvara"] = Convert.ToInt32(hfId.Get("idAlvara"));
        }

        protected void gvRespTecsAlvara_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            var teste = e.Values["ResponsavelTecnico.Id"];
            ResponsavelTecnicoCDL respNovo = new ResponsavelTecnicoCDL();

            if (teste != null)
                respNovo = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(teste));
        }

        protected void gvRespTecsAlvara_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            if (hfId.Contains("idAlvara") && hfId.Get("idAlvara") != null)
            {
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(hfId.Get("idAlvara")));
                var tec = (AlvaraSanitarioTecnicoCDL)gvRespTecsAlvara.GetRow(gvRespTecsAlvara.FindVisibleIndexByKeyValue(e.Keys["Id"]));
                ResponsavelTecnicoCDL respNovo = new ResponsavelTecnicoCDL();

                if (e.NewValues["ResponsavelTecnico.Id"] != null)
                    respNovo = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(e.NewValues["ResponsavelTecnico.Id"]));
                else
                {
                    e.Cancel = true;
                    gvRespTecsAlvara.CancelEdit();
                    return;
                }

                tec.ResponsavelTecnico = respNovo;
                tec.Alvara = alvara;

                Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Update(tec);

                e.Cancel = true;

                gvRespTecsAlvara.CancelEdit();
            }
            else
            {
                e.Cancel = true;
                gvRespTecsAlvara.CancelEdit();
                return;
            }
        }

        protected void gvRespTecsAlvara_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            if (hfId.Contains("idAlvara") && hfId.Get("idAlvara") != null)
            {
                var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(hfId.Get("idAlvara")));
                var tec = new AlvaraSanitarioTecnicoCDL();

                if (e.NewValues["ResponsavelTecnico.Id"] != null)
                    tec.ResponsavelTecnico = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(e.NewValues["ResponsavelTecnico.Id"]));
                else
                {
                    e.Cancel = true;
                    gvRespTecsAlvara.CancelEdit();
                    return;
                }

                tec.Alvara = alvara;
                Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(tec);
                e.Cancel = true;
                gvRespTecsAlvara.CancelEdit();
            }
            else
            {
                e.Cancel = true;
                gvRespTecsAlvara.CancelEdit();
                return;
            }
        }
    }

    public class StatusAndamento
    {
        private StatusAndamento(string value, Color color)
        {
            Mensagem = value;
            Color = color;
        }

        public string Mensagem { get; set; }
        public Color Color { get; set; }

        public static StatusAndamento SemProcesso { get { return new StatusAndamento("Sem processo", Color.Black); } }
        public static StatusAndamento AguardandoSolicitarAnalise { get { return new StatusAndamento("Aguardando solicitar análise de doc.", Color.Black); } }
        public static StatusAndamento AguardandoPagarTaxasEEnvioDeDocs { get { return new StatusAndamento("Aguard. pag. de taxa/Envio de docs", Color.Black); } }
        public static StatusAndamento AguardandoPagamentoDeTaxas { get { return new StatusAndamento("Aguardando pagamento de taxa", Color.Black); } }

        public static StatusAndamento Indeferida { get { return new StatusAndamento("Indeferido", System.Drawing.Color.Red); } }
        public static StatusAndamento Vencido { get { return new StatusAndamento("Vencido", System.Drawing.Color.Red); } }
        public static StatusAndamento Baixado { get { return new StatusAndamento("Baixado", System.Drawing.Color.Brown); } }
        public static StatusAndamento AguardandoRetirada { get { return new StatusAndamento("Aguardando Retirada", Color.Blue); } }
        public static StatusAndamento Emitido { get { return new StatusAndamento("Emitido", Color.Green); } }
        public static StatusAndamento Incompleto { get { return new StatusAndamento("Processo incompleto. Atualize", Color.Red); } }
        public static StatusAndamento SemSituacao { get { return new StatusAndamento(" - ", Color.Red); } }
        public static StatusAndamento EmAndamento { get { return new StatusAndamento("Em Andamento", Color.DarkBlue); } }
        public static StatusAndamento EmFiscalizacao { get { return new StatusAndamento("Em Fiscalização", Color.DarkBlue); } }

    }

}
