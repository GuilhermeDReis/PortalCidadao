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
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.ERP;
using NHibernate.Mapping;
using FEESC.Framework.Web.Report;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.CDL;
using FEESC.Framework.Util;
using FEESC.Framework.BLL;
using FEESC.Framework.CooliteTool.MessageFactory;
using Coolite.Ext.Web;
using FEESC.Model.BLL;
using System.Net.Mail;
using System.Net;
using FEESC.Model.BLL.Erp;


namespace FEESC.Web.App.Peticoes
{
    public partial class Alvara : System.Web.UI.Page
    {

        private AlvaraSanitarioCDL AlvaraSelecionado
        {
            get { return Session["alvara_selecionado"] == null ? null : (AlvaraSanitarioCDL)Session["alvara_selecionado"]; }
            set { Session["alvara_selecionado"] = value; }
        }

        private string GridComando
        {
            get { return Session["grid_comando"] == null ? "" : (string)Session["grid_comando"]; }
            set { Session["grid_comando"] = value; }
        }
        private List<ResponsavelTecnicoCDL> CacheTecnicos
        {
            get { return (List<ResponsavelTecnicoCDL>)Session["Tecnicos"]; }
            set { Session["Tecnicos"] = value; }
        }

        private int TipoProcesso
        {
            get { return Session["tipo_processo"] == null ? 0 : (int)Session["tipo_processo"]; }
            set { Session["tipo_processo"] = value; }
        }

        private List<ResponsavelTecnicoCDL> ListaTecnicos
        {
            get { return Session["lista_tecnicos"] == null ? null : (List<ResponsavelTecnicoCDL>)Session["lista_tecnicos"]; }
            set { Session["lista_tecnicos"] = value; }
        }

        private AlvaraSanitarioCDL UltimoAlvara
        {
            get { return Session["ultimo_alvara"] == null ? null : (AlvaraSanitarioCDL)Session["ultimo_alvara"]; }
            set { Session["ultimo_alvara"] = value; }
        }

        private Stack<System.Web.UI.WebControls.View> PilhaView
        {
            get { return Session["pilha_view"] == null ? null : (Stack<System.Web.UI.WebControls.View>)Session["pilha_view"]; }
            set { Session["pilha_view"] = value; }
        }

        private IList<ViImovelCDL> listaImoveisPesquisa
        {
            get { return (IList<ViImovelCDL>)Session["listaImoveis"]; }
            set { Session["listaImoveis"] = value; }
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
            /*if (Session["USUARIO_PRACA"] == null)
            {
                Master.MostrarErro("Usuário não autorizado");
                MultiViewAlvara.ActiveViewIndex = -1;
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
            //Response.Redirect("~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.aspx");
            return;

            Console.WriteLine(retorno.Token.Token);
            var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

            HiddenField.Value = "0";
            if (LoginContadorPraca())
            {
                Master.LimparErro();
                DropDownListDescLograd.AppendDataBoundItems = true;
                ComponentesResumoAlvara(false);
                Session["UploadArquivosCMSDK_idProcesso"] = 0;
                Session["Processo_ID"] = 0;
                linkFormulario.Visible = false;
                lbAlteracoesEndereco.Text = "";
                lbAlteracoesEndereco.Visible = false;
                if (AlvaraSelecionado != null)
                {
                    if (AlvaraSelecionado.Processo != null)
                    {
                        Session["UploadArquivosCMSDK_idProcesso"] = AlvaraSelecionado.Processo.Id;
                        Session["Processo_ID"] = AlvaraSelecionado.Processo.Id;
                        linkFormulario.Visible = true;
                    }
                }
                if (!IsPostBack)
                {
                    CooliteMsg mensagem = new CooliteMsg("Caso houver problemas com processos, favor contatar a Praça do Cidadão.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();

                    IList<LancamentoCDL> lancamento = Singleton<ViPessoaTodasBLL>.Instance.AlvaraLocalizacaoValido(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                    if (lancamento.Count == 0)
                    {
                        ListaTecnicos = new List<ResponsavelTecnicoCDL>();
                        PilhaView = new Stack<System.Web.UI.WebControls.View>();

                        UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
                        if (UltimoAlvara != null)
                        {
                            if (SelecionaAtos1.AlteracoesPessoa(UltimoAlvara))
                            {
                                lbAlteracoesEndereco.Text = "O endereço no processo " + UltimoAlvara.Processo.Numero + "/" + UltimoAlvara.Processo.Exercicio + ", está diferente do endereço atual da empresa!";
                                UltimoAlvara = null;
                                lbAlteracoesEndereco.Visible = true;
                                lkAlvaraInicial.Enabled = true;
                            }

                            if (UltimoAlvara != null)
                                lkAlvaraInicial.Enabled = Singleton<AlvaraSanitarioBLL>.Instance.UltimoProcessoBaixa(Singleton<PessoaLogada>.Instance.GetPessoaLogada());

                        }
                        /*f (UltimoAlvara != null)
                   {
                       if (UltimoAlvara.Processo != null)
                       {
                           Session["UploadArquivosCMSDK_idProcesso"] = UltimoAlvara.Processo.Id;
                           Session["Processo_ID"] = UltimoAlvara.Processo.Id;
                       }
                   }*/
                        TipoProcesso = 0;

                        MultiViewAlvara.ActiveViewIndex = 0;
                    }
                    else
                    {
                        string strLanc = "";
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
                        MultiViewAlvara.ActiveViewIndex = -1;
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

        #region Métodos do grid de Técnico

        protected void GridTecnico_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            ListaTecnicos.RemoveAt(e.RowIndex);
            GridTecnico.DataSource = ListaTecnicos;
            GridTecnico.DataBind();
        }

        protected void GridTecnico_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            TextBox txtNrConselho = (TextBox)GridTecnico.Rows[e.RowIndex].FindControl("TxtNrConselho");
            DropDownList ddlConselhoTecnico = (DropDownList)GridTecnico.Rows[e.RowIndex].FindControl("ddlConselhoTecnico");
            Master.LimparErro();
            /* if (txtNrConselho.Text.Trim() == "")
             {
                 Master.MostrarErro("O campo Nº Conselho é obrigatório.");
                 e.Cancel = true;
             }
            */
            if (txtNrConselho.Text.Trim() != "")
                if (ddlConselhoTecnico.SelectedIndex <= 0)
                {
                    Master.MostrarErro("O campo Conselho Técnico é obrigatório.");
                    e.Cancel = true;
                }

            if (!e.Cancel)
            {
                ResponsavelTecnicoCDL tecnico = ListaTecnicos[e.RowIndex];
                if (txtNrConselho.Text.Trim() != "")
                {
                    tecnico.NroConselho = txtNrConselho.Text;
                    tecnico.ConselhoTecnico = Singleton<ConselhoTecnicoBLL>.Instance.SelectByKey(int.Parse(ddlConselhoTecnico.SelectedValue));
                }
                GridTecnico.EditIndex = -1;
                GridTecnico.DataSource = ListaTecnicos;
                GridTecnico.DataBind();
            }
        }
        #endregion

        protected void GridAlvara_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbAlteracoesEndereco.Visible = false;
            AlvaraSelecionado = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(GridAlvara.SelectedValue);
            if (AlvaraSelecionado != null)
            {
                if (AlvaraSelecionado.Processo != null)
                {
                    Session["UploadArquivosCMSDK_idProcesso"] = AlvaraSelecionado.Processo.Id;
                    Session["Processo_ID"] = AlvaraSelecionado.Processo.Id;
                    linkFormulario.Visible = true;
                }

                UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
                if (UltimoAlvara != null)
                {
                    if (SelecionaAtos1.AlteracoesPessoa(UltimoAlvara))
                    {
                        lbAlteracoesEndereco.Text = "O endereço no processo " + UltimoAlvara.Processo.Numero + "/" + UltimoAlvara.Processo.Exercicio + ", está diferente do endereço atual da empresa!";
                        UltimoAlvara = null;
                        lbAlteracoesEndereco.Visible = true;
                        lkAlvaraInicial.Enabled = true;
                    }
                }
            }

            if (GridComando.Equals("Baixar"))
            {
                TipoProcesso = TipoProcessoCDL.proc_alvara_baixa;
                PilhaView.Push(ViewGridAlvara);
                MultiViewAlvara.SetActiveView(ViewConcluir);
            }
            else if (GridComando.Equals("Revalidar"))
            {
                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                AlvaraSanitarioCDL ultimo = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraSemLegado(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                if (lbAlteracoesEndereco.Visible)
                {
                    CooliteMsg mensagem = new CooliteMsg("O endereço no processo " + ultimo.Processo.Numero + "/" + ultimo.Processo.Exercicio + ", está diferente do endereço atual da empresa, nesse caso selecione a opção Alvará Inicial. ", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();
                }
                else if (AlvaraSelecionado != null && AlvaraSelecionado.DataEmissao == null && AlvaraSelecionado.Status != EnumStatusAlvara.Indeferido)
                {
                    CooliteMsg mensagem = new CooliteMsg("O alvará está em análise pela Vigilância Sanitária. Por favor aguarde o deferimento do processo. Em caso de dúvidas entre em contato com a Vigilância Sanitária.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();
                }
                else
                    if (ultimo != null)
                    {
                        // ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(UltimoAlvara.Pessoa.Id);

                        /* int ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                         if (ChaveErp == -1)
                         {//caso a chaveerp retorne -1 significa que a pessoa do alvará possui mais de uma chave de acesso ao erp
                             CooliteMsg mensagem = new CooliteMsg("Problemas no cadastro da prefeitura.Verificar se a pessoa possui duplicidade ERP", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                             mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                             mensagem.ShowMessage();
                         }
                         else
                         {*/
                        CooliteMsg mensagem = new CooliteMsg("Caso seja necessário realizar a baixa de algum responsável técnico do Alvará Sanitário, recomendamos fazer antes da revalidação.", "IMPORTANTE", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO);
                        mensagem.AdicionaBotao("Estou ciente", TipoBotao.Ok);
                        TipoProcesso = TipoProcessoCDL.proc_alvara_revalidacao;
                        PilhaView.Push(ViewGridAlvara);
                        CopiaListasUltimoAlvara();
                        VerificaImovelPessoa();

                        MultiViewAlvara.SetActiveView(ViewImovel);
                        mensagem.ShowMessage();
                        //  }
                    }
                    else
                    {
                        CooliteMsg mensagem = new CooliteMsg("O processo de Alvará Inicial não foi encontrado. Para poder revalidar é necessário ter um Alvará Inicial. ", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                        mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                        mensagem.ShowMessage();
                    }
            }
            else if (AlvaraSelecionado != null && AlvaraSelecionado.TipoProcesso.Id == 125)
            {
                lkAlvaraInicial.Enabled = true;
                btnAltTecnico.Enabled = true;
                btnIncluirAto.Enabled = true;
                BtnSegundaVia.Enabled = true;
                HlEnviar.Enabled = false;
            }
            else if (AlvaraSelecionado != null && AlvaraSelecionado.AlvaraEmAndamento())
            {
                lkAlvaraInicial.Enabled = false;
                BtnSegundaVia.Enabled = true;
                btnAltTecnico.Enabled =
                        ((AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao) && (AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa));
                btnIncluirAto.Enabled =
                  ((AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao) && (AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa));
                HlEnviar.Enabled = true;
            }
            else if (AlvaraSelecionado != null && AlvaraSelecionado.AlvaraVencido())
            {
                if (lbAlteracoesEndereco.Visible)
                    lkAlvaraInicial.Enabled = true;
                else
                    lkAlvaraInicial.Enabled = false;
                BtnSegundaVia.Enabled = false;
                HlEnviar.Enabled = false;
                btnAltTecnico.Enabled = false;
                btnIncluirAto.Enabled = false;
            }
            else if (AlvaraSelecionado != null && AlvaraSelecionado.AlvaraEmitido())
            {
                lkAlvaraInicial.Enabled = false;
                BtnSegundaVia.Enabled = true;
                btnAltTecnico.Enabled =
                        ((AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao) && (AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa));
                btnIncluirAto.Enabled =
                  ((AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao) && (AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa));
                HlEnviar.Enabled = false;
            }
            else if (AlvaraSelecionado != null && AlvaraSelecionado.AlvaraBaixado())
            {
                lkAlvaraInicial.Enabled = true;
                lbAlvaraAcoesInfo.Text = "Seu Alvará Sanitário foi baixado, para fazer uma petição clique em Alvará Inicial.";
                BtnSegundaVia.Enabled = false;
                btnAltTecnico.Enabled = false;
                btnIncluirAto.Enabled = false;
                btnImprimir.Enabled = false;
            }

            if (AlvaraSelecionado != null)
            {
                string msg = "";
                if (AlvaraSelecionado.Processo != null)
                {
                    bool situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(AlvaraSelecionado.Processo.Id, out msg);
                    if (!situacao)
                    {
                        lkAlvaraInicial.Enabled = false;
                        BtnSegundaVia.Enabled = AlvaraSelecionado.AlvaraEmitido();
                        btnAltTecnico.Enabled =
                                ((AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao) && (AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa));
                        btnIncluirAto.Enabled =
                          ((AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao) && (AlvaraSelecionado.TipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa));
                        //HlEnviar.Enabled = true;
                    }
                }
            }
        }

        protected void GridAlvara_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                string msg = "";
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    AlvaraSanitarioCDL alvara = (AlvaraSanitarioCDL)e.Row.DataItem;
                    bool habilitaRevalidacao = alvara.TipoProcesso.Id.Equals(2) || alvara.TipoProcesso.Id.Equals(3) || alvara.TipoProcesso.Id.Equals(125);
                    System.Web.UI.WebControls.LinkButton lkRevalida = (System.Web.UI.WebControls.LinkButton)e.Row.FindControl("lkRevalidar");
                    System.Web.UI.WebControls.LinkButton lkBaixa = (System.Web.UI.WebControls.LinkButton)e.Row.FindControl("lkBaixar");
                    bool situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(alvara.Processo.Id, out msg);
                    e.Row.Cells[2].Text = alvara.TipoProcesso.Nome;
                    if (e.Row.RowIndex != -1)
                    {
                        /*   if (alvara.DataEmissao == null)
                           {
                               lkBaixa.Enabled = false;
                           }*/
                        //lkRevalida.Enabled = alvara.PermiteRevalidacao();
                        //Alvará Vencido
                        if (alvara.AlvaraVencido())
                        {
                            e.Row.Cells[1].Text = "Vencido";
                            e.Row.Cells[1].ForeColor = Color.Red;
                            lkRevalida.Enabled = alvara.TipoProcesso.Id.Equals(2) || alvara.TipoProcesso.Id.Equals(3) || alvara.TipoProcesso.Id.Equals(125);
                        }

                        //Alvará Baixado
                        else if (alvara.AlvaraBaixado())
                        {
                            e.Row.Cells[1].Text = "Baixado";
                            e.Row.Cells[1].ForeColor = Color.Brown;
                            lkRevalida.Enabled = false;
                            lkBaixa.Enabled = false;
                        }
                        //Alvará Em Andamento
                        else if (alvara.AlvaraEmAndamento())
                        {
                            lkRevalida.Enabled = false;
                            lkBaixa.Enabled = false;

                            if (alvara.TipoProcesso.Id == 125)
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
                                lkRevalida.Enabled = false;
                                lkBaixa.Enabled = false;
                            }
                            else
                            {
                                e.Row.Cells[1].Text = "Em Andamento";
                                e.Row.Cells[1].ForeColor = Color.DarkBlue;
                                linkFormulario.Visible = false;
                                lkRevalida.Enabled = false;
                                lkBaixa.Enabled = true;
                            }
                        }
                        //Alvará Emitido
                        else if (alvara.AlvaraEmitido())
                        {
                            e.Row.Cells[1].Text = "Emitido";
                            e.Row.Cells[1].ForeColor = Color.Green;
                            linkFormulario.Visible = false;
                            lkBaixa.Enabled = true;
                            lkRevalida.Enabled = alvara.PermiteRevalidacao() && habilitaRevalidacao;
                        }
                        else if (!situacao)
                        {
                            e.Row.Cells[1].Text = msg;
                            e.Row.Cells[1].ForeColor = Color.Red;
                            lkRevalida.Enabled = false;
                            lkBaixa.Enabled = false;
                        }
                        //AlvaraSanitarioCDL ultimo = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraSemLegado(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                        //lkRevalida.Enabled = ultimo != null;
                    }
                }
            }
            catch { }
        }

        protected void SelecionaViewAnterior(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.View v = PilhaView.Pop();
            for (int i = 0; i < MultiViewAlvara.Views.Count; i++)
            {
                if (MultiViewAlvara.Views[i].ID == v.ID)
                    MultiViewAlvara.ActiveViewIndex = i;
                if (i == 0)
                    VerificaImovelPessoa();
            }
        }

        protected void btnProximoAto_Click(object sender, EventArgs e)
        {
            List<AtoCDL> listAtos = SelecionaAtos1.GetAtosSelecionados();
            listAtos = SelecionaAtos1.removeAtosFiscalizadosPelaVisaSDR(listAtos);

            IList<AtoCDL> atosFiscalizadosPelaVisaSDR = SelecionaAtos1.retornaAtosFiscalizadosPelaVisaSDR();
            if (atosFiscalizadosPelaVisaSDR != null)
            {
                string msg = "Por determinação da Diretoria de Vigilância Sanitária do Estado de Santa Catarina os seguintes atos são fiscalizados pela Vigilância Sanitária da Secretaria de Desenvolvimento Regional de Blumenau:" + "<br />";

                msg += "<br />";

                foreach (var ato in atosFiscalizadosPelaVisaSDR)
                    msg += "      " + ato.Codigo + " - " + ato.Descricao + "<br />";

                msg += "<br />";

                msg += "Estes atos não serão incluídos no alvará." + "<br />";
                msg += "Em caso de dúvidas favor entrar em contato com a Vigilância Sanitária.";

                CooliteMsg.ShowMessageAviso(msg);
            }

            if (AlvaraSelecionado != null)
                if (AlvaraSelecionado.TipoProcesso.Id == 125)
                    CopiaListasUltimoAlvara();
            if (SelecionaAtos1.RequerQtdadeAndQtdadePreenchida())
            {
                PilhaView.Push(ViewAto);
                if (listAtos.Count > 0)
                {
                    if (SelecionaAtos1.VerificaAtosSelecionados())
                    {
                        bool tecnico = false;
                        foreach (AtoCDL ato in listAtos)
                        {
                            if (ato.RequerTecnico)
                                tecnico = true;
                        }
                        if (tecnico)
                            MultiViewAlvara.SetActiveView(ViewTecnico);
                        else
                            if (ExigePeticao())
                            {
                                MultiViewAlvara.SetActiveView(ViewClasseProdutos);
                            }
                            else
                            {
                                MultiViewAlvara.SetActiveView(ViewConcluir);
                            }
                    }
                    else
                        Master.MostrarErro("Verifique os códigos dos atos selecionados. Não pode ter atos selecionados com a mesma numeração.");
                }
                else
                    Master.MostrarErro("Você deve selecionar uma ou mais atividades para prosseguir.");
            }
            else
                Master.MostrarErro("Você deve digitar a quantidade.");
        }

        protected void btnProximoClasseProdutos_Click(object sender, EventArgs e)
        {
            PilhaView.Push(ViewClasseProdutos);
            List<VsClasseProdutoEmpresaCDL> listClasseProdutos = SelecionaClasseProdutos1.GetClasseProdutosSelecionados();

            if ((listClasseProdutos.Count > 0) || (SelecionaClasseProdutos1.OutraClasseProdutos() != ""))
            {
                MultiViewAlvara.SetActiveView(ViewConcluir);
            }
            else
                Master.MostrarErro("Você deve selecionar uma ou mais classe de produtos.");
        }

        protected void ViewTecnico_Activate(object sender, EventArgs e)
        {
            GridTecnico.DataSource = ListaTecnicos;
            GridTecnico.DataBind();
        }

        protected void btnAddTec_Click(object sender, EventArgs e)
        {
            if (!FeescUtil.ValidaCPF(txtCPF.Text.Trim()))
                Master.MostrarErro("CPF informado inválido.");
            else
            {
                ResponsavelTecnicoCDL tecnico = Singleton<ResponsavelTecnicoBLL>.Instance.GetTecnicoByCPF(txtCPF.Text.Trim());
                ViPessoaTodasCDL pessoa = null;
                GridTecnico.EditIndex = -1;
                if (tecnico == null)
                {
                    Master.MostrarMensagem("Selecione o conselho do responsável técnico e digite o número do conselho. Em seguida clique em salvar.<br/>");
                    pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(txtCPF.Text);
                    if (pessoa != null &&
                        (pessoa.Tipo == "PF" || pessoa.Tipo == "PFC"))
                    {
                        tecnico = new ResponsavelTecnicoCDL();
                        tecnico.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id);
                    }
                }
                if (tecnico != null)
                {
                    bool RespJaAdicionado = false;
                    foreach (ResponsavelTecnicoCDL rt in ListaTecnicos)
                    {
                        if (rt.Pessoa.Id == tecnico.Pessoa.Id)
                            RespJaAdicionado = true;
                    }
                    if (RespJaAdicionado)
                        Master.MostrarErro("O Responsável Técnico já foi adicionado na lista.");
                    else
                    {
                        ListaTecnicos.Add(tecnico);
                        if (CacheTecnicos == null)
                        {
                            CacheTecnicos = new List<ResponsavelTecnicoCDL>();
                        }
                        CacheTecnicos.Add(tecnico); // guarda em cache os técnicos inseridos
                        //coloca em edição o grid quando a pessoa só existe na prefeitura
                        if (pessoa != null)
                            GridTecnico.EditIndex = ListaTecnicos.Count - 1;
                        GridTecnico.DataSource = ListaTecnicos;
                        GridTecnico.DataBind();
                    }
                }
                else
                {
                    //                    Master.MostrarErro("CPF não encontrado.<br/>Para realizar seu cadastro clique em <a href=\"http://e-governo.blumenau.sc.gov.br/bas$/bas$_cadastrogeral_web.asp?cd_programa=11133&acesso_direto=Sim\">solicitação de cadastro/recadastramento.");
                    Master.MostrarErro("CPF não encontrado.<br/>Para realizar O cadastro envie os seguintes dados para a Vigilância Sanitária:  <br/><br/> * CPF <br/> * NOME <br/> * E-MAIL <br/> * FONE <br/> * CIDADE - UF <br/> * ENDEREÇO - Nº - COMPLEMENTO <br/> * BAIRRO <br/> * CEP <br/> * NASCIMENTO <br/> * RG - ÓRGÃO EMISSOR<br/> * NOME DA MÃE <br/> * CARTEIRA DO CONSELHO <br/> * NÚMERO DO CONSELHO <br/>");
                }
            }
        }

        protected void btnProximoTecnico_Click(object sender, EventArgs e)
        {
            PilhaView.Push(ViewTecnico);
            List<AtoCDL> atos = SelecionaAtos1.GetAtosSelecionados();
            atos = SelecionaAtos1.removeAtosFiscalizadosPelaVisaSDR(atos);
            if (ListaTecnicos.Count == 0)
                Master.MostrarErro("Para prosseguir você deve adicionar ao menos um Responsável Técnico.");
            else if (GridTecnico.EditIndex != -1)
                Master.MostrarErro("Para prosseguir você deve salvar o Responsável Técnico que está sendo editado.");
            else if (atos.Count == 0 && TipoProcesso != TipoProcessoCDL.proc_resp_tecnico_inclusao)
            {
                Master.MostrarErro("Você deve selecionar uma ou mais atividades para prosseguir.");
            }
            else
            {
                if (ExigePeticao())
                {
                    MultiViewAlvara.SetActiveView(ViewClasseProdutos);
                }
                else
                {
                    MultiViewAlvara.SetActiveView(ViewConcluir);
                }
            }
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

        private bool ImprimeAlvara(AlvaraSanitarioCDL alvara)
        {
            //TESTE APRSENTAÇÃO
            return true;
            return (LancamentoAlvaraAberto(alvara) && HabilitaImprimirAlvara(alvara));
        }

        private bool LancamentoAlvaraAberto(AlvaraSanitarioCDL Alvara)
        {
            return (!Singleton<AlvaraSanitarioBLL>.Instance.LancamentosAlvaraAberto(Alvara));
        }

        private bool HabilitaImprimirAlvara(AlvaraSanitarioCDL ultimoalvara)
        {
            if (ultimoalvara != null && ultimoalvara.DataEmissao != null)
            {
                ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();
                if (DateTime.Now.Date <= ultimoalvara.DataEmissao.Value.AddDays(config.NumDiasImpressao))
                {
                    btnImprimir.ToolTip = "Impressão disponível por " + config.NumDiasImpressao.ToString() + " dias contando a partir da data de emissão.";
                    return true;
                }
                else
                {
                    btnImprimir.ToolTip = "Impressão não disponível";
                    return false;
                }
            }
            else
                return false;
        }

        protected void ViewGridAlvara_Activate(object sender, EventArgs e)
        {
            List<AlvaraSanitarioCDL> list = new List<AlvaraSanitarioCDL>();
            IList<AlvaraSanitarioCDL> listaAlvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectListaAlvaraPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            if (listaAlvara.Count > 0)
                foreach (AlvaraSanitarioCDL alvara in listaAlvara)
                {
                    list.Add(alvara);
                }
            GridAlvara.DataSource = list;
            GridAlvara.DataBind();
            if (UltimoAlvara != null)
            {
                lbAlvaraInfo.Text = "Esse é o último Alvará Sanitário referente a sua empresa:(clique no processo para obter mais informações) ";
                // list.Add(UltimoAlvara);
                //GridAlvara.DataSource = list;
                //GridAlvara.DataBind();
                string msg = "";
                bool situacao = true;
                if (UltimoAlvara.Processo != null)
                    situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(UltimoAlvara.Processo.Id, out msg);

                /*  if (UltimoAlvara.AlvaraBaixado())
                  {
                      lkAlvaraInicial.Enabled = true;
                      lbAlvaraAcoesInfo.Text = "Seu Alvará Sanitário foi baixado, para fazer uma petição clique em Alvará Inicial.";
                      btnBaixaAlvara.Enabled = false;
                      BtnSegundaVia.Enabled = false;
                      btnRevalidacaoAlvara.Enabled = false;
                      btnAltTecnico.Enabled = false;
                      btnIncluirAto.Enabled = false;
                      btnImprimir.Enabled = ImprimeAlvara(UltimoAlvara);
                  }
                  else
                  {*/

                //lkAlvaraInicial.Enabled = false;
                lkAlvaraInicial.Enabled = Singleton<AlvaraSanitarioBLL>.Instance.UltimoProcessoBaixa(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
                if (UltimoAlvara.AlvaraEmAndamento())
                {
                    switch (UltimoAlvara.TipoProcesso.Id)
                    {
                        case 2: { lbAlvaraAcoesInfo.Text = "O processo de ALVARÁ INICIAL está em andamento na Vigilância Sanitária."; break; }
                        case 3: { lbAlvaraAcoesInfo.Text = "O processo de REVALIDAÇÃO está em andamento na Vigilância Sanitária."; break; }
                        case 7: { lbAlvaraAcoesInfo.Text = "O processo de BAIXA DE ALVARÁ está em andamento na Vigilância Sanitária."; break; }
                        case 10: { lbAlvaraAcoesInfo.Text = "O processo de INCLUSÃO DE RESPONSÁVEL TÉCNICO está em andamento na Vigilância Sanitária."; break; }
                        case 42: { lbAlvaraAcoesInfo.Text = "O processo de BAIXA DE RESPONSÁVEL TÉCNICO está em andamento na Vigilância Sanitária."; break; }
                        case 61: { lbAlvaraAcoesInfo.Text = "O processo de INCLUSÃO DE ATO está em andamento na Vigilância Sanitária."; break; }
                        case 123: { lbAlvaraAcoesInfo.Text = "O processo de Alvará Sanitário 2º Via está em andamento na Vigilância Sanitária."; break; }
                        case 125: { lbAlvaraAcoesInfo.Text = "O processo de ALVARÁ está em andamento na Vigilância Sanitária."; break; }
                    }
                    /*  if (UltimoAlvara.TipoProcesso.Id == 125)
                      {

                          AlvaraSanitarioCDL Alvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraSemLegado(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                          btnRevalidacaoAlvara.Enabled = Alvara != null;
                          btnAltTecnico.Enabled = Alvara != null;
                          btnIncluirAto.Enabled = Alvara != null;
                          lkAlvaraInicial.Enabled = Alvara == null;
                          BtnSegundaVia.Enabled = false;
                          btnBaixaAlvara.Enabled = true;
                      }
                      else
                      {
                          btnBaixaAlvara.Enabled = false;
                          BtnSegundaVia.Enabled = false;
                          btnRevalidacaoAlvara.Enabled = false;
                          btnAltTecnico.Enabled = false;
                          btnIncluirAto.Enabled = false;
                          btnImprimir.Enabled = ImprimeAlvara(UltimoAlvara);
                      }*/
                }
                /* else
                 {
                     if (UltimoAlvara.AlvaraVencido())
                     {
                         btnAltTecnico.Enabled = false;
                         btnIncluirAto.Enabled = false;
                         BtnSegundaVia.Enabled = false;
                         btnImprimir.Enabled = ImprimeAlvara(UltimoAlvara);
                     }
                     else if (!situacao)
                     {
                         btnBaixaAlvara.Enabled = false;
                         BtnSegundaVia.Enabled = false;
                         btnRevalidacaoAlvara.Enabled = false;
                         btnAltTecnico.Enabled = false;
                         btnIncluirAto.Enabled = false;
                     }
                     else
                     {
                         lbAlvaraAcoesInfo.Text = "Clique em uma das ações abaixo para dar sequência ao processo:";
                         btnBaixaAlvara.Enabled = false;
                         BtnSegundaVia.Enabled = true;
                         if (UltimoAlvara.PermiteRevalidacao())
                             btnRevalidacaoAlvara.Enabled = true;
                         else
                             btnRevalidacaoAlvara.Enabled = false;
                         btnAltTecnico.Enabled = true;
                         btnIncluirAto.Enabled = true;
                         btnImprimir.Enabled = ImprimeAlvara(UltimoAlvara);
                     }
                 }*/
                //}
            }
            else
            {
                lbAlvaraInfo.Text = "Sua empresa ainda não possui um Alvará Sanitário";
                lbAlvaraAcoesInfo.Text = "Clique em Alvará Inicial para prosseguir";
                lkAlvaraInicial.Enabled = true;
                /* btnBaixaAlvara.Enabled = false;
                 BtnSegundaVia.Enabled = false;
                 btnRevalidacaoAlvara.Enabled = false;
                 btnAltTecnico.Enabled = false;
                 btnIncluirAto.Enabled = false;
                 btnImprimir.Enabled = ImprimeAlvara(UltimoAlvara);*/
            }
            btnImprimir.Enabled = false;//retirado conforme email do juliano(15/02/2010)
        }

        public void AtualizaAlvara()
        {
            try
            {
                TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcesso);
                List<AtoCDL> atos = SelecionaAtos1.GetAtosSelecionados();
                atos = SelecionaAtos1.removeAtosFiscalizadosPelaVisaSDR(atos);
                int idUnidade = 0;
                if (gridUnidade.SelectedValue != null)
                {
                    idUnidade = (int)gridUnidade.SelectedValue;
                }
                else
                {
                    if (Session["IdUnidade"] != null)
                        idUnidade = (int)Session["IdUnidade"];
                }
                ViImovelUnidadeCDL unidadeImovel = null;
                if (idUnidade > 0)
                    unidadeImovel = Singleton<ViImovelUnidadeBLL>.Instance.SelectByKey(idUnidade);

                AlvaraSanitarioCDL alvara = AlvaraSelecionado;//Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                AlvaraSanitarioCDL ultimo = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraSemLegado(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                InsertClasseProdutoProcesso(AlvaraSelecionado);

                //Singleton<AlvaraSanitarioBLL>.Instance.AtualizaUltimoAlvara(alvara,
                //     Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                //     tipoProc,
                //     atos,
                //     ListaTecnicos,
                //     unidadeImovel,
                //     ultimo,
                //     SelecionaAtos1.GetQtdadeAtos(),
                //     (cbAceite.Checked && cbIsencao.Checked),
                //     chkSolicitarUsoSaldo.Checked);

                blDocumentos.Items.Clear();

                //Limpando Cache dos técnicos
                if (CacheTecnicos != null)
                {
                    Session.Remove("Tecnicos");
                }
                btConcluir.Enabled = false;
                btnDocAnterior.Enabled = false;

                lbConclusaoInfo.Visible = false;
                lbProcesso.Visible = false;
                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                PilhaView.Push(ViewFinal);
                UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
                if (UltimoAlvara != null)
                {
                    Session["UploadArquivosCMSDK_idProcesso"] = UltimoAlvara.Processo.Id;
                    Session["Processo_ID"] = UltimoAlvara.Processo.Id;
                }
                MultiViewAlvara.SetActiveView(ViewGridAlvara);
                // Response.Redirect("~/Default.aspx");

                Session.Remove("IdUnidade");
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageException("Processo não atualizado. ", ex);
            }

        }
        public void concluiProcesso()
        {
            if (AceitaIsencao())
            {
                try
                {
                    TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcesso);
                    List<AtoCDL> atos = SelecionaAtos1.GetAtosSelecionados();
                    atos = SelecionaAtos1.removeAtosFiscalizadosPelaVisaSDR(atos);
                    int idUnidade = 0;
                    if (gridUnidade.SelectedValue != null)
                    {
                        idUnidade = (int)gridUnidade.SelectedValue;
                    }
                    else
                    {
                        if (Session["IdUnidade"] != null)
                            idUnidade = (int)Session["IdUnidade"];
                    }
                    IList<DocumentoCDL> docs = tipoProc.Documentos;

                    blDocumentos.Items.Clear();
                    if (docs.Count > 0)
                    {
                        pnDocumentos.Visible = true;
                        int counter = 0;
                        foreach (DocumentoCDL doc in docs)
                        {
                            counter++;
                            blDocumentos.Items.Add(Convert.ToString(counter) + " - " + doc.Descricao);
                        }
                    }
                    else
                        blDocumentos.Items.Add("Nenhum documento requerido.");

                    UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraPessoaVisaComDataValidade((Singleton<PessoaLogada>.Instance.GetPessoaLogada()).Id);
                    if (UltimoAlvara != null && tipoProc.Id != TipoProcessoCDL.proc_alvara_baixa && SelecionaAtos1.AlteracoesPessoa(UltimoAlvara))
                        UltimoAlvara = null;

                    // CRIA PROCESSO 
                    ProcessoCDL Processo = Singleton<AlvaraSanitarioBLL>.Instance.CriaProcessoAlvara(
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                        UltimoAlvara,
                        tipoProc,
                        ListaTecnicos,
                        atos,
                        idUnidade,
                        (cbAceite.Checked && cbIsencao.Checked),
                        SelecionaAtos1.GetQtdadeAtos(),
                        chkSolicitarUsoSaldo.Checked);

                    //Limpando Cache dos técnicos
                    if (CacheTecnicos != null)
                    {
                        Session.Remove("Tecnicos");
                    }

                    Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                    UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
                    //ProcessoCDL pr = Singleton<ProcessoBLL>.Instance.SelectByKey(UltimoAlvara.Processo.Id);
                    // lbConclusaoInfo.Text = "O processo foi concluído com sucesso. O número do protocolo gerado é:";
                    //lbConclusaoInfo.Visible = true;
                    //lbProcesso.Text = pr.Numero.ToString();
                    // lbProcesso.Visible = true;
                    if (UltimoAlvara != null)
                    {
                        Session["UploadArquivosCMSDK_idProcesso"] = UltimoAlvara.Processo.Id;
                        Session["Processo_ID"] = UltimoAlvara.Processo.Id;
                        InsertClasseProdutoProcesso(UltimoAlvara);
                    }
                    PilhaView.Push(ViewFinal);
                    MultiViewAlvara.SetActiveView(ViewGridAlvara);
                    // Response.Redirect("~/Default.aspx");

                    Session.Remove("IdUnidade");
                }
                catch (Exception ex)
                {
                    Global.Log("Processo não concluído", ex);
                    string msg = "";
                    if (ex.InnerException != null)
                        msg = ex.InnerException.ToString();
                    else
                        msg = ex.Message;
                    CooliteMsg.ShowMessageErro(string.Concat("Processo não concluído. ", msg));
                }
            }
        }

        protected void btConcluir_Click(object sender, EventArgs e)
        {
            btConcluir.Enabled = false;
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            if (UltimoAlvara != null)
            {
                if (AlvaraSelecionado != null && AlvaraSelecionado.TipoProcesso.Id == 125)
                {
                    AtualizaAlvara();
                }
                else
                    concluiProcesso();
            }
            else
                concluiProcesso();

            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            btConcluir.Enabled = true;
        }

        public void InsertClasseProdutoProcesso(AlvaraSanitarioCDL alvara)
        {
            if ((SelecionaClasseProdutos1.GetClasseProdutosSelecionados().Count > 0) || (SelecionaClasseProdutos1.OutraClasseProdutos() != ""))
                if (alvara != null)
                    if (alvara.Processo != null)
                        Singleton<VsClasseProdutoProcessoBLL>.Instance.GravaClasseProdutoProcesso(
                            SelecionaClasseProdutos1.GetClasseProdutosSelecionados(),
                            alvara.Processo.Id,
                            SelecionaClasseProdutos1.OutraClasseProdutos());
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

        private void CopiaListasUltimoAlvara()
        {
            ListaTecnicos.Clear();

            foreach (ResponsavelTecnicoCDL tecnico in AlvaraSelecionado.Tecnicos)
            {
                bool RespSemBaixa = Singleton<AlvaraSanitarioBLL>.Instance.ProcessoBaixaRT(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, tecnico.Id);
                if (!RespSemBaixa)
                    if (!ListaTecnicos.Exists(x => x.Id == tecnico.Id))
                        ListaTecnicos.Add(tecnico);
            }

            IList<AlvaraSanitarioCDL> listaAlvaras =
                Singleton<AlvaraSanitarioBLL>.Instance.retornaAlvarasInclusaoBaixaRT(
                    Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id
                    );

            if (listaAlvaras != null)
            {
                foreach (var a in listaAlvaras)
                {
                    if (a.TipoProcesso.Id == 10)//inclusão RT
                    {
                        foreach (var t in a.Tecnicos)
                            if (!ListaTecnicos.Exists(x => x.Id == t.Id))
                                ListaTecnicos.Add(t);
                    }
                    else if (a.TipoProcesso.Id == 42) //baixa RT
                    {
                        foreach (var t in a.TecnicosBaixados)
                            if (ListaTecnicos.Exists(x => x.Id == t.Id))
                                ListaTecnicos.Remove(t);
                    }
                }
            }

            foreach (AtoCDL ato in AlvaraSelecionado.Atos)
                SelecionaAtos1.SelecionaAtos(AlvaraSelecionado.Atos);
            IList<VsClasseProdutoEmpresaCDL> listaprodutos = new List<VsClasseProdutoEmpresaCDL>();
            string OutraClasseProcesso = null;
            if (AlvaraSelecionado.Processo != null)
            {
                listaprodutos = Singleton<VsClasseProdutoEmpresaBLL>.Instance.ListaClasseProcesso(AlvaraSelecionado.Processo.Id);
                if (listaprodutos.Count > 0)
                    SelecionaClasseProdutos1.SelecionaClasseProdutos(listaprodutos);

                OutraClasseProcesso = Singleton<VsClasseProdutoEmpresaBLL>.Instance.OutraClasseProcesso(AlvaraSelecionado.Processo.Id);
            }
            if (OutraClasseProcesso != null)
                SelecionaClasseProdutos1.SelecionaClasseProdutosOutros(OutraClasseProcesso);
        }

        protected void btnRevalidacaoAlvara_Click(object sender, EventArgs e)
        {
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            /* ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(UltimoAlvara.Pessoa.Id);
             int ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
             if (ChaveErp == -1)
             {//caso a chaveerp retorne -1 significa que a pessoa do alvará possui mais de uma chave de acesso ao erp
                 CooliteMsg mensagem = new CooliteMsg("Problemas no cadastro da prefeitura.Verificar se a pessoa possui duplicidade ERP", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                 mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                 mensagem.ShowMessage();
             }
             else
             {*/
            CooliteMsg mensagem = new CooliteMsg("Caso seja necessário realizar a baixa de algum responsável técnico do Alvará Sanitário, recomendamos fazer antes da revalidação.", "IMPORTANTE", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO);
            mensagem.AdicionaBotao("Estou ciente", TipoBotao.Ok);
            TipoProcesso = TipoProcessoCDL.proc_alvara_revalidacao;
            PilhaView.Push(ViewGridAlvara);
            CopiaListasUltimoAlvara();
            VerificaImovelPessoa();

            MultiViewAlvara.SetActiveView(ViewImovel);
            mensagem.ShowMessage();
            // }
        }

        private void VerificaImovelPessoa()
        {
            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            IList<ViImovelCDL> imoveis = Singleton<ViImovelBLL>.Instance.PesquisaImovel(pessoa.Id);
            listaImoveisPesquisa = imoveis;
            tableEndereco.Visible = true;
            btPesquisaImovel.Visible = true;
            GridImoveis.SelectedIndex = -1;
            HiddenField.Value = pessoa.Id.ToString();
            if (imoveis != null)
            {
                tableEndereco.Visible = false;
                btPesquisaImovel.Visible = false;
                GridImoveis.DataSource = imoveis;
                GridImoveis.DataBind();

                if (imoveis.Count == 1)
                {
                    GridImoveis.SelectedIndex = 0;

                    IList<ViImovelUnidadeCDL> unidades = Singleton<ViImovelUnidadeBLL>.Instance.SelectUndadeByIdImovel(imoveis[0].Id, pessoa.Id);
                    if (unidades.Count == 1)
                    {
                        gridUnidade.SelectedIndex = 0;
                        Session["IdUnidade"] = unidades[0].Id;
                    }
                }
            }
        }

        protected void btnBaixaAlvara_Click(object sender, EventArgs e)
        {
            TipoProcesso = TipoProcessoCDL.proc_alvara_baixa;
            PilhaView.Push(ViewGridAlvara);
            MultiViewAlvara.SetActiveView(ViewConcluir);
        }

        protected void lkAlvaraInicial_Click(object sender, EventArgs e)
        {
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            /*ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            int ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
            if (ChaveErp == -1)
            {//caso a chaveerp retorne -1 significa que a pessoa do alvará possui mais de uma chave de acesso ao erp
                CooliteMsg mensagem = new CooliteMsg("Problemas no cadastro da prefeitura.Verificar se a pessoa possui duplicidade ERP", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else
            {*/
            TipoProcesso = TipoProcessoCDL.proc_alvara_inicial;
            if (GridAlvara.Rows.Count == 0)
                AlvaraSelecionado = null;
            PilhaView.Push(ViewGridAlvara);
            VerificaImovelPessoa();
            MultiViewAlvara.SetActiveView(ViewImovel);
            // }
        }

        protected void btnAltTecnico_Click(object sender, EventArgs e)
        {
            PilhaView.Push(ViewGridAlvara);
            TipoProcesso = TipoProcessoCDL.proc_resp_tecnico_inclusao;
            CopiaListasUltimoAlvara();
            MultiViewAlvara.SetActiveView(ViewTecnico);
        }

        protected void ViewAto_Activate(object sender, EventArgs e)
        {
            if (AlvaraSelecionado != null && AlvaraSelecionado.Atos.Count > 0)
                if (TipoProcesso == TipoProcessoCDL.proc_Inclusao_ato)
                    SelecionaAtos1.SelecionaAtosInclusaoAtos(AlvaraSelecionado.Atos);
                else
                    SelecionaAtos1.SelecionaAtos(AlvaraSelecionado.Atos);

            /* if (SelecionaAtos1.RequerQtdade(SelecionaAtos1.GetAtosSelecionados()))
                 PanelQtdade.Visible = true;
             else PanelQtdade.Visible = false;
             */

            if (!SelecionaAtos1.possuiAtivMapeada)
            {
                btnProximoAto.Enabled = SelecionaAtos1.CarregaAtosAnteriores();
            }
            else
                btnProximoAto.Enabled = true;
        }

        protected void ViewClasseProdutos_Activate(object sender, EventArgs e)
        {
            btnProximoClasseProdutos.Enabled = true;
        }

        protected void ViewConcluir_Activate(object sender, EventArgs e)
        {
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            TipoProcessoCDL proc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(TipoProcesso);
            List<AtoCDL> atos = SelecionaAtos1.GetAtosSelecionados();
            atos = SelecionaAtos1.removeAtosFiscalizadosPelaVisaSDR(atos);
            List<VsClasseProdutoEmpresaCDL> classeprodutos = SelecionaClasseProdutos1.GetClasseProdutosSelecionados();

            IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(proc.Documentos, atos);
            pnDocumentos.Visible = true;
            blDocumentos.Items.Clear();
            if (docs.Count > 0)
            {
                int counter = 0;
                foreach (DocumentoCDL doc in docs)
                {
                    counter++;
                    blDocumentos.Items.Add(Convert.ToString(counter) + " - " + doc.Descricao);
                }
            }
            else
                blDocumentos.Items.Add("Nenhum documento requerido.");

            lbTipoProcesso.Text = proc.Nome;
            int i = 1;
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
                blAtividades.Items.Add("Nenhum Ato selecionado");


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


            if (ListaTecnicos.Count > 0)
            {
                pnTecnico.Visible = true;

                blTecnicos.Items.Clear();
                i = 1;
                foreach (ResponsavelTecnicoCDL tecnico in ListaTecnicos)
                {
                    blTecnicos.Items.Add(i.ToString() + " - " + tecnico.Pessoa.Nome);
                    i++;
                }
            }
            else
                pnTecnico.Visible = false;

            if ((proc.Id == TipoProcessoCDL.proc_alvara_segunda_via) || (proc.Id == TipoProcessoCDL.proc_resp_tecnico_inclusao) || (proc.Id == TipoProcessoCDL.proc_resp_tecnico_baixa))
            {
                double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
                ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();
                double tx = Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversaReais();
                string valor;
                double aux = Math.Round(u * config.ValorSegundaVia, 2);
                double total = aux + tx;
                valor = string.Concat("*Valor: R$", aux.ToString("#,0.00"), "<br>", "Taxa: R$", tx.ToString("#,0.00"), "<br>", "Total: R$", total.ToString("#,0.00"), "<br>");
                lblValorTotalAtos.Text = valor;
            }
            else if (proc.Id == TipoProcessoCDL.proc_alvara_baixa)
            {
                double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
                double tx = Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversaReais();
                string valor;
                double aux = Math.Round(u * SelecionaAtos1.valorTotalAtos, 2);
                double total = aux + tx;
                valor = string.Concat("*Valor: R$", aux.ToString("#,0.00"), "<br>", "Taxa: R$", tx.ToString("#,0.00"), "<br>", "Total: R$", total.ToString("#,0.00"), "<br>");
                lblValorTotalAtos.Text = valor;
            }
            else
            {
                if (atos.Count > 0)
                {
                    double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
                    double tx = 0;
                    if (AlvaraSelecionado != null)
                    {
                        if (AlvaraSelecionado.TipoProcesso.Id != 125)
                            tx = Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversaReais();
                    }
                    else
                        tx = Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversaReais();
                    string valor;
                    double aux = 0;
                    if (SelecionaAtos1.RequerQtdadeAndQtdadePreenchida())
                    {
                        foreach (AtoCDL a in atos)
                        {
                            if (a.RequerQtdade)
                            {
                                aux = aux + (a.Valor * SelecionaAtos1.GetQtdadeAtos());
                            }
                            else
                                aux = aux + a.Valor;
                        }
                        aux = Math.Round(u * aux, 2);
                    }
                    else
                        aux = Math.Round(u * SelecionaAtos1.valorTotalAtos, 2);


                    double total = aux + tx;

                    valor = string.Concat("*Valor: R$", aux.ToString("#,0.00"), "<br>", "Taxa: R$", tx.ToString("#,0.00"), "<br>", "Total: R$", total.ToString("#,0.00"), "<br>");
                    lblValorTotalAtos.Text = valor;
                }
            }
        }

        protected void GridAlvara_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            GridComando = e.CommandArgument.ToString();
            if (e.CommandName == "Processo")
            {
                if (AlvaraSelecionado == null)
                {
                    CooliteMsg mensagem = new CooliteMsg("Selecione um processo.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();
                }
                else
                {
                    ViProcessoERPCDL p = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(AlvaraSelecionado.Processo.ChaveErpProtocolo);
                    Session["Processo_ID"] = AlvaraSelecionado.Processo.Id;
                    Session["UploadArquivosCMSDK_idProcesso"] = AlvaraSelecionado.Processo.Id;
                    string html = Singleton<ProcessoErpBLL>.Instance.GetInfoProcesso(p.TipoProtocolo, AlvaraSelecionado.Processo.Numero, AlvaraSelecionado.Processo.Exercicio.ToString());

                    TipoProcessoCDL proc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(AlvaraSelecionado.TipoProcesso.Id);
                    List<AtoCDL> atos = SelecionaAtos1.GetAtosSelecionados();
                    atos = SelecionaAtos1.removeAtosFiscalizadosPelaVisaSDR(atos);

                    IList<DocumentoCDL> docs = new List<DocumentoCDL>();// Singleton<DocumentoBLL>.Instance.GetDocumentos(proc.Documentos, atos);
                    //Singleton<VsDocProcessoBLL>.Instance.GetDocProcesso
                    IList<ViDocumentoProcessoCDL> docprocesso = Singleton<ViDocumentoProcessoBLL>.Instance.GetDocumentosProcesso(AlvaraSelecionado.Processo.Id);
                    if (docprocesso != null)
                        foreach (var item in docprocesso)
                        {
                            docs.Add(Singleton<DocumentoBLL>.Instance.SelectByKey(item.IdDocumento));
                        }

                    listaDocConsulta.Items.Clear();
                    int counter = 0;
                    if (docs.Count > 0)
                    {
                        foreach (DocumentoCDL doc in docs)
                        {
                            counter++;
                            listaDocConsulta.Items.Add(Convert.ToString(counter) + " - " + doc.Descricao);
                        }
                    }
                    else
                    {
                        blDocumentos.Items.Add("");
                        blDocumentos.Items.Add("Nenhum documento requerido.");
                    }
                    //                lbProcessoInfo.Text = html;
                    counter = 0;
                    ListaLancamentos.Items.Clear();
                    IList<AlvaraSanitarioLancamentoCDL> lancamentos = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosAlvara(AlvaraSelecionado);
                    if (lancamentos.Count > 0)
                    {
                        foreach (AlvaraSanitarioLancamentoCDL lanc in lancamentos)
                        {
                            counter++;
                            ListaLancamentos.Items.Add(Convert.ToString(counter) + " - Tributo:" + lanc.Lancamento.Tributo.Descricao + " - R$" + lanc.Lancamento.ValorLancamento.ToString("0.00") + " - " + lanc.Lancamento.LancamentoSituacao.Descricao + "/" + lanc.Lancamento.LancamentoSituacaoMotivo.Descricao);
                        }
                    }
                    else
                        ListaLancamentos.Items.Add("Não foram encontrados lançamentos para esse processo.");
                    ComponentesResumoAlvara(true);
                }
            }
            else
                ComponentesResumoAlvara(false);
        }

        private void ComponentesResumoAlvara(bool value)
        {
            lblLancamentos.Visible = value;
            lblDocExigida.Visible = value;
            TabContainerHistorico.Visible = value;
            //lbProcessoInfo.Visible = value;
            HyperLinkAdobe.Visible = value;
            btnResumoProcessso.Visible = value;
        }

        protected void btnBuscarProprietario_Click(object sender, EventArgs e)
        {
            /*GridImoveis.SelectedIndex = -1;
            gridUnidade.SelectedIndex = -1;
            GridImoveis.DataBind();*/
        }

        protected void btnProximoImovel_Click(object sender, EventArgs e)
        {
            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (((pessoa.Tipo == "PJC") || (pessoa.Tipo == "PJ")) && (gridUnidade.SelectedValue == null))
                Master.MostrarErro("Para avançar é necessário informar a Unidade de Avaliação.");
            else
                if ((gridUnidade.SelectedValue == null)
                    && (pessoa.Tipo != "PF")
                    && (pessoa.Tipo != "PFC")
                    && (listaImoveisPesquisa.Count > 0))
                    Master.MostrarErro("Para avançar é necessário informar a Unidade de Avaliação.");
                else
                {
                    PilhaView.Push(ViewImovel);
                    MultiViewAlvara.SetActiveView(ViewAto);
                }
        }

        protected void GridImoveis_SelectedIndexChanged(object sender, EventArgs e)
        {
            //VerificaImovelPessoa();
            gridUnidade.DataBind();
        }

        protected void gridUnidade_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["IdUnidade"] = gridUnidade.SelectedValue;
        }


        protected void ViewImovel_Activate(object sender, EventArgs e)
        {

            /* caso alteracao futura desejar que busque os imoveis do alvara de localizaçao
             * implementar aqui.
             * ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
            if (pessoa.Tipo.Equals("PJC")) {
                Label4.Visible = false;
                btnBuscarProprietario.Visible = false;
                txtNomeProprietario.Visible = false;                
                Label3.Text = "Relação de imóveis disponíveis no Álvara de localização.";                
                odsImovel.SelectMethod = "SelectImovelByIdImovel";                
                odsImovel.SelectParameters.Add("idPessoa", TypeCode.Int32, .ToString());
                odsImovel.DataBind();
                GridImoveis.DataSource = Singleton<ViImovelBLL>.Instance.SelectImovelByIdImovel(UltimoAlvara.Processo.IdImovel);                
                } else {
                Label4.Visible = true;
                btnBuscarProprietario.Visible = true;
                txtNomeProprietario.Visible = true;
                odsImovel.SelectMethod = "SelectByProprietario";
                odsImovel.SelectParameters.Add("nomeProprietario", TypeCode.String, txtNomeProprietario.ToString());
                odsImovel.DataBind();
                Label3.Text = "Escolha o imóvel para o qual será feito a petição do alvará sanitário.";
              */
        }

        private static void SetDataSouce(AlvaraSanitarioCDL UltimoAlvara, ResponseReport Relatorio)
        {
            Relatorio.Report.DataSources.Clear();
            ReportDataSource dsAlvara = new ReportDataSource();
            ReportDataSource dsImovelunidade = new ReportDataSource();
            ReportDataSource dsAtosAlvara = new ReportDataSource();
            ReportDataSource dsDocumentos = new ReportDataSource();
            ReportDataSource dsHistorico = new ReportDataSource();
            ReportDataSource dsRespTecnico = new ReportDataSource();

            List<AlvaraSanitarioCDL> alvara = new List<AlvaraSanitarioCDL>();
            List<ViImovelUnidadeCDL> imovelUnidade = new List<ViImovelUnidadeCDL>();
            List<AtoCDL> atoAlvara = new List<AtoCDL>();
            List<DocumentoCDL> documentos = new List<DocumentoCDL>();
            TipoProcessoCDL proc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(UltimoAlvara.TipoProcesso.Id);
            //IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(proc.Documentos, UltimoAlvara.Atos);

            IList<DocumentoCDL> docs = new List<DocumentoCDL>();
            IList<ViDocumentoProcessoCDL> docprocesso = Singleton<ViDocumentoProcessoBLL>.Instance.GetDocumentosProcesso(UltimoAlvara.Processo.Id);
            if (docprocesso != null)
                foreach (var item in docprocesso)
                {
                    docs.Add(Singleton<DocumentoBLL>.Instance.SelectByKey(item.IdDocumento));
                }

            IList<HistoricoCDL> historico = Singleton<HistoricoBLL>.Instance.GetHistoricoProcesso(UltimoAlvara.Processo.Id);

            //IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(UltimoAlvara.TipoProcesso.Documentos, UltimoAlvara.Atos);
            AlvaraSanitarioCDL alvara1 = UltimoAlvara;
            alvara.Add(UltimoAlvara);
            dsRespTecnico.Name = "ResponsavelTecnicoCDL";
            //Se for baixa, mostra no relatório o responsável baixado
            if (UltimoAlvara.TipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_baixa)
            {
                dsRespTecnico.Value = Singleton<AlvaraSanitarioBLL>.Instance.BuscaResponsavelTecnicoBaixado(UltimoAlvara.Id);
            }
            else
            {
                IList<ResponsavelTecnicoCDL> tecnicos = new List<ResponsavelTecnicoCDL>();
                foreach (ResponsavelTecnicoCDL tecnico in Singleton<AlvaraSanitarioBLL>.Instance.BuscaResponsavelTecnico(UltimoAlvara.Id))
                {
                    bool RespSemBaixa = Singleton<AlvaraSanitarioBLL>.Instance.ProcessoBaixaRT(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, tecnico.Id);
                    if (!RespSemBaixa)
                        tecnicos.Add(tecnico);
                }
                dsRespTecnico.Value = tecnicos;
            }
            dsDocumentos.Name = "DocumentoCDL";
            dsDocumentos.Value = docs;

            dsHistorico.Name = "HistoricoCDL";
            dsHistorico.Value = historico;

            dsImovelunidade.Name = "ViImovelUnidadeCDL";
            List<ViImovelUnidadeCDL> list = new List<ViImovelUnidadeCDL>();
            if (alvara[0].ImovelUnidade != null)
                alvara[0].ImovelUnidade.Imovel.CpfCnpjProprietarioDireito = FEESC.Framework.Util.FormatacaoUtil.FormataCpfCnpj(alvara[0].ImovelUnidade.Imovel.CpfCnpjProprietarioDireito);
            else
                alvara[0].ImovelUnidade = null;

            list.Add(alvara[0].ImovelUnidade);
            dsAtosAlvara.Name = "AtoCDL";
            dsAtosAlvara.Value = alvara[0].Atos;
            dsImovelunidade.Name = "ViImovelUnidadeCDL";
            dsImovelunidade.Value = list;
            dsAlvara.Name = "AlvaraSanitarioCDL";
            dsAlvara.Value = alvara;

            Relatorio.Report.DataSources.Add(dsAtosAlvara);
            Relatorio.Report.DataSources.Add(dsAlvara);
            Relatorio.Report.DataSources.Add(dsImovelunidade);
            Relatorio.Report.DataSources.Add(dsDocumentos);
            Relatorio.Report.DataSources.Add(dsHistorico);
            Relatorio.Report.DataSources.Add(dsRespTecnico);
        }

        private static ResponseReport CriaRelatorio(string pRelatorio)
        {
            ResponseReport Relatorio = new ResponseReport(pRelatorio);
            return Relatorio;
        }

        private void CriaRelatorio(AlvaraSanitarioCDL UltimoAlvara)
        {
            ResponseReport Relatorio = CriaRelatorio("~/Reports/InfoProcesso.rdlc");
            ReportParameter[] RptParameters = SetParameters();
            SetDataSouce(UltimoAlvara, Relatorio);
            Relatorio.Render(ResponseReport.ReportFormat.PDF, RptParameters);
        }

        private static ReportParameter[] SetParameters()
        {
            ReportParameter[] RptParameters = new ReportParameter[1];

            RptParameters[0] = new ReportParameter("USUARIO_LOGADO", Singleton<PessoaLogada>.Instance.GetPessoaLogada().Nome.ToString());
            return RptParameters;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (AlvaraSelecionado != null)
                CriaRelatorio(AlvaraSelecionado);
        }

        protected void GridTecnico_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (CacheTecnicos != null)
                {
                    foreach (ResponsavelTecnicoCDL res in CacheTecnicos)
                    {
                        if (res.Id == ((ResponsavelTecnicoCDL)e.Row.DataItem).Id)
                        {
                            System.Web.UI.WebControls.LinkButton lkbt = (System.Web.UI.WebControls.LinkButton)e.Row.FindControl("LinkButton1");
                            lkbt.Visible = true;
                        }
                    }
                }
            }
        }

        protected void btnIncluirAto_Click(object sender, EventArgs e)
        {
            PilhaView.Push(ViewGridAlvara);
            TipoProcesso = TipoProcessoCDL.proc_Inclusao_ato;
            CopiaListasUltimoAlvara();
            PilhaView.Push(ViewAto);
            MultiViewAlvara.SetActiveView(ViewAto);
        }

        #region Pesquisa imóveis

        protected void btPesquisaImovel_Click(object sender, EventArgs e)
        {
            CooliteMsg msg = new CooliteMsg("Não foram encontrados imóveis com as informações fornecidas.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO);
            msg.AdicionaBotao("Ok", TipoBotao.Ok);
            BairroCDL bairro = null;
            string descBairro = string.Empty;
            if (DataViewLookupBairro.SelectedValue != string.Empty)
            {
                bairro = Singleton<BairroBLL>.Instance.SelectByKey(int.Parse(DataViewLookupBairro.SelectedValue));
                descBairro = bairro.Descricao;
            }
            if ((txtCPF_CNPJ_Imovel.Text == string.Empty) && (bairro == null) && (DropDownListDescLograd.SelectedItem.Text == string.Empty || DropDownListDescLograd.SelectedItem.Text == "SELECIONE") && (txtNumero.Text == string.Empty) && (txtCep.Text == string.Empty))
            {
                msg.Mensagem = "Ao menos um critério para pesquisa deve ser informado!";
                msg.ShowMessage();
            }
            else
            {
                IList<ViImovelCDL> imoveis = Singleton<ViImovelBLL>.Instance.PesquisaImovel(txtCPF_CNPJ_Imovel.Text, "", "", descBairro, DropDownListDescLograd.SelectedItem.Text, txtNumero.Text, "", txtCep.Text);
                listaImoveisPesquisa = imoveis;
                if (imoveis != null)
                {
                    ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                    Session["idpessoa"] = pessoa.Id;
                    GridImoveis.DataSource = imoveis;
                    GridImoveis.DataBind();
                    if (imoveis.Count == 0)
                    {
                        msg.ShowMessage();
                    }
                }
            }
        }

        protected void GridImoveis_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridImoveis.PageIndex = e.NewPageIndex;
            GridImoveis.DataSource = listaImoveisPesquisa;
            GridImoveis.DataBind();
        }

        #endregion

        protected void BtnSegundaVia_Click(object sender, EventArgs e)
        {
            TipoProcesso = TipoProcessoCDL.proc_alvara_segunda_via;
            CopiaListasUltimoAlvara();
            PilhaView.Push(ViewGridAlvara);
            MultiViewAlvara.SetActiveView(ViewConcluir);
        }

        private string CriaParametrosListaSocios(AlvaraSanitarioCDL alvara)
        {
            String listaSocios = "";
            if (alvara != null)
            {
                if (alvara.Pessoa != null)
                {
                    if (alvara.Pessoa.Socios != null)
                    {
                        foreach (ViPessoaTodasCDL socio in alvara.Pessoa.Socios)
                        {
                            listaSocios += socio.Nome + "; ";
                        }
                    }
                }
            }
            return listaSocios;
        }

        private string CriaParametrosListaResponsavel(AlvaraSanitarioCDL alvara)
        {
            String listaResponsavel = "";
            if (alvara != null)
            {
                if (alvara.Tecnicos != null)
                {
                    foreach (ResponsavelTecnicoCDL tecnico in alvara.Tecnicos)
                    {
                        listaResponsavel += tecnico.Pessoa.Nome + "; ";
                    }
                }
            }
            return listaResponsavel;
        }

        private String CriaParametrosListaAtos(AlvaraSanitarioCDL alvara)
        {
            String listaAtos = "";
            if (alvara != null)
            {
                if (alvara.Atos != null)
                {
                    foreach (AtoCDL ato in alvara.Atos)
                    {
                        listaAtos += ato.Descricao + " (" + ato.Codigo + "); ";
                    }
                }
            }
            return listaAtos;
        }

        protected void btnImprimir_Click(object sender, EventArgs e)
        {
            if (UltimoAlvara != null)
            {
                List<AlvaraSanitarioCDL> listaAlvara = new List<AlvaraSanitarioCDL>();
                listaAlvara.Add(UltimoAlvara);
                if (listaAlvara.Count > 0)
                {
                    ResponseReport Relatorio = CriaRelatorio("~/Reports/Alvara.rdlc");

                    ReportParameter[] RptParameters = new ReportParameter[4];
                    RptParameters[0] = new ReportParameter("Atos", CriaParametrosListaAtos(UltimoAlvara));
                    RptParameters[1] = new ReportParameter("Responsaveis", CriaParametrosListaResponsavel(UltimoAlvara));
                    RptParameters[2] = new ReportParameter("Socios", CriaParametrosListaSocios(UltimoAlvara));
                    RptParameters[3] = new ReportParameter("USUARIO_LOGADO", Singleton<PessoaLogada>.Instance.GetPessoaLogada().Nome.ToString());

                    ReportDataSource ds = new ReportDataSource();
                    ds.Value = listaAlvara;
                    ds.Name = "AlvaraSanitarioCDL";

                    Relatorio.Report.DataSources.Add(ds);
                    Relatorio.Render(ResponseReport.ReportFormat.PDF, RptParameters);
                }

            }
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
                if (tipoProc.Documentos != null)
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

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Session["Manutencao"] = "S";
            Response.Redirect("~/Pages/Visa/Publico/ResponsavelTecnico.aspx");
        }

        protected void HlEnviar_Click(object sender, EventArgs e)
        {
            if (AlvaraSelecionado != null)
            {
                if ((AlvaraSelecionado.Processo != null) && (!AlvaraSelecionado.AlvaraEmitido()))
                {
                    /*   IList<VsDocProcessoCDL> docprocesso = Singleton<VsDocProcessoBLL>.Instance.GetListaDocProcesso(AlvaraSelecionado.Processo.Id);
                       if (docprocesso.Count > 0)*/
                    Response.Redirect("~/Pages/ArquivoUpload.aspx");
                    /*  else
                      {
                          if (AlvaraSelecionado.Processo.DataAbertura.Value.Year >= DateTime.Now.Year)
                          {
                              /*CooliteMsg mensagem = new CooliteMsg("O Processo não possui documentos. O sistema irá vincular os documentos necessários para esse processo", "Aviso", Coolite.Ext.Web.MessageBox.Button.YESNO, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                              mensagem.AdicionaBotao("OK", "Grava()", TipoBotao.Yes);
                              //mensagem.AdicionaBotao("Não", TipoBotao.No);
                              mensagem.ShowMessage();*/
                    //    Grava();
                    //   }
                    // }
                }
            }
            else
            {
                Session["UploadArquivosCMSDK_idProcesso"] = 0;
                Session["Processo_ID"] = 0;
                CooliteMsg mensagem = new CooliteMsg("Selecione um processo.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
        }

        //  [AjaxMethod]
        public void Grava()
        {
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            int ok = Singleton<VsDocProcessoBLL>.Instance.GravaDocumentos(AlvaraSelecionado.Processo.Id, AlvaraSelecionado.TipoProcesso.Id);
            if (ok == 1)
            {
                Session["UploadArquivosCMSDK_idProcesso"] = AlvaraSelecionado.Processo.Id;
                CooliteMsg mensagem = new CooliteMsg("Concluído com sucesso, clique novamente em 'Enviar Arquivo'.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else
            {
                Session["UploadArquivosCMSDK_idProcesso"] = 0;
                CooliteMsg mensagem = new CooliteMsg("Erro tente novamente mais tarde.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
        }
    }
}

