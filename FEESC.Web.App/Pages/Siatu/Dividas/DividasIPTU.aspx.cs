using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using CodigoDeBarras;
using System.Text;
using System.IO;

namespace FEESC.Web.App.Pages.Siatu.Dividas
{
    public partial class DividasIPTU : System.Web.UI.Page
    {
        const int pidTributo = 1;
        const string pTitulo = "Carnês IPTU:";
        private IList<ViDividasTributariasCDL> SessionDividasTributariasIPTU
        {
            get
            {
                if (Session["SessionDividasTributariasIPTU"] == null)
                    Session["SessionDividasTributariasIPTU"] = new List<ViDividasTributariasCDL>();
                return (IList<ViDividasTributariasCDL>)Session["SessionDividasTributariasIPTU"];
            }

            set
            {
                Session["SessionDividasTributariasIPTU"] = value;
            }
        }

        private IList<ParcelaCDL> SessionParcelasIPTU
        {
            get
            {
                if (Session["SessionParcelasIPTU"] == null)
                    Session["SessionParcelasIPTU"] = new List<ParcelaCDL>();
                return (IList<ParcelaCDL>)Session["SessionParcelasIPTU"];
            }

            set
            {
                Session["SessionParcelasIPTU"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            UpdatePanel1.Focus();
            if (SessionDividasTributariasIPTU.Count == 0)
                SessionDividasTributariasIPTU = ((IList<ViDividasTributariasCDL>)Session["SessionDividasTributarias"] as List<ViDividasTributariasCDL>).FindAll(x => x.IdTributo == pidTributo).ToList<ViDividasTributariasCDL>();
            IList<int> ListaIdLancamento = (SessionDividasTributariasIPTU as List<ViDividasTributariasCDL>).Select(x => x.Id).Distinct().ToList<int>();
            IList<ViLancamentoCarneCDL> ListaIPTU = new List<ViLancamentoCarneCDL>();
            foreach (var item in ListaIdLancamento)
            {
                ViLancamentoCarneCDL lanc = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(item);
                if (lanc != null)
                    ListaIPTU.Add(lanc);
            }

            UcSelecaoLancamentoCarneIPTU1.Titulo = pTitulo;
            UcSelecaoLancamentoCarneIPTU1.ListaEntrada = ListaIPTU;
            UcSelecaoLancamentoCarneIPTU1.Processamento();
            UcSelecaoLancamentoCarneIPTU1.Visible = UcSelecaoLancamentoCarneIPTU1.ListaEntrada.Count > 0;
            UcSelecaoLancamentoCarneIPTU1.DelegateIndexChange += IndexChangeSelecaoCarne;
            UcSelecaoParcela1.MultiSelecao = UcSelecaoParcela1.MultiSelecao = int.Parse(rbTipoOperacao.Value.ToString()) == 1;
            // btnEmitir.Visible = UcSelecaoLancamentoCarneIPTU1.Visible;
            IndexChangeSelecaoCarne();
            if (DateEdit.Date.ToString("dd/MM/yyyy") == "01/01/0001")
                DateEdit.Date = DateTime.Today;
        }

        private void IndexChangeSelecaoCarne()
        {
            if (UcSelecaoLancamentoCarneIPTU1.Selecionado == 0)
                Session.Remove("SessionParcelasIPTU");

            if (SessionParcelasIPTU.Count == 0)
                SessionParcelasIPTU = Singleton<ParcelaBLL>.Instance.RetornaParcelasPorCarne(UcSelecaoLancamentoCarneIPTU1.Selecionado);

            UcSelecaoParcela1.ListaEntrada = SessionParcelasIPTU;
            UcSelecaoParcela1.MultiSelecao = UcSelecaoParcela1.MultiSelecao = int.Parse(rbTipoOperacao.Value.ToString()) == 1;
            UcSelecaoParcela1.Processamento();
            UcSelecaoParcela1.Visible = UcSelecaoParcela1.ListaEntrada.Count > 0;

            btnEmitir.Visible = UcSelecaoParcela1.Visible;
            rbTipoOperacao.Visible = UcSelecaoParcela1.Visible;
            lbTipoDocumento.Visible = UcSelecaoParcela1.Visible;
        }

        protected void btnEmitir_Click(object sender, EventArgs e)
        {
            if ((int.Parse(rbTipoOperacao.Value.ToString()) >= 0 && (UcSelecaoParcela1.Selecionado > 0 || UcSelecaoParcela1.Selecionados.Count > 0)))
            {
                PopupControlEmitir.ShowOnPageLoad = true;
                PopupControlEmitir.Modal = true;
            }
        }

        protected void btnNaoEmitir_Click(object sender, EventArgs e)
        {
            PopupControlEmitir.ShowOnPageLoad = false;
        }

        protected void btnSimEmitir_Click(object sender, EventArgs e)
        {
            EmitirSim();
        }

        private bool ValidaParcelaSelecionada()
        {
            int parcelaZero = -1;
            bool ok = true;
            for (int i = 0; i < UcSelecaoParcela1.Selecionados.Count; i++)
            {
                ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(UcSelecaoParcela1.Selecionados[i]);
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

        private void EmitirSim()
        {
            PopupControlEmitir.ShowOnPageLoad = false;
            if (!UcSelecaoParcela1.MultiSelecao)
                UcSelecaoParcela1.Selecionados.Add(UcSelecaoParcela1.Selecionado);

            if (UcSelecaoParcela1.Selecionados.Count > 0)
            {
                if (ValidaParcelaSelecionada())
                {
                    string Parcelas = "";
                    IList<int> ListaIdParcela = new List<int>();
                    for (int i = 0; i < UcSelecaoParcela1.Selecionados.Count; i++)
                    {
                        ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(UcSelecaoParcela1.Selecionados[i]);
                        if (i == 0)
                            Parcelas = parc.NroParcela.ToString();
                        else
                            Parcelas += "," + parc.NroParcela.ToString();
                        ListaIdParcela.Add(UcSelecaoParcela1.Selecionados[i]);
                    }

                    CarneCDL carne = Singleton<CarneBLL>.Instance.SelectByKey(UcSelecaoLancamentoCarneIPTU1.Selecionado);
                    CarneLancamentoCDL carnelanc = Singleton<CarneLancamentoBLL>.Instance.GetLancamentoByCarne(carne);
                    LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(carnelanc.Lancamento.Id);

                    string dataVencimento = null;
                    if (int.Parse(rbTipoOperacao.Value.ToString()) == 1)
                    {
                        if (DateEdit.Date.ToString("dd/MM/yyyy") == "01/01/0001")
                            DateEdit.Date = DateTime.Today;

                        dataVencimento = DateEdit.Date.ToString("dd/MM/yyyy");
                    }

                    IList<DocArrecadacaoCDL> ListaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(
                       lancamento,
                       196932,
                       "EMISSAO DE " + lancamento.Tributo.Sigla, ListaIdParcela, dataVencimento, int.Parse(rbTipoOperacao.Value.ToString()),
                       Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO
                       );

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

                        if (int.Parse(rbTipoOperacao.Value.ToString()) == 1)
                            Parcelas = "1";

                        Session["ParcelaSelecionada"] = Parcelas;
                        ViLancamentoCarneCDL cadastro = Singleton<ViLancamentoCarneBLL>.Instance.SelectByKey(UcSelecaoLancamentoCarneIPTU1.Selecionado);
                        Session["Cadastros"] = cadastro.NumeroCadastro.ToString();

                        //Session["NroParcelas"] = Parcelas;

                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Siatu/Dividas/DividasBoleto.aspx');", true);
                    }
                }
            }
        }

        protected void rbTipoOperacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            DivVencimento.Visible = false;
            UcSelecaoParcela1.MultiSelecao = false;
            UcSelecaoParcela1.GridUnselectAll();
            btnSelecionar.Visible = false;
            if (int.Parse(rbTipoOperacao.Value.ToString()) == 1)
            {
                DateEdit.MinDate = DateTime.Today;
                DateEdit.MaxDate = DateTime.Today.AddDays(30);
                DateEdit.Date = DateTime.Today;

                UcSelecaoParcela1.MultiSelecao = true;
                DivVencimento.Visible = true;
                btnSelecionar.Visible = true;
            }
        }

        protected void btnSelecionar_Click(object sender, EventArgs e)
        {
            if (btnSelecionar.Text == "Selecionar Todas")
            {
                btnSelecionar.Text = "Desmarcar Todas";
                UcSelecaoParcela1.GridSelectAll();
            }
            else
            {
                btnSelecionar.Text = "Selecionar Todas";
                UcSelecaoParcela1.GridUnselectAll();
            }
        }
    }
}

