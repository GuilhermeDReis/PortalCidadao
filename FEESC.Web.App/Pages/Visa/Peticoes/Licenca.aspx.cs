using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Framework;
using System.Drawing;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System.Collections.Generic;
using FEESC.Model.BLL.ERP;
using FEESC.Model.BLL;
using FEESC.Framework.Web.Report;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Framework.CooliteTool.MessageFactory;
using NHibernate;

namespace FEESC.Web.App.Peticoes
{
    public partial class Licenca : System.Web.UI.Page
    {
        private int TipoProcesso
        {
            get { return Session["tipo_processo"] == null ? 0 : (int)Session["tipo_processo"]; }
            set { Session["tipo_processo"] = value; }
        }

        private string GridComando
        {
            get { return Session["grid_comando"] == null ? "" : (string)Session["grid_comando"]; }
            set { Session["grid_comando"] = value; }
        }

        private LicencaTransporteCDL LicencaSelecionada
        {
            get { return Session["licenca_selecionada"] == null ? null : (LicencaTransporteCDL)Session["licenca_selecionada"]; }
            set { Session["licenca_selecionada"] = value; }
        }

        private Stack<System.Web.UI.WebControls.View> PilhaView
        {
            get { return Session["pilha_view"] == null ? null : (Stack<System.Web.UI.WebControls.View>)Session["pilha_view"]; }
            set { Session["pilha_view"] = value; }
        }

        private bool LoginContadorPraca()
        {
            if (Session["contador"] != null)
            {
                if (Session["contador"] == Session["PESSOA_LOGADA_PORTAL"])
                    return false;
            }
            if (Session["USUARIO_PRACA"] != null)
            {
                if (Session["PESSOA_LOGADA_PORTAL"] == null)
                    return false;
            }
            return true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("http://www.blumenau.sc.gov.br/visa");
            /* if (Session["USUARIO_PRACA"] == null)
             {
                 Master.MostrarErro("Usuário não autorizado");
                 MultiViewLicenca.ActiveViewIndex = -1;
             }
             else
             {*/
            var dest = new string[1];
            dest[0] = "lucas@feesc.org.br";
            var retorno = FEESC.Framework.BLL.EmailService.Enviar(new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
            {
                Assunto = "Acesso a página antiga",
                Mensagem = "Nome:" + Singleton<PessoaLogada>.Instance.GetPessoaLogada().Nome + " CPF/CNPJ: " + Singleton<PessoaLogada>.Instance.GetPessoaLogada().CpfCnpj + " CMC: " + Singleton<PessoaLogada>.Instance.GetPessoaLogada().Cmc,
                Remetente = "egoverno@blumenau.sc.gov.br",
                Destinatarios = dest, //String.IsNullOrEmpty(destinoComCont[1]) ? destinoSemCont : destinoComCont,
                Anexos = null,
                DestinatariosCCO = null
            });
            //Response.Redirect("~/Pages/Visa/Peticoes/LicencaTransporte/Licenca.aspx");

            return;

            Session["UploadArquivosCMSDK_idProcesso"] = 0;
            Session["Processo_ID"] = 0;
            linkFormulario.Visible = false;
            if (LicencaSelecionada != null)
            {
                if (LicencaSelecionada.Processo != null)
                {
                    Session["UploadArquivosCMSDK_idProcesso"] = LicencaSelecionada.Processo.Id;
                    Session["Processo_ID"] = LicencaSelecionada.Processo.Id;
                    linkFormulario.Visible = true;
                }
            }
            if (LoginContadorPraca())
            {
                Master.LimparErro();
                EnabledDisabledValidator(false);
                btnImpressao.Enabled = ImprimeLicenca(LicencaSelecionada);
                if (!IsPostBack)
                {
                    CooliteMsg mensagem = new CooliteMsg("Caso houver problemas com processos, favor contatar a Praça do Cidadão.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();

                    IList<LancamentoCDL> lancamento = Singleton<ViPessoaTodasBLL>.Instance.AlvaraLocalizacaoValido(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                    if (lancamento.Count == 0)
                    {
                        PilhaView = new Stack<System.Web.UI.WebControls.View>();
                        MultiViewLicenca.SetActiveView(ViewInicial);
                        /*
                        AlvaraSanitarioCDL UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
                        if (UltimoAlvara != null)
                        {
                            if (!UltimoAlvara.AlvaraBaixado())
                            {
                                if (!UltimoAlvara.AlvaraVencido())
                                {
                                    PilhaView = new Stack<View>();
                                    if (MultiViewLicenca.ActiveViewIndex == -1)
                                    {
                                        MultiViewLicenca.SetActiveView(ViewInicial);
                                    }
                                }
                                else
                                {
                                    Master.MostrarErro("Seu Alvará Sanitário está vencido. Para prosseguir você deverá regularizá-lo.");
                                    MultiViewLicenca.ActiveViewIndex = -1;
                                }
                            }
                            else
                            {
                                Master.MostrarErro("Seu Alvará Sanitário está baixado.");
                                MultiViewLicenca.ActiveViewIndex = -1;
                            }
                        }
                        else
                        {
                            Master.MostrarErro("Voce não possui Alvará Sanitário. Para prosseguir você deverá regularizá-lo.");
                            MultiViewLicenca.ActiveViewIndex = -1;
                        }
                        */
                    }
                    else
                    {
                        string strLanc = "";
                        //int cont = 1;
                        double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
                        foreach (LancamentoCDL lanc in lancamento)
                        {
                            if (lanc.CarneLancamento[0] != null)
                            {
                                strLanc = string.Concat(strLanc, lanc.CarneLancamento[0].Lancamento.Tributo.Descricao, "<br/><br/>");
                                IList<ParcelaCDL> listaparcela = Singleton<ParcelaBLL>.Instance.RetornaParcelasVencidasCarne(lanc.CarneLancamento[0].Carne.Id);//retorna pasrcelas vencidas
                                if (listaparcela != null)
                                    if (listaparcela.Count > 0)
                                        foreach (ParcelaCDL parc in listaparcela)
                                        {
                                            strLanc = string.Concat(strLanc, "Nro. Parcela: " + parc.NroParcela.ToString() + " - Vencimento: " + parc.DataVencimento.ToString("dd/MM/yyyy") + " - R$: " + Convert.ToString(Math.Round(u * parc.ValorParcela, 2)), "<br/>");
                                            //strLanc = string.Concat(parc.NroParcela.ToString(), " - ", strLanc, " Vencimento: ", parc.DataVencimento.ToString("dd/MM/yyyy"), " - R$:", Convert.ToString(Math.Round(u * parc.ValorParcela, 2)), "<br/>");
                                        }
                            }
                        }
                        Master.MostrarErro(string.Concat("Seu Alvará de Localização está com pendências na prefeitura. Para prosseguir você deverá regularizá-lo.", "<br/>", strLanc));
                        MultiViewLicenca.ActiveViewIndex = -1;
                    }

                    ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                    if (pessoa != null)
                    {
                        VsSaldoDevolucaoTaxaCDL saldo = Singleton<VsSaldoDevolucaoTaxaBLL>.Instance.retornaSaldoPorPessoa(pessoa.Id);
                        if (saldo != null)
                        {
                            if (saldo.Saldo > 0)
                                pnlSolicitacaoUsoSaldo.Visible = true;
                            else
                                pnlSolicitacaoUsoSaldo.Visible = false;
                        }
                        else
                            pnlSolicitacaoUsoSaldo.Visible = false;
                    }
                    else
                        pnlSolicitacaoUsoSaldo.Visible = false;
                }
            }
            else
                Response.Redirect("~/Default.aspx");
            //}
        }

        private bool ImprimeLicenca(LicencaTransporteCDL licenca)
        {
            return (LancamentoLicencaAberto(licenca) && HabilitaImprimirLicenca(licenca));
        }

        private bool LancamentoLicencaAberto(LicencaTransporteCDL Alvara)
        {
            return (!Singleton<LicencaTransporteBLL>.Instance.LancamentosLicencaAberto(Alvara));
        }

        private bool HabilitaImprimirLicenca(LicencaTransporteCDL licenca)
        {
            if (licenca != null && licenca.DataEmissao != null)
            {
                ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();
                if (DateTime.Now.Date <= licenca.DataEmissao.Value.AddDays(config.NumDiasImpressao))
                {
                    btnImpressao.ToolTip = "Impressão disponível por " + config.NumDiasImpressao.ToString() + " dias contando a partir da date de emissão.";
                    return true;
                }
                else
                {
                    btnImpressao.ToolTip = "Impressão não disponível";
                    return false;
                }
            }
            else
                return false;
        }

        public bool ExigePeticao()
        {
            bool ok = false;
            TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcesso);
            foreach (DocumentoCDL documento in tipoProc.Documentos)
            {
                if (documento.Id == 345)
                {
                    ok = true;
                    break;
                }
            }
            return ok;
        }

        protected void btnProximoClasseProdutos_Click(object sender, EventArgs e)
        {
            PilhaView.Push(ViewClasseProdutos);
            List<VsClasseProdutoEmpresaCDL> listClasseProdutos = SelecionaClasseProdutos1.GetClasseProdutosSelecionados();

            if ((listClasseProdutos.Count > 0) || (SelecionaClasseProdutos1.OutraClasseProdutos() != ""))
            {
                MultiViewLicenca.SetActiveView(ViewFinal);
            }
            else
                Master.MostrarErro("Você deve selecionar uma ou mais classe de produtos.");
        }

        protected void ViewClasseProdutos_Activate(object sender, EventArgs e)
        {
            btnProximoClasseProdutos.Enabled = true;
        }

        protected void SelecionaViewAnterior(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.View v = PilhaView.Pop();
            for (int i = 0; i < MultiViewLicenca.Views.Count; i++)
            {
                if (MultiViewLicenca.Views[i].ID == v.ID)
                    MultiViewLicenca.ActiveViewIndex = i;
            }
            EnabledDisabledValidator(false);
        }

        protected void ViewInicial_Activate(object sender, EventArgs e)
        {
            GridLicenca.DataBind();
        }

        protected void btnProximoAto_Click(object sender, EventArgs e)
        {
            if (!SelecionaAtos1.ExisteAtosSelecionados())
                Master.MostrarErro("Você deve selecionar uma ou mais atividades para prosseguir.");
            else
            {
                if (SelecionaAtos1.VerificaAtosSelecionados())
                {
                    PilhaView.Push(ViewAto);
                    MultiViewLicenca.SetActiveView(ViewVeiculo);
                }
                else
                    Master.MostrarErro("Verifique os códigos dos atos selecionados. Não pode ter atos selecionados com a mesma numeração.");
            }
        }

        protected void btnProximoVeiculo_Click(object sender, EventArgs e)
        {
            if (EnabledDisabledValidator(true))
            {
                var placa = txtPlaca.Text.Trim();
                placa = placa.Replace(" ", "");
                if (placa.Length != 7)
                    Master.MostrarErro("Informe a placa do veículo no formato AAA9999.");
                else if (txtRenavam.Text.Trim().Length != 9)
                    Master.MostrarErro("Renavam do veículo deve ter 9 dígitos.");
                else
                {
                    txtPlaca.Text = txtPlaca.Text.ToUpper();
                    txtModelo.Text = txtModelo.Text.ToUpper();
                    txtProprietario.Text = txtProprietario.Text.ToUpper();
                    PilhaView.Push(ViewVeiculo);
                    if (ExigePeticao())
                    {
                        MultiViewLicenca.SetActiveView(ViewClasseProdutos);
                    }
                    else
                        MultiViewLicenca.SetActiveView(ViewFinal);
                }
            }
        }

        private bool EnabledDisabledValidator(bool value)
        {
            TextBox1.Visible = value && (txtPlaca.Text.Length == 0);
            TextBox2.Visible = value && (txtRenavam.Text.Length == 0);
            TextBox3.Visible = value && (txtModelo.Text.Length == 0);
            TextBox4.Visible = value && (txtProprietario.Text.Length == 0);
            return (value && (txtPlaca.Text.Length > 0) && (txtModelo.Text.Length > 0) && (txtProprietario.Text.Length > 0) && (txtRenavam.Text.Length > 0));
        }

        protected void lkLicencaInicial_Click(object sender, EventArgs e)
        {
            if (LicencaSelecionada != null)
            {
                if (LicencaSelecionada.TipoProcesso.Id == 127)
                {
                    TipoProcesso = TipoProcessoCDL.proc_licenca_transporte_inicial;
                    SelecionaAtos1.GetAtosTransporte();
                    MultiViewLicenca.SetActiveView(ViewAto);
                    SetDadosLicenca(LicencaSelecionada);
                    IList<VsClasseProdutoEmpresaCDL> listaprodutos = Singleton<VsClasseProdutoEmpresaBLL>.Instance.ListaClasseProcesso(LicencaSelecionada.Processo.Id);
                    if (listaprodutos.Count > 0)
                        SelecionaClasseProdutos1.SelecionaClasseProdutos(listaprodutos);
                    string OutraClasseProcesso = Singleton<VsClasseProdutoEmpresaBLL>.Instance.OutraClasseProcesso(LicencaSelecionada.Processo.Id);
                    if (OutraClasseProcesso != null)
                        SelecionaClasseProdutos1.SelecionaClasseProdutosOutros(OutraClasseProcesso);
                }
                else
                {
                    TipoProcesso = TipoProcessoCDL.proc_licenca_transporte_inicial;
                    LicencaSelecionada = null;
                    SelecionaAtos1.GetAtosTransporte();
                    SelecionaAtos1.LimpaSelecao();
                    SetDadosLicenca(null);
                    PilhaView.Push(ViewInicial);
                    MultiViewLicenca.SetActiveView(ViewAto);
                }
            }
            else
            {
                TipoProcesso = TipoProcessoCDL.proc_licenca_transporte_inicial;
                LicencaSelecionada = null;
                SelecionaAtos1.GetAtosTransporte();
                SelecionaAtos1.LimpaSelecao();
                SetDadosLicenca(null);
                PilhaView.Push(ViewInicial);
                MultiViewLicenca.SetActiveView(ViewAto);
            }
        }

        private bool AceitaIsencao()
        {
            if (cbIsencao.Checked)
            {
                if (!cbNaoAceito.Checked && !cbAceite.Checked)
                {
                    CooliteMsg.ShowMessageAviso("Você não confirmou o aceite do pedido de Isenção.");
                    return false;
                }
                else
                    return true;
            }
            else
                return true;
        }

        public void AtualizaLicenca()
        {
            try
            {
                TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcesso);
                List<AtoCDL> atos = SelecionaAtos1.GetAtosSelecionadosTransporte();

                InsertClasseProdutoProcesso(LicencaSelecionada.Processo.Id);

                Singleton<LicencaTransporteBLL>.Instance.AtualizaUltimoLicenca(LicencaSelecionada,
                Singleton<PessoaLogada>.Instance.GetPessoaLogada(), tipoProc, atos, txtPlaca.Text,
                txtRenavam.Text,
                txtModelo.Text,
                txtProprietario.Text,
                (cbAceite.Checked && cbIsencao.Checked));

                blDocumentos.Items.Clear();

                btConcluir.Enabled = true;
                btnAnteriorFinal.Enabled = true;
                // lbConclusaoInfo.Text = "O processo foi atualizado com sucesso";
                lbConclusaoInfo.Visible = true;

                PilhaView.Push(ViewFinal);
                MultiViewLicenca.SetActiveView(ViewInicial);
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageException("Processo não atualizado. ", ex);
            }

        }
        protected void btConcluir_Click(object sender, EventArgs e)
        {
            btConcluir.Enabled = false;
            btnAnteriorFinal.Enabled = false;
            if (LicencaSelecionada != null)
            {
                Singleton<LicencaTransporteBLL>.Instance.CurrentSession.Clear();
                var listAtos = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(LicencaSelecionada.Id);
                if ((LicencaSelecionada.TipoProcesso.Id == 21) || (TipoProcesso == TipoProcessoCDL.proc_licenca_transporte_baixa))
                {
                    IList<AtoCDL> listaAtoLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(LicencaSelecionada.Id);
                    SelecionaAtos1.SelecionaAtos(listaAtoLicenca);
                }
                else
                    SelecionaAtos1.SelecionaAtos(listAtos);
                if (LicencaSelecionada.TipoProcesso.Id == 127)
                {
                    AtualizaLicenca();
                }
                else
                    if (AceitaIsencao())
                    {
                        try
                        {
                            ConcluiProcesso();
                        }
                        catch (Exception ex)
                        {
                            CooliteMsg.ShowMessageException("Processo não concluído. ", ex);
                        }
                    }
            }
            else
                if (AceitaIsencao())
                {
                    try
                    {
                        Singleton<LicencaTransporteBLL>.Instance.CurrentSession.Clear();
                        ConcluiProcesso();
                    }
                    catch (Exception ex)
                    {
                        CooliteMsg.ShowMessageException("Processo não concluído. ", ex);
                    }
                }
            btConcluir.Enabled = true;
            btnAnteriorFinal.Enabled = true;
        }

        private void ConcluiProcesso()
        {
            ITransaction trans = Singleton<LicencaTransporteBLL>.Instance.CurrentSession.BeginTransaction();
            TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcesso);
            List<AtoCDL> atos = SelecionaAtos1.GetAtosSelecionadosTransporte();
            IList<DocumentoCDL> docs1 = tipoProc.Documentos;

            IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(docs1, atos);
            if (docs.Count > 0)
            {
                pnDocumentos.Visible = true;
                blDocumentos.Items.Clear();
                foreach (DocumentoCDL doc in docs)
                    blDocumentos.Items.Add(doc.Descricao);
            }
            else
                pnDocumentos.Visible = false;

            /* if (tipoProc.Id == 21)//LICENÇA DE TRANSPORTE - BAIXA 
             {
                 if (atos.Count == 0)
                 {
                     if (Session["ListaAtos"].ToString() != "")
                     {
                         IList<AtoCDL> listaato = new List<AtoCDL>();
                         listaato = (IList<AtoCDL>)Session["ListaAtos"];
                         if (listaato.Count > 0)
                             foreach (AtoCDL ato in listaato)
                             {
                                 atos.Add(ato);
                             }
                     }
                 }
             }*/
            SisUsuarioCDL usu = (SisUsuarioCDL)Session["USUARIO_PRACA"];
            int idProcesso = Singleton<LicencaTransporteBLL>.Instance.CriaProcessoLicencaTransp(
                Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                LicencaSelecionada,
                tipoProc,
                atos,
                txtPlaca.Text,
                txtRenavam.Text,
                txtModelo.Text,
                txtProprietario.Text,
                (cbAceite.Checked && cbIsencao.Checked),
                chkSolicitarUsoSaldo.Checked,
                trans,
                usu).Processo.Id;
            Session["ListaAtos"] = null;

            btConcluir.Enabled = false;
            btnAnteriorFinal.Enabled = false;
            ProcessoCDL Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
            /* lbConclusaoInfo.Text = "O processo foi concluído com sucesso.O número do protocolo gerado é:";
             lbConclusaoInfo.Visible = true;
             lbProcesso.Text = Processo.Numero.ToString() + "/" + Processo.Exercicio.ToString();
             lbProcesso.Visible = true;*/
            InsertClasseProdutoProcesso(Processo.Id);
            Session["UploadArquivosCMSDK_idProcesso"] = Processo.Id;
            Session["Processo_ID"] = Processo.Id;

            PilhaView.Push(ViewFinal);
            MultiViewLicenca.SetActiveView(ViewInicial);
        }

        public void InsertClasseProdutoProcesso(int idprocesso)
        {
            Singleton<VsClasseProdutoProcessoBLL>.Instance.GravaClasseProdutoProcesso(
                SelecionaClasseProdutos1.GetClasseProdutosSelecionados(),
                idprocesso,
                SelecionaClasseProdutos1.OutraClasseProdutos());
        }

        protected void ViewFinal_Activate(object sender, EventArgs e)
        {
            TipoProcessoCDL proc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcesso);
            List<AtoCDL> atos = SelecionaAtos1.GetAtosSelecionadosTransporte();
            List<VsClasseProdutoEmpresaCDL> classeprodutos = SelecionaClasseProdutos1.GetClasseProdutosSelecionados();

            lbTipoProcesso.Text = proc.Nome;
            int i = 1;
            if (proc.Id == TipoProcessoCDL.proc_licenca_transporte_seg_via)
            {
                IList<AtoCDL> listaAtoLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(LicencaSelecionada.Id);
                if (listaAtoLicenca.Count > 0)
                {
                    pnAtividades.Visible = true;
                    blAtividades.Items.Clear();
                    foreach (AtoCDL ato in listaAtoLicenca)
                    {
                        blAtividades.Items.Add(i.ToString() + " - " + ato.Descricao + " (" + ato.Codigo + ")");
                        i++;
                    }
                }
                else
                    pnAtividades.Visible = false;
                MontaValorTotalSegVia();
            }
            else
            {
                i = 1;
                if (atos.Count > 0)
                {
                    pnAtividades.Visible = true;
                    blAtividades.Items.Clear();
                    foreach (AtoCDL ato in atos)
                    {
                        blAtividades.Items.Add(i.ToString() + " - " + ato.Descricao + " (" + ato.Codigo + ")");
                        i++;
                    }
                }
                else
                    pnAtividades.Visible = false;
                MontaValorTotalAtos();
            }
            blClasseProdutos.Items.Clear();
            if (ExigePeticao())
            {
                if ((classeprodutos.Count > 0) || (SelecionaClasseProdutos1.OutraClasseProdutos() != ""))
                {
                    i = 1;
                    pnClasseProdutos.Visible = true;
                    if (classeprodutos.Count > 0)
                        foreach (VsClasseProdutoEmpresaCDL classeproduto in classeprodutos)
                        {
                            blClasseProdutos.Items.Add(i.ToString() + " - " + classeproduto.Descricao);
                            i++;
                        }
                    if (SelecionaClasseProdutos1.OutraClasseProdutos() != "")
                        blClasseProdutos.Items.Add(i.ToString() + " - " + SelecionaClasseProdutos1.OutraClasseProdutos());
                }
                else
                {
                    blClasseProdutos.Items.Add("Nenhuma Classe de produtos selecionada");
                }
            }

            IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(proc.Documentos, atos);
            blDocumentos.Items.Clear();
            i = 1;
            if (docs.Count > 0)
            {
                foreach (DocumentoCDL doc in docs)
                {
                    blDocumentos.Items.Add(i.ToString() + " - " + doc.Descricao);
                    i++;
                }
            }
            else
                blDocumentos.Items.Add("Nenhum documento requerido");

            lbPlaca.Text = txtPlaca.Text;
            lbMarca.Text = txtModelo.Text;
            lbProprietario.Text = txtProprietario.Text;
            lbRenavam.Text = txtRenavam.Text;
        }

        private void MontaValorTotalAtos()
        {
            double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            double tx = 0;
            double aux = Math.Round(u * SelecionaAtos1.valorTotalAtos, 2);
            if (LicencaSelecionada != null)
            {
                if (LicencaSelecionada.TipoProcesso.Id != 127)
                    tx = Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversaReais();
            }
            else
                tx = Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversaReais();
            string valor;
            double total = aux + tx;
            valor = string.Concat("*Valor: R$", aux.ToString("#,0.00"), "<br>", "Taxa: R$", tx.ToString("#,0.00"), "<br>", "Total: R$", total.ToString("#,0.00"), "<br>");
            lblValorTotalAtos.Text = valor;
        }

        private void MontaValorTotalSegVia()
        {
            double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();
            double aux = Math.Round(u * config.ValorSegundaVia, 2);
            double tx = Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversaReais();
            string valor;
            double total = aux + tx;
            ;
            valor = string.Concat("*Valor: R$", aux.ToString("#,0.00"), "<br>", "Taxa: R$", tx.ToString("#,0.00"), "<br>", "Total: R$", total.ToString("#,0.00"));
            lblValorTotalAtos.Text = valor;
        }

        protected void GridLicenca_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridComando = e.CommandArgument.ToString();
        }

        protected void GridLicenca_SelectedIndexChanged(object sender, EventArgs e)
        {
            PilhaView.Push(ViewInicial);
            //            lbProcessoInfo.Visible = false;
            TabContainerHistorico.Visible = false;
            TabContainerHistorico1.Visible = false;
            LicencaSelecionada = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(GridLicenca.SelectedValue);
            if (LicencaSelecionada != null)
            {
                if (LicencaSelecionada.Processo != null)
                {
                    Session["UploadArquivosCMSDK_idProcesso"] = LicencaSelecionada.Processo.Id;
                    Session["Processo_ID"] = LicencaSelecionada.Processo.Id;
                    linkFormulario.Visible = true;
                }
            }
            IList<AtoCDL> listaAtoLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(LicencaSelecionada.Id);
            Session["ListaAtos"] = listaAtoLicenca;
            if (GridComando.Equals("Baixar"))
            {
                TipoProcesso = TipoProcessoCDL.proc_licenca_transporte_baixa;
                SetDadosLicenca(LicencaSelecionada);
                MultiViewLicenca.SetActiveView(ViewFinal);
            }
            else if (GridComando.Equals("Revalidar"))
            {
                TipoProcesso = TipoProcessoCDL.proc_licenca_transporte_revalidacao;
                SelecionaAtos1.GetAtosTransporte();
                MultiViewLicenca.SetActiveView(ViewAto);
                SetDadosLicenca(LicencaSelecionada);
                IList<VsClasseProdutoEmpresaCDL> listaprodutos = Singleton<VsClasseProdutoEmpresaBLL>.Instance.ListaClasseProcesso(LicencaSelecionada.Processo.Id);
                if (listaprodutos.Count > 0)
                    SelecionaClasseProdutos1.SelecionaClasseProdutos(listaprodutos);
                string OutraClasseProcesso = Singleton<VsClasseProdutoEmpresaBLL>.Instance.OutraClasseProcesso(LicencaSelecionada.Processo.Id);
                if (OutraClasseProcesso != null)
                    SelecionaClasseProdutos1.SelecionaClasseProdutosOutros(OutraClasseProcesso);
            }
            else if (GridComando.Equals("Processo"))
            {
                MontaResumoProcesso(LicencaSelecionada);
                MultiViewLicenca.SetActiveView(ViewResumo);
            }
            else if (LicencaSelecionada.TipoProcesso.Id == 127)
                lkLicencaInicial.Enabled = true;
            else if (LicencaSelecionada != null && LicencaSelecionada.LicencaEmAndamento())
            {
                lkLicencaInicial.Enabled = false;
                btnSegundaVia.Enabled = false;
            }
            else if (LicencaSelecionada.LicencaVencido())
            {
                lkLicencaInicial.Enabled = false;
                btnSegundaVia.Enabled = false;
            }
            else if (LicencaSelecionada.LicencaEmitido())
            {
                lkLicencaInicial.Enabled = false;
                btnSegundaVia.Enabled = true;
            }
            btnImpressao.Enabled = ImprimeLicenca(LicencaSelecionada);
        }

        private void MontaResumoProcesso(LicencaTransporteCDL licenca)
        {
            ViProcessoERPCDL p = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(licenca.Processo.ChaveErpProtocolo);
            //lbProcessoInfo.Text = Singleton<ProcessoErpBLL>.Instance.GetInfoProcesso(p.TipoProtocolo, licenca.Processo.Numero, licenca.Exercicio.ToString());
            //lbProcessoInfo.Visible = true;
            TabContainerHistorico.Visible = true;
            TabContainerHistorico1.Visible = true;
            Session["Processo_ID"] = LicencaSelecionada.Processo.Id;
            Session["UploadArquivosCMSDK_idProcesso"] = LicencaSelecionada.Processo.Id;
            //lblResumoERP.Text = lbProcessoInfo.Text;
            Label6.Text = licenca.TipoProcesso.Nome;
            Label7.Text = licenca.Placa;
            Label8.Text = licenca.Renavam;
            Label9.Text = licenca.Modelo;
            Label10.Text = licenca.NomeProprietario;
            blAtividadeResumo.Items.Clear();
            int i = 1;
            IList<AtoCDL> listaAtoLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(LicencaSelecionada.Id);
            if (listaAtoLicenca.Count > 0)
            {
                foreach (AtoCDL ato in listaAtoLicenca)
                {
                    blAtividadeResumo.Items.Add(i.ToString() + " - " + ato.Descricao + " (" + ato.Codigo + ")");
                    i++;
                }
            }
            else
                blAtividadeResumo.Items.Add("Não foram encontradas atividade vinculadas a essa licença.");

            TipoProcessoCDL proc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(licenca.TipoProcesso.Id);
            List<AtoCDL> atos = SelecionaAtos1.GetAtosTransporte();

            IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(proc.Documentos, atos);

            blDocResumo.Items.Clear();
            i = 1;
            if (docs.Count > 0)
            {
                foreach (DocumentoCDL doc in docs)
                {
                    blDocResumo.Items.Add(i.ToString() + " - " + doc.Descricao);
                    i++;
                }
            }
            else
                blDocResumo.Items.Add("Nenhum documento requerido.");
            ListaLancamentos.Items.Clear();
            i = 1;
            IList<AlvaraSanitarioLancamentoCDL> lancamentos = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosLicenca(licenca);
            if (lancamentos.Count > 0)
            {
                foreach (AlvaraSanitarioLancamentoCDL lanc in lancamentos)
                {
                    i++;
                    ListaLancamentos.Items.Add(Convert.ToString(i) + " - Tributo:" + lanc.Lancamento.Tributo.Descricao + " - R$" + lanc.Lancamento.ValorLancamento.ToString("0.00") + " - " + lanc.Lancamento.LancamentoSituacao.Descricao + "/" + lanc.Lancamento.LancamentoSituacaoMotivo.Descricao);
                }
            }
            else
                ListaLancamentos.Items.Add("Não foram encontrados lançamentos para esse processo.");
        }

        private void SetDadosLicenca(LicencaTransporteCDL licenca)
        {
            if (licenca != null)
            {
                txtPlaca.Text = licenca.Placa;
                txtRenavam.Text = licenca.Renavam;
                txtModelo.Text = licenca.Modelo;
                if (licenca.NomeProprietario != null)
                    txtProprietario.Text = licenca.NomeProprietario;
                else
                    txtProprietario.Text = licenca.Pessoa.Nome;
                if (licenca.TipoProcesso.Id == 127)
                {
                    txtPlaca.ReadOnly = false;
                    txtRenavam.ReadOnly = false;
                    txtModelo.ReadOnly = false;
                    txtProprietario.ReadOnly = false;
                }
                else
                {
                    txtPlaca.ReadOnly = true;
                    txtRenavam.ReadOnly = true;
                    txtModelo.ReadOnly = true;
                    txtProprietario.ReadOnly = true;
                }
            }
            else
            {
                txtPlaca.Text = "";
                txtRenavam.Text = "";
                txtModelo.Text = "";
                txtProprietario.Text = "";
                txtPlaca.ReadOnly = false;
                txtRenavam.ReadOnly = false;
                txtModelo.ReadOnly = false;
                txtProprietario.ReadOnly = false;
            }
        }

        protected void odsLicenca_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {

        }

        protected void GridLicenca_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LicencaTransporteCDL licenca = (LicencaTransporteCDL)e.Row.DataItem;
                LinkButton lkRevalida = (LinkButton)e.Row.FindControl("lkRevalidar");
                LinkButton lkBaixa = (LinkButton)e.Row.FindControl("lkBaixar");
                if (licenca.DataEmissao == null)
                {
                    lkBaixa.Enabled = false;
                }
                lkRevalida.Enabled = licenca.PermiteRevalidacao();
                //Licença Baixado
                if (licenca.LicencaBaixado())
                {
                    e.Row.Cells[1].Text = "Baixado";
                    e.Row.Cells[1].ForeColor = Color.Brown;
                }
                //Licença Vencido
                else if (licenca.LicencaVencido())
                {
                    e.Row.Cells[1].Text = "Vencido";
                    e.Row.Cells[1].ForeColor = Color.Red;
                    lkRevalida.Enabled = true;
                }
                //Licença Em Andamento
                else if (licenca.LicencaEmAndamento())
                {
                    string msg = "";
                    bool situacao = true;
                    if (licenca.Processo != null)
                        situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(licenca.Processo.Id, out msg);

                    if (licenca.TipoProcesso.Id == 127)
                    {
                        e.Row.Cells[1].Text = "Processo incompleto. Atualize";
                        e.Row.Cells[1].ForeColor = Color.Red;
                        lkRevalida.Enabled = true;
                        lkBaixa.Enabled = true;
                    }
                    else if (!situacao)
                    {
                        e.Row.Cells[1].Text = msg;
                        e.Row.Cells[1].ForeColor = Color.Red;
                    }
                    else
                    {
                        e.Row.Cells[1].Text = "Em Andamento";
                        e.Row.Cells[1].ForeColor = Color.DarkBlue;
                    }
                }

//Licença Emitido
                else if (licenca.LicencaEmitido())
                {
                    e.Row.Cells[1].Text = "Emitido";
                    e.Row.Cells[1].ForeColor = Color.Green;
                    lkRevalida.Enabled = licenca.PermiteRevalidacao();
                }
            }
        }

        protected void ViewAto_Activate(object sender, EventArgs e)
        {
            IList<AtoCDL> listaAtoLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(LicencaSelecionada.Id);
            if (LicencaSelecionada != null && listaAtoLicenca.Count > 0)
                SelecionaAtos1.SelecionaAtos(listaAtoLicenca);
        }

        protected void btnSegundaVia_Click(object sender, EventArgs e)
        {
            if (LicencaSelecionada == null)
                Master.MostrarErro("Para prosseguir você deve selecionar uma licença.");
            else
            {
                if (LicencaSelecionada.LicencaEmAndamento())
                    Master.MostrarErro("Processo em andamento.");
                else
                {
                    TipoProcesso = TipoProcessoCDL.proc_licenca_transporte_seg_via;
                    SelecionaAtos1.GetAtosTransporte();
                    SetDadosLicenca(LicencaSelecionada);
                    PilhaView.Push(ViewInicial);
                    MultiViewLicenca.SetActiveView(ViewFinal);
                }
            }
        }

        private static void SetDataSouce(LicencaTransporteCDL licenca, ResponseReport Relatorio)
        {
            

            Relatorio.Report.DataSources.Clear();
            ReportDataSource dsLicenca = new ReportDataSource();
            ReportDataSource dsAtosLicenca = new ReportDataSource();
            ReportDataSource dsDocumentos = new ReportDataSource();
            ReportDataSource dsHistorico = new ReportDataSource();

            List<LicencaTransporteCDL> licencaList = new List<LicencaTransporteCDL>();
            List<AtoCDL> atoLicenca = new List<AtoCDL>();
            List<DocumentoCDL> documentos = new List<DocumentoCDL>();

            TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(licenca.TipoProcesso.Id);
            IList<AtoCDL> listaAto = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(licenca.Id);
            IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(tipoProc.Documentos, listaAto);
            IList<HistoricoCDL> historico = Singleton<HistoricoBLL>.Instance.GetHistoricoProcesso(licenca.Processo.Id);

            dsHistorico.Name = "HistoricoCDL";
            dsHistorico.Value = historico;

            //IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(licenca.TipoProcesso.Documentos, licenca.Atos);
            licencaList.Add(licenca);
            dsDocumentos.Name = "DocumentoCDL";
            dsDocumentos.Value = docs;
            IList<AtoCDL> listaAtoLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(licencaList[0].Id);
            dsAtosLicenca.Name = "AtoCDL";
            dsAtosLicenca.Value = listaAtoLicenca;
            dsLicenca.Name = "LicencaTransporteCDL";
            dsLicenca.Value = licencaList;

            Relatorio.Report.DataSources.Add(dsAtosLicenca);
            Relatorio.Report.DataSources.Add(dsLicenca);
            Relatorio.Report.DataSources.Add(dsDocumentos);
            Relatorio.Report.DataSources.Add(dsHistorico);
        }


        private static ReportParameter[] SetParameters()
        {
            ReportParameter[] RptParameters = new ReportParameter[1];
            //  SisUsuarioCDL usuariologado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            RptParameters[0] = new ReportParameter("USUARIO_LOGADO", Singleton<PessoaLogada>.Instance.GetPessoaLogada().Nome.ToString());
            return RptParameters;
        }

        private static ResponseReport CriaRelatorio(string pRelatorio)
        {
            ResponseReport Relatorio = new ResponseReport(pRelatorio);
            return Relatorio;
        }

        private void CriaRelatorio(LicencaTransporteCDL licenca)
        {
            ResponseReport Relatorio = CriaRelatorio("~/Reports/InfoProcessoLicenca.rdlc");
            ReportParameter[] RptParameters = SetParameters();
            SetDataSouce(licenca, Relatorio);
            Relatorio.Render(ResponseReport.ReportFormat.PDF, RptParameters);
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (LicencaSelecionada != null)
                CriaRelatorio(LicencaSelecionada);
        }

        private LicencaTransporteCDL RetornaLicencaTransporte(LicencaTransporteCDL licenca)
        {
            if (licenca != null)
                return Singleton<LicencaTransporteBLL>.Instance.SelectByKey(licenca.Id);
            return null;
        }

        private String CriaParametrosListaAtos(LicencaTransporteCDL licenca)
        {
            String listaAtos = "";
            IList<AtoCDL> listaAtoLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(licenca.Id);
            if (licenca != null)
            {
                if (listaAtoLicenca != null)
                {
                    foreach (AtoCDL ato in listaAtoLicenca)
                    {
                        listaAtos += ato.Descricao + " (" + ato.Codigo + "); ";
                    }
                }
            }
            return listaAtos;
        }

        protected void btnImpressao_Click(object sender, EventArgs e)
        {
            if (LicencaSelecionada != null)
            {
                List<LicencaTransporteCDL> listaLicenca = new List<LicencaTransporteCDL>();
                listaLicenca.Add(RetornaLicencaTransporte(LicencaSelecionada));
                if (listaLicenca.Count > 0)
                {
                    ReportDataSource ds = new ReportDataSource();
                    ds.Value = listaLicenca;
                    ds.Name = "LicencaTransporteCDL";
                    ResponseReport Relatorio = CriaRelatorio("~/Reports/LicencaTransporte.rdlc");
                    ReportParameter[] RptParameters = new ReportParameter[2];
                    RptParameters[0] = new ReportParameter("Atos", CriaParametrosListaAtos(LicencaSelecionada));
                    RptParameters[1] = new ReportParameter("USUARIO_LOGADO", Singleton<PessoaLogada>.Instance.GetPessoaLogada().Nome.ToString());
                    Relatorio.Report.DataSources.Add(ds);
                    Relatorio.Render(ResponseReport.ReportFormat.PDF, RptParameters);
                }
            }
        }

        protected void TextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        protected void cbIsencao_CheckedChanged(object sender, EventArgs e)
        {
            if (cbIsencao.Checked == true)
            {
                lblIsencao.Visible = true;
                cbAceite.Visible = true;
                cbNaoAceito.Visible = true;
                cbAceite.Checked = false;
                cbNaoAceito.Checked = false;
                TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcessoCDL.proc_isencao);
                int i = 1;
                string html = "";
                string html1 = "Documentação exigida:";
                if (tipoProc.Documentos.Count > 0)
                {
                    foreach (DocumentoCDL doc in tipoProc.Documentos)
                    {
                        html1 = string.Concat(html1, "<br>", i.ToString(), " - ", doc.Descricao);
                        i++;
                    }
                }
                else
                    html1 = "Nenhum documento requerido.";
                html = "<p> <strong>ACEITE</strong></p>" +
                           "<ul>" +
                                "<li> PARA A ISENÇÃO DE TAXA DA VIGILÂNCIA SANITÁRIA, O CONTRIBUINTE DEVERÁ OBSERVAR E PREENCHER OS REQUISITOS MENCIONADOS NO ART 8.º, ART 9º e ART 341, INCLUSIVE SEUS INCISOS, ALINEAS E PARÁGRAFOS DO CÓDIGO TRIBUTÁRIO MUNICIPAL, LEI COMPLEMENTAR Nº632 DE 30 DE MARÇO DE 2007.  ALÉM DE OBSERVAR OS ITENS ACIMA O REQUERENTE DEVERÁ APRESENTAR OS DOCUMENTOS COMPROBATÓRIOS. A INOBSERVÂNCIA DESTES QUESITOS IMPLICARÁ NA ANULAÇÃO DO BENEFÍCIO.</li>" +
                                "<li> <br> Legislação: </li>" +
                                "<li> Art. 339 Em decorrência do exercício do poder de polícia ou em razão da utilização, efetiva ou potencial, de serviço público específico e divisível, prestado ao contribuinte ou posto à sua disposição, serão cobrados pelo Município as seguintes taxas:</li>" +
                                "<li> ....  </li>" +
                                "<li> VII - Vigilância Sanitária; </li>" +
                                "<li><br> Art. 341 São isentos de taxas:</li>" +
                                "<li> I - a União e o Estado, bem como suas fundações e autarquias</li>" +
                                "<li> II - as fundações e autarquias municipais;</li>" +
                                "<li> III - as associações de pais e professores - APP dos estabelecimentos escolares devidamente autorizados pelo Conselho Estadual de Educação, as associações de moradores, as associações de bairro, as associações de classe, centros comunitários e associações de pais e funcionários - APF, sem fins lucrativos;</li>" +
                                "<li> IV - desde que reconhecidos de utilidade pública por lei municipal, os clubes de caça e tiro e as associações culturais, devidamente registradas no Departamento de Cultura do Município, as sociedades desportivas, recreativas e os clubes amadores;</li>" +
                                "<li> VI - as instituições de educação e as de assistência social, sem fins lucrativos. </li>" +
                                "<li> VII - as microempresas, no que se refere àquelas previstas nos incisos I e V do artigo 339. </li>" +
                                "<li> Parágrafo Único - Para usufruir da isenção prevista neste artigo, as pessoas jurídicas referidas nos incisos III, IV e VI deverão preencher os requisitos previstos no art. 9º. </li>" +
                                "<li> <br> Art. 9º O disposto na alínea c do inciso VI do art. 8º é subordinado à observância dos seguintes requisitos pelas entidades nele referidas: </li>" +
                                "<li> I - não distribuírem qualquer parcela de seu patrimônio ou de suas rendas, a qualquer título. </li>" +
                                "<li> II - aplicarem integralmente, no País, os seus recursos na manutenção dos seus objetivos institucionais; </li>" +
                                "<li> III - manterem escrituração de suas receitas e despesas em livros revestidos de formalidades capazes de assegurar sua exatidão.  </li>" +
                                "<li> Parágrafo Único - Na falta de cumprimento do disposto neste artigo, a autoridade competente pode suspender a aplicação do benefício. </li>" +
                                "<li> <br>Art. 8º Sem prejuízo de outras garantias asseguradas ao contribuinte, é vedado ao Município: </li>" +
                                "<li> VI - instituir impostos sobre: </li>" +
                                "<li> a) patrimônio e serviços, dos Municípios, dos Estados e da União; </li>" +
                                "<li> b) templos de qualquer culto; </li>" +
                                "<li> c) patrimônio e serviços dos partidos políticos, inclusive suas fundações, das entidades sindicais dos trabalhadores, das instituições de educação e de assistência social sem fins lucrativos, atendidos os requisitos da lei; </li>" +
                           "</ul>"
            + html1;
                lblIsencao.Text = html;
            }
            else
            {
                lblIsencao.Visible = false;
                cbAceite.Visible = false;
                cbNaoAceito.Visible = false;
            }
        }

        protected void cbNaoAceito_CheckedChanged(object sender, EventArgs e)
        {
            lblIsencao.Visible = false;
            cbAceite.Visible = false;
            cbNaoAceito.Visible = false;
            cbIsencao.Checked = false;
        }
    }
}
