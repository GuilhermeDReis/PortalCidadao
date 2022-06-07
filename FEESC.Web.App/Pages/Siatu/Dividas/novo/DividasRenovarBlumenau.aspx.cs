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
using DevExpress.Web;

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasRenovarBlumenau : System.Web.UI.Page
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
                Response.Redirect("~/Default.aspx");
            if (!IsPostBack)
            {
                /*  if (((idUsuarioLogado == 110356) || (idUsuarioLogado == 127)))//EDSON LUIS FRANCES - CESAR
                  {
                      MultiView1.ActiveViewIndex = 1;
                  }
                  else*/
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
            gvSelecao.Columns[0].Visible = true;
            gvSelecao.SettingsBehavior.AllowSelectSingleRowOnly = true;


            gvSelecao.DataSource = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.GetParcelamentosAbertoPorPessoa(pessoa.Id);
            gvSelecao.DataBind();

        }

        private void atualizarParcelas()
        {
            gridParcelas.SettingsBehavior.AllowSelectSingleRowOnly = true;

            var id = gvSelecao.GetSelectedFieldValues("Id");
            if (id.Count > 0)
            {
                int idLancamentoSelecionado = Convert.ToInt32(id[0]);
                ViParcRefisAbertoPessoaCDL parcelamento = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.SelectByKey(idLancamentoSelecionado);
                SessionParcelamento = parcelamento;
                ASPxButton1.Visible = false;

                ASPxButton1.Visible = parcelamento.QtdParcelas > 1;
                Singleton<LancamentoBLL>.Instance.AtualizaParcelaComSelic(parcelamento.Id, parcelamento.IdTributo);
                IList<ViParcelaAbertaRefisCDL> listaParcela = Singleton<ViParcelaAbertaRefisBLL>.Instance.GetParcelaAbertaRefisPorParcelamento(parcelamento.IdTributo, parcelamento.Id);
                SessionParcela = listaParcela;

                gridParcelas.DataSource = listaParcela;
                gridParcelas.DataBind();
            }
            else
            {
                SessionParcela = null;
                gridParcelas.DataSource = null;
                gridParcelas.DataBind();
            }
            //divParc.Visible = SessionParcela.Count > 0;
        }


        public bool EmitirParcela()
        {
            try
            {
                var idsParcelas = gridParcelas.GetSelectedFieldValues("Id");

                var id = gvSelecao.GetSelectedFieldValues("Id");
                int idLancamentoSelecionado = Convert.ToInt32(id[0]);
                Session.Remove("LancamentoBoleto");
                Session.Remove("TributoBoleto");
                ViParcRefisAbertoPessoaCDL parcelamento = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.SelectByKey(idLancamentoSelecionado);
                ViParcelaAbertaRefisCDL vparcela = Singleton<ViParcelaAbertaRefisBLL>.Instance.SelectByKey(idsParcelas[0]);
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
                   idLancamentoSelecionado, (SessionParcela.Count == 1),
                   idUsuario, DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

                if (docArrecadacao != null)
                {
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
                    ASPxWebControl.RedirectOnCallback("../../../../Pages/Siatu/Boleto.aspx");
                }

                return true;
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public bool EmitirTermo()
        {
            try
            {
                var id = gvSelecao.GetSelectedFieldValues("Id");
                int idLancamentoSelecionado = Convert.ToInt32(id[0]);

                ViParcRefisAbertoPessoaCDL parcelamento = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.SelectByKey(idLancamentoSelecionado);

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

                        ASPxWebControl.RedirectOnCallback("../../../../Pages/Siatu/TermoConfissaoRefis.aspx");
                    }
                }
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
            return true;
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

        protected void callbackEmitir_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            e.Result = EmitirParcela().ToString();
        }


        protected void callbackEmitirTermo_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            e.Result = EmitirTermo().ToString();
        }
    }
}
