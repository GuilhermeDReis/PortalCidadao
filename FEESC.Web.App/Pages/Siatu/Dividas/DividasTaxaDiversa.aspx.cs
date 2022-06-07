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
using FEESC.Report.Siatu.Alvara;
using FEESC.Framework.DynamicFactory.Mensagens;




namespace FEESC.Web.App.Pages.Siatu.Dividas
{
    public partial class DividasTaxaDiversa : System.Web.UI.Page
    {
        const int pidTributo = 21;
        const string pTitulo = "Taxas Diversas:";
        private IList<ViDividasTributariasCDL> SessionDividasTributariasTaxasDiversas
        {
            get
            {
                if (Session["SessionDividasTributariasTaxasDiversas"] == null)
                    Session["SessionDividasTributariasTaxasDiversas"] = new List<ViDividasTributariasCDL>();
                return (IList<ViDividasTributariasCDL>)Session["SessionDividasTributariasTaxasDiversas"];
            }

            set
            {
                Session["SessionDividasTributariasTaxasDiversas"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            UpdatePanel1.Focus();

            /*if (!IsPostBack)
                DateEdit.Date = DateTime.Today;*/

            if (SessionDividasTributariasTaxasDiversas.Count == 0)
                SessionDividasTributariasTaxasDiversas = ((IList<ViDividasTributariasCDL>)Session["SessionDividasTributarias"] as List<ViDividasTributariasCDL>).FindAll(x => x.IdTributo == pidTributo).ToList<ViDividasTributariasCDL>();
            IList<int> ListaIdLancamento = (SessionDividasTributariasTaxasDiversas as List<ViDividasTributariasCDL>).Select(x => x.Id).Distinct().ToList<int>();
            IList<ViLancamentoTaxaCDL> ListaTaxas = new List<ViLancamentoTaxaCDL>();
            foreach (var item in ListaIdLancamento)
            {
                ViLancamentoTaxaCDL lanc = Singleton<ViLancamentoTaxaBLL>.Instance.RetornaLancamentoTaxaPorIdLancamento(item);
                if (lanc != null)
                    ListaTaxas.Add(lanc);
            }

            UcSelecaoLancamentoTaxaDiversas2.Titulo = pTitulo;
            UcSelecaoLancamentoTaxaDiversas2.ListaEntrada = ListaTaxas;
            UcSelecaoLancamentoTaxaDiversas2.Processamento();
            UcSelecaoLancamentoTaxaDiversas2.Visible = UcSelecaoLancamentoTaxaDiversas2.ListaEntrada.Count > 0;
            UcSelecaoLancamentoTaxaDiversas2.DelegateIndexChange += IndexChangeSelecaoLancamento;
            UcSelecaoLancamentoTaxaDiversas2.MultiSelecao = false;
            IndexChangeSelecaoLancamento();
           /* if (DateEdit.Date.ToString("dd/MM/yyyy") == "01/01/0001")
                DateEdit.Date = DateTime.Today;

            DateEdit.MinDate = DateTime.Today;

            DateEdit.MaxDate = DateTime.Today.AddDays(30);*/

        }

        private void IndexChangeSelecaoLancamento()
        {
            btnEmitir.Visible = false;
            DivVencimento.Visible = false;
            btnSelecionar.Visible = false;

            if (UcSelecaoLancamentoTaxaDiversas2.Selecionado > 0)
            {
                btnEmitir.Visible = true;
                DivVencimento.Visible = false;
                btnSelecionar.Visible = false;
            }
        }

        protected void btnEmitir_Click(object sender, EventArgs e)
        {
            if (UcSelecaoLancamentoTaxaDiversas2.Selecionado > 0)
            {
                PopupControlEmitir.ShowOnPageLoad = true;
                // lbMsgEmitir.Text = "Deseja realmente emitir?";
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

        private void EmitirSim()
        {
            PopupControlEmitir.ShowOnPageLoad = false;

            EmitirGuia();
            UpdatePanel1.Focus();
        }

        /// <summary>
        /// alterado 07/04/2017 - Diego Paulin
        /// </summary>
        private void EmitirGuia()
        {
            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(UcSelecaoLancamentoTaxaDiversas2.Selecionado);

            DocArrecadacaoCDL ListaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
            lancamento,
            13323,
            "EMISSAO DE " + lancamento.Tributo.Sigla, Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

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
                Session["DocBoleto"] = ListaDocArrecadacao;
                Session["ParcelamentoBoleto"] = null;
                Session["ParcelaSelecionada"] = "1";
                //ViLancamentoTaxaCDL cadastro = Singleton<ViLancamentoTaxaBLL>.Instance.SelectByKey(UcSelecaoLancamentoTaxaDiversas2.Selecionado);
                //Session["Cadastros"] = "";// cadastro.NumeroCadastro.ToString();

                // Session["NroParcelas"] = "1";

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Siatu/Dividas/DividasBoleto.aspx');", true);
            }
        }

        protected void btnSelecionar_Click(object sender, EventArgs e)
        {
            if (btnSelecionar.Text == "Selecionar Todas")
            {
                btnSelecionar.Text = "Desmarcar Todas";
                UcSelecaoLancamentoTaxaDiversas2.GridSelectAll();
            }
            else
            {
                btnSelecionar.Text = "Selecionar Todas";
                UcSelecaoLancamentoTaxaDiversas2.GridUnselectAll();
            }
        }
    }
}
