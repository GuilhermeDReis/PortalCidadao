using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using CodigoDeBarras;
using FEESC.Model.BLL.Siatu;
using System.Text;

using FEESC.Model.CDL.Cartografia.Secretaria;
using FEESC.Model.BLL.Cartografia.Secretaria;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;

using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL.Cartografia.Consultas.Lotear;
using FEESC.Model.BLL.Cartografia.Consultas.Desmembrar;
using FEESC.Model.CDL.Cartografia.Consultas.Lotear;
using FEESC.Model.CDL.Cartografia.Consultas.Desmembrar;
using FEESC.Model.CDL.Cartografia;
using NHibernate;

namespace FEESC.View.Siatu.EmissaoTaxa.ConsultaViabilidade
{
    public partial class UcEmiteTaxaConsultaViabilidade : System.Web.UI.UserControl
    {
        #region Propriedades públicas

        public string HTMLBoletoSession
        {
            get { return (string)Session["boleto"]; }
            set { Session["boleto"] = value; }
        }

        public int IdLancamento
        {
            get
            {
                if (ViewState["EmissaoTaxasDiversas_IdLancamento"] != null)
                    return (int)ViewState["EmissaoTaxasDiversas_IdLancamento"];
                else
                    return 0;
            }

            set { ViewState["EmissaoTaxasDiversas_IdLancamento"] = value; }
        }

        public int IdPessoa
        {
            get { return (int)ViewState["EmissaoTaxasDiversas_IdPessoa"]; }
            set { ViewState["EmissaoTaxasDiversas_IdPessoa"] = value; }
        }

        public string ObservacaoDocArrecadacao
        {
            get { return (string)ViewState["EmissaoTaxasDiversas_ObservacaoLancamento"]; }
            set { ViewState["EmissaoTaxasDiversas_ObservacaoLancamento"] = value; }
        }

        public int IdConsultaViabilidade
        {
            get
            {
                if (ViewState["EmissaoTaxasDiversas_IdConsultaViabilidade"] != null)
                    return (int)ViewState["EmissaoTaxasDiversas_IdConsultaViabilidade"];
                else
                    return 0;
            }
            set { ViewState["EmissaoTaxasDiversas_IdConsultaViabilidade"] = value; }
        }

        /// <summary>
        /// id do tipo da consulta
        /// </summary>
        public int TipoEmissao
        {
            get
            {
                if (ViewState["EmissaoTaxasDiversas_TipoEmissao"] != null)
                    return (int)ViewState["EmissaoTaxasDiversas_TipoEmissao"];
                else
                    return 0;
            }
            set { ViewState["EmissaoTaxasDiversas_TipoEmissao"] = value; }
        }

        /// <summary>
        /// Controla a possibilidade de impressão do boleto.
        /// </summary>
        public Boolean PermiteImpressao
        {
            get
            {
                return btGeraBoleto.Enabled;
            }
            set { btGeraBoleto.Enabled = value; }
        }

        #region Propriedades especificas por aplicação

        #region Cartografia

        /// <summary>
        /// Id da consulta CNAE na qual será gerado lançamento
        /// </summary>
        public int IdConsultaCNAE
        {
            get { return (Int32)ViewState["EmissaoTaxasDiversas_IdConsultaCNAE"]; }
            set { ViewState["EmissaoTaxasDiversas_IdConsultaCNAE"] = value; }
        }

        #endregion
        #endregion

        #endregion

        #region Métodos do controle (.net)
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        #endregion

        #region Métodos para receber informações

        /// <summary>
        /// Método deve ser chamado para o funcionamento do Controle
        /// </summary>
        /// <param name="pIdLancamento">Id do lançamento</param>
        /// <param name="pIdPessoa">Id da pessa</param>
        /// <param name="pObservacaoLancamento">Observações </param>
        /// <param name="pTipoEmissao ">Configura o método para operações específicas. Caso não possuam nenuma, passar como parâmetro "Nenhum".</param>
        public void InicializaControle(int? pIdLancamento, int pIdPessoa, string pObservacaoDocArrecadacao, int pTipoEmissao)
        {
            if (pIdLancamento.HasValue)
                IdLancamento = pIdLancamento.Value;
            IdPessoa = pIdPessoa;
            ObservacaoDocArrecadacao = pObservacaoDocArrecadacao;
            PermiteImpressao = true;
            TipoEmissao = pTipoEmissao;
        }

        #endregion

        #region Métodos para execução das operações do controle
        protected void btGeraBoleto_Click(object sender, EventArgs e)
        {
            ITransaction transacao = Singleton<CaConsultaBLL>.Instance.CurrentSession.BeginTransaction();
            if (TipoEmissao > 0)
            {
                switch (TipoEmissao)
                {
                    case (int)CartografiaConstantes.ConsultaAtividadeEconomica:
                        {
                            break;
                        }
                    case (int)CartografiaConstantes.ConsultaEstabelecer:
                        {
                            GeraLancamentoConsultaEstabelecer(transacao);
                            break;
                        }
                    case (int)CartografiaConstantes.ConsultaConstruir:
                        {
                            
                            try
                            {
                                GeraLancamentoConstruir(transacao);
                                transacao.Commit();
                            }
                            catch (Exception ex)
                            {
                                transacao.Rollback();
                                FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage(ex.Message);
                                return;
                            }
                            break;
                        }
                    case (int)CartografiaConstantes.ConsultaLotear:
                        {
                            
                            try
                            {
                                GeraLancamentoLotear(transacao);
                                transacao.Commit();
                            }
                            catch (Exception ex)
                            {
                                transacao.Rollback();
                                FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage(ex.Message);
                                return;
                            }
                            break;
                        }
                    case (int)CartografiaConstantes.ConsultaDesmembrar:
                        {
                            ITransaction trans = Singleton<CaConsultaDesmembrarBLL>.Instance.CurrentSession.BeginTransaction();
                            try
                            {
                                GeraLancamentoDesmembrar(trans);
                                trans.Commit();
                            }
                            catch (Exception ex)
                            {
                                trans.Rollback();
                                FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage(ex.Message);
                                return;
                            }
                            break;
                        }
                }
                CriaDocArrecadacao();
            }
            else
                DevExpressMessage.ShowMessage("Consulta não localizada");
        }

        public void CriaDocArrecadacao()
        {
            if (IdLancamento > 0)
            {
                LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);
                if (lanc != null)
                {
                    DocArrecadacaoCDL docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
                        lanc,
                        IdPessoa,
                        ObservacaoDocArrecadacao, null, DocArrecadacaoOrigemCDL.ORIGEM_CONSULTAS_VIABILIDADE);

                    if (docArrecadacao != null)
                    {
                        ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lanc.Tributo, DateTime.Now.Year);
                        BoletoCDL boleto = Singleton<BoletoBLL>.Instance.AddBoleto(lanc, docArrecadacao, paransBanco);
                        StringBuilder boletoHTML = new StringBuilder();
                        HTMLBoleto geraBoleto = new HTMLBoleto();
                        geraBoleto.ImagesFolder = "../../Images/CodigoDeBarras";
                        geraBoleto.MontaInicioArquivo(boletoHTML);
                        geraBoleto.AddBoleto(boleto, boletoHTML);
                        HTMLBoletoSession = boletoHTML.ToString();

                        string aux = string.Empty;
                        if (Request.Url.AbsoluteUri.Contains("cartografiawebteste"))
                            aux = "/cartografiawebteste";
                        else
                            if (Request.Url.AbsoluteUri.Contains("cartografiaweb"))
                                aux = "/cartografiaweb";

                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('" + aux + "/Pages/publico/ImpressaoBoleto.aspx');", true);
                    }
                }
                else
                    throw new Exception("Não foi possível encontrar o lançamento para gerar o boleto.");
            }
            else
            {
                throw new Exception("Propriedade da consulta IdLancamento não foi preenchida.");
            }
        }

        #endregion


        #region Métodos específicos por aplicação        

        private void GeraLancamentoConsultaEstabelecer(ITransaction transacao)
        {
            if (IdConsultaViabilidade > 0)
            {
                try
                {
                    CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(IdConsultaViabilidade);
                    if (consulta.Lancamento == null)
                    {
                        IdLancamento = Singleton<CaConsultaBLL>.Instance.GeraLancamentoConsultaAprovadaSEFAZ(consulta, transacao);
                    }
                    else
                        IdLancamento = consulta.Lancamento.Id;
                }
                catch (Exception ex)
                {
                    FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage("Não foi possível gerar o lançamento da consulta. Erro: " + ex.Message);
                }
            }
        }

        private void GeraLancamentoConstruir(ITransaction trans)
        {
            if (IdConsultaViabilidade > 0)
            {
                try
                {
                    CaConsultaConstruirCDL consulta = Singleton<CaConsultaConstruirBLL>.Instance.SelectByKey(IdConsultaViabilidade);
                    if (consulta.Lancamento == null)
                    {
                        IdLancamento = Singleton<CaConsultaConstruirBLL>.Instance.GeraLancamentoConsultaConstruir(consulta, trans);
                    }
                    else
                        IdLancamento = consulta.Lancamento.Id;
                }
                catch (Exception ex)
                {
                    throw new Exception("Não foi possível gerar o lançamento da consulta. Erro: " + ex.Message);
                }
            }
        }

        private void GeraLancamentoLotear(ITransaction trans)
        {
            if (IdConsultaViabilidade > 0)
            {
                try
                {
                    CaConsultaLotearCDL consulta = Singleton<CaConsultaLotearBLL>.Instance.SelectByKey(IdConsultaViabilidade);
                    if (consulta.Lancamento == null)
                    {
                        IdLancamento = Singleton<CaConsultaLotearBLL>.Instance.GeraLancamentoConsulta(consulta, trans);
                    }
                    else
                        IdLancamento = consulta.Lancamento.Id;
                }
                catch (Exception ex)
                {
                    throw new Exception("Não foi possível gerar o lançamento da consulta. Erro: " + ex.Message);
                }
            }
        }

        private void GeraLancamentoDesmembrar(ITransaction trans)
        {
            if (IdConsultaViabilidade > 0)
            {
                try
                {
                    CaConsultaDesmembrarCDL consulta = Singleton<CaConsultaDesmembrarBLL>.Instance.SelectByKey(IdConsultaViabilidade);
                    if (consulta.Lancamento == null)
                    {
                        IdLancamento = Singleton<CaConsultaDesmembrarBLL>.Instance.GeraLancamentoConsulta(consulta, trans);
                    }
                    else
                        IdLancamento = consulta.Lancamento.Id;
                }
                catch (Exception ex)
                {
                    throw new Exception("Não foi possível gerar o lançamento da consulta. Erro: " + ex.Message);
                }
            }
        }

        #endregion
    }
}