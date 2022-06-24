using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.Text;
using CodigoDeBarras;
using System.IO;
using NHibernate.Mapping;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL.Visa;
using FEESC.Report.Siatu.Alvara;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Report.Siatu;

namespace FEESC.Web.App.Pages.Siatu.Mobiliario
{
    public partial class EmissaoAlvara : System.Web.UI.Page
    {

        private List<EmissaoAlvaraLancamento> LancamentosParaEmissao
        {
            get
            {
                if (Session["FEESC_LANCAMENTOS"] == null)
                    Session["FEESC_LANCAMENTOS"] = new List<EmissaoAlvaraLancamento>();

                return Session["FEESC_LANCAMENTOS"] as List<EmissaoAlvaraLancamento>;
            }
            set
            {
                Session["FEESC_LANCAMENTOS"] = value;
            }
        }

        private Random random = new Random();

        public string HTMLBoletoSession
        {
            get { return (string)Session["boleto"]; }
            set { Session["boleto"] = value; }
        }

        public int SituacaoPessoAlvara
        {
            get { return (int)Session["situacaoalvara"]; }
            set { Session["situacaoalvara"] = value; }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Redirect("~/Default.aspx");

            if (!IsPostBack)
            {
                LancamentosParaEmissao = new List<EmissaoAlvaraLancamento>();

                btnImprimirBoleto.Enabled = false;
                btImprimirAlvara.Enabled = false;
                Session["EmissaoAlvara"] = "S";

            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null || Singleton<PessoaLogada>.Instance.GetPessoaLogada().Cmc == null)
                    Response.Redirect("~/Default.aspx?returnUrl=/Pages/Siatu/Mobiliario/EmissaoAlvara.aspx");

                var cmcPessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Cmc;
                var pessoaPj = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(cmcPessoaLogada);
                if (pessoaPj == null)
                {
                    DevExpressMessage.ShowMessage("Não existe pessoa jurídica contribuinte com o CMC: " + cmcPessoaLogada);
                }
                else
                {
                    Session["situacaoalvara"] = pessoaPj.IdPessoaSituacaoAlvara;
                    if (pessoaPj.EhMei != null && pessoaPj.EhMei.Equals("S"))
                    {
                        var tributoIssTll = Singleton<TributoBLL>.Instance.SelectByKey(3);
                        if (pessoaPj.DataCadastro != null)
                        {
                            // deixar fixo somente os últimos 5 anos. Não mostrar registros anteriores a esse período
                            // diminui 4 pois o ano atual tb conta como um ano válido
                            var anoLimite = DateTime.Now.Year - 4; // pessoaPj.DataCadastro.Value.Year;
                            
                            for (int i = DateTime.Now.Year; i >= anoLimite; i--)
                                AdicionarNovoLancamentoDeEmissao(null, i);
                        }
                        else
                        {
                            // deixar fixo somente os últimos 5 anos. Não mostrar registros anteriores a esse período
                            // diminui 4 pois o ano atual tb conta como um ano válido
                            var anoLimite = DateTime.Now.Year - 4; // pessoaPj.DataAbertura.Year - 5;

                            for (int i = DateTime.Now.Year; i >= anoLimite; i--)
                                AdicionarNovoLancamentoDeEmissao(null, i);
                        }
                    }
                    else
                    {
                        IList<LancamentoCDL> listaLanc = Singleton<LancamentoBLL>.Instance.GetLancamentosISSPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);

                        var dataFimRenovacao = Singleton<LancamentoBLL>.Instance.GetPeriodoAlvaraRenovacao();

                        
                        //empresas antigas com lançamentos
                        if (listaLanc != null) //chamado 4934
                        {
                            if (dataFimRenovacao.Year < DateTime.Now.Year)
                            {
                                (Master as Page).MostrarAviso("Não foi configurado período para o exercício atual.");
                                return;
                            }

                            foreach (var lanc in listaLanc)
                            {

                                if (DateTime.Now.Date > dataFimRenovacao.Date)
                                {
                                    //mostra lançamento exercicio atual
                                    AdicionarNovoLancamentoDeEmissao(lanc, 0);
                                }
                                else
                                {
                                    //mostra lançamento exercicio passado
                                    AdicionarNovoLancamentoDeEmissao(lanc, lanc.Exercicio);
                                }
                            }
                        }
                        else
                        // Osvaldo
                        //empresas antigas sem lançamentos
                        if ((listaLanc == null || !listaLanc.Where(item => item.DataEmissao.Year == pessoaPj.DataAbertura.Year).Any()))
                        {

                            //se não existem lançamentos, procura lançamento pelo exercício anterior
                            //IList<LancamentoCDL> listalancs = Singleton<LancamentoBLL>.Instance.GetLancamentosISSPessoaExercicio(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, pessoaPj.DataAbertura.Year);
                            IList<LancamentoCDL> listalancs = Singleton<LancamentoBLL>.Instance.GetLancamentosISSPessoaExercicio(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, (DateTime.Now.Year - 1));

                            var listaIdLancamentos = LancamentosParaEmissao.Select(x => x.Id);

                            //empresa antiga
                            if (pessoaPj.DataAbertura.Year < DateTime.Now.Year)
                            {
                                if (listalancs != null)
                                {
                                    foreach (var lanc in listalancs)
                                    {
                                        if (!listaIdLancamentos.Any(x => x == lanc.Id))
                                            AdicionarNovoLancamentoDeEmissao(lanc, 0);
                                    }
                                }
                                else //renovação, sem lançamentos do exercício anterior nem do atual
                                {
                                    var isencoes = Singleton<IsencaoBLL>.Instance.SelectIsencoesByIdPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                                    //se for renovacao (empresa velha) e não tiver lançamentos, mostra lançamento isento do ano anterior (confirmar isso)
                                    if (!isencoes.Any())
                                    {
                                        (Master as Page).MostrarAviso("Esse cadastro não possui lançamentos e não está cadastrado como isento.");
                                        return;
                                    }
                                    else
                                    {
                                        AdicionarNovoLancamentoDeEmissao(null, DateTime.Now.Year - 1);
                                    }
                                    
                                    //se for renovação, não tiver lançamentos e não tiver cadastrado como isento
                                }

                            }
                            //empresas novas
                            else
                            {
                                //Alterado deixando regra definida pela prefeitura (deixar igual MEI) - chamado 3513
                                //AdicionarNovoLancamentoDeEmissao(null, pessoaPj.DataAbertura.Year);
                                if (pessoaPj != null)
                                {
                                    //for (int i = DateTime.Now.Year; i >= pessoaPj.DataCadastro.Value.Year; i--)
                                    AdicionarNovoLancamentoDeEmissao(null, DateTime.Now.Year);
                                }
                            }
                        }
                    }
                }
            }

            if ((!this.IsPostBack) || (this.Session["CaptchaImageText"] == null)) // (!this.IsPostBack) 
                this.Session["CaptchaImageText"] = GenerateRandomCode();

            if (Session["msgCaptcha"] != null)
            {
                // lbMensagem.Text = (String)Session["msgCaptcha"];
                Session["msgCaptcha"] = null;
            }

            AtualizarGridLancamentos();
        }

        private void AtualizarGridLancamentos()
        {
            gvLancamentos.DataSource = LancamentosParaEmissao;
            gvLancamentos.DataBind();
        }

        private string GenerateRandomCode()
        {
            string s = "";
            for (int i = 0; i < 6; i++)
                s = String.Concat(s, this.random.Next(10).ToString());
            return s;
        }

        //private void Imprimir()
        //{
        //    ViParcelaCarneCDL pc = Singleton<ViParcelaCarneBLL>.Instance.SelectByKey(int.Parse(gvParcelas.GetSelectedFieldValues("Id")[0].ToString()));
        //    DateTime DataVencGuia;
        //    if (pc.DataVencimento >= DateTime.Now.Date)
        //        DataVencGuia = pc.DataVencimento;
        //    else DataVencGuia = DateTime.Now.AddDays(5);

        //    DocArrecadacaoCDL docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(pc.IdLancamento,
        //         int.Parse(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id.ToString()),
        //         "EMISSÃO ISS ON-LINE",
        //         pc.Id,
        //         DataVencGuia.ToString("dd/MM/yyyy"), Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);
        //    LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(pc.IdLancamento);
        //    ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(
        //        lanc.Tributo,
        //        DateTime.Now.Year);
        //    ViPessoaTodasCDL pess = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lanc.Pessoa.Id);
        //    BoletoCDL boleto = Singleton<BoletoBLL>.Instance.AddBoleto(lanc, docArrecadacao, paransBanco);
        //    StringBuilder boletoHTML = new StringBuilder();
        //    HTMLBoleto geraBoleto = new HTMLBoleto();
        //    geraBoleto.ImagesFolder = "../../../Images/CodigoDeBarras";
        //    geraBoleto.MontaInicioArquivo(boletoHTML);
        //    geraBoleto.AddBoleto(boleto, boletoHTML);
        //    HTMLBoletoSession = boletoHTML.ToString();
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Visa/Publico/ImpressaoBoleto.aspx');", true);
        //}

        protected void Imprimir()
        {
         
            try
            {

                ViParcelaCarneCDL pc = Singleton<ViParcelaCarneBLL>.Instance.SelectByKey(int.Parse(gvParcelas.GetSelectedFieldValues("Id")[0].ToString()));
                DateTime DataVencGuia;
                if (pc.DataVencimento >= DateTime.Now.Date)
                    DataVencGuia = pc.DataVencimento;
                else DataVencGuia = DateTime.Now.AddDays(5);

                DocArrecadacaoCDL docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(pc.IdLancamento,
                     int.Parse(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id.ToString()),
                     "EMISSÃO ISS ON-LINE",
                     pc.Id,
                     DataVencGuia.ToString("dd/MM/yyyy"), Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);
                LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(pc.IdLancamento);
                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(
                    lanc.Tributo,
                    DateTime.Now.Year);
                ViPessoaTodasCDL pess = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lanc.Pessoa.Id);

                byte[] rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                {
                    CpfCnpj = lanc.Pessoa.CpfCnpj,
                    IdPessoa = lanc.Pessoa.Id,
                    IdTributo = lanc.Tributo.Id,
                    DocArrecadacao = docArrecadacao
                }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaPdfBoleto);



                Response.Buffer = true;
                Response.Clear();


                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                Response.BinaryWrite(rel);
                Response.Flush();



            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnImprimirBoleto_Click(object sender, EventArgs e)
        {
            try
            {
                List<object> l = gvParcelas.GetSelectedFieldValues("Id");
                if (l.Count != 0)
                    Imprimir();
                else
                    DevExpressMessage.ShowMessage("Selecione a parcela a ser impressa.");
            }
            catch (Exception ex)
            {
                DevExpressMessage.ShowMessage(ex.Message);
            }
        }

        protected void ASPxButton1_Click(object sender, EventArgs e)
        {

            try
            {
                byte[] arquivo = null;

                WSAlvara.Alvara serviceAlvara = new WSAlvara.Alvara();

                var usuarioLogado = (SisUsuarioCDL)Session["USUARIO_PRACA"];
                int? idUsuario = usuarioLogado != null ? (int?)usuarioLogado.Id : null;

                var contadorLogado = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                int? idContadorLogado = null;
                if (!idUsuario.HasValue)
                    idContadorLogado = contadorLogado != null ? (int?)contadorLogado.Id : null;

                var idLancamento = int.Parse(gvLancamentos.GetSelectedFieldValues("Id")[0].ToString());

                if (idLancamento == 0)
                {
                    var exercicio = Convert.ToInt32(gvLancamentos.GetSelectedFieldValues("Exercicio")[0]);
                    var idPessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;

                    arquivo = serviceAlvara.EmitirAlvaraPorPessoaEExercicio(idPessoa, idUsuario, idContadorLogado, null, 2, exercicio);
                }
                else
                {
                    var lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    arquivo = serviceAlvara.EmitirAlvara(lanc.Pessoa.Id, idUsuario, idContadorLogado, null, 2, int.Parse(gvLancamentos.GetSelectedFieldValues("Id")[0].ToString()));
                }

                Response.Buffer = true;
                Response.ContentType = "text/pdf";
                Response.AddHeader("Content-Disposition", String.Format("attachment;filename={0}.pdf", "Alvará"));
                Response.BinaryWrite(arquivo);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                DevExpressMessage.ShowMessage(ex.Message);
            }
        }

        protected void gvLancamentos_PageIndexChanged(object sender, EventArgs e)
        {
            AtualizarGridLancamentos();
        }

        private void AdicionarNovoLancamentoDeEmissao(LancamentoCDL lancamento, int exercicio)
        {
            var emissao = new EmissaoAlvaraLancamento();

            if (lancamento != null)
            {
                emissao.Id = lancamento.Id;
                emissao.Exercicio = lancamento.Exercicio;
                emissao.Saldo = lancamento.ValorSaldo;
                emissao.LancamentoExisteNoBanco = true;
                emissao.Tributo = lancamento.Tributo.Descricao;
                emissao.Valor = lancamento.ValorLancamento;
                emissao.Situacao = lancamento.LancSituacao;
            }
            else
            {
                emissao.LancamentoExisteNoBanco = false;
                emissao.Exercicio = exercicio;
                emissao.Tributo = "ISS/TLL";
                emissao.Situacao = "INATIVO/ISENTO";
            }

            LancamentosParaEmissao.Add(emissao);
        }

        protected void callbackPanelGeral_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            var idLancamento = int.Parse(gvLancamentos.GetSelectedFieldValues("Id")[0].ToString());

            if (idLancamento == 0)
            {
                btImprimirAlvara.Enabled = ((int)Session["situacaoalvara"] == 1);
                return;
            }
            else
            {
                IList<ViParcelaCarneCDL> pc = Singleton<ViParcelaCarneBLL>.Instance.GetParcelasLancamento(idLancamento);
                gvParcelas.DataSource = pc;
                gvParcelas.DataBind();
                btImprimirAlvara.Enabled = true;
                btnImprimirBoleto.Enabled = true;
                if (pc != null)
                {
                    LancamentoCDL l = Singleton<LancamentoBLL>.Instance.SelectByKey(pc[0].IdLancamento);
                    if (l.LancamentoSituacaoMotivo.Id != 2)//PAGO
                    {
                        foreach (ViParcelaCarneCDL o in pc)
                        {
                            //SE NAO PAGOU COTA UNICA TEM QUE PAGAR PARCELA 1 PARA LIBERAR ALVARÁ
                            if (o.NroParcela < 2)
                                btImprimirAlvara.Enabled = false;
                        }



                    }
                    else
                    {
                        btImprimirAlvara.Enabled = true;
                        btnImprimirBoleto.Enabled = false;
                    }
                }
                else
                {
                    btnImprimirBoleto.Enabled = false;
                    btnImprimirBoleto.Enabled = false;
                }


            }
            if (btImprimirAlvara.Enabled)
            {
                btImprimirAlvara.Enabled = ((int)Session["situacaoalvara"] == 1);
            }

        }
    }

    [Serializable]
    class EmissaoAlvaraLancamento
    {
        public int Id { get; set; }
        public int Exercicio { get; set; }
        public string Situacao { get; set; }
        public double Valor { get; set; }
        public double Saldo { get; set; }
        public string Tributo { get; set; }
        public bool LancamentoExisteNoBanco { get; set; }
    }
}
