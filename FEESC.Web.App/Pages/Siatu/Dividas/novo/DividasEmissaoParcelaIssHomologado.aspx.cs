using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using CodigoDeBarras;
using System.IO;
using DevExpress.Web;
using FEESC.Report.Siatu.Boleto;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.BLL;
using FEESC.Report.Siatu.Boleto.DividasAtivas;
using FEESC.Web.App.WSParcelamento;
using System.Web.Configuration;
using FEESC.Report.Siatu.Boleto.ISSHomologado;
using FEESC.Model;
using System.Data;
using System.Web.Services.Protocols;
using FEESC.Report.Siatu;

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasEmissaoParcelaIssHomologado : System.Web.UI.Page
    {
        private int IdTributo
        {
            get
            {
                var id = 0;
                if (string.IsNullOrEmpty(Request.Params["t"]))
                    return id;

                return Convert.ToInt32(new ClassUCrypt().Decrypt(Request.Params["t"]));
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                dataVencimento.Date = DateTime.Today;
            }

            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
                Response.Redirect("~/Default.aspx");

            fsdsLancamentos.SelectCommand = Singleton<LancamentoBLL>.Instance.SqlRetornaParcelamentoDividasIssHomologado(IdTributo, Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            gridLancamentosIPTU.DataBind();

            //gridParcelas.SettingsBehavior.AllowSelectSingleRowOnly = (Convert.ToInt32(rbTipoDocumento.Value) == 0);

            //limita a data de vencimento
            dataVencimento.MinDate = DateTime.Today;
            dataVencimento.MaxDate = DateTime.Today.AddDays(30);
        }

        private void atualizarParcelas()
        {
            gridParcelas.SettingsBehavior.AllowSelectSingleRowOnly = (Convert.ToInt32(rbTipoDocumento.Value) == 0);

            var id = gridLancamentosIPTU.GetSelectedFieldValues("ID_ISS_PARCELAMENTO");

            if (id.Count > 0)
            {
                int idLancamentoIPTUSelecionado = Convert.ToInt32(id[0]);
                IList<ParcelaCDL> listaParcelasDA = Singleton<ParcelaBLL>.Instance.GetParcelasEmAbertoIssParcelamento(idLancamentoIPTUSelecionado);
                IList<ParcelaCDL> listaParcelas = new List<ParcelaCDL>();

                ISSParcelamentoCDL da = Singleton<ISSParcelamentoBLL>.Instance.SelectByKey(idLancamentoIPTUSelecionado);
                foreach (var item in listaParcelasDA)
                {
                    item.ValorParcela = DocArrecadacaoBLL.ToReal(item.ValorParcela, da.DataGeracao.Date);
                    listaParcelas.Add(item);
                }

                gridParcelas.DataSource = listaParcelas;
                gridParcelas.DataBind();
            }
            else
            {
                gridParcelas.DataSource = null;
                gridParcelas.DataBind();
            }

        }

        protected void gridParcelas_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gridParcelas.Selection.UnselectAll();
            atualizarParcelas();
        }

        protected void gridParcelas_PageIndexChanged(object sender, EventArgs e)
        {
            atualizarParcelas();
        }

        /// <summary>
        /// Valida se foi selecionada alguma cota única juntamente com parcelas normais
        /// </summary>
        /// <returns></returns>
        private bool ValidaParcelaSelecionada()
        {
            int parcelaZero = -1;
            bool ok = true;
            var idsParcelas = gridParcelas.GetSelectedFieldValues("Id");
            for (int i = 0; i < idsParcelas.Count; i++)
            {
                ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(idsParcelas[i]);
                if (parc.NroParcela == 0)
                    parcelaZero = parc.NroParcela;

                if ((parcelaZero > -1) && (i > 0))
                {
                    ok = false;
                    break;
                }
            }
            return ok;
        }

        private bool EmitirSim()
        {
            if (gridParcelas.Selection.Count > 0)
            {
                if (ValidaParcelaSelecionada())
                {
                    string Parcelas = "";
                    string ListaParcelas = "";
                    string ListaExercicios = "";
                    var ListaIdParcelaObj = gridParcelas.GetSelectedFieldValues("Id");
                    IList<int> ListaIdParcela = new List<int>();

                    //IList<int> ListaIdParcela = new List<int>();
                    bool primeira = true;
                    //for (int i = 0; i < UcSelecaoParcela1.Selecionados.Count; i++)
                    foreach (var id in ListaIdParcelaObj)
                    {
                        ListaIdParcela.Add(Convert.ToInt32(id));
                        ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(id);
                        if (primeira)
                        {
                            Parcelas = parc.NroParcela.ToString();
                            primeira = false;
                        }
                        else
                            Parcelas += "," + parc.NroParcela.ToString();
                    }

                    var idsLancamentoIPTUSelecionado = gridLancamentosIPTU.GetSelectedFieldValues("ID_ISS_PARCELAMENTO");
                    if (idsLancamentoIPTUSelecionado != null && idsLancamentoIPTUSelecionado.Count > 0)
                    {
                        int idLancamentoIPTUSelecionado = Convert.ToInt32(idsLancamentoIPTUSelecionado[0]);
                        IList<ISSParcLancCDL> carnelanc = Singleton<ISSParcLancBLL>.Instance.GetIssParcLanc(idLancamentoIPTUSelecionado);
                        ISSParcelamentoCDL IssParcelamento = Singleton<ISSParcelamentoBLL>.Instance.SelectByKey(idLancamentoIPTUSelecionado);
                        int x = 0;
                        foreach (var item in carnelanc)
                        {
                            x++;
                            if (ListaExercicios == "")
                                ListaExercicios = item.Lancamento.Exercicio.ToString();
                            else if (x < carnelanc.Count)
                                ListaExercicios = ListaExercicios + ", " + item.Lancamento.Exercicio.ToString();
                            else
                                ListaExercicios = ListaExercicios + " e " + item.Lancamento.Exercicio.ToString();
                        }

                        LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.GetLancamentoIdLancamento(carnelanc[0].Lancamento.Id);

                        string data = null;
                        if (int.Parse(rbTipoDocumento.Value.ToString()) == 1)
                        {
                            if (dataVencimento.Date.ToString("dd/MM/yyyy") == "01/01/0001")
                                dataVencimento.Date = DateTime.Today;

                            data = dataVencimento.Date.ToString("dd/MM/yyyy");
                        }

                        IList<DocArrecadacaoCDL> ListaDocArrecadacao = new List<DocArrecadacaoCDL>();
                        if (int.Parse(rbTipoDocumento.Value.ToString()) == 1)
                        {
                            primeira = true;
                            foreach (var id in ListaIdParcelaObj)
                            {
                                if (primeira)
                                {
                                    ListaParcelas = id.ToString();
                                    primeira = false;
                                }
                                else
                                    ListaParcelas += "," + id.ToString();
                            }
                        }

                        if (int.Parse(rbTipoDocumento.Value.ToString()) == 0)
                        {
                            ListaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(
                            lancamento,
                            Singleton<PessoaLogada>.Instance.retornaIdPessoaImpressaoBoleto(),
                            "EMISSAO DE " + lancamento.Tributo.Sigla, ListaIdParcela, data, 2,
                            Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);
                        }
                        else
                        {//emissão de guia
                            DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaDA(Singleton<PessoaLogada>.Instance.retornaIdPessoaImpressaoBoleto(),
                            ListaParcelas, lancamento.Tributo.Id, dataVencimento.Date, 4, idLancamentoIPTUSelecionado, Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);
                            ListaDocArrecadacao.Add(doc);
                        }


                        if (ListaDocArrecadacao != null && ListaDocArrecadacao.Count > 0)
                        {
                            // alterar tributo aqui também
                            var paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(Singleton<TributoBLL>.Instance.SelectByKey(lancamento.Tributo.Id), DateTime.Now.Year);
                            var lg = paransBanco.Banco.Sigla + ".JPG";
                            var s = Server.MapPath("~\\Images\\" + lg);

                            var fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                            var sr = new BinaryReader(fs);
                            var logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));


                            if (int.Parse(rbTipoDocumento.Value.ToString()) == 0)
                            {
                                // IList<ParcelaCDL> listaParcelasDA = Singleton<ParcelaBLL>.Instance.GetParcelasIssParcelamento(idLancamentoIPTUSelecionado);

                                List<ParcelaCDL> listaParcelasGeradas = new List<ParcelaCDL>();
                                foreach (var item in ListaIdParcelaObj)
                                {
                                    ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(item);
                                    listaParcelasGeradas.Add(parc);
                                }

                                var parcelas = new List<ISSParcelamentoCDL.Parcela>();
                                foreach (var id in ListaIdParcelaObj)
                                {

                                    ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(id);
                                    var parcelaISS = new ISSParcelamentoCDL.Parcela();
                                    parcelaISS.Valor = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(parc.ValorParcela, IssParcelamento.DataGeracao));
                                    parcelaISS.DataPagamento = parc.DataVencimento;
                                    parcelaISS.SaldoDevedor = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(parc.ValorParcela, IssParcelamento.DataGeracao));
                                    parcelaISS.Numero = parc.NroParcela;
                                    parcelaISS.Juros = 0M;

                                    parcelas.Add(parcelaISS);
                                }

                                List<byte[]> imagensBoletos = new List<byte[]>();
                                foreach (DocArrecadacaoCDL doc in ListaDocArrecadacao)
                                {
                                    imagensBoletos.Add(ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito(){
                                        DocArrecadacao = doc,
                                        IdTributo = Convert.ToInt32(lancamento.IdTributo),
                                        IdPessoa = doc.Pessoa.Id,
                                        CpfCnpj = doc.Pessoa.CpfCnpj
                                    }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaImagemBoleto));

                                }

                                var relatorio = new GuiaRecolhimentoISSHomologado(lancamento.IdTributo);
                                relatorio.ImagensBoleto = imagensBoletos;
                                relatorio.IdIssParcelamento = idLancamentoIPTUSelecionado;
                                relatorio.Parcelas = parcelas;
                                relatorio.BoletoImagem = logo;
                                relatorio.Lancamento = lancamento;
                                relatorio.DocsArrecadacao = ListaDocArrecadacao.ToList();
                                relatorio.ParcelasGeradas = listaParcelasGeradas;
                                relatorio.ComTermo = false;

                                MemoryStream streamRelatorio = new MemoryStream();
                                relatorio.ExportToPdf(streamRelatorio);

                                byte[] bytes = streamRelatorio.GetBuffer();

                                Session["isshomolog_tipo_relatorio"] = "boletos";
                                Session["isshomolog_relatorio"] = bytes;

                                ASPxWebControl.RedirectOnCallback("DividasISSHomologadoDownload.aspx");
                            }
                            else
                            {
                                Session["ImagemBoleto"] = logo;
                                Session["LancamentoBoleto"] = lancamento;
                                Session["TributoBoleto"] = lancamento.Tributo;
                                Session["DocBoleto"] = ListaDocArrecadacao[0];
                                Session["ParcelamentoBoleto"] = null;
                                Session["idParcelamentoISS"] = IssParcelamento.Id;

                                if (int.Parse(rbTipoDocumento.Value.ToString()) == 1 && ListaIdParcela.Count > 1)
                                    Parcelas = "1";

                                Session["ParcelaSelecionada"] = Parcelas;
                                // alterar tributo
                                ViLancamentoCarneCDL cadastro = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarneIdCarneTributo(idLancamentoIPTUSelecionado, lancamento.Tributo.Id);
                                Session["Cadastros"] = cadastro.NumeroCadastro.ToString();

                                Session["NroParcelas"] = Parcelas;
                                Session["tipoDocumento"] = "guia_recolhimentoISS";

                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../../Pages/Siatu/Dividas/DividasBoleto.aspx');", true);
                                ASPxWebControl.RedirectOnCallback("../../../../Pages/Siatu/Dividas/DividasBoleto.aspx");
                            }

                        }
                        else
                        {
                            Master.MostrarAvisoCallback("Uma das parcelas selecionadas se refere a uma cota única. Devem ser selecionadas somente parcelas normais, ou somente uma cota única.", callbackEmitir);
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        protected void callbackEmitir_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            e.Result = EmitirSim().ToString();
        }


        protected void callbackEmitirTermo_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            e.Result = TermoConfissao().ToString();
        }

        protected void gridLancamentosIPTU_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Parcela")
            {
                var numero = e.GetListSourceFieldValue("NroParcela");
                if (Convert.ToInt32(numero) == 0)
                    e.Value = "Cota única";
                else
                    e.Value = numero.ToString();
            }
        }

        public bool TermoConfissao()
        {
            gridParcelas.SettingsBehavior.AllowSelectSingleRowOnly = (Convert.ToInt32(rbTipoDocumento.Value) == 0);

            var id = gridLancamentosIPTU.GetSelectedFieldValues("ID_ISS_PARCELAMENTO");
            int idLancamentoIPTUSelecionado = Convert.ToInt32(id[0]);

            if (id.Count > 0)
            {
                if (RetornaNotificacoes().Count > 0)
                {

                    ISSParcelamentoCDL IssParcelamento = Singleton<ISSParcelamentoBLL>.Instance.SelectByKey(idLancamentoIPTUSelecionado);

                    IList<ISSParcLancCDL> carnelanc = Singleton<ISSParcLancBLL>.Instance.GetIssParcLanc(idLancamentoIPTUSelecionado);
                    LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.GetLancamentoIdLancamento(carnelanc[0].Lancamento.Id);


                    var servico = new ParcelamentoService();
                    servico.Url = WebConfigurationManager.AppSettings["url_wsparcelamento"];
                    var parcelasWS = servico.ParcelarLancamento(Convert.ToDecimal(DocArrecadacaoBLL.ToReal(IssParcelamento.VlrTotal, IssParcelamento.DataGeracao)), new RegrasParcelamento
                    {
                        DataPrimeiraParcela = IssParcelamento.DataVenc1aParcela.Date,
                        Juros = 0.01M,
                        QuantidadeMaximaParcela = IssParcelamento.QtdParcelas,
                        QuantidadeMinimaParcela = 1,
                        QuantidadeParcelas = IssParcelamento.QtdParcelas,
                        ValorMinimo = 10
                    });

                    var parcelas = new List<ISSParcelamentoCDL.Parcela>();
                    foreach (var parcela in parcelasWS)
                    {
                        var parcelaISS = new ISSParcelamentoCDL.Parcela();
                        parcelaISS.Valor = parcela.Valor;
                        parcelaISS.DataPagamento = parcela.DataPagamento;
                        parcelaISS.SaldoDevedor = parcela.SaldoDevedor;
                        parcelaISS.Numero = parcela.Numero;
                        parcelaISS.Juros = parcela.Juros;

                        parcelas.Add(parcelaISS);
                    }

                    // Osvaldo relatório

                    var relatorio = new GuiaRecolhimentoISSHomologado(lancamento.IdTributo);
                    relatorio.IdIssParcelamento = idLancamentoIPTUSelecionado;
                    relatorio.IdPessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                    relatorio.NrTermoConfissao = (Singleton<ISSParcConfissaoBLL>.Instance.RetornaConfissaoPorISSParcelamento(idLancamentoIPTUSelecionado)).Numero;
                    relatorio.Notificacoes = RetornaNotificacoes();
                    relatorio.Parcelas = parcelas;
                    relatorio.Lancamento = lancamento;
                    relatorio.ValorTotal = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(IssParcelamento.VlrTotal, IssParcelamento.DataGeracao));
                    relatorio.PercentReducaoMulta = Singleton<MultaBLL>.Instance.RetornaReducaoMultaAsDecimal(DateTime.Now.Year, 16, IssParcelamento.QtdParcelas);
                    relatorio.SomenteTermo = true;
                    relatorio.DataTermo = IssParcelamento.DataGeracao;

                    MemoryStream streamRelatorio = new MemoryStream();
                    relatorio.ExportToPdf(streamRelatorio);

                    byte[] bytes = streamRelatorio.GetBuffer();

                    Session["isshomolog_tipo_relatorio"] = "termo";
                    Session["isshomolog_relatorio"] = bytes;

                    ASPxWebControl.RedirectOnCallback("DividasISSHomologadoDownload.aspx");
                }
                else
                {
                    Master.MostrarAvisoCallback("Termo não disponível.", callbackEmitirTermo);
                    return false;
                }
            }
            return true;
        }

        public List<ISSParcelamentoCDL.Notificacao> RetornaNotificacoes()
        {
            var id = gridLancamentosIPTU.GetSelectedFieldValues("ID_ISS_PARCELAMENTO");
            int idLancamentoIPTUSelecionado = Convert.ToInt32(id[0]);

            var notificacoesCDL = Singleton<FiscalizNotificacaoBLL>.Instance.RetornaFiscalizNotificacaoPorIdParcelamento(idLancamentoIPTUSelecionado);
            var notificacoesParcelamento = new List<ISSParcelamentoCDL.Notificacao>();
            foreach (var item in notificacoesCDL)
            {
                String sQuery = @"SELECT DISTINCT t.*, (correcao + imposto + juros + multa) subtotal, 
       (imposto + correcao + juros + multa + juros_mora) total 
      FROM (select nvl(fni.VRL_RECEITA_TOTAL, 0) RECEITA, 
                   siatublu.pk_siatu.to_real(nvl(fh.valor_tributo, 0)) IMPOSTO, 
                   siatublu.pk_siatu.to_real(nvl(fh.Valor_Multa_Infracao, 0)) MULTA, 
                   siatublu.pk_siatu.to_real(nvl(fh.Valor_Juros, 0)) JUROS, 
                   siatublu.pk_siatu.to_real(nvl(fh.Valor_Juros_Mora, 0)) JUROS_MORA, 
                   siatublu.pk_siatu.to_real(nvl(fh.valor_correcao, 0)) CORRECAO 
            from siatublu.lancamento l 
               inner join siatublu.ficha_homologado fh 
                 on fh.id_ficha_homologado = l.id_ficha_homologado 
               inner join siatublu.fiscaliz_notificacao fni 
                  ON FNI.ID_LANCAMENTO = L.ID_LANCAMENTO 
       AND FNI.ID_FISCALIZ_NOTIFICACAO = " + item.Id.ToString() + ") T";

                BancoDados bd = new BancoDados(BancoDados.STR_CONEXAO_FEESC);
                DataTable tb = bd.GetDataTable(sQuery);
                foreach (DataRow reg in tb.Rows)
                {
                    var novaNotif = new ISSParcelamentoCDL.Notificacao();
                    novaNotif.NotificacaoCDL = item;
                    novaNotif.Receita = (decimal)reg["RECEITA"];
                    novaNotif.Imposto = (decimal)reg["IMPOSTO"];
                    novaNotif.Correcao = (decimal)reg["CORRECAO"];
                    novaNotif.Juros = (decimal)reg["JUROS"];
                    novaNotif.Multa = (decimal)reg["MULTA"];
                    novaNotif.SubTotal = (decimal)reg["SUBTOTAL"];
                    novaNotif.JurosMora = (decimal)reg["JUROS_MORA"];
                    novaNotif.Total = (decimal)reg["TOTAL"];

                    notificacoesParcelamento.Add(novaNotif);
                }
            }
            return notificacoesParcelamento;

        }
    }
}
