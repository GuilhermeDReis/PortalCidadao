using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;
using DevExpress.Web;
using UCrypt.vb.ClassUCrypt;
using System.Drawing;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.Web.Report;

namespace FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte
{
    public partial class Licenca : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("http://www.blumenau.sc.gov.br/visa");
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
            {
                Response.Redirect("~/Default.aspx");
            }

            IList<LicencaTransporteCDL> listaLicenca = Singleton<LicencaTransporteBLL>.Instance.GetListaLicencaPorIdPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);

            if (listaLicenca.Count > 0 && listaLicenca.All(item => !item.LicencaAtual))
            {
                Response.Redirect("LicencaSelecao.aspx");
                return;
            }

            if (hfLicenca.Contains("visibleIndex") && hfLicenca.Get("visibleIndex") != null)
            {
                FSqlDataSource2.SelectCommand = Singleton<ProcessoBLL>.Instance.RetornaSqlHistoricoProcessoPorIdProcesso(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfLicenca.Get("visibleIndex").ToString()), "Processo.Id").ToString()));
                gvHistProc.DataBind();
            }
        }

        protected void ObjectDataSource1_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idPessoa"] = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
        }

        protected void gridPrincipal_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Tipo")
            {
                TipoProcessoCDL tipoProcesso = (TipoProcessoCDL)e.GetListSourceFieldValue("TipoProcesso");
                e.Value = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(tipoProcesso.Nome.ToLower());
            }

            if (e.Column.FieldName == "StatusLicenca")
            {
                var id = Convert.ToInt32(e.GetListSourceFieldValue("Id"));
                var licencaTransporte = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(id);
                ProcessoCDL processo = (ProcessoCDL)e.GetListSourceFieldValue("Processo");

                var statusLicenca = GerenciaMensagemSituacaoAndamento(processo, licencaTransporte);

                e.Value = statusLicenca.Item1;
                e.Column.CellStyle.ForeColor = statusLicenca.Item2;

            }
            if (e.Column.FieldName == "StatusAlv")
            {
                int enumStatus = (int)e.GetListSourceFieldValue("Status");
                if (enumStatus == 0)
                    e.Value = "Não Informado";
                else
                {
                    EnumStatusAlvara stats = (EnumStatusAlvara)enumStatus;
                    e.Value = stats.ToString();
                }
            }
        }

        private Tuple<string, Color> GerenciaMensagemSituacaoAndamento(ProcessoCDL processo, LicencaTransporteCDL licenca)
        {
            string msg = null;

            var response = new Tuple<string, Color>(string.Empty, Color.Empty);

            //chamado1480-previne erro se licença nao tiver processo vinculado.
            if (processo == null)
            {
                return new Tuple<string, Color>(StatusAndamento.SemProcesso.Mensagem, StatusAndamento.SemProcesso.Color);
            }

            var situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(processo.Id, out msg);

            if (licenca.LicencaVencido())
            {
                response = new Tuple<string, Color>(StatusAndamento.Vencido.Mensagem, StatusAndamento.Vencido.Color);
            }
            else if (licenca.LicencaBaixado())
            {
                response = new Tuple<string, Color>(StatusAndamento.Baixado.Mensagem, StatusAndamento.Baixado.Color);
            }
            else if (licenca.LicencaEmitido())
            {
                response = new Tuple<string, Color>(StatusAndamento.Emitido.Mensagem, StatusAndamento.Emitido.Color);
            }
            else if (licenca.LicencaEmAndamento())
            {
                if (licenca.TipoProcesso.Id == 125)
                {
                    response = new Tuple<string, Color>(StatusAndamento.Incompleto.Mensagem, StatusAndamento.Incompleto.Color);
                }
                else if (!situacao)
                {
                    response = new Tuple<string, Color>(msg, StatusAndamento.SemSituacao.Color);
                }
                else
                {
                    response = new Tuple<string, Color>(StatusAndamento.EmAndamento.Mensagem, StatusAndamento.EmAndamento.Color);
                }
            }

            return response;
        }



        protected void hlEnvioArq_Init(object sender, EventArgs e)
        {
            if (hfLicenca.Contains("visibleIndex") && hfLicenca.Get("visibleIndex") != null)
            {
                var index = int.Parse(hfLicenca.Get("visibleIndex").ToString());
                var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(gridPrincipal.GetRowValues(index, "Id"));
                var hlEnvioArq = sender as ASPxHyperLink;



                if (licenca.DataEmissao == null &&
                    !Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcesso(licenca.Processo.Id) &&
                    !Singleton<VsAnaliseDocumentacaoBLL>.Instance.VerificaAnalisePendenteProceso(licenca.Processo.Id) &&
                    licenca.Status != EnumStatusAlvara.Indeferido)
                {
                    hlEnvioArq.ForeColor = System.Drawing.ColorTranslator.FromHtml("#467AA7");
                    hlEnvioArq.ClientEnabled = true;
                    hlEnvioArq.NavigateUrl = "~/Pages/Visa/Peticoes/AlvaraSanitario/EnvioArquivo.aspx?idProcesso=" + Singleton<ClassUCrypt>.Instance.Encrypt(licenca.Processo.Id.ToString());
                }
                else
                {
                    hlEnvioArq.ForeColor = System.Drawing.Color.Gray;
                    hlEnvioArq.ClientEnabled = false;
                }
            }
        }

        protected void ASPxGridView2_BeforePerformDataSelect(object sender, EventArgs e)
        {
            try
            {
                int idLicenca = Convert.ToInt32((sender as ASPxGridView).GetMasterRowKeyValue());
                IList<LicencaTransporteAtoCDL> list = Singleton<LicencaTransporteAtoBLL>.Instance.SelectLicencaTransporteAtos(idLicenca);
                (sender as ASPxGridView).DataSource = list;
            }
            catch { }
        }

        protected void lbRenavam_Init(object sender, EventArgs e)
        {
            ASPxLabel link = (sender as ASPxLabel);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = gridPrincipal.GetRow(container.VisibleIndex) as LicencaTransporteCDL;
            if (licenca == null) return;

            var lbRenavam = link;
            lbRenavam.Text = "Renavam: " + licenca.Renavam;

        }

        protected void lbModelo_Init(object sender, EventArgs e)
        {
            ASPxLabel link = (sender as ASPxLabel);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = gridPrincipal.GetRow(container.VisibleIndex) as LicencaTransporteCDL;
            if (licenca == null) return;

            var lbModelo = link;
            lbModelo.Text = "Modelo/Marca: " + licenca.Modelo;
        }

        protected void lbProprietario_Init(object sender, EventArgs e)
        {
            ASPxLabel link = (sender as ASPxLabel);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = gridPrincipal.GetRow(container.VisibleIndex) as LicencaTransporteCDL;
            if (licenca == null) return;

            var lbProprietario = link;

            lbProprietario.Text = "Proprietário: " + licenca.NomeProprietario;
        }

        protected void hlRevalidarLicen_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = gridPrincipal.GetRow(container.VisibleIndex) as LicencaTransporteCDL;
            if (licenca == null) return;
            var hpRevalidar = link;
            if (licenca.DataValidade != null && DateTime.Now.AddDays(90) > licenca.DataValidade)
            {
                hpRevalidar.ForeColor = System.Drawing.ColorTranslator.FromHtml("#467AA7");
                hpRevalidar.ClientEnabled = true;
                hpRevalidar.NavigateUrl = "RevalidarLicenca.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(licenca.Id.ToString());
            }
            else
            {
                hpRevalidar.ForeColor = System.Drawing.Color.Gray;
                hpRevalidar.ClientEnabled = false;
            }
        }

        protected void ASPxHyperLink6_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = gridPrincipal.GetRow(container.VisibleIndex) as LicencaTransporteCDL;
            if (licenca == null) return;

            var hpBaixa = link;
            hpBaixa.NavigateUrl = "BaixaLicenca.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(licenca.Id.ToString());
            hpBaixa.ClientEnabled = licenca.DataEmissao != null ? true : false;
        }

        protected void ASPxHyperLink2_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = gridPrincipal.GetRow(container.VisibleIndex) as LicencaTransporteCDL;
            if (licenca == null) return;

            var hlFormulario = link;
            if (licenca.DataEmissao == null && !Singleton<VsFiscalizacaoBLL>.Instance.VerificaSeExisteFiscalizacaoPorProcesso(licenca.Processo.Id))
            {
                hlFormulario.ForeColor = System.Drawing.ColorTranslator.FromHtml("#467AA7");
                hlFormulario.ClientEnabled = true;
                hlFormulario.NavigateUrl = "~/Pages/visa/relatorio/formulariopeticaolt.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(licenca.Id.ToString());
            }
            else
            {
                hlFormulario.ForeColor = System.Drawing.Color.Gray;
                hlFormulario.ClientEnabled = false;
            }
        }

        protected void gvHistProc_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvHistProc.DataBind();
        }

        protected void ASPxButton1_Click(object sender, EventArgs e)
        {
            if (hfLicenca.Contains("visibleIndex") && hfLicenca.Get("visibleIndex") != null)
            {
                var index = int.Parse(hfLicenca.Get("visibleIndex").ToString());
                var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(gridPrincipal.GetRowValues(index, "Id"));
                CriaRelatorio(licenca);
            }
        }


        private static void SetDataSouce(LicencaTransporteCDL licenca, ResponseReport Relatorio)
        {


            Relatorio.Report.DataSources.Clear();
            ReportDataSource dsLicenca = new ReportDataSource();
            ReportDataSource dsAtosLicenca = new ReportDataSource();
            ReportDataSource dsDocumentos = new ReportDataSource();
            ReportDataSource dsHistorico = new ReportDataSource();

            List<LicencaTransporteCDL> licencaList = new List<LicencaTransporteCDL>();
            List<AtoCDL> atoLicenca = new List<AtoCDL>();
            List<DocumentoCDL> documentos = new List<DocumentoCDL>();

            TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(licenca.TipoProcesso.Id);
            IList<AtoCDL> listaAto = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(licenca.Id);
            IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(tipoProc.Documentos, listaAto);
            IList<HistoricoCDL> historico = Singleton<HistoricoBLL>.Instance.GetHistoricoProcesso(licenca.Processo.Id);

            dsHistorico.Name = "HistoricoCDL";
            dsHistorico.Value = historico;

            //IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(licenca.TipoProcesso.Documentos, licenca.Atos);
            licencaList.Add(licenca);
            dsDocumentos.Name = "DocumentoCDL";
            dsDocumentos.Value = docs;
            IList<AtoCDL> listaAtoLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(licencaList[0].Id);
            dsAtosLicenca.Name = "AtoCDL";
            dsAtosLicenca.Value = listaAtoLicenca;
            dsLicenca.Name = "LicencaTransporteCDL";
            dsLicenca.Value = licencaList;

            Relatorio.Report.DataSources.Add(dsAtosLicenca);
            Relatorio.Report.DataSources.Add(dsLicenca);
            Relatorio.Report.DataSources.Add(dsDocumentos);
            Relatorio.Report.DataSources.Add(dsHistorico);
        }


        private static ReportParameter[] SetParameters()
        {
            ReportParameter[] RptParameters = new ReportParameter[1];
            //  SisUsuarioCDL usuariologado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            RptParameters[0] = new ReportParameter("USUARIO_LOGADO", Singleton<PessoaLogada>.Instance.GetPessoaLogada().Nome.ToString());
            return RptParameters;
        }

        private static ResponseReport CriaRelatorio(string pRelatorio)
        {
            ResponseReport Relatorio = new ResponseReport(pRelatorio);
            return Relatorio;
        }

        private void CriaRelatorio(LicencaTransporteCDL licenca)
        {
            ResponseReport Relatorio = CriaRelatorio("~/Reports/InfoProcessoLicenca.rdlc");
            ReportParameter[] RptParameters = SetParameters();
            SetDataSouce(licenca, Relatorio);
            Relatorio.Render(ResponseReport.ReportFormat.PDF, RptParameters);
        }

        protected void lkSegundaVia_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = gridPrincipal.GetRow(container.VisibleIndex) as LicencaTransporteCDL;
            if (licenca == null) return;

            if (Singleton<VsSolicitacaoSegundaViaBLL>.Instance.VerificaSeExisteSegundaVia(licenca.Processo.Id))
            {
                link.ForeColor = System.Drawing.ColorTranslator.FromHtml("#467AA7");
                link.ClientEnabled = false;
                link.ForeColor = System.Drawing.ColorTranslator.FromHtml("#4C7BC7");
                link.ClientSideEvents.Click = "function(s,e){ ApresentarMensagemPopup('Já existe uma solicitação de Segunda Via em andamento para esse processo', 'aviso'); }";

            }
            else
            {
                if (licenca.DataEmissao != null)
                {
                    link.ForeColor = System.Drawing.ColorTranslator.FromHtml("#467AA7");
                    link.ClientEnabled = true;
                    link.NavigateUrl = "SegundaViaLicen.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(licenca.Id.ToString());
                }
                else
                {
                    link.ForeColor = System.Drawing.Color.Gray;
                    link.ClientEnabled = false;
                }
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