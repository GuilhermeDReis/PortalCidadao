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

namespace FEESC.Web.App.Pages.Siatu.Mobiliario
{
    public partial class Refis2013 : System.Web.UI.Page
    {
        private ViPessoaTodasCDL pessoa;

        public double TotalSubtotal
        {
            set
            {
                ViewState["TotalSubtotal"] = value;
            }
            get
            {
                if (ViewState["TotalSubtotal"] == null)
                    ViewState["TotalSubtotal"] = 0.0;
                return (double)ViewState["TotalSubtotal"];
            }
        }

        public double TotalSaldoDevedor
        {
            set
            {
                ViewState["TotalSaldoDevedor"] = value;
            }
            get
            {
                if (ViewState["TotalSaldoDevedor"] == null)
                    ViewState["TotalSaldoDevedor"] = 0.0;
                return (double)ViewState["TotalSaldoDevedor"];
            }
        }

        public double Abatimento
        {
            set
            {
                ViewState["Abatimento"] = value;
            }
            get
            {
                if (ViewState["Abatimento"] == null)
                    ViewState["Abatimento"] = 0.0;
                return (double)ViewState["Abatimento"];
            }
        }

        public bool EhSimulacao
        {
            set
            {
                ViewState["EhSimulacao"] = value;
            }
            get
            {
                if (ViewState["EhSimulacao"] == null)
                    ViewState["EhSimulacao"] = false;
                return (bool)ViewState["EhSimulacao"];
            }
        }

        public double TotalPago
        {
            set
            {
                ViewState["TotalPago"] = value;
            }
            get
            {
                if (ViewState["TotalPago"] == null)
                    ViewState["TotalPago"] = 0.0;
                return (double)ViewState["TotalPago"];
            }
        }

        public double TotalReducao
        {
            set
            {
                ViewState["TotalReducao"] = value;
            }
            get
            {
                if (ViewState["TotalReducao"] == null)
                    ViewState["TotalReducao"] = 0.0;
                return (double)ViewState["TotalReducao"];
            }
        }

        public double TotalJurosMulta
        {
            set
            {
                ViewState["TotalJurosMulta"] = value;
            }
            get
            {
                if (ViewState["TotalJurosMulta"] == null)
                    ViewState["TotalJurosMulta"] = 0.0;
                return (double)ViewState["TotalJurosMulta"];
            }
        }
        private IList<ViLancamentoDaAbertoPessoaCDL> SessionLancDA
        {
            get
            {
                if (Session["SessionLancDA"] == null)
                    Session["SessionLancDA"] = new List<ViLancamentoDaAbertoPessoaCDL>();
                return (IList<ViLancamentoDaAbertoPessoaCDL>)Session["SessionLancDA"];
            }

            set
            {
                Session["SessionLancDA"] = value;
            }
        }

        private IList<LancamentoComponenteCDL> SessionListaComponente
        {
            get
            {
                if (Session["SessionListaComponente"] == null)
                    Session["SessionListaComponente"] = new List<LancamentoComponenteCDL>();
                return (IList<LancamentoComponenteCDL>)Session["SessionListaComponente"];
            }

            set
            {
                Session["SessionListaComponente"] = value;
            }
        }


        private IList<ViParcelamentosAbertoPessoaCDL> SessionParcelamentosAbertoPessoa
        {
            get
            {
                if (Session["SessionParcelamentosAbertoPessoa"] == null)
                    Session["SessionParcelamentosAbertoPessoa"] = new List<ViParcelamentosAbertoPessoaCDL>();
                return (IList<ViParcelamentosAbertoPessoaCDL>)Session["SessionParcelamentosAbertoPessoa"];
            }

            set
            {
                Session["SessionParcelamentosAbertoPessoa"] = value;
            }
        }

        private IList<ParcelaCDL> SessionParcela
        {
            get
            {
                if (Session["SessionParcela"] == null)
                    Session["SessionParcela"] = new List<ParcelaCDL>();
                return (IList<ParcelaCDL>)Session["SessionParcela"];
            }

            set
            {
                Session["SessionParcela"] = value;
            }
        }

        private IList<TributoCDL> SessionTributo
        {
            get
            {
                if (Session["SessionTributo"] == null)
                    Session["SessionTributo"] = new List<TributoCDL>();
                return (IList<TributoCDL>)Session["SessionTributo"];
            }

            set
            {
                Session["SessionTributo"] = value;
            }
        }

        private IList<int> SessionListaLancAjuizados
        {
            get
            {
                if (Session["SessionListaLancAjuizados"] == null)
                    Session["SessionListaLancAjuizados"] = new List<int>();
                return (IList<int>)Session["SessionListaLancAjuizados"];
            }

            set
            {
                Session["SessionListaLancAjuizados"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            int idUsuarioLogado = 0;
            if (pessoa == null)
                Response.Redirect("~/PageLogin.aspx");
            if (!IsPostBack)
            {
                if (Session["USUARIO_PRACA"] != null)
                {
                    idUsuarioLogado = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
                }
                //REFISBLU-2013 01/04/2013 até 29/05/2013
                if (((idUsuarioLogado == 110356) || (idUsuarioLogado == 127) || (idUsuarioLogado == 102916) || (idUsuarioLogado == 89)))//EDSON LUIS FRANCES - CESAR - ALBIO
                //if (((pessoa.Tipo == "PJ") || (pessoa.Tipo == "PJC")) && ((idUsuarioLogado == 110356) || (idUsuarioLogado == 127)))//EDSON LUIS FRANCES - CESAR
                //if (((pessoa.Tipo == "PJ") || (pessoa.Tipo == "PJC")) &&(DateTime.Today.Date >= DateTime.Parse("30/03/2013")) && (DateTime.Today.Date < DateTime.Parse("29/06/2013")))
                {
                    MultiView1.ActiveViewIndex = 1;
                }
                else
                    MultiView1.ActiveViewIndex = 0;

                Session.Remove("SessionLancDA");
                Session.Remove("SessionParcela");
                Session.Remove("SessionParcelamentosAbertoPessoa");
                Session.Remove("SessionTributo");
                Session.Remove("SessionListaComponente");
                RemoveSessionSimulacao();
            }
            if ((MultiView1.ActiveViewIndex == 1) || (MultiView1.ActiveViewIndex == 2))
                CarregaInformacoes();
        }
        private void CarregaInformacoes()
        {
            int idUsuarioLogado = 0;
            if (Session["USUARIO_PRACA"] != null)
            {
                idUsuarioLogado = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
            }
            txtAbatimento.Visible = false;
            lbAbatimento.Visible = false;

            bool ok = (Singleton<LancamentoBLL>.Instance.LiberaCampoAbatimento(idUsuarioLogado)) > 0;
            if (ok)
            {
                txtAbatimento.Visible = true;
                lbAbatimento.Visible = true;
            }

            UcSelecaoLancamentosDA1.VerificaMarcados();
            //if ((SessionListaLancAjuizados.Count == 0) && (EhSimulacao == false))
            // {
            //UcSelecaoLancamentosDA1.LimpaListaLancamentosAjuizados();
            //     SessionListaLancAjuizados = UcSelecaoLancamentosDA1.GetLancamentosComHonorarios();
            // }

            if (SessionParcelamentosAbertoPessoa.Count == 0)
                SessionParcelamentosAbertoPessoa = Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.GetParcelamentosAbertoPorPessoa(pessoa.Id);
            UcSelecaoParcelamentosDA1.ListaEntrada = SessionParcelamentosAbertoPessoa;
            UcSelecaoParcelamentosDA1.Processamento();
            UcSelecaoParcelamentosDA1.Visible = UcSelecaoParcelamentosDA1.ListaEntrada.Count > 0;
            lbIncluirPrograma.Visible = UcSelecaoParcelamentosDA1.ListaEntrada.Count > 0;
            btnMigrar.Visible = UcSelecaoParcelamentosDA1.ListaEntrada.Count > 0;
            UcSelecaoParcelamentosDA1.DelegateIndexChange += IndexChangeSelecaoParcelamento;
            UcSelecaoParcelamentosDA1.MultiSelecao = true;

            if (SessionTributo.Count == 0)
                SessionTributo = Singleton<ViLancamentoDaAbertoPessoaBLL>.Instance.GetTributosLancamentosDAPorPessoa(pessoa.Id);
            UcSelecaoTributo1.ListaEntrada = SessionTributo;
            UcSelecaoTributo1.MultiSelecao = false;
            UcSelecaoTributo1.Processamento();
            UcSelecaoTributo1.Visible = UcSelecaoTributo1.ListaEntrada.Count > 0;
            lbTributo.Visible = UcSelecaoTributo1.ListaEntrada.Count > 0;

            UcSelecaoTributo1.DelegateIndexChange += IndexChangeSelecaoTributo;
            UcSelecaoLancamentosDA1.DelegateIndexChange += IndexChangeSelecaoLancamento;
            UcSelecaoLancamentosDA1.MultiSelecao = true;

            UcSelecaoLancamentosDA1.ListaEntrada = SessionLancDA;
            UcSelecaoParcela1.ListaEntrada = SessionParcela;

            UcSelecaoLancamentosDA1.Visible = SessionLancDA.Count > 0;
            btnMarcarTodos.Visible = SessionLancDA.Count > 0;
            btnDesmarcarTodos.Visible = SessionLancDA.Count > 0;
            btnParcelar.Visible = SessionLancDA.Count > 0;
            UcSelecaoParcela1.SomenteLeitura = true;
            UpdatePanel1.Focus();

            lbLanc.Visible = ((UcSelecaoTributo1.ListaEntrada.Count == 0) && (UcSelecaoParcelamentosDA1.ListaEntrada.Count == 0));
        }

        private void IndexChangeSelecaoTributo()
        {
            UcSelecaoLancamentosDA1.LimpaListaLancamentosAjuizados();
            SessionListaLancAjuizados.Clear();
            IList<ViLancamentoDaAbertoPessoaCDL> listaLancDa = Singleton<ViLancamentoDaAbertoPessoaBLL>.Instance.GetLancamentosDAPorPessoa(pessoa.Id);
            SessionLancDA = (listaLancDa as List<ViLancamentoDaAbertoPessoaCDL>).FindAll(x => x.IdTributo == UcSelecaoTributo1.Selecionado).ToList<ViLancamentoDaAbertoPessoaCDL>();
            UcSelecaoLancamentosDA1.ListaEntrada = SessionLancDA;
            UcSelecaoLancamentosDA1.Processamento(UcSelecaoTributo1.Selecionado);
            UcSelecaoLancamentosDA1.Visible = SessionLancDA.Count > 0;
            if (SessionLancDA.Count > 0)
                SessionListaLancAjuizados = UcSelecaoLancamentosDA1.GetLancamentosComHonorarios();
            else
                UcSelecaoLancamentosDA1.LimpaListaLancamentosAjuizados();
            lbValorMinimo.Visible = SessionLancDA.Count > 0;
            //UcSelecaoLancamentosDA1.GridUnSelectAll();
            UcSelecaoLancamentosDA1.GridSelectAll();
            //SessionListaLancAjuizados = UcSelecaoLancamentosDA1.GetLancamentosComHonorarios();
            IndexChangeSelecaoLancamento();
            btnMarcarTodos.Visible = UcSelecaoLancamentosDA1.Visible;
            btnDesmarcarTodos.Visible = UcSelecaoLancamentosDA1.Visible;
            btnParcelar.Visible = UcSelecaoLancamentosDA1.Visible;
            divParc.Visible = false;//UcSelecaoLancamentosDA1.Visible;
        }

        private void IndexChangeSelecaoLancamento()
        {
            Session.Remove("SessionListaComponente");
            //AtualizarInformacoesParcelamento(1);
            divParc.Visible = false;// UcSelecaoLancamentosDA1.Visible;
            btnParcelar.Enabled = true;// (TotalSaldoDevedor + (TotalSaldoDevedor * 0.01)) >= 150.00;
        }

        public void AtualizarInformacoesParcelamento(int QtdParcela)
        {
            TotalSubtotal = 0.0;
            TotalSaldoDevedor = 0.0;
            TotalPago = 0.0;
            TotalReducao = 0.0;
            TotalJurosMulta = 0.0;
            double APrincipal = 0.0;
            double AMultas = 0.0;
            double AJuros = 0.0;
            double ACorrecao = 0.0;
            double ASubTotal = 0.0;
            double ATotalJaPago = 0.0;
            double AMultaInfracao = 0.0;
            double AJurosFiscais = 0.0;
            double AReducaoMulta = 0.0;
            double AReducaoJuros = 0.0;
            double APercentReducao = 0.0;
            double AJurosMulta = 0.0;
            double AAliquota = 0.0;
            double ADevedor = 0.0;
            double ASUMCorrecao = 0.0;
            double ASUMTotalJaPago = 0.0;
            double ASUMReducaoMulta = 0.0;
            double ASUMReducaoJuros = 0.0;
            double ASUMJurosMulta = 0.0;
            double ASUMDevedor = 0.0;
            double ASUMSubTotal = 0.0;
            double AHonorarios = 0.0;
            double ASUMHonorarios = 0.0;
            Session.Remove("SessionListaComponente");
            if (Session["LancSelecionados"] != null)
            {
                IList<ViLancamentoDaAbertoPessoaCDL> ListaLanc = (IList<ViLancamentoDaAbertoPessoaCDL>)Session["LancSelecionados"];
                //Singleton<ViLancamentoDaAbertoPessoaBLL>.Instance.InstanciaListaPorId(UcSelecaoLancamentosDA1.Selecionados);
                if (ListaLanc != null)
                {
                    if (txtVenc1Parcela.Text == "")
                    {
                        // if (QtdParcela > 1)
                        //     txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Today).ToString("dd/MM/yyyy");
                        // else
                        txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.PrevDiaUtil(DateTime.Parse(txtDataParcelamento.Text).AddMonths(1)).ToString("dd/MM/yyyy");
                    }
                    //ID_TRIBUTO = 266 - REFIS
                    APercentReducao = Singleton<DocArrecadacaoBLL>.Instance.GetReducaoJurosMulta(QtdParcela, 266);
                    foreach (var item in ListaLanc)
                    {
                        // APercentReducao = GetReducaoJurosMulta(QtdParcela);
                        if ((item.IdTributo == 16) || (item.IdTributo == 173))
                            Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.AtualizaFichaHomologado(item.Id, txtDataParcelamento.Text);
                        else
                            Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.AtualizaFichaHomologado(item.Id, txtVenc1Parcela.Text);
                        // String sQuery = @"select t.PRINCIPAL,t.PRINCIPAL_ATUALIZADO,t.JUROS,t.MULTA,t.SUBTOTAL,t.DESCONTO,t.TOTAL," +
                        //                  " t.JUROS_FISCAIS,t.CORRECAO,t.MULTA_INFRACAO,t.VALOR_PAGO,t.ID_LANCAMENTO,t.ALIQUOTA" +
                        //                  " from TABLE(siatublu.pk_lanc_saldo.fc_retorna_valores_da(" + item.Id.ToString() + "," + item.IdTributo.ToString() + "," + "'" + DateTime.Today.ToString("dd/MM/yyyy") + "'" + ")) T";

                        RetornaValoresDA valoresDa = new RetornaValoresDA();
                        valoresDa.CarregaValoresDaPorLancamento(item.Id, item.IdTributo, txtDataParcelamento.Text);//DateTime.Today.ToString("dd/MM/yyyy"));

                        // foreach (DataRow reg in tb.Rows)
                        //  {
                        ACorrecao = valoresDa.Correcao;// Convert.ToDouble(reg["CORRECAO"]);
                        APrincipal = valoresDa.Principal; //Convert.ToDouble(reg["PRINCIPAL"]);
                        AMultas = valoresDa.Multa;// Convert.ToDouble(reg["MULTA"]);
                        AJuros = valoresDa.Juros; //Convert.ToDouble(reg["JUROS"]);

                        ASubTotal = APrincipal + ACorrecao + AJuros + AMultas;

                        ATotalJaPago = valoresDa.ValorPago;// Convert.ToDouble(reg["VALOR_PAGO"]);
                        AMultaInfracao = valoresDa.MultaInfracao;// Convert.ToDouble(reg["MULTA_INFRACAO"]);
                        AJurosFiscais = valoresDa.JurosFiscais;// Convert.ToDouble(reg["JUROS_FISCAIS"]);
                        AAliquota = valoresDa.Aliquota;// Convert.ToDouble(reg["ALIQUOTA"]);
                        //  }

                        if ((item.IdTributo == 19) || (item.IdTributo == 16) || (item.IdTributo == 173))
                        {
                            /*  if (txtVenc1Parcela.Text == "")
                              {
                                  if (QtdParcela > 1)
                                      txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Today).ToString("dd/MM/yyyy");
                                  else
                                      txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Today.AddMonths(1)).ToString("dd/MM/yyyy");
                              }
                              //Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.AtualizaFichaHomologado(item.Id, txtVenc1Parcela.Text);

                              /*   String sQuery = @"select t.PRINCIPAL,t.PRINCIPAL_ATUALIZADO,t.JUROS,t.MULTA,t.SUBTOTAL,t.DESCONTO,t.TOTAL," +
                                    " t.JUROS_FISCAIS,t.CORRECAO,t.MULTA_INFRACAO,t.VALOR_PAGO,t.ID_LANCAMENTO,t.ALIQUOTA" +
                                    " from TABLE(siatublu.pk_lanc_saldo.fc_retorna_valores_da(" + item.Id.ToString() + "," + item.IdTributo + "," + txtVenc1Parcela.Text + ")) T";

                                 BancoDados bd = new BancoDados(BancoDados.STR_CONEXAO_FEESC);
                                 DataTable tb = bd.GetDataTable(sQuery);

                                 foreach (DataRow reg in tb.Rows)
                                 {
                                     ACorrecao = Convert.ToDouble(reg["CORRECAO"]);
                                     APrincipal = Convert.ToDouble(reg["PRINCIPAL"]);
                                     AMultas = Convert.ToDouble(reg["MULTA"]);
                                     AJuros = Convert.ToDouble(reg["JUROS"]);

                                     ASubTotal = APrincipal + ACorrecao + AJuros + AMultas;

                                     ATotalJaPago = Convert.ToDouble(reg["VALOR_PAGO"]);
                                     AMultaInfracao = Convert.ToDouble(reg["MULTA_INFRACAO"]);
                                     AJurosFiscais = Convert.ToDouble(reg["JUROS_FISCAIS"]);
                                     AAliquota = Convert.ToDouble(reg["ALIQUOTA"]);
                                 }*/

                            ASubTotal = ASubTotal + AMultaInfracao + AJurosFiscais;

                            // multas - (proporcao multas * valor pago)
                            AMultas = AMultas - ((AMultas / ASubTotal) * ATotalJaPago);
                            AMultaInfracao = AMultaInfracao - ((AMultaInfracao / ASubTotal) * ATotalJaPago);

                            // juros - (proporcao juros * valor pago)
                            AJuros = AJuros - ((AJuros / ASubTotal) * ATotalJaPago);
                            AJurosFiscais = AJurosFiscais - ((AJurosFiscais / ASubTotal) * ATotalJaPago);

                            AReducaoMulta = APercentReducao * (AMultas + AMultaInfracao); // total pago multas
                            // if (QtdParcela == 1)
                            //     APercentReducao = 0.95;
                            AReducaoJuros = APercentReducao * (AJuros + AJurosFiscais);

                            if (AMultaInfracao > 0)
                                AJurosMulta = AMultaInfracao * AAliquota;
                        }
                        else
                        {
                            ACorrecao = 0;

                            /*  APrincipal = item.ValorPrincipalAtualizado;
                              AMultas = item.Multa;
                              AJuros = item.Juros;*/
                            ASubTotal = APrincipal + ACorrecao + AJuros + AMultas;
                            //ATotalJaPago = item.ValorPago;

                            AReducaoMulta = AMultas * APercentReducao;
                            // if (QtdParcela == 1)
                            //       APercentReducao = 0.95;
                            AReducaoJuros = AJuros * APercentReducao;
                        }
                        ADevedor = ASubTotal - AReducaoMulta - AReducaoJuros - ATotalJaPago;

                        AHonorarios = AdicionaHonorarios(ADevedor, item.Id);
                        if (AHonorarios > 0)
                        {
                            double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
                            LancamentoComponenteCDL componente = new LancamentoComponenteCDL();
                            componente.IdLancamento = item.Id;
                            componente.Valor = Math.Round(AHonorarios / u, 6);
                            componente.Percentual = 2;
                            ReceitaContaCDL receitaConta = Singleton<ReceitaContaBLL>.Instance.RetornaReceitaContaProgem(DateTime.Today.Year);
                            componente.Descricao = receitaConta.Descricao;
                            componente.IdReceitaConta = receitaConta.Id;

                            SessionListaComponente.Add(componente);
                        }
                        ADevedor += AHonorarios;

                        ASUMCorrecao += ACorrecao;
                        ASUMTotalJaPago += ATotalJaPago;
                        ASUMReducaoMulta += AReducaoMulta;
                        ASUMReducaoJuros += AReducaoJuros;
                        ASUMJurosMulta += AJurosMulta;
                        ASUMDevedor += ADevedor;
                        ASUMSubTotal += ASubTotal;
                        ASUMHonorarios += AHonorarios;
                    }
                }
            }

            TotalSubtotal = ASUMSubTotal;
            TotalSaldoDevedor = ASUMDevedor - Abatimento;
            TotalPago = ASUMTotalJaPago;
            TotalReducao = ASUMReducaoMulta + ASUMReducaoJuros;
            TotalJurosMulta = ASUMJurosMulta;

            txtSubTotal.Text = TotalSubtotal.ToString("c");
            txtValorPago.Text = TotalPago.ToString("c");
            txtRedJurosMulta.Text = TotalReducao.ToString("c");
            txtJurosMulta.Text = TotalJurosMulta.ToString("c");
            txtSaldoDevedor.Text = TotalSaldoDevedor.ToString("c");
            Session["VlrDescMulta"] = ASUMReducaoMulta;
            Session["VlrDescJuros"] = ASUMReducaoJuros;
            Session["VlrTotalDevedor"] = TotalSubtotal;

            txtSubtotal1.Text = TotalSubtotal.ToString("c");
            txtValorPago1.Text = TotalPago.ToString("c");
            txtRedJurosMulta1.Text = TotalReducao.ToString("c");
            txtJurosMulta1.Text = TotalJurosMulta.ToString("c");
            txtSaldoDevedor1.Text = TotalSaldoDevedor.ToString("c");
            txtHonorarios.Text = ASUMHonorarios.ToString("c");
        }

        private double AdicionaHonorarios(double saldoDevedor, int idLancamento)
        {
            double valorAlterado = 0.0;
            int id = ((List<int>)SessionListaLancAjuizados).Find(x => x == idLancamento);
            if (id > 0)
                valorAlterado = (saldoDevedor * 0.02);

            /* foreach (int id in SessionListaLancAjuizados)
             {
                 if (idLancamento == id)
                 {
                     valorAlterado = (saldoDevedor * 0.02);
                     break;
                 }
             }*/
            return Math.Round(valorAlterado, 2);
        }

        private void IndexChangeSelecaoParcelamento()
        {
            btnMigrar.Enabled = UcSelecaoParcelamentosDA1.Selecionados.Count > 0;
        }

        protected void btnMarcarTodos_Click(object sender, EventArgs e)
        {
            UcSelecaoLancamentosDA1.GridSelectAll();
            IndexChangeSelecaoLancamento();
        }

        protected void btnDesmarcarTodos_Click(object sender, EventArgs e)
        {
            UcSelecaoLancamentosDA1.GridUnSelectAll();
            IndexChangeSelecaoLancamento();
        }

        protected void btnParcelar_Click(object sender, EventArgs e)
        {
            Session["LancSelecionados"] = null;
            UcSelecaoLancamentosDA1.GetItensSelecionados();
            if (UcSelecaoLancamentosDA1.Selecionados.Count > 0)
            {
                RemoveSessionSimulacao();
                CalculaValorComAbatimento();
                //btnSimulacao.Visible = ((UcSelecaoTributo1.Selecionado != 16) && (UcSelecaoTributo1.Selecionado != 19) && (UcSelecaoTributo1.Selecionado != 173));
                Session["LancSelecionados"] = Singleton<ViLancamentoDaAbertoPessoaBLL>.Instance.InstanciaListaPorId(UcSelecaoLancamentosDA1.Selecionados);
                SessionListaLancAjuizados = UcSelecaoLancamentosDA1.GetListaAjuizadosAtualizado();
                //EhSimulacao = true;
                //txtVenc1Parcela.Text = DateTime.Today.ToString("dd/MM/yyyy");
                txtDataParcelamento.Text = DateTime.Today.ToString("dd/MM/yyyy");
                txtQtdParcelas.Text = "1";
                AtualizarInformacoesParcelamento(1);
                GetListaParcelas(1);
                btnSimulacao.Enabled = true;
                btnEfetuarParcelamento.Enabled = true;
                MultiView1.ActiveViewIndex = 2;
            }
        }

        private bool GetListaParcelas(int qtdParcelas)
        {
            UcSelecaoParcela1.ListaEntrada = GerarParcelas(qtdParcelas);
            UcSelecaoParcela1.Processamento();
            UcSelecaoParcela1.Visible = UcSelecaoParcela1.ListaEntrada.Count > 0;
            return UcSelecaoParcela1.ListaEntrada.Count > 0;
        }

        private IList<ParcelaCDL> GerarParcelas(int qtdParcela)
        {
            IList<ParcelaCDL> ListaParcelas = new List<ParcelaCDL>();
            //  if (qtdParcela > 1)
            //     txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Today).ToString("dd/MM/yyyy");
            // else
            txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.PrevDiaUtil(DateTime.Parse(txtDataParcelamento.Text).AddMonths(1)).ToString("dd/MM/yyyy");
            Session["dataVenc1Parcela"] = DateTime.Parse(txtVenc1Parcela.Text);
            double SumParcela = 0.0;
            for (int i = 1; i <= qtdParcela; i++)
            {
                ParcelaCDL parcela = new ParcelaCDL();
                parcela.NroParcela = i;
                parcela.ValorParcela = Math.Round((TotalSaldoDevedor / qtdParcela), 2);
                parcela.TipoParcela = 2;
                if (i == 1)
                    parcela.DataVencimento = DateTime.Parse(txtVenc1Parcela.Text);
                else
                {
                    if (i == 2)
                        parcela.ValorParcela = parcela.ValorParcela + (parcela.ValorParcela * 0.01);
                    parcela.DataVencimento = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Parse(txtVenc1Parcela.Text).AddMonths(i - 1));
                }
                ListaParcelas.Add(parcela);
                SumParcela += parcela.ValorParcela;
            }
            lbTotalParcelamento.Text = "Total " + SumParcela.ToString("c");
            SessionParcela = ListaParcelas;
            Session["VlrTotalParcelado"] = SumParcela;
            Session["ListaParcela"] = ListaParcelas;
            Session["VlrAmortizacao"] = ListaParcelas[0].ValorParcela;
            return ListaParcelas;
        }

        private int GetQtdCorretaParcela()
        {
            double ValorParcela = 0.0;
            double ValorMin = 150;
            if ((pessoa.Tipo == "PF") || (pessoa.Tipo == "PFC"))
            {
                ValorMin = 30;
            }
            int qtdParcela = 0;
            for (int i = 1; i <= int.Parse(txtQtdParcelas.Text); i++)
            {
                ValorParcela = (TotalSaldoDevedor / i);
                //ValorParcela = ValorParcela +(ValorParcela * 0.01);
                qtdParcela = i;
                if (ValorParcela == ValorMin)
                    break;
                else if (ValorParcela < ValorMin)
                {
                    qtdParcela--;
                    break;
                }
            }
            if (qtdParcela == 0)
                qtdParcela = 1;
            return qtdParcela;
        }

        private bool ValidaParcela(int qtdParcela)
        {
            double ValorMin = 150;
            if ((pessoa.Tipo == "PF") || (pessoa.Tipo == "PFC"))
            {
                ValorMin = 30;
            }

            bool ok = false;
            if (qtdParcela == 1)
            {
                ok = true;
            }
            else
            {
                double ValorParcela = 0.0;
                ValorParcela = Math.Round((TotalSaldoDevedor / qtdParcela), 2);
                //ValorParcela = ValorParcela + (ValorParcela * 0.01);
                ok = ValorParcela >= ValorMin;
            }
            return ok;
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            voltar();
        }

        private void voltar()
        {
            //EhSimulacao = false;
            btnSimulacao.Enabled = false;
            txtQtdParcelas.Text = "1";
            MultiView1.ActiveViewIndex = 1;
            Session.Remove("SessionParcela");
            CarregaInformacoes();
            Abatimento = 0.0;
            txtAbatimento.Text = "0,00";
            //Session.Remove("SessionListaComponente");
            // AtualizarInformacoesParcelamento(1);
        }

        protected void btnEfetuarParcelamento_Click(object sender, EventArgs e)
        {
            /*if (AtualizaParcela())
            {*/
            PopupControlParcelar.HeaderText = "Confirmação";
            lbMsgParcelar.Text = "Deseja realmente parcelar?";
            PopupControlParcelar.ShowOnPageLoad = true;
            PopupControlParcelar.Modal = true;
            /*  }
              else
              {
                  PopupControl2.HeaderText = "ATENÇÃO";
                  lbErroData.Text = "Verificar dados do parcelamento.";
                  PopupControl2.ShowOnPageLoad = true;
                  PopupControl2.Modal = true;
              }*/
        }

        private bool Parcelamento()
        {
            ITransaction transc = Singleton<LancamentoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                int idUsuarioLogado = 0;
                string NomeUsuario = null;
                if (Session["USUARIO_PRACA"] != null)
                {
                    idUsuarioLogado = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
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
                IList<ViLancamentoDaAbertoPessoaCDL> ListaLanc = Singleton<ViLancamentoDaAbertoPessoaBLL>.Instance.InstanciaListaPorId(UcSelecaoLancamentosDA1.Selecionados);
                string lancs = null;
                foreach (var item in ListaLanc)
                {
                    if (lancs == null)
                        lancs = item.Id.ToString();
                    else
                        lancs += "," + item.Id.ToString();
                }

                IList<ParcelaCDL> ListaParcelas = (IList<ParcelaCDL>)SessionParcela;
                int qtdParcela = ListaParcelas.Count;

                String sQuery = @"SELECT C.ID_COBRANCA FROM siatublu.COBRANCA_LANCAMENTO CL, siatublu.COBRANCA C" +
                 " WHERE C.ID_COBRANCA = CL.ID_COBRANCA AND C.ID_COBRANCA_SITUACAO = 1" +
                 " AND CL.ID_LANCAMENTO IN (" + lancs + ")";

                BancoDados bd = new BancoDados(BancoDados.STR_CONEXAO_FEESC);
                DataTable tb = bd.GetDataTable(sQuery);

                int idCobranca = 0;
                if (tb != null)
                {
                    foreach (DataRow reg in tb.Rows)
                    {
                        idCobranca = Convert.ToInt32(reg["ID_COBRANCA"]);
                    }
                }

                /*gera parcelamento*/
                int idDaParcelamento = Singleton<LancamentoBLL>.Instance.GeraRefisParcelamento(qtdParcela,
                             TotalSaldoDevedor,
                             DateTime.Parse(txtVenc1Parcela.Text),
                             DateTime.Parse(txtDataParcelamento.Text),
                             pessoa.Id,
                             ListaLanc[0].IdTributo,
                             idUsuarioLogado,
                             NomeUsuario,
                             (double)Session["VlrDescJuros"],
                             (double)Session["VlrDescMulta"],
                             Abatimento,
                             idCobranca,
                             transc);

                double reducao = Singleton<DocArrecadacaoBLL>.Instance.GetReducaoJurosMulta(qtdParcela, 266);
                /*Verifica se o parcelamento foi gerado*/
                if (idDaParcelamento > 0)
                {
                    /*gera parc lanc*/
                    foreach (var item in ListaLanc)
                    {
                        double AMultaReduzida = item.Multa - (item.Multa * reducao);
                        double AValorTotal = 0.0;

                        if ((item.IdTributo == 16) || (item.IdTributo == 19) || (item.IdTributo == 173))
                            AValorTotal = item.ValorPrincipal + item.Correcao + item.Multa +
                                          item.Juros + item.MultaInfracao - item.ValorPago;
                        else
                            AValorTotal = item.ValorPrincipal + item.Multa + item.Juros;


                        double DebitoTotal = AValorTotal - (item.Multa * reducao);
                        Singleton<LancamentoBLL>.Instance.GeraParclancRefis(item.Id,
                            item.IdTributo,
                            idDaParcelamento,
                            item.Juros,
                            Math.Round(AMultaReduzida, 2),
                            item.ValorPrincipal,
                            Math.Round(DebitoTotal, 2),
                            Abatimento,
                            transc);
                    }

                    /*atualiza percentual do parcelamento */
                    Singleton<LancamentoBLL>.Instance.AtualizaPercentualParcRefis(idDaParcelamento, ListaLanc[0].IdTributo, transc);

                    /*insert na tabela parcela*/
                    double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
                    foreach (var item in ListaParcelas)
                    {
                        if ((ListaLanc[0].IdTributo == 16) || (ListaLanc[0].IdTributo == 173))
                            item.IdIssParcelamento = idDaParcelamento;
                        else
                            item.IdDaParcelamento = idDaParcelamento;

                        item.ValorParcela = Math.Round(item.ValorParcela / u, 6);

                        Singleton<ParcelaBLL>.Instance.Insert(item);
                        ParcelaOriginalRefis2013CDL parcOrg = new ParcelaOriginalRefis2013CDL();
                        parcOrg.Id = item.Id;
                        parcOrg.NroParcela = item.NroParcela;
                        parcOrg.DataVencimento = item.DataVencimento;
                        parcOrg.ValorParcelaOriginal = item.ValorParcela;
                        if ((ListaLanc[0].IdTributo == 16) || (ListaLanc[0].IdTributo == 173))
                            parcOrg.IdIssParcelamento = idDaParcelamento;
                        else
                            parcOrg.IdDaParcelamento = idDaParcelamento;
                        Singleton<ParcelaOriginalRefis2013BLL>.Instance.Insert(parcOrg);
                    }

                    if (SessionListaComponente.Count > 0)
                    {
                        foreach (var item in SessionListaComponente)
                        {
                            IList<LancamentoComponenteCDL> ListComp = Singleton<LancamentoComponenteBLL>.Instance.VerificaComponenteLancProgem(item.IdLancamento, item.IdReceitaConta);
                            if (ListComp.Count == 0)
                                Singleton<LancamentoComponenteBLL>.Instance.Insert(item);
                            Singleton<LancamentoBLL>.Instance.ClassContabilProgem(item.IdLancamento, item.IdReceitaConta, item.Valor, transc);
                        }
                    }

                    transc.Commit();
                    Session["IdParcelamentoGerado"] = idDaParcelamento;
                    return true;
                }
                else
                {
                    transc.Rollback();
                    PopupControlSucesso.ShowOnPageLoad = false;
                    PopupControlSucesso.Dispose();
                    return false;
                }
            }
            catch (Exception ex)
            {
                transc.Rollback();
                return false;
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        private void ValidaParcelamento()
        {
            try
            {
                PopupControlParcelar.ShowOnPageLoad = false;
                PopupControlParcelar.Dispose();

                PopupControl2.ShowOnPageLoad = false;
                PopupControl2.Dispose();

                /* if (AtualizaParcela())
                 {*/
                if (Parcelamento())
                {
                    PopupControlSucesso.HeaderText = "Informação";
                    lbSucesso.Text = "Parcelamento efetuado com sucesso!";
                    PopupControlSucesso.ShowOnPageLoad = true;
                    PopupControlSucesso.Modal = true;
                }
                else
                {
                    PopupControl2.HeaderText = "ATENÇÃO";
                    lbErroData.Text = "Verificar dados do parcelamento.";
                    PopupControl2.ShowOnPageLoad = true;
                    PopupControl2.Modal = true;
                }
                /* }
                 else
                 {
                     PopupControl2.HeaderText = "ATENÇÃO";
                     lbErroData.Text = "Verificar dados do parcelamento.";
                     PopupControl2.ShowOnPageLoad = true;
                     PopupControl2.Modal = true;
                 }*/
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                PopupControl2.HeaderText = "ATENÇÃO";
                lbErroData.Text = "Ocorreu um erro ao gravar as informações do parcelamento no banco de dados. \n " + msg;
                PopupControl2.ShowOnPageLoad = true;
                PopupControl2.Modal = true;
            }
        }

        protected void btnAtualizaParcela_Click(object sender, EventArgs e)
        {
            btnEfetuarParcelamento.Enabled = AtualizaParcela();
            btnSimulacao.Enabled = AtualizaParcela();
        }

        private bool AtualizaParcela()
        {
            bool ok = false;
            CalculaValorComAbatimento();
            // DateTime data;
            if ((txtQtdParcelas.Text == "") || (txtQtdParcelas.Text == "0"))
                txtQtdParcelas.Text = "1";

            if (int.Parse(txtQtdParcelas.Text) > 96)
                txtQtdParcelas.Text = "96";

            if (txtVenc1Parcela.Text == "")
            {
                // if (int.Parse(txtQtdParcelas.Text) > 1)
                //     txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Today).ToString("dd/MM/yyyy");
                // else
                txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.PrevDiaUtil(DateTime.Parse(txtDataParcelamento.Text).AddMonths(1)).ToString("dd/MM/yyyy");
            }

            /*  try
              {
                  data = DateTime.Parse(String.Format("{0:dd/MM/yyyy}", txtVenc1Parcela.Text));
                  txtVenc1Parcela.Text = data.ToString("dd/MM/yyyy");
              }
              catch
              {
                  txtVenc1Parcela.Text = DateTime.Today.ToString("dd/MM/yyyy");
              }*/

            /*if (DateTime.Parse(txtVenc1Parcela.Text) < DateTime.Today)
            {
                txtVenc1Parcela.Text = DateTime.Today.ToString("dd/MM/yyyy");
                PopupControl2.HeaderText = "Aviso";
                lbErroData.Text = "A data de vencimento não pode ser definida como menor do que à atual.";
                PopupControl2.ShowOnPageLoad = true;
                PopupControl2.Modal = true;
            }
            else if (DateTime.Parse(txtVenc1Parcela.Text) > DateTime.Today.AddDays(30))
            {
                txtVenc1Parcela.Text = DateTime.Today.ToString("dd/MM/yyyy");
                PopupControl2.HeaderText = "Aviso";
                lbErroData.Text = "A data de vencimento não pode ter mais do que 30 dias em relação à atual.";
                PopupControl2.ShowOnPageLoad = true;
                PopupControl2.Modal = true;
            }
            else if ((DateTime.Parse(txtVenc1Parcela.Text) > DateTime.Parse("29/05/2013")) && (txtQtdParcelas.Text == "1"))//data limite pata vencimento à vista
            {
                PopupControl2.HeaderText = "Aviso";
                lbErroData.Text = "A data limite para pagamento à vista é 29/05/2013.";
                PopupControl2.ShowOnPageLoad = true;
                PopupControl2.Modal = true;
            }
            else*/
            ok = CalcularParcelas();

            return ok;
        }

        private bool CalcularParcelas()
        {
            //  if (int.Parse(txtQtdParcelas.Text) > 1)
            //      txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Today).ToString("dd/MM/yyyy");
            //  else
            txtVenc1Parcela.Text = Singleton<DocArrecadacaoBLL>.Instance.PrevDiaUtil(DateTime.Parse(txtDataParcelamento.Text).AddMonths(1)).ToString("dd/MM/yyyy");

            AtualizarInformacoesParcelamento(int.Parse(txtQtdParcelas.Text));

            /*Para parcela única vale qualquer valor*/
            if (int.Parse(txtQtdParcelas.Text) > 1)
            {
                while (!ValidaParcela(int.Parse(txtQtdParcelas.Text)))
                {
                    txtQtdParcelas.Text = GetQtdCorretaParcela().ToString();
                    AtualizarInformacoesParcelamento(int.Parse(txtQtdParcelas.Text));
                }
            }
            return GetListaParcelas(int.Parse(txtQtdParcelas.Text));
        }

        protected void btnMigrar_Click(object sender, EventArgs e)
        {
            //DevExpressMessage.ShowMessage(UpdatePanel1, "Deseja realmente incluir este(s) parcelamento(s)?", IncluirPrograma, NaoIncluirPrograma);

            PopupControl.HeaderText = "Confirmação";
            lbMensagem.Text = "Deseja realmente incluir este(s) parcelamento(s)?";
            PopupControl.ShowOnPageLoad = true;
            PopupControl.Modal = true;
        }

        public void IncluirPrograma()
        {
            if (UcSelecaoParcelamentosDA1.Selecionados.Count > 0)
            {
                int idUsuarioLogado = 0;
                string NomeUsuario = null;
                if (Session["USUARIO_PRACA"] != null)
                {
                    idUsuarioLogado = int.Parse(((SisUsuarioCDL)Session["USUARIO_PRACA"]).IdUsuarioSiatu.ToString());
                }
                else
                {
                    ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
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

                IList<ViParcelamentosAbertoPessoaCDL> ListaParc = Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.InstanciaListaPorId(UcSelecaoParcelamentosDA1.Selecionados);
                if (ListaParc != null)
                {
                    foreach (var item in ListaParc)
                    {
                        Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.CancelaDaParcelamento(item.Id, idUsuarioLogado, item.IdTributo, NomeUsuario);
                    }
                }
            }
            Session.Remove("SessionLancDA");
            Session.Remove("SessionParcela");
            Session.Remove("SessionParcelamentosAbertoPessoa");
            Session.Remove("SessionTributo");
            Session.Remove("SessionListaComponente");
            RemoveSessionSimulacao();
            UcSelecaoLancamentosDA1.GridUnSelectAll();
            UcSelecaoParcelamentosDA1.GridUnSelectAll();
            UcSelecaoTributo1.GridUnSelectAll();
            CarregaInformacoes();
            btnMigrar.Enabled = false;
            divParc.Visible = false;
            PopupControl.ShowOnPageLoad = false;
            PopupControl.Dispose();
        }

        public void NaoIncluirPrograma()
        {
            UcSelecaoParcelamentosDA1.GridUnSelectAll();
            btnMigrar.Enabled = false;
            PopupControl.ShowOnPageLoad = false;
            PopupControl.Dispose();
        }

        protected void btSim_Click(object sender, EventArgs e)
        {
            IncluirPrograma();
            Response.Redirect("~/Pages/Siatu/Mobiliario/Refis2013.aspx");
        }

        protected void btnao_Click(object sender, EventArgs e)
        {
            NaoIncluirPrograma();
            Response.Redirect("~/Pages/Siatu/Mobiliario/Refis2013.aspx");
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            PopupControl2.ShowOnPageLoad = false;
            PopupControl2.Dispose();
        }

        protected void btnParcelamento_Click(object sender, EventArgs e)
        {
            ValidaParcelamento();
        }

        protected void btnNaoParcelar_Click(object sender, EventArgs e)
        {
            PopupControlParcelar.ShowOnPageLoad = false;
            PopupControlParcelar.Dispose();
        }

        protected void btnOkSucesso_Click(object sender, EventArgs e)
        {
            PopupControlSucesso.ShowOnPageLoad = false;
            PopupControlSucesso.Dispose();
            EmitirTermo();
        }

        public void EmitirTermo()
        {
            try
            {
                ViParcRefisAbertoPessoaCDL parcelamento = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.SelectByKey(int.Parse(Session["IdParcelamentoGerado"].ToString()));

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
                        Session["UsuarioEmissaoTermo"] = NomeUsuario;
                        Session["TermoBoleto"] = parcelamento;
                        Session["VlrAbatimento"] = Abatimento;
                        //Response.Redirect("~/Pages/Siatu/TermoConfissaoRefis.aspx");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Siatu/TermoConfissaoRefis.aspx');", true);
                    }
                }
                CarregaInformacoes();
                voltar();
                // Response.Redirect("~/Pages/Siatu/Mobiliario/Refis2013.aspx");
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        protected void txtQtdParcelas_TextChanged(object sender, EventArgs e)
        {
            //AtualizaParcela();
            btnEfetuarParcelamento.Enabled = AtualizaParcela();
        }

        protected void txtVenc1Parcela_TextChanged(object sender, EventArgs e)
        {
            // btnEfetuarParcelamento.Enabled = AtualizaParcela();
        }

        public void RemoveSessionSimulacao()
        {
            Session.Remove("ListaLanc");
            Session.Remove("ListaParcela");
            Session.Remove("Cadastros");
            Session.Remove("VlrAmortizacao");
            Session.Remove("VlrTotalParcelado");
            Session.Remove("dataVenc1Parcela");

            Session.Remove("VlrDescMulta");
            Session.Remove("VlrDescJuros");
            Session.Remove("VlrTotalDevedor");
        }

        protected void btnSimulacao_Click(object sender, EventArgs e)
        {
            string cadastros = "";
            if (Session["LancSelecionados"] != null)
            {
                IList<LancamentoCDL> lancamentos = new List<LancamentoCDL>();
                IList<ViLancamentoDaAbertoPessoaCDL> ListaLanc = (IList<ViLancamentoDaAbertoPessoaCDL>)Session["LancSelecionados"];
                foreach (var item in ListaLanc)
                {
                    LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(item.Id);
                    lancamentos.Add(lanc);
                    if (lanc.Imovel != null)
                    {
                        if (cadastros == "")
                            cadastros = item.Numero_Cadastro;
                        else
                            cadastros += ',' + item.Numero_Cadastro;
                    }
                }

                Session["Cadastros"] = cadastros;
                Session["ListaLanc"] = lancamentos;
                Session["VlrAbatimento"] = Abatimento;

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Simulação", "window.open('../../../Pages/Siatu/SimulacaoParcRenovar.aspx');", true);
            }
        }

        protected void txtAbatimento_TextChanged(object sender, EventArgs e)
        {
            AtualizaParcela();
        }

        public void CalculaValorComAbatimento()
        {
            if ((txtAbatimento.Text.Trim() == null) || (txtAbatimento.Text.Trim() == ""))
                Abatimento = 0.0;
            else
                Abatimento = double.Parse(txtAbatimento.Text);

            txtAbatimento.Text = Abatimento.ToString("N");
        }

        protected void txtDataParcelamento_TextChanged(object sender, EventArgs e)
        {
            //AtualizaParcela();
            btnEfetuarParcelamento.Enabled = AtualizaParcela();

        }
    }
}