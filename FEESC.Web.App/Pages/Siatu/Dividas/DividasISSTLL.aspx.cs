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
    public partial class DividasISSTLL : System.Web.UI.Page
    {
        const int pidTributo = 3;
        const string pTitulo = "Carnês/Guias ISS/TLL:";
        private IList<ViDividasTributariasCDL> SessionDividasTributariasISSTLL
        {
            get
            {
                if (Session["SessionDividasTributariasISSTLL"] == null)
                    Session["SessionDividasTributariasISSTLL"] = new List<ViDividasTributariasCDL>();
                return (IList<ViDividasTributariasCDL>)Session["SessionDividasTributariasISSTLL"];
            }

            set
            {
                Session["SessionDividasTributariasISSTLL"] = value;
            }
        }

        private IList<ParcelaCDL> SessionParcelasISSTLL
        {
            get
            {
                if (Session["SessionParcelasISSTLL"] == null)
                    Session["SessionParcelasISSTLL"] = new List<ParcelaCDL>();
                return (IList<ParcelaCDL>)Session["SessionParcelasISSTLL"];
            }

            set
            {
                Session["SessionParcelasISSTLL"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            UpdatePanel1.Focus();

            if (!IsPostBack)
                btnAlvara.Enabled = false;

            if (SessionDividasTributariasISSTLL.Count == 0)
                SessionDividasTributariasISSTLL = ((IList<ViDividasTributariasCDL>)Session["SessionDividasTributarias"] as List<ViDividasTributariasCDL>).FindAll(x => x.IdTributo == pidTributo).ToList<ViDividasTributariasCDL>();
            IList<int> ListaIdLancamento = (SessionDividasTributariasISSTLL as List<ViDividasTributariasCDL>).Select(x => x.Id).Distinct().ToList<int>();
            IList<ViLancamentoCarneCDL> ListaISS = new List<ViLancamentoCarneCDL>();
            foreach (var item in ListaIdLancamento)
            {
                ViLancamentoCarneCDL lanc = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(item);
                if (lanc != null)
                    ListaISS.Add(lanc);
            }

            UcSelecaoLancamentoCarneISS2.Titulo = pTitulo;
            UcSelecaoLancamentoCarneISS2.ListaEntrada = ListaISS;
            UcSelecaoLancamentoCarneISS2.Processamento();
            UcSelecaoLancamentoCarneISS2.Visible = UcSelecaoLancamentoCarneISS2.ListaEntrada.Count > 0;
            UcSelecaoLancamentoCarneISS2.DelegateIndexChange += IndexChangeSelecaoCarne;
            UcSelecaoParcela1.MultiSelecao = UcSelecaoParcela1.MultiSelecao = int.Parse(rbTipoOperacao.Value.ToString()) == 1;
            IndexChangeSelecaoCarne();
            if (DateEdit.Date.ToString("dd/MM/yyyy") == "01/01/0001")
                DateEdit.Date = DateTime.Today;
        }

        private void IndexChangeSelecaoCarne()
        {
            if (UcSelecaoLancamentoCarneISS2.Selecionado == 0)
                Session.Remove("SessionParcelasISSTLL");

            if (SessionParcelasISSTLL.Count == 0)
                SessionParcelasISSTLL = Singleton<ParcelaBLL>.Instance.RetornaParcelasPorCarne(UcSelecaoLancamentoCarneISS2.Selecionado);

            UcSelecaoParcela1.ListaEntrada = SessionParcelasISSTLL;
            UcSelecaoParcela1.MultiSelecao = UcSelecaoParcela1.MultiSelecao = int.Parse(rbTipoOperacao.Value.ToString()) == 1;
            UcSelecaoParcela1.Processamento();
            UcSelecaoParcela1.Visible = UcSelecaoParcela1.ListaEntrada.Count > 0;

            rbTipoOperacao.Enabled = true;
            btnEmitir.Visible = UcSelecaoParcela1.Visible;
            rbTipoOperacao.Visible = UcSelecaoParcela1.Visible;
            lbTipoDocumento.Visible = UcSelecaoParcela1.Visible;

            if (UcSelecaoLancamentoCarneISS2.Selecionado > 0)
            {
                ViLancamentoCarneCDL lanc = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(UcSelecaoLancamentoCarneISS2.Selecionado);
                if (lanc.IdOrigem > 1)
                {
                    btnEmitir.Visible = true;
                    rbTipoOperacao.Visible = true;
                    rbTipoOperacao.Enabled = false;
                    rbTipoOperacao.Value = 2;
                    lbTipoDocumento.Visible = true;
                }
                else
                {
                    if (rbTipoOperacao.Items[2].Selected)
                    {
                        rbTipoOperacao.Items[0].Selected = true;
                    }
                }

                CarneCDL carne = Singleton<CarneBLL>.Instance.SelectByKey(UcSelecaoLancamentoCarneISS2.Selecionado);
                CarneLancamentoCDL carnelanc = Singleton<CarneLancamentoBLL>.Instance.GetLancamentoByCarne(carne);
                LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(carnelanc.Lancamento.Id);

                IList<ViParcelaCarneCDL> pc = Singleton<ViParcelaCarneBLL>.Instance.GetParcelasLancamento(lancamento.Id);
                btnAlvara.Enabled = true;
                if (pc != null)
                {
                    foreach (ViParcelaCarneCDL o in pc)
                    {
                        if (o.NroParcela < 2)
                            btnAlvara.Enabled = false;
                    }
                }
            }
        }

        protected void btnEmitir_Click(object sender, EventArgs e)
        {
            if ((int.Parse(rbTipoOperacao.Value.ToString()) == 2 && UcSelecaoLancamentoCarneISS2.Selecionado > 0)
                || (int.Parse(rbTipoOperacao.Value.ToString()) < 2 && (UcSelecaoParcela1.Selecionado > 0 || UcSelecaoParcela1.Selecionados.Count > 0)))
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

            if (int.Parse(rbTipoOperacao.Value.ToString()) < 2)
            {
                EmitirCarne_GuiaRecolhimento();
            }
            else
            {
                EmitirGuia();
            }
            UpdatePanel1.Focus();
        }


        private void EmitirCarne_GuiaRecolhimento()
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

                    CarneCDL carne = Singleton<CarneBLL>.Instance.SelectByKey(UcSelecaoLancamentoCarneISS2.Selecionado);
                    CarneLancamentoCDL carnelanc = Singleton<CarneLancamentoBLL>.Instance.GetLancamentoByCarne(carne);
                    LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(carnelanc.Lancamento.Id);

                    DateTime dataVencimento;
                    if (int.Parse(rbTipoOperacao.Value.ToString()) >= 1)
                    {
                        if (DateEdit.Date.ToString("dd/MM/yyyy") == "01/01/0001")
                            DateEdit.Date = DateTime.Today;

                        dataVencimento = DateEdit.Date;
                    }
                    else
                    {
                        ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(UcSelecaoParcela1.Selecionados[0]);
                        if (parc.DataVencimento >= DateTime.Now.Date)
                            dataVencimento = parc.DataVencimento;
                        else dataVencimento = DateTime.Now.AddDays(5);
                    }

                    //Alterado 07/04/2014 - Diego Paulin
                    IList<DocArrecadacaoCDL> ListaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(
                       lancamento,
                       196932,
                       "EMISSAO DE " + lancamento.Tributo.Sigla, ListaIdParcela, dataVencimento.Date.ToString("dd/MM/yyyy"), int.Parse(rbTipoOperacao.Value.ToString())
                       , Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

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
                        ViLancamentoCarneCDL cadastro = Singleton<ViLancamentoCarneBLL>.Instance.SelectByKey(UcSelecaoLancamentoCarneISS2.Selecionado);
                        Session["Cadastros"] = cadastro.NumeroCadastro.ToString();

                        //Session["NroParcelas"] = Parcelas;

                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Siatu/Dividas/DividasBoleto.aspx');", true);
                    }
                }
            }
            else
            {
                DevExpressMessage.ShowMessage("Selecione a parcela a ser impressa.");
            }
        }

        private void EmitirGuia()
        {
            ViLancamentoCarneCDL lanc = Singleton<ViLancamentoCarneBLL>.Instance.SelectByKey(UcSelecaoLancamentoCarneISS2.Selecionado);
            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.IdLancamento);

            DocArrecadacaoCDL ListaDocArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
            lancamento,
            196932,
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
                //ViLancamentoCarneCDL cadastro = Singleton<ViLancamentoCarneBLL>.Instance.SelectByKey(UcSelecaoLancamentoCarneISS2.Selecionado);
                //Session["Cadastros"] = "";// cadastro.NumeroCadastro.ToString();

                // Session["NroParcelas"] = "1";

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Siatu/Dividas/DividasBoleto.aspx');", true);
            }
        }

        protected void rbTipoOperacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            DivVencimento.Visible = false;
            UcSelecaoParcela1.MultiSelecao = false;
            UcSelecaoParcela1.GridUnselectAll();
            btnSelecionar.Visible = false;
            if (int.Parse(rbTipoOperacao.Value.ToString()) > 0)
            {
                DateEdit.MinDate = DateTime.Today;
                DateEdit.MaxDate = DateTime.Today.AddDays(30);
                DateEdit.Date = DateTime.Today;

                UcSelecaoParcela1.MultiSelecao = true;
                DivVencimento.Visible = true;
                btnSelecionar.Visible = true;
            }
        }

        protected void btnAlvara_Click(object sender, EventArgs e)
        {
            try
            {
                CarneCDL carne = Singleton<CarneBLL>.Instance.SelectByKey(UcSelecaoLancamentoCarneISS2.Selecionado);
                CarneLancamentoCDL carnelanc = Singleton<CarneLancamentoBLL>.Instance.GetLancamentoByCarne(carne);
                LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(carnelanc.Lancamento.Id);

                MemoryStream streamRelatorio = new MemoryStream();
                byte[] bytes;
                AlvaraLocalizFunc alvara = new AlvaraLocalizFunc();
                alvara.IdLancamento = lancamento.Id;
                alvara.ExportToPdf(streamRelatorio);
                bytes = streamRelatorio.GetBuffer();
                Response.Buffer = true;
                Response.ContentType = "text/pdf";
                Response.AddHeader("Content-Disposition", String.Format("attachment;filename={0}.pdf", "Alvará"));
                Response.BinaryWrite(bytes);
                Response.Flush();
            }
            catch (Exception ex)
            {
                DevExpressMessage.ShowMessage(ex.Message);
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
