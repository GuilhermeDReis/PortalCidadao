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

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasEmissaoParcelasDA : System.Web.UI.Page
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

            fsdsLancamentos.SelectCommand = Singleton<LancamentoBLL>.Instance.SqlRetornaParcelamentoDividasDA(IdTributo, Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            gridLancamentosIPTU.DataBind();

            //gridParcelas.SettingsBehavior.AllowSelectSingleRowOnly = (Convert.ToInt32(rbTipoDocumento.Value) == 0);

            //limita a data de vencimento
            dataVencimento.MinDate = DateTime.Today;
            dataVencimento.MaxDate = DateTime.Today.AddDays(30);
        }

        private void atualizarParcelas()
        {
            gridParcelas.SettingsBehavior.AllowSelectSingleRowOnly = (Convert.ToInt32(rbTipoDocumento.Value) == 0);

            var id = gridLancamentosIPTU.GetSelectedFieldValues("ID_DA_PARCELAMENTO");

            if (id.Count > 0)
            {
                int idLancamentoIPTUSelecionado = Convert.ToInt32(id[0]);
                IList<ParcelaCDL> listaParcelasDA = Singleton<ParcelaBLL>.Instance.GetParcelasEmAbertoDaParcelamento(idLancamentoIPTUSelecionado);
                IList<ParcelaCDL> listaParcelas = new List<ParcelaCDL>();

                DaParcelamentoCDL da = Singleton<DaParcelamentoBLL>.Instance.SelectByKey(idLancamentoIPTUSelecionado);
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

                    var idsLancamentoIPTUSelecionado = gridLancamentosIPTU.GetSelectedFieldValues("ID_DA_PARCELAMENTO");
                    if (idsLancamentoIPTUSelecionado != null && idsLancamentoIPTUSelecionado.Count > 0)
                    {
                        int idLancamentoIPTUSelecionado = Convert.ToInt32(idsLancamentoIPTUSelecionado[0]);
                        IList<DaParcLancCDL> carnelanc = Singleton<DaParcLancBLL>.Instance.GetDaParcLanc(idLancamentoIPTUSelecionado);
                        DaParcelamentoCDL daParcelamento = Singleton<DaParcelamentoBLL>.Instance.SelectByKey(idLancamentoIPTUSelecionado);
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

                        //alterado 07/04/2014 - Diego Paulin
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

                            DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaDA(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                                ListaParcelas, lancamento.Tributo.Id, dataVencimento.Date, 3, idLancamentoIPTUSelecionado, Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);
                            ListaDocArrecadacao.Add(doc);
                        }
                        else
                            ListaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(
                          lancamento,
                          Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                          "EMISSAO DE " + lancamento.Tributo.Sigla, ListaIdParcela, data, int.Parse(rbTipoDocumento.Value.ToString()),
                          Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

                        if (ListaDocArrecadacao != null)
                        {
                            ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
                            string lg = paransBanco.Banco.Sigla + ".JPG";
                            string s = Server.MapPath("~\\Images\\" + lg);

                            System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                            BinaryReader sr = new BinaryReader(fs);
                            byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                            Session["ImagemBoleto"] = logo;
                            Session["LancamentoBoleto"] = lancamento;
                            Session["TributoBoleto"] = lancamento.Tributo;
                            Session["DocBoleto"] = ListaDocArrecadacao[0];
                            Session["ParcelamentoBoleto"] = null;

                            if (int.Parse(rbTipoDocumento.Value.ToString()) != 1)
                                Parcelas = "1";

                            Session["ParcelaSelecionada"] = ListaParcelas;
                            Session["Cadastros"] = Singleton<ViLancamentoCarneBLL>.Instance.RetornaNumCadastrodoDaParcelamento(idLancamentoIPTUSelecionado, IdTributo);
                            Session["NroParcelas"] = Parcelas;

                            //define se imprimirá somente o boleto, ou a guia de recolhimento
                            if (Convert.ToInt32(rbTipoDocumento.Value) == 0)
                            {
                                Session["tipoDocumento"] = "parcelamentoDA";
                                Session["ParcelamentoBoleto"] = daParcelamento;
                                Session["DocBoleto"] = ListaDocArrecadacao[0];
                                Session["ParcelaSelecionada"] = ListaIdParcela[0];
                                Session["ListaExercicios"] = ListaExercicios;
                            }
                            else
                            {
                                Session["tipoDocumento"] = "guia_recolhimento";
                                Session["TituloGuia"] = "GUIA RECOLHIMENTO - PARCELAMENTO";
                            }

                            ASPxWebControl.RedirectOnCallback("../../../../Pages/Siatu/Dividas/DividasBoleto.aspx");

                        }
                    }
                }
                else
                {
                    Master.MostrarAvisoCallback("Uma das parcelas selecionadas se refere a uma cota única. Devem ser selecionadas somente parcelas normais, ou somente uma cota única.", callbackEmitir);
                    return false;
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
            e.Result = TermoConfissaoDA().ToString();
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

        public bool TermoConfissaoDA()
        {
            gridParcelas.SettingsBehavior.AllowSelectSingleRowOnly = (Convert.ToInt32(rbTipoDocumento.Value) == 0);

            var id = gridLancamentosIPTU.GetSelectedFieldValues("ID_DA_PARCELAMENTO");
            int idLancamentoIPTUSelecionado = Convert.ToInt32(id[0]);

            if (id.Count > 0)
            {
                var parcelamentoGerado = Singleton<DaParcelamentoBLL>.Instance.RetornaParcelamentoDA(idLancamentoIPTUSelecionado);

                IList<DaParcLancCDL> carnelanc = Singleton<DaParcLancBLL>.Instance.GetDaParcLanc(idLancamentoIPTUSelecionado);
                DaParcelamentoCDL da = Singleton<DaParcelamentoBLL>.Instance.SelectByKey(idLancamentoIPTUSelecionado);

                var lancamentos = new List<DaParcelamentoCDL.Lancamento>();

                double AReducaoMulta = 0.0;
                double APercentReducao = 0.0;
                APercentReducao = Singleton<DocArrecadacaoBLL>.Instance.GetReducaoJurosMulta(da.QtdParcelas, IdTributo, da.DataGeracao.Year);
                foreach (var linhaLancamento in carnelanc)
                {
                    RetornaValoresDA valoresDa = new RetornaValoresDA();
                    valoresDa.CarregaValoresDaPorLancamento(linhaLancamento.Lancamento.Id, IdTributo, da.DataGeracao.ToString("dd/MM/yyyy"));//DateTime.Today.ToString("dd/MM/yyyy"));


                    AReducaoMulta += DocArrecadacaoBLL.ToReal((double)linhaLancamento.MultaDa, da.DataGeracao.Date); // *APercentReducao;

                    var lanc = new DaParcelamentoCDL.Lancamento();
                    lanc.IdLancamento = linhaLancamento.Lancamento.Id;
                    lanc.Exercicio = Convert.ToInt32(linhaLancamento.Lancamento.Exercicio);
                    lanc.PrincAtualizado = Convert.ToDecimal(valoresDa.Principal);
                    lanc.Juros = Convert.ToDecimal(valoresDa.Juros);
                    lanc.Multa = Convert.ToDecimal(valoresDa.Multa);
                    lanc.Total = lanc.PrincAtualizado + lanc.Juros + lanc.Multa;
                    lanc.Data = Convert.ToDateTime(linhaLancamento.Lancamento.DataEmissao);

                    lancamentos.Add(lanc);
                }

                var servico = new ParcelamentoService();
                servico.Url = WebConfigurationManager.AppSettings["url_wsparcelamento"];
                Parcela[] parcelasGeradas = null;


                decimal total = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(da.VlrTotal, da.DataGeracao));
                parcelasGeradas = ParcelasGeradasDA(total, da.QtdParcelas, da.DataVenc1aParcela, servico);

                var parcelas = new List<DaParcelamentoCDL.Parcela>();
                foreach (var parcela in parcelasGeradas)
                {
                    var parcelaDA = new DaParcelamentoCDL.Parcela();
                    parcelaDA.Valor = parcela.Valor;
                    parcelaDA.DataPagamento = parcela.DataPagamento;
                    parcelaDA.SaldoDevedor = parcela.SaldoDevedor;
                    parcelaDA.Numero = parcela.Numero;
                    parcelaDA.Juros = parcela.Juros;

                    parcelas.Add(parcelaDA);
                }

                var parcelamento = new Parcelamento
                {
                    Parcelas = parcelas,
                    Lancamentos = lancamentos,
                    ValorTotal = total,
                    ValorReducaoMulta = Convert.ToDecimal(AReducaoMulta)
                };


                var relatorio = new TermoEAnexo();
                relatorio.ParamsRelatorio = new TermoEAnexo.Parametros
                {
                    Parcelamento = parcelamentoGerado.DaParcelamento,
                    Identificacao = Singleton<DaParcelamentoBLL>.Instance.CarregarIdentificacaoRelatorioParcelamentoDA(IdTributo, Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, 0, parcelamento.Lancamentos.Select(item => item.IdLancamento).ToList()),
                    Parcelas = parcelamento.Parcelas,
                    Lancamentos = parcelamento.Lancamentos,
                    ValorTotal = parcelamento.ValorTotal,
                    Cadastros = Singleton<PessoaLogada>.Instance.GetPessoaLogada().CpfCnpjFormatado,
                    ParcelasGeradas = parcelamentoGerado.Parcelas,
                    ValorReducaoMulta = parcelamento.ValorReducaoMulta
                };

                MemoryStream streamRelatorio = new MemoryStream();
                relatorio.ExportToPdf(streamRelatorio);

                byte[] bytes = streamRelatorio.GetBuffer();

                Session["da_tipo_relatorio"] = "termo";
                Session["da_relatorio"] = bytes;

                ASPxWebControl.RedirectOnCallback("DividasDaDownload.aspx");
            }
            return true;
        }

        private Parcela[] ParcelasGeradasDA(decimal total, int qtParcelas, DateTime datevencimento, ParcelamentoService servico)
        {
            var parcelasGeradas = servico.ParcelarLancamento(total, new RegrasParcelamento
            {
                QuantidadeParcelas = qtParcelas,
                DataPrimeiraParcela = datevencimento.Date,
                Juros = 0.01m,
                ValorMinimo = 10m
            });
            return parcelasGeradas;
        }

        class Parcelamento
        {
            public decimal ValorReducaoMulta { get; set; }
            public decimal ValorTotal { get; set; }
            public List<DaParcelamentoCDL.Parcela> Parcelas { get; set; }
            public List<DaParcelamentoCDL.Lancamento> Lancamentos { get; set; }
        }
    }
}
