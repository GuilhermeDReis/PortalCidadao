using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model;
using FEESC.Model.BLL.Cartografia;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Drawing;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedorConsulta : System.Web.UI.Page
    {
        public int IdPessoaLogada { get; set; }

        public RetornoUsuario RetornoUsuario { get; set; }

        //public RetornoUsuario RetornoUsuarioMensagem { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                if (Singleton<CaCadastroAvisoBLL>.Instance.ExisteAvisoAtivo(13, DateTime.Now))
                    pupAviso.ShowOnPageLoad = true;

            var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (pessoaLogada == null && Session["Contador"] == null)
                Response.Redirect("~/Default.aspx");

            //var idPessoaLogada = 0;
            IdPessoaLogada = 0;

            if (pessoaLogada != null)
                IdPessoaLogada = pessoaLogada.Id;
            else if (Session["Contador"] != null)
                IdPessoaLogada = (Session["Contador"] as ViPessoaTodasCDL).Id;

            var qntBoletinsRascunho = Singleton<BcBoletimInformacaoBLL>.Instance.RetornaQuantBoletinsDeRascunhoPorIdPessoaCadastro(IdPessoaLogada);

            if (qntBoletinsRascunho > 0)
            {
                var palavraBoletim = " boletim salvo";

                if (qntBoletinsRascunho > 1)
                    palavraBoletim = " boletins salvos";

                lblQntBicinsSalvosCmRascunho.Text = "Você possui " + qntBoletinsRascunho + palavraBoletim + " como rascunho.";
                btPreencherNovo.ClientSideEvents.Click = @"function(s, e) {popupBoletinsDeRascunho.Show();}";
            }
        }

        protected bool VerificaLancamentosInativosPagos(int idBoletim)
        {
            var retorno = true;

            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

            //var pendenciasDA = Singleton<LancamentoBLL>.Instance.RetornarLancamentosDA(boletim.Cmc);

            if (boletim.Processo == null)
            {
                return true;
            }

            bool existeTaxaEmAberto = Singleton<LancamentoBLL>.Instance.VerificaSeTemLancamentoEmAbertoPorIdProcesso(boletim.Processo.Id);

            if (existeTaxaEmAberto)
            {
                retorno = false;
            }

            return retorno;
        }

        protected void gvConsultas_CustomButtonCallback(object sender, DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID != "documentos")
                return;

            var idBoletim = Convert.ToInt32(gvConsultas.GetRowValues(e.VisibleIndex, "Id"));

            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

            if (boletim.TipoServico == BcBoletimTipoServico.BaixaNormal || boletim.TipoServico == BcBoletimTipoServico.BaixaRetroativa)
            {
                ASPxWebControl.RedirectOnCallback("PracaEmpreendedorBaixa/PracaEmpreendedorDocumentosBaixa.aspx?idPjContrib=" + boletim.IdPessoaCadastro + "&b=" + new ClassUCrypt().Encrypt(idBoletim + ""));
            }
            else
            {
                ASPxWebControl.RedirectOnCallback("PracaEmpreendedorDocumentos.aspx?b=" + new ClassUCrypt().Encrypt(idBoletim + ""));
            }
        }

        protected void gvConsultas_HtmlRowPrepared(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (gvConsultas.VisibleRowCount == 0)
                return;

            var status = (EnumBcBoletimStatus)gvConsultas.GetRowValues(e.VisibleIndex, "Status");
            var idBoletim = (EnumBcBoletimStatus)gvConsultas.GetRowValues(e.VisibleIndex, "Id");
            var taxasPagas = !VerificaLancamentosInativosPagos(Convert.ToInt32(idBoletim));
            var backColor = new Color();
            var foreColor = new Color();

            switch (status)
            {
                case EnumBcBoletimStatus.AguardandoEnvioDocumentos:
                    {
                        backColor = StatusAndamento.AguardandoEnvioDocumentos.BackColor;
                        foreColor = StatusAndamento.AguardandoEnvioDocumentos.ForeColor;
                        break;
                    }
                case EnumBcBoletimStatus.AguardandoRetificacaoDocumentos:
                    {
                        backColor = StatusAndamento.AguardandoRetificacaoDocumentos.BackColor;
                        foreColor = StatusAndamento.AguardandoRetificacaoDocumentos.ForeColor;
                        break;
                    }
                case EnumBcBoletimStatus.Cancelado:
                    {
                        backColor = StatusAndamento.Cancelado.BackColor;
                        foreColor = StatusAndamento.Cancelado.ForeColor;
                        break;
                    }
            }

            //verifica se nao tem outras pendencias antes do processo ir para frente que nao podem ser definidas com status exemplo: lançamentos pagos.
            backColor = taxasPagas && status == EnumBcBoletimStatus.AguardandoAnaliseDocumentos ?
               StatusAndamento.AguardandoPagamentoDeTaxas.BackColor : backColor;

            foreColor = taxasPagas && status == EnumBcBoletimStatus.AguardandoAnaliseDocumentos ?
              StatusAndamento.AguardandoPagamentoDeTaxas.ForeColor : foreColor;

            e.Row.BackColor = backColor;
            e.Row.ForeColor = foreColor;

        }

        protected void odsBoletins_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            if (pessoaLogada != null)
                e.InputParameters["idPessoa"] = pessoaLogada.Id;
            else if (Session["Contador"] != null)
                e.InputParameters["idPessoa"] = (Session["Contador"] as ViPessoaTodasCDL).Id;
        }

        protected void odsGridBoletinsConcluidos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var cnpj = tbxCnpj.Text;
            var razaoSocial = tbxRazaoSocial.Text;
            var numConsulta = tbxNumConsulta.Text;

            var cmc = 0;

            if (spinCmc.Number > 0)
                cmc = Convert.ToInt32(spinCmc.Number);

            if (cnpj.Equals("") && cmc == 0 && razaoSocial.Equals("") && numConsulta.Equals(""))
            {
                e.Cancel = true;
                return;
            }

            e.InputParameters["cnpj"] = cnpj;
            e.InputParameters["cmc"] = cmc;
            e.InputParameters["razaoSocial"] = razaoSocial;
            e.InputParameters["numeroConsulta"] = numConsulta;
        }

        protected void gridBoletinsConcluidos_HtmlRowPrepared(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (gridBoletinsConcluidos.VisibleRowCount > 0)
                e.Row.BackColor = Color.LightGreen;
        }

        protected void callbackCancelarBicim_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                //var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Convert.ToInt32(e.Parameter));

                //if (boletim.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos || boletim.Status == EnumBcBoletimStatus.AguardandoAnaliseDocumentos)
                //{
                //    Master.MostrarAvisoCallback("Este boletim não pode ser cancelado pois já foi enviado para análise.", callbackCancelarBicim);
                //    trans.Rollback();
                //    return;
                //}

                //boletim.Status = EnumBcBoletimStatus.Cancelado;

                //Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);
                var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

                var idPessoaqueCancelouProcesso = 0;

                if (pessoaLogada != null)
                {
                    idPessoaqueCancelouProcesso = pessoaLogada.Id;
                }
                else if (Session["Contador"] != null)
                {
                    idPessoaqueCancelouProcesso = (Session["Contador"] as ViPessoaTodasCDL).Id;
                }
                else
                {
                    RetornoUsuario.BooleanRetorno = false;
                    RetornoUsuario.AdicionaNotificacoes(Notification.BAIXA_Erro_Pessoa_Nao_Encontrada);

                    Master.MostrarAvisoCallback(RetornoUsuario.MensagemUsuarioToString(RetornoUsuario.Notifications), callbackCancelarBicim);
                    trans.Rollback();
                    return;
                }

                RetornoUsuario = Singleton<BcBoletimInformacaoBLL>.Instance.CancelaBicim(Convert.ToInt32(e.Parameter), memoMotivoCancelamento.Text, pessoaLogada.Id);

                if (RetornoUsuario.BooleanRetorno)
                {
                    trans.Commit();
                }
                else
                {
                    Master.MostrarAvisoCallback(RetornoUsuario.MensagemUsuarioToString(RetornoUsuario.Notifications), callbackCancelarBicim);
                    trans.Rollback();
                    return;
                }

            }
            catch (Exception ex)
            {
                var mensagem = "Erro ao tentar cancelar um boletim, ID: " + e.Parameter;

                trans.Rollback();

                var token = Global.Log(mensagem, ex);

                Master.MostrarAvisoCallback("Ops! Algo inesperado aconteceu, tente novamente ou informe a praça do cidadão. Código: " + token.Token, callbackCancelarBicim);
            }
        }

        protected void gvConsultas_CustomButtonInitialize(object sender, DevExpress.Web.ASPxGridViewCustomButtonEventArgs e)
        {
            var statusBoletim = (EnumBcBoletimStatus)gvConsultas.GetRowValues(e.VisibleIndex, "Status");

            if (e.ButtonID.Equals("documentos"))
            {
                var tipoServico = (BcBoletimTipoServico)gvConsultas.GetRowValues(e.VisibleIndex, "TipoServico");

                //e.Visible = DevExpress.Utils.DefaultBoolean.True;

                switch (statusBoletim)
                {
                    case EnumBcBoletimStatus.AguardandoEnvioDocumentos:
                        e.Visible = DevExpress.Utils.DefaultBoolean.Default;
                        break;
                    case EnumBcBoletimStatus.AguardandoAnaliseDocumentos:
                        e.Visible = DevExpress.Utils.DefaultBoolean.False;
                        break;
                    case EnumBcBoletimStatus.AguardandoRetificacaoDocumentos:
                        e.Visible = DevExpress.Utils.DefaultBoolean.Default;

                        break;
                    case EnumBcBoletimStatus.EmpreendimentoInscrito:
                        break;
                    case EnumBcBoletimStatus.Cancelado:
                        e.Visible = DevExpress.Utils.DefaultBoolean.False;
                        break;
                    case EnumBcBoletimStatus.SalvoComoRascunho:
                        e.Visible = DevExpress.Utils.DefaultBoolean.False;
                        break;
                    case EnumBcBoletimStatus.AguardandoAnalise:
                        e.Visible = DevExpress.Utils.DefaultBoolean.False;
                        break;
                    case EnumBcBoletimStatus.EmpreendimentoBaixado:
                        break;
                    default:
                        break;
                }

            }
            else if (e.ButtonID.Equals("cancelar_bicim"))
            {
                if (statusBoletim == EnumBcBoletimStatus.Cancelado)
                    e.Visible = DevExpress.Utils.DefaultBoolean.False;
                else
                    e.Visible = DevExpress.Utils.DefaultBoolean.Default;
            }
            else if (e.ButtonID.Equals("motivo_cancelamento"))
            {
                if (statusBoletim == EnumBcBoletimStatus.Cancelado)
                    e.Visible = DevExpress.Utils.DefaultBoolean.Default;
                else
                    e.Visible = DevExpress.Utils.DefaultBoolean.False;
            }
        }

        protected void callbackVisualizarMotivoCancBicim_Callback(object sender, CallbackEventArgsBase e)
        {
            var idBoletim = Convert.ToInt32(gvConsultas.GetRowValues(Convert.ToInt32(e.Parameter), "Id"));

            var boletimCancelado = Singleton<BcBoletimCanceladoBLL>.Instance.RetornaBoletimCanceladoPorIdBoletim(idBoletim);

            if (boletimCancelado != null)
            {
                if (boletimCancelado.IdUsuarioCancSiatuWeb.HasValue)
                    lblUsuarioCancelamento.Text = "Boletim cancelado pela Praça do Empreendedor, qualquer dúvida entre em contato.";
                else if (boletimCancelado.IdPessoaCancPortal.HasValue)
                    lblUsuarioCancelamento.Text = Singleton<PessoaBLL>.Instance.SelectByKey(boletimCancelado.IdPessoaCancPortal.Value).Nome;

                lblDataCancelamento.Text = boletimCancelado.DataCancelamento.ToString(@"dd/MM/yyyy HH:mm");

                if (!String.IsNullOrEmpty(boletimCancelado.MotivoCancelamento))
                    lblMotivoCancelamento.Text = boletimCancelado.MotivoCancelamento;
                else
                    lblMotivoCancelamento.Text = "Não foi descrito nenhum motivo para o cancelamento deste BICIM.";
            }
        }

        protected void odsBoletinsSalvosComoRascunho_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            if (pessoaLogada != null)
                e.InputParameters["idPessoa"] = pessoaLogada.Id;
            else if (Session["Contador"] != null)
                e.InputParameters["idPessoa"] = (Session["Contador"] as ViPessoaTodasCDL).Id;
        }

        protected void callbackExcluirRascunho_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<BcBoletimInformacaoBLL>.Instance.DeletarBoletim(Convert.ToInt32(e.Parameter), trans);
                trans.Commit();

                var idPessoaLogada = 0;
                var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoaLogada != null)
                    idPessoaLogada = pessoaLogada.Id;
                else if (Session["Contador"] != null)
                    idPessoaLogada = (Session["Contador"] as ViPessoaTodasCDL).Id;

                var qntBoletinsRascunho = Singleton<BcBoletimInformacaoBLL>.Instance.RetornaQuantBoletinsDeRascunhoPorIdPessoaCadastro(idPessoaLogada);

                if (qntBoletinsRascunho > 0)
                {
                    var palavraBoletim = " boletim salvo";

                    if (qntBoletinsRascunho > 1)
                        palavraBoletim = " boletins salvos";

                    e.Result = "Você possui " + qntBoletinsRascunho + palavraBoletim + " como rascunho.;";
                }
                else
                {
                    e.Result = "Você não possui nenhum boletim salvo como rascunho.;";
                }

                e.Result += "Rascunho excluído com sucesso!!!";
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                //var testeerro = Notification.BICIM_Erro_Generico;
                //e.Result = "erro;Ops! Desculpe, algo inesperado aconteceu, tente novamente ou informe a Praça do Empreendedor. Código: " + tk.Token;

                e.Result = string.Format("{0};{1}{2}", (Notification.BICIM_Erro_Generico).NomePropriedade, (Notification.BICIM_Erro_Generico).Mensagem, tk.Token);
            }
        }

        protected void pupAviso_Init(object sender, EventArgs e)
        {
            var aviso = Singleton<CaCadastroAvisoBLL>.Instance.RetornaAvisosAtivosPorAplicacao(13);
            if (aviso != null)
            {
                bimConteudo.ContentBytes = aviso.Conteudo;

                System.Drawing.Image image = System.Drawing.Image.FromStream(new System.IO.MemoryStream(aviso.Conteudo));

                var width = image.Width;
                var height = image.Height;


                while (width > 1000 || height > 1000)
                {
                    width = width / 2;
                    height = height / 2;
                }

                pupAviso.JSProperties.Add("cpSize", width + "|" + height);
            }
        }

        protected void callbackDeletarBicim_Callback(object source, CallbackEventArgs e)
        {
            var idBoletim = Convert.ToInt32(e.Parameter);

            RetornoUsuario = new RetornoUsuario();

            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

                //chamado - 1736 => Por soicitação da praça, agora é permitido cancelar bicim quando estiver em análise.

                //if (boletim.Status == EnumBcBoletimStatus.AguardandoRetificacaoDocumentos || boletim.Status == EnumBcBoletimStatus.AguardandoAnaliseDocumentos)
                //{
                //    e.Result = Notification.BICIM_Boletim_ja_esta_em_analise.Mensagem; // "aviso;Este boletim não pode ser deletado pois já foi enviado para análise.";
                //    trans.Rollback();
                //    return;
                //}

                boletim.Deletado = true;

                Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);

                RetornoUsuario = Singleton<PessoaPjContribuinteBLL>.Instance.RetiraProcessoDeEncerramentoDaPessoa(boletim.Cmc, boletim.Processo.Id);

                if (RetornoUsuario.BooleanRetorno)
                {
                    trans.Commit();
                }

                e.Result = "ok;Boletim deletado com sucesso.";
            }
            catch (Exception ex)
            {
                trans.Rollback();

                var tk = Global.Log(ex);

                e.Result = "erro;Erro ao tentar deletar boletim. Código: " + tk.Token;
            }
        }

        public string VerificaseExisteProcessoDeBaixaEmAndamento()
        {
            var pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            var msg = string.Empty;

            var retorno = Singleton<BcBoletimInformacaoBLL>.Instance.VerificaSeJaTemUmProcessoDeBaixaAbertoParaCMCInformado(pessoa.Cmc);

            return retorno.MensagemUsuarioToString(retorno.Notifications);
        }

        protected void cbBtProcessosBaixa_Callback(object source, CallbackEventArgs e)
        {
            e.Result = VerificaseExisteProcessoDeBaixaEmAndamento();
            Master.FPopupAvisoBarra1.ApresentarMensagemCallback(e.Result, 6000, Color.Red, Color.Black, cbBtProcessosBaixa);

        }
    }

    public class StatusAndamento
    {
        private StatusAndamento(Color bcolor, Color fcolor)
        {
            BackColor = bcolor;
            ForeColor = fcolor;
        }

        public Color BackColor { get; set; }
        public Color ForeColor { get; set; }

        public static StatusAndamento AguardandoEnvioDocumentos { get { return new StatusAndamento((Color)new WebColorConverter().ConvertFrom("#b3e5fc"), Color.Black); } }
        public static StatusAndamento AguardandoRetificacaoDocumentos { get { return new StatusAndamento((Color)new WebColorConverter().ConvertFrom("#fff59d"), Color.Black); } }
        public static StatusAndamento Cancelado { get { return new StatusAndamento((Color)new WebColorConverter().ConvertFrom("#79FFE5"), Color.Black); } }
        public static StatusAndamento AguardandoPagamentoDeTaxas { get { return new StatusAndamento(Color.Tomato, Color.Black); } }
        public static StatusAndamento Default { get { return new StatusAndamento(Color.Transparent, Color.Black); } }

    }
}