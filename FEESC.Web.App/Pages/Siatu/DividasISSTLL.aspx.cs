using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;

namespace FEESC.Web.App.Pages.Siatu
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
            if (SessionDividasTributariasISSTLL.Count == 0)
                SessionDividasTributariasISSTLL = ((IList<ViDividasTributariasCDL>)Session["SessionDividasTributarias"] as List<ViDividasTributariasCDL>).FindAll(x => x.IdTributo == pidTributo).ToList<ViDividasTributariasCDL>();
            IList<int> ListaIdLancamento = (SessionDividasTributariasISSTLL as List<ViDividasTributariasCDL>).Select(x => x.Id).Distinct().ToList<int>();
            IList<ViLancamentoCarneCDL> ListaISS = new List<ViLancamentoCarneCDL>();
            foreach (var item in ListaIdLancamento)
            {
                ListaISS.Add(Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(item));
            }

            UcSelecaoLancamentoCarneISS2.Titulo = pTitulo;
            UcSelecaoLancamentoCarneISS2.ListaEntrada = ListaISS;
            UcSelecaoLancamentoCarneISS2.Processamento();
            UcSelecaoLancamentoCarneISS2.Visible = UcSelecaoLancamentoCarneISS2.ListaEntrada.Count > 0;
            UcSelecaoLancamentoCarneISS2.DelegateIndexChange += IndexChangeSelecaoCarne;
        }

        private void IndexChangeSelecaoCarne()
        {
            if (SessionParcelasISSTLL.Count == 0)
            {
                SessionParcelasISSTLL = Singleton<ParcelaBLL>.Instance.RetornaParcelasPorCarne(UcSelecaoLancamentoCarneISS2.Selecionado);
                if (UcSelecaoLancamentoCarneISS2.ListaEntrada[0].IdLancamento > 0)
                {
                    btnEmitir.Visible = true;
                }
                
            }
            else
            {
                UcSelecaoParcela1.ListaEntrada = SessionParcelasISSTLL;
                UcSelecaoParcela1.MultiSelecao = true;
                UcSelecaoParcela1.Processamento();
                UcSelecaoParcela1.Visible = UcSelecaoParcela1.ListaEntrada.Count > 0;
                btnEmitir.Visible = UcSelecaoParcela1.Visible;
            }

        }

        protected void btnEmitir_Click(object sender, EventArgs e)
        {
            PopupControlEmitir.ShowOnPageLoad = true;
            lbMsgEmitir.Text = "Deseja realmente emitir a guia ?";
            PopupControlEmitir.Modal = true;
        }
        protected void btnNaoEmitir_Click(object sender, EventArgs e)
        {
            PopupControlEmitir.ShowOnPageLoad = false;
            PopupControlEmitir.Dispose();
        }

        protected void btnSimEmitir_Click(object sender, EventArgs e)
        {
            EmitirSim();
        }

        private void EmitirSim()
        {
            PopupControlEmitir.ShowOnPageLoad = false;
            PopupControlEmitir.Dispose();

        }
    }
}
