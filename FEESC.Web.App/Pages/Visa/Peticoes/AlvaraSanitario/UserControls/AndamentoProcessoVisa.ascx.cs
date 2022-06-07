using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.UserControls
{
    public partial class AndamentoProcessoVisa : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbpProcVisa_Callback(object sender, CallbackEventArgsBase e)
        {
            var idProcesso = Convert.ToInt32(e.Parameter);

            hfIdProcesso.Set("idProcesso", idProcesso);

            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            gridAnaliseDocumentacao.DataSource = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorProcesso(processo.Id);

            gridFiscalizacao.DataSource = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaListaFiscalizacaoSetorPorProcesso(processo.Id);

            gridProcAdm.DataSource = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaControlePorProcesso(processo.Id);

            gridAnaliseDocumentacao.DataBind();
            gridFiscalizacao.DataBind();
            gridProcAdm.DataBind();

            var ultAnalise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcesso(processo.Id);
            var ultFisc = Singleton<VsFiscalizacaoBLL>.Instance.RetornaUltimaFiscPorProc(processo.Id);
            var ultAdm = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaUltimoControlePorProcesso(processo.Id);

            var AndamentoFiscalizacao = GerenciaMensagemAndamentoFiscalizacao(ultFisc, ultAnalise);

            if (ultAnalise != null)
            {
                var listAnaliseSet = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorAnaliseDoc(ultAnalise.Id);
                if (ultAnalise.DataConclusao != null)
                    lbAnaliseObs.Text = "Análise concluida em " + ultAnalise.DataConclusao;
                else if (listAnaliseSet.Any())
                {
                    foreach (var setor in listAnaliseSet)
                    {
                        var fiscais = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(setor.Id);
                        if (setor.DataConclusao != null && ultAnalise.DataConclusao == null)
                        {
                            lbAnaliseObs.Text = "Documentação aguardando análise da coordenação";
                            break;
                        }
                        else if (!fiscais.Any())
                        {
                            lbAnaliseObs.Text = "Aguardando envio da análise de documentação para os fiscais";
                            break;
                        }
                        else if (fiscais.Any())
                        {
                            lbAnaliseObs.Text = "Enviado para os fiscais: ";
                            foreach (var item in fiscais)
                            {
                                lbAnaliseObs.Text += item.DataEnvio.ToString() + " - " + item.Fiscal.Usuario.Nome + "; ";
                            }
                            break;
                        }
                    }
                }
            }
            else if (ultAnalise == null)
                lbAnaliseObs.Text = "Aguardando envio da documentação pelo requerente/contador. O requerente/contador deve clicar em “Solicitar análise da documentação”";

            lbFiscObs.Text = AndamentoFiscalizacao.Item1;
            lbFiscObs.ForeColor = AndamentoFiscalizacao.Item2;

            if (ultAdm != null)
            {
                if (ultAdm.DataAssinatura == null)
                    lbAdmObs.Text = "Documento ja emitido, aguardando assinatura";
                else if (ultAdm.DataAssinatura != null && ultAdm.DataRetirada == null)
                    lbAdmObs.Text = "Documento ja foi assinado, aguardando retirada";
                else if (ultAdm.DataRetirada != null)
                    lbAdmObs.Text = "Documento retirado dia " + ultAdm.DataRetirada + ", retirado por " + ultAdm.NomePessoaRetirada;
            }
        }

        protected void gridAnaliseDocumentacao_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("Fiscal"))
            {
                var analiseSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"));
                string fiscais = "";
                var fiscaisSetor = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(analiseSetor.Id);
                foreach (var fiscal in fiscaisSetor)
                {
                    if (String.IsNullOrEmpty(fiscais))
                    {
                        if (VerificaGrupoFiscais(Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(fiscal.Fiscal.Usuario.Id)))
                            fiscais = "Fiscal: " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
                        else
                            fiscais = "Usuário: " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
                    }
                    else
                    {
                        if (VerificaGrupoFiscais(Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(fiscal.Fiscal.Usuario.Id)))
                            fiscais += ", fiscal: " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
                        else
                            fiscais += ", usuário: " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
                    }
                }
                if (String.IsNullOrEmpty(fiscais))
                    fiscais = "Não foi enviado a nenhum usuário";

                e.Value = fiscais;
            }
            else if (e.Column.FieldName.Equals("Aprovado"))
            {
                var analiseSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"));
                e.Value = analiseSetor.AnaliseDocumentacao.Aprovado;
            }
            else if (e.Column.FieldName.Equals("SETOR"))
            {
                if (hfIdProcesso.Contains("idProcesso"))
                {
                    var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(hfIdProcesso.Get("idProcesso")));

                    var servicoAnaliseDocs = new AnaliseDocumentosVisa.AnaliseDocumentosSoapClient();

                    if (servicoAnaliseDocs.VerificaSeProcessoEstaNaPracaDoEmpreendedor(processo.ToString()))
                        e.Value = "Praça do Empreendedor";
                }

                if (e.Value == null)
                {
                    var analiseSetor = gridAnaliseDocumentacao.GetRow(e.ListSourceRowIndex) as VsAnaliseDocSetorCDL;

                    e.Value = analiseSetor.Setor.Descricao;
                }
            }
        }

        protected void gridAnaliseDocumentacao_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridAnaliseDocumentacao.DataBind();
        }

        protected void gridFiscalizacao_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            var fieldName = e.Column.FieldName;

            switch (fieldName)
            {
                //case "PROCESSO":
                //    {
                //        var exercicio = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Fiscalizacao.Processo.Exercicio").ToString();
                //        var numero = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Fiscalizacao.Processo.Numero").ToString();
                //        e.Value = numero + "/" + exercicio;
                //        break;
                //    }
                case "Fiscais":
                    {
                        var idFiscalizacaoSetor = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Id").ToString();
                        //e.Value = //Singleton<FiscalizacaoFiscalBLL>.Instance.RetornaNomesFiscaisPorIdFiscalizacaoSetor(Convert.ToInt32(idFiscalizacaoSetor));
                        Table listaFiscalData = gridFiscalizacao.FindRowCellTemplateControl(e.ListSourceRowIndex, gridFiscalizacao.Columns["FISCAIS"] as GridViewDataColumn, "tbFiscalData") as Table;
                        if (listaFiscalData != null)
                        {
                            //var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID").ToString()));
                            var lista = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(Convert.ToInt32(idFiscalizacaoSetor));

                            foreach (var item in lista)
                            {
                                TableRow rowFiscal = new TableRow();
                                TableCell cellFiscal = new TableCell();
                                TableCell cellData = new TableCell();
                                cellFiscal.Text = item.Fiscal.Usuario.Nome + ":";
                                var data = item.DataEnvioFiscal;
                                cellData.Text = String.Format("{0:dd/MM/yyyy}", data);
                                cellData.Font.Bold = true;
                                rowFiscal.Cells.Add(cellFiscal);
                                rowFiscal.Cells.Add(cellData);
                                listaFiscalData.Rows.Add(rowFiscal);
                            }
                        }
                        break;
                    }
            }
        }

        protected void gridFiscalizacao_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridFiscalizacao.DataBind();
        }

        protected void gridProcAdm_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridProcAdm.DataBind();
        }

        protected void gridProcAdm_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Situacao")
            {
                var idCon = gridProcAdm.GetRowValues(e.ListSourceRowIndex, "Id");
                if (String.IsNullOrEmpty(idCon.ToString()))
                    return;
                var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idCon);
                string situacao = "";
                if (controle.DataAssinatura == null)
                    situacao = "Aguardando assinatura";
                else if (controle.DataRetirada == null)
                    situacao = "Documento assinado, aguardando retirada";
                else if (controle.DataRetirada != null)
                    situacao = "Documento retirado";

                e.Value = situacao;
            }
            else if (e.Column.FieldName == "ProcessoNum")
            {
                var idCon = gridProcAdm.GetRowValues(e.ListSourceRowIndex, "Id");
                var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idCon);
                e.Value = controle.Processo.ToString();
            }
        }

        private Tuple<string, Color> GerenciaMensagemAndamentoFiscalizacao(VsFiscalizacaoCDL ultFisc, VsAnaliseDocumentacaoCDL ultAnalise)
        {
            if (ultFisc != null)
            {
                var ultFiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaUltimaFiscSetorDaFiscalizacao(ultFisc.Id);
                var fiscais = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(ultFiscSetor.Id);
                var ultFiscFiscal = Singleton<FiscalizacaoFiscalBLL>.Instance.RetornaUltimaFiscFiscalDoSetor(ultFiscSetor.Id);

                if (ultFiscSetor != null)
                {
                    if (ultFiscSetor.DataConclusao != null)
                        new Tuple<string, Color>(StatusAndamento.ConcatenaStatus(StatusAndamento.Concluida, ultFisc.DataConclusao.ToString()), StatusAndamento.Concluida.Color);

                    if (ultFiscSetor.Status == StatusFisc.IndeferidoPeloAdministrativo ||
                        ultFiscSetor.Status == StatusFisc.IndeferidoPeloCoordenador ||
                        ultFiscSetor.Status == StatusFisc.IndeferidoPeloFiscal)
                        return new Tuple<string, Color>(StatusAndamento.Indeferida.Mensagem, StatusAndamento.Indeferida.Color);

                    if (ultFiscSetor.Status == StatusFisc.AguardandoEnvioParaFiscal)
                        return new Tuple<string, Color>(StatusAndamento.AguardandoEnvio.Mensagem, StatusAndamento.AguardandoEnvio.Color);

                    if (ultFiscSetor.Status == StatusFisc.AguardandoAprovaçãoDoCoordenador)
                        return new Tuple<string, Color>(StatusAndamento.AguardandoAprovacaoDoCoordenador.Mensagem, StatusAndamento.AguardandoAprovacaoDoCoordenador.Color);

                    if (ultFiscSetor.Status == StatusFisc.EnviadoParaOFiscal && fiscais.Count > 0)
                    {
                        var fiscal = string.Empty;

                        foreach (var item in fiscais)
                        {
                            fiscal += item.DataEnvioFiscal.ToString();// +" - " + item.Fiscal.Usuario.Nome + "; ";
                        }
                        return new Tuple<string, Color>(StatusAndamento.ConcatenaStatus(StatusAndamento.EnviadoParaFiscais, fiscal), StatusAndamento.EnviadoParaFiscais.Color);
                    }
                }
            }
            else
            {
                return new Tuple<string, Color>(StatusAndamento.AguardandoAnaliseDocumentos.Mensagem, StatusAndamento.AguardandoAnaliseDocumentos.Color);
            }

            return new Tuple<string, Color>("", Color.Black);

            //ESTE STATUS DEVE SER COLOCADO NA ANALISE DO SETOR ADM
            //if (ultFisc.DataConclusao != null && ultFisc.StatusFiscalizacao == 1)
            //   return new Tuple<string, Color>(StatusAndamento.AguardandoParecer.Mensagem, System.Drawing.Color.Red);

        }

        bool VerificaGrupoFiscais(SisUsuarioCDL user)
        {
            var grupoVerificacao = Singleton<SisUsuarioGrupoUsuarioBLL>.Instance.RetornaDesenvolvedores(17);//17 é o ID do grupo de fiscais
            foreach (var item in grupoVerificacao)
                if (item.Usuario == user)
                    return true;
            return false;
        }

        protected void lbParecer_Init(object sender, EventArgs e)
        {
            var label = sender as ASPxLabel;
            var container = label.NamingContainer as GridViewDetailRowTemplateContainer;

            var fisc = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(Convert.ToInt32(gridFiscalizacao.GetRowValues(container.VisibleIndex, "Id")));
            label.Text = fisc.Parecer;
        }
    }

    public class StatusAndamento
    {
        private StatusAndamento(string value, Color color)
        {
            Mensagem = value;
        }

        public string Mensagem { get; set; }
        public Color Color { get; set; }

        public static StatusAndamento AguardandoAnaliseDocumentos { get { return new StatusAndamento("Aguardando a análise dos documentos", Color.Black); } }
        public static StatusAndamento AguardandoEnvio { get { return new StatusAndamento("Fiscalização aguardando envio para os fiscais", Color.Black); } }
        public static StatusAndamento AguardandoAprovacaoDoCoordenador { get { return new StatusAndamento("Fiscalização aguardando a aprovação do coordenador", Color.Black); } }
        public static StatusAndamento EnviadoParaFiscais { get { return new StatusAndamento("Enviado para os fiscais: ", Color.Black); } }
        public static StatusAndamento AguardandoParecer { get { return new StatusAndamento("Fiscalização aguardando parecer do setor administrativo", Color.Black); } }
        public static StatusAndamento Indeferida { get { return new StatusAndamento("Fiscalização indeferida", System.Drawing.Color.Black); } }
        public static StatusAndamento Concluida { get { return new StatusAndamento("Fiscalização concluída dia ", Color.Black); } }

        public static string ConcatenaStatus(StatusAndamento status, string complemento)
        {
            return string.Format("{0} {1}", status.Mensagem, complemento);
        }

    }
}