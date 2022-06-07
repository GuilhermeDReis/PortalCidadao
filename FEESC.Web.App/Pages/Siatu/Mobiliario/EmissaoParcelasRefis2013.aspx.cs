using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Framework.CDL;
using FEESC.Framework.DynamicFactory.Mensagens;
using System.Collections;
using FEESC.Model;
using System.Data;
using FEESC.Model.BLL;
using CodigoDeBarras;
using System.Text;
using System.IO;

namespace FEESC.Web.App.Pages.Siatu.Mobiliario
{
    public partial class EmissaoParcelasRefis2013 : System.Web.UI.Page
    {
        private ViPessoaTodasCDL pessoa;

        public string HTMLBoletoSession
        {
            get { return (string)Session["boleto"]; }
            set { Session["boleto"] = value; }
        }

        private IList<ViParcelaAbertaRefisCDL> SessionParcela
        {
            get
            {
                if (Session["SessionParcela"] == null)
                    Session["SessionParcela"] = new List<ViParcelaAbertaRefisCDL>();
                return (IList<ViParcelaAbertaRefisCDL>)Session["SessionParcela"];
            }

            set
            {
                Session["SessionParcela"] = value;
            }
        }

        private ViParcRefisAbertoPessoaCDL SessionParcelamento
        {
            get
            {
                if (Session["SessionParcelamento"] == null)
                    Session["SessionParcelamento"] = new ViParcRefisAbertoPessoaCDL();
                return (ViParcRefisAbertoPessoaCDL)Session["SessionParcelamento"];
            }

            set
            {
                Session["SessionParcelamento"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            int idUsuarioLogado = 0;
            if (Session["USUARIO_PRACA"] != null)
            {
                idUsuarioLogado = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
            }

            pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (pessoa == null)
                Response.Redirect("~/PageLogin.aspx");
            if (!IsPostBack)
            {
                if (((idUsuarioLogado == 110356) || (idUsuarioLogado == 127) || (idUsuarioLogado == 102916)))//EDSON LUIS FRANCES - CESAR
                {
                    MultiView1.ActiveViewIndex = 1;
                }
                else
                    if ((pessoa.Tipo == "PJ") || (pessoa.Tipo == "PJC"))
                    {
                        MultiView1.ActiveViewIndex = 1;
                    }
                    else
                        MultiView1.ActiveViewIndex = 0;

                Session.Remove("SessionParcela");
                Session.Remove("LancamentoBoleto");
                Session.Remove("TributoBoleto");
            }
            CarregaInformacoes();
        }

        private void CarregaInformacoes()
        {
            UcSelecaoParcRefisAberto1.ListaEntrada = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.GetParcelamentosAbertoPorPessoa(pessoa.Id);
            UcSelecaoParcRefisAberto1.Processamento();
            UcSelecaoParcRefisAberto1.Visible = UcSelecaoParcRefisAberto1.ListaEntrada.Count > 0;
            UcSelecaoParcRefisAberto1.DelegateIndexChange += IndexChangeSelecaoParcelamento;
            UcSelecaoParcRefisAberto1.MultiSelecao = false;

            UcSelecaoParcelaRefis1.ListaEntrada = SessionParcela;
            UcSelecaoParcelaRefis1.Processamento();
            UcSelecaoParcelaRefis1.DelegateIndexChange += IndexChangeSelecaoParcela;
            if (UcSelecaoParcRefisAberto1.ListaEntrada.Count > 0)
                lbSelecioneParcelamento.Text = "Selecione o parcelamento para emitir a(s) parcela(s)";
            else
                lbSelecioneParcelamento.Text = "Não existem parcelamentos ativos.";

            lbParcelamentos.Visible = UcSelecaoParcRefisAberto1.ListaEntrada.Count > 0;

            UpdatePanel1.Focus();
        }

        private void IndexChangeSelecaoParcelamento()
        {
            ViParcRefisAbertoPessoaCDL parcelamento = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.SelectByKey(UcSelecaoParcRefisAberto1.Selecionado);
            SessionParcelamento = parcelamento;
            btnTermo.Visible = false;
            if (parcelamento != null)
            {
                btnTermo.Visible = parcelamento.QtdParcelas > 1;
                Singleton<LancamentoBLL>.Instance.AtualizaParcelaComSelic(parcelamento.Id, parcelamento.IdTributo);
                IList<ViParcelaAbertaRefisCDL> listaParcela = Singleton<ViParcelaAbertaRefisBLL>.Instance.GetParcelaAbertaRefisPorParcelamento(parcelamento.IdTributo, parcelamento.Id);
                SessionParcela = listaParcela;
            }
            else
                SessionParcela = null;
            UcSelecaoParcelaRefis1.ListaEntrada = SessionParcela;
            UcSelecaoParcelaRefis1.Processamento();
            UcSelecaoParcelaRefis1.GridUnSelectAll();
            divParc.Visible = SessionParcela.Count > 0;
        }

        private void IndexChangeSelecaoParcela()
        {
            btnEmitir.Enabled = UcSelecaoParcelaRefis1.Selecionado > 0;
        }

        protected void btnEmitir_Click(object sender, EventArgs e)
        {
            // PopupControlEmitir.ShowOnPageLoad = true;
            //  PopupControlEmitir.Modal = true;
            EmitirSim();
        }

        protected void btnEmitirTermo_Click(object sender, EventArgs e)
        {
            EmitirTermo();
        }

        protected void btnSimEmitir_Click(object sender, EventArgs e)
        {
            EmitirSim();
        }

        private void EmitirSim()
        {
            PopupControlEmitir.ShowOnPageLoad = false;
            PopupControlEmitir.Dispose();

            try
            {
                EmitirParcela();
                IList<ViParcelaAbertaRefisCDL> listaParcela = Singleton<ViParcelaAbertaRefisBLL>.Instance.GetParcelaAbertaRefisPorParcelamento(SessionParcelamento.IdTributo, SessionParcelamento.Id);
                SessionParcela = listaParcela;
                CarregaInformacoes();
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                PopupControlSucesso.HeaderText = "ATENÇÃO";
                lbSucesso.Text = "Ocorreu um erro ao emitir a parcela. \n " + msg;
                PopupControlSucesso.ShowOnPageLoad = true;
                PopupControlSucesso.Modal = true;
            }
        }

        protected void btnNaoEmitir_Click(object sender, EventArgs e)
        {
            PopupControlEmitir.ShowOnPageLoad = false;
            PopupControlEmitir.Dispose();
        }

        public void EmitirParcela()
        {
            try
            {
                Session.Remove("LancamentoBoleto");
                Session.Remove("TributoBoleto");
                ViParcRefisAbertoPessoaCDL parcelamento = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.SelectByKey(UcSelecaoParcRefisAberto1.Selecionado);
                ViParcelaAbertaRefisCDL vparcela = Singleton<ViParcelaAbertaRefisBLL>.Instance.SelectByKey(UcSelecaoParcelaRefis1.Selecionado);
                ParcelaCDL parcela = Singleton<ParcelaBLL>.Instance.SelectByKey(vparcela.Id);

                LancamentoCDL Lanc = Singleton<ViParcelaAbertaRefisBLL>.Instance.GetLancamentoParcelamento(parcelamento.IdTributo, parcelamento.Id);
                TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(parcelamento.IdTributo);
                int tipoCarne = 0;
                if ((parcelamento.IdTributo == 16) || (parcelamento.IdTributo == 173))
                    tipoCarne = 4;
                else
                    tipoCarne = 3;
                                
                int idPessoa = 0;
                int idUsuario = 0;
                if (Session["USUARIO_PRACA"] != null)
                {
                    idUsuario = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
                    idPessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
                }
                if (Session["Contador"] != null)
                {
                    idPessoa = ((ViPessoaTodasCDL)Session["Contador"]).Id;
                }
                else
                    idPessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;//RENOVARWEB

                DocArrecadacaoCDL docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcelaRefis(                   
                   idPessoa,
                   vparcela.Id, parcelamento.IdTributo, tipoCarne,
                   UcSelecaoParcRefisAberto1.Selecionado, (SessionParcela.Count == 1),
                   idUsuario, DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

                if (docArrecadacao != null)
                {
                    /*para carregar logo do banco
                      caixa = Server.MapPath("~\\Images\\CEF.JPG");                     
                      hsbc = Server.MapPath("~\\Images\\LogoHSBC.bmp"); 
                     
                      string s = Server.MapPath("~\\Images\\CEF.JPG");

                      System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                      BinaryReader sr = new BinaryReader(fs);
                      byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));                      
                     */
                    string s = Server.MapPath("~\\Images\\CEF.JPG");

                    System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                    BinaryReader sr = new BinaryReader(fs);
                    byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                    Session["ImagemBoleto"] = logo;
                    Session["LancamentoBoleto"] = Lanc;
                    Session["TributoBoleto"] = tributo;
                    Session["DocBoleto"] = docArrecadacao;
                    Session["ParcelamentoBoleto"] = parcelamento;
                    Session["ParcelaSelecionada"] = parcela;
                    /*     ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(tributo, DateTime.Now.Year);
                         BoletoCDL boleto = Singleton<BoletoBLL>.Instance.AddBoleto(pessoa, tributo, docArrecadacao, paransBanco);
                         StringBuilder boletoHTML = new StringBuilder();
                         HTMLBoleto geraBoleto = new HTMLBoleto();
                         geraBoleto.ImagesFolder = "../../../Images/CodigoDeBarras";
                         geraBoleto.MontaInicioArquivo(boletoHTML);
                         geraBoleto.AddBoleto(boleto, boletoHTML);
                         HTMLBoletoSession = boletoHTML.ToString();

                         ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Visa/Publico/ImpressaoBoleto.aspx');", true);
                         */
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Siatu/Boleto.aspx');", true);
                }
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public void EmitirTermo()
        {
            try
            {
                ViParcRefisAbertoPessoaCDL parcelamento = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.SelectByKey(UcSelecaoParcRefisAberto1.Selecionado);

                if (parcelamento != null)
                {
                    if (parcelamento.QtdParcelas > 1)
                    {
                        string NomeUsuario = null;
                        if (Session["USUARIO_PRACA"] != null)
                        {
                            NomeUsuario = ((SisUsuarioCDL)Session["USUARIO_PRACA"]).Nome;
                        }
                        else
                        {
                            if (Session["Contador"] != null)
                            {
                                // idUsuarioLogado = ((ViPessoaTodasCDL)Session["Contador"]).Id;
                                NomeUsuario = ((ViPessoaTodasCDL)Session["Contador"]).Nome;
                            }
                            else
                            {
                                if (pessoa != null)
                                {
                                    //idUsuarioLogado = pessoa.Id;
                                    NomeUsuario = pessoa.Nome;
                                }
                            }
                        }
                        IList<LancamentoCDL> listaLanc = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.RetornaLancamentosDoParcelamento(parcelamento.Id, parcelamento.IdTributo);
                        IList<LancamentoComponenteCDL> listaComp = new List<LancamentoComponenteCDL>();
                        foreach (var item in listaLanc)
                        {
                            IList<LancamentoComponenteCDL> componente = Singleton<LancamentoComponenteBLL>.Instance.VerificaComponenteLancProgem(item.Id, 4239);
                            if (componente.Count > 0)
                            {
                                listaComp.Add(componente[0]);
                            }
                        }

                        Session["SessionListaComponente"] = listaComp;
                        Session["UsuarioEmissaoTermo"] = NomeUsuario;
                        Session["TermoBoleto"] = parcelamento;

                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Siatu/TermoConfissaoRefis.aspx');", true);
                    }
                }
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        protected void btnOkSucesso_Click(object sender, EventArgs e)
        {
            PopupControlSucesso.ShowOnPageLoad = false;
            PopupControlSucesso.Dispose();
        }
    }
}
