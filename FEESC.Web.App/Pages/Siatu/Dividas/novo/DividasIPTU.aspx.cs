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

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasIPTU : System.Web.UI.Page
    {
        private const int ID_TRIBUTO_IPTU = 1;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                dataVencimento.Date = DateTime.Today;
            }

            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
                Response.Redirect("~/Default.aspx");

            //recuperar a lista de dívidas referente a iptu
            IList<ViDividasTributariasCDL> listaDividas =
                Singleton<ViDividasTributariasBLL>.Instance.GetDividasTributariasPorPessoaTributo(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, ID_TRIBUTO_IPTU);//(197334, ID_TRIBUTO_IPTU);

            //recupera os ids dos lançamentos
            IList<int> listaIdsLancamentos = listaDividas.Select(x => x.Id).Distinct().ToList<int>();

            IList<ViLancamentoCarneCDL> listaIPTU = new List<ViLancamentoCarneCDL>();
            foreach (var item in listaIdsLancamentos)
            {
                ViLancamentoCarneCDL lanc = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(item);
                if (lanc != null)
                    listaIPTU.Add(lanc);
            }

            gridLancamentosIPTU.DataSource = listaIPTU;
            gridLancamentosIPTU.DataBind();

            //gridParcelas.SettingsBehavior.AllowSelectSingleRowOnly = (Convert.ToInt32(rbTipoDocumento.Value) == 0);

            //limita a data de vencimento
            dataVencimento.MinDate = DateTime.Today;
            dataVencimento.MaxDate = DateTime.Today.AddDays(30);
        }

        private void atualizarParcelas()
        {
            gridParcelas.SettingsBehavior.AllowSelectSingleRowOnly = (Convert.ToInt32(rbTipoDocumento.Value) == 0);

            var id = gridLancamentosIPTU.GetSelectedFieldValues("Id");
            if (id.Count > 0)
            {
                int idLancamentoSelecionado = Convert.ToInt32(id[0]);
                IList<ParcelaCDL> listaParcelas = Singleton<ParcelaBLL>.Instance.RetornaParcelasPorCarne(idLancamentoSelecionado);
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

                    var idsLancamentoIPTUSelecionado = gridLancamentosIPTU.GetSelectedFieldValues("Id");
                    if (idsLancamentoIPTUSelecionado != null && idsLancamentoIPTUSelecionado.Count > 0)
                    {
                        int idLancamentoIPTUSelecionado = Convert.ToInt32(idsLancamentoIPTUSelecionado[0]);
                        CarneCDL carne = Singleton<CarneBLL>.Instance.SelectByKey(idLancamentoIPTUSelecionado);
                        CarneLancamentoCDL carnelanc = Singleton<CarneLancamentoBLL>.Instance.GetLancamentoByCarne(carne);
                        LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.GetLancamentoIdLancamento(carnelanc.Lancamento.Id);


                        int modalidade = int.Parse(rbTipoDocumento.Value.ToString());
                        if (modalidade == 0)
                        {
                            ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(ListaIdParcelaObj[0]);
                            if (parc.DataVencimento < DateTime.Now.Date)
                                modalidade = 1;
                        }

                        string data = null;
                        if (modalidade == 1)
                        {
                            if (dataVencimento.Date.ToString("dd/MM/yyyy") == "01/01/0001")
                                dataVencimento.Date = DateTime.Today;

                            data = dataVencimento.Date.ToString("dd/MM/yyyy");
                        }

                        //alterado 07/04/2014 - Diego Paulin
                        IList<DocArrecadacaoCDL> ListaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(
                           lancamento,
                           Singleton<PessoaLogada>.Instance.retornaIdPessoaImpressaoBoleto(),
                           "EMISSAO DE " + lancamento.Tributo.Sigla, ListaIdParcela, data, modalidade,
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

                            if (modalidade == 1 && ListaIdParcela.Count > 1)
                                Parcelas = "1";

                            Session["ParcelaSelecionada"] = Parcelas;
                            Session["Cadastros"] = Singleton<ViLancamentoCarneBLL>.Instance.RetornaNumCadastrdoLancamentoCarneIdCarneTributo(idLancamentoIPTUSelecionado, ID_TRIBUTO_IPTU);
                            Session["NroParcelas"] = Parcelas;

                            //define se imprimirá somente o boleto, ou a guia de recolhimento
                            if (modalidade == 0)
                                Session["tipoDocumento"] = "carne";
                            else
                                Session["tipoDocumento"] = "guia_recolhimento";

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
    }
}
