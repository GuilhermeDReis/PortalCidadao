using CodigoDeBarras;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu;
using FEESC.Web.App.Pages.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Procon
{
    public partial class EmissaoTaxaProcon : System.Web.UI.Page
    {
        public string HTMLBoletoSession
        {
            get { return (string)Session["boleto"]; }
            set { Session["boleto"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtNumeroMulta.Focus();
            }
            Session.Remove("boleto");
            Session.Remove("__imprimir_b0leto_arrecadacao");
        }

        protected void cbpEmitirArrecadacao_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (string.IsNullOrEmpty(e.Parameter) && captcha.IsValid)
            {
                string numeroMulta = txtNumeroMulta.Text;
                string cpfcnpj = txtCPFCNPJ.Text.Replace(".", string.Empty).Replace("-", string.Empty).Replace("/", string.Empty);
                try
                {
                    double pSaldoAtualizado = 0; double pJuros = 0; double pMulta = 0; double pDesconto = 0;
                    int pIdlancamento = 0;
                    bool achou = Singleton<LancamentoBLL>.Instance.RetornaProcessosProconComMulta(numeroMulta, cpfcnpj, out pSaldoAtualizado, out pJuros, out pMulta, out pDesconto, out pIdlancamento);
                    if (achou)
                    {
                        //LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.GetLancamentoProcon(numeroMulta.Trim(), cpfcnpj.Trim());
                        ITransaction trans = Singleton<DocArrecadacaoBLL>.Instance.CurrentSession.BeginTransaction();
                        try
                        {
                            LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(pIdlancamento);
                            GuiaCDL guia = new GuiaCDL();
                            guia.DataGeracao = DateTime.Now;
                            guia.Observacoes = "Guia Multa PROCON WEB";
                            guia.VlrAbatimento = 0;
                            Singleton<GuiaBLL>.Instance.Insert(guia);

                            DateTime dataJuros = DateTime.Now;
                            MultaCDL multa = Singleton<MultaBLL>.Instance.SelectByKey(lanc.Multa.Id);
                            DateTime dtVencimento;
                            if (multa.DataEmissao.AddDays(30).CompareTo(DateTime.Now) <= 0)
                                dtVencimento = DateTime.Now.AddDays(1);
                            else
                                dtVencimento = multa.DataEmissao.AddDays(30);
                            dtVencimento = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(dtVencimento);

                            GuiaLancamentoCDL guiaLancamento = new GuiaLancamentoCDL();
                            guiaLancamento.JurosDa = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(pJuros, dataJuros.Year);
                            guiaLancamento.MultaDa = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(pMulta, dataJuros.Year);
                            guiaLancamento.Percentual = 100;
                            guiaLancamento.Desconto = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(pDesconto, DateTime.Now.Year);
                            guiaLancamento.VlrPagoFicha = 0;
                            guiaLancamento.VlrPrincipal = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(pSaldoAtualizado, DateTime.Now.Year);
                            guiaLancamento.VlrTotal = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(((pSaldoAtualizado + pMulta + pJuros) - pDesconto), DateTime.Now.Year);
                            guiaLancamento.Guia = guia;
                            guiaLancamento.Lancamento = lanc;
                            Singleton<GuiaLancamentoBLL>.Instance.Insert(guiaLancamento);

                            string retorno = Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(
                                null,
                                dtVencimento,
                                guia.Id,
                                lanc.IdTributo,
                                lanc.Pessoa.Id,
                                null,
                                1,
                                "N",
                                true,
                                null,//lanc.Pessoa.Id,
                                9,
                                0,
                                trans);

                            int idDocReturn;
                            if (int.TryParse(retorno, out idDocReturn)) //Verifica se retornou um idDocArrecadacao correto
                            {
                                trans.Commit();
                                DocArrecadacaoCDL docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocReturn);
                                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lanc.Tributo, DateTime.Now.Year);
                                //BoletoCDL boleto = Singleton<BoletoBLL>.Instance.AddBoleto(lanc, docArrecadacao, paransBanco);

                                byte[] bytes = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                                {
                                    ValorEstaEmUfir = true,
                                    IdPessoa = lanc.Pessoa != null ? lanc.Pessoa.Id : 0,
                                    CpfCnpj = cpfcnpj,
                                    DocArrecadacao = docArrecadacao,
                                    IdTributo = Convert.ToInt32(lanc.IdTributo),
                                    CustasCartorio = guiaLancamento.Guia.VlrCustasCartorio,
                                    Honorarios = guiaLancamento.Guia.VlrHonorarioAdv,
                                    Observacoes = guiaLancamento.Guia.Observacoes,
                                    Parcelas = new List<ParcelaParametroMaxicredito>() { new ParcelaParametroMaxicredito(){ 
                                                            NumeroParcela = "1",
                                                            Vencimento = Convert.ToDateTime( guiaLancamento.Guia.DataVencimento),
                                                            PrincipalAtualizado = guiaLancamento.VlrPrincipal,
                                                            Juros = guiaLancamento.JurosDa,
                                                            Multa = guiaLancamento.MultaDa,
                                                            SubTotal =  guiaLancamento.VlrPrincipal + guiaLancamento.JurosDa + guiaLancamento.MultaDa,
                                                            Desconto = guiaLancamento.Desconto,
                                                            Total = (guiaLancamento.VlrPrincipal + guiaLancamento.JurosDa + guiaLancamento.MultaDa) - guiaLancamento.Desconto
                                    } }
                                }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);

                                //StringBuilder boletoHTML = new StringBuilder();
                                //HTMLBoleto geraBoleto = new HTMLBoleto();
                                //geraBoleto.ImagesFolder = "../../../Images/CodigoDeBarras";
                                //geraBoleto.MontaInicioArquivo(boletoHTML);
                                //geraBoleto.AddBoleto(boleto, boletoHTML);
                                //HTMLBoletoSession = boletoHTML.ToString();
                                HTMLBoletoSession = Convert.ToBase64String(bytes);
                                Session["__downloadPdf"] = true;
                                Session["__imprimir_b0leto_arrecadacao"] = true;
                                txtNumeroMulta.Text = txtCPFCNPJ.Text = string.Empty;
                                txtNumeroMulta.Focus();
                                Master.MostrarAvisoCallback("Documento emitido com sucesso!", cbpEmitirArrecadacao);
                                docEmitido = true;
                            }
                            else
                            {
                                string msgEx = string.Format("Lancamento: {0}, idPessoaLogada: {1}, idUsuarioSiatu: {1} e SistemOrigem: {2}", lanc.Id, lanc.Pessoa.Id, DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);
                                throw new Exception("Não foi gerado o doc arrecadação com os parâmetros: " + msgEx);
                            }
                            // throw new Exception(retorno);
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            throw ex;
                        }
                    }
                    else
                    {
                        Master.MostrarAvisoCallback("Multa não encontrada com este número e CPF/CNPJ.", cbpEmitirArrecadacao);
                    }

                }
                catch (Exception ex)
                {
                    Session.Remove("boleto");
                    LogToken lt = Global.Log(ex);
                    Master.MostrarAvisoCallback("Ocorreu um erro ao tentar emitir o <br />documento de arrecadação. Código do erro: " + lt.Token, cbpEmitirArrecadacao);
                }
            }
        }

        bool docEmitido = false;
        protected void cbpEmitirArrecadacao_CustomJSProperties(object sender, DevExpress.Web.CustomJSPropertiesEventArgs e)
        {
            e.Properties["cpDocEmitido"] = docEmitido;
        }

    }
}