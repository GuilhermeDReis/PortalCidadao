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
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.Util;
using FEESC.Framework.List;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using System.Collections.Generic;


namespace FEESC.Web.App.Pages.Siatu.CND
{
    public partial class EmissaoCNDImovel : System.Web.UI.Page
    {
        public string TipoEspecial
        {
            get
            {
                if (Session["TipoEspecialEmissaoCND"] != null)
                    return Session["TipoEspecialEmissaoCND"].ToString();
                else
                    return null;
            }
            set { Session["TipoEspecialEmissaoCND"] = value; }
        }
        public string MensagemCaptcha
        {
            get
            {
                if (Session["msgCaptchaEmissaoCND"] != null)
                    return Session["msgCaptchaEmissaoCND"].ToString();
                else
                    return null;
            }
            set { Session["msgCaptchaEmissaoCND"] = value; }
        }
        public string CaptchaImageText
        {
            get
            {
                if (Session["CaptchaImageText"] != null)
                    return Session["CaptchaImageText"].ToString();
                else
                    return null;
            }
            set { Session["CaptchaImageText"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["OBJ_CND"] = null; //mexer aqui
            Page.SetFocus(txtCpfCnpjRequerente);
            if (!IsPostBack)
            {
                var sisUser = (SisUsuarioCDL)Session["USUARIO_PRACA"];
                bool temPermissaoCertidaoEspecial = false;
                if (sisUser != null)
                    temPermissaoCertidaoEspecial = Singleton<UsuarioBLL>.Instance.VerificaPermissaoUsuarioEmissaoCnd(sisUser.Login);

                if (hlEmissaoEspecial.Visible = temPermissaoCertidaoEspecial)
                    hlEmissaoEspecial.NavigateUrl = "EmissaoCNDImovel.aspx?Especial=P";

                TipoEspecial = Page.Master.Request.Params["Especial"];
                lbTitulo.Text = "Emissão de Certidão Exclusiva de Imóvel";
                if ((TipoEspecial == "S") || (TipoEspecial == "P"))
                {
                    lbTitulo.Text = lbTitulo.Text + " (Especial)";

                    if (!Page.User.Identity.IsAuthenticated)
                    {
                        Response.Redirect("~/PageLogin.aspx?ReturnUrl=" + Request.AppRelativeCurrentExecutionFilePath);
                    }
                    else if (!temPermissaoCertidaoEspecial)
                    {
                        //311743 - EMERSON TELES DOS SANTOS - USUÁRIO ERP
                        //213551 - CESAR DOMENICO POLTRONIERI - USUÁRIO ERP
                        Response.Redirect("~/PageLogin.aspx?ReturnUrl=" + Request.AppRelativeCurrentExecutionFilePath);
                    }
                    ddlTipoCertidao.Visible = true;
                    spQtdeDias.Visible = ddlTipoCertidao.Visible;
                }
                else
                {
                    TipoEspecial = "N";
                }

            }
            if (!IsCallback)
            {
                // Create a random code and store it in the Session object.            
                if ((!this.IsPostBack) || (string.IsNullOrWhiteSpace(CaptchaImageText))) // (!this.IsPostBack) 
                    CaptchaImageText = GenerateRandomCode();

                if (!string.IsNullOrWhiteSpace(MensagemCaptcha))
                {
                    lbMensagem.Text = MensagemCaptcha;
                    MensagemCaptcha = null;
                }
            }
        }

        private bool GerarCND()
        {
            string cpfCnpj = null;
            ViImovelCDL imovel = null;
            ViPessoaTodasCDL requerente = null;
            // Imovel
            if (tbParametro.Text == "")
            {
                lbMensagem.Text = "Número do cadastro não foi informado.";//GetMensagem(WebCNDMensagem.MSG_IMOVEL_NAO_INFORMADO);
                return false;
            }
            else
            {
                try
                {
                    imovel = Singleton<ViImovelBLL>.Instance.SelectByNumeroCadastro(int.Parse(tbParametro.Text));
                    if (imovel == null)
                    {
                        lbMensagem.Text = "Imóvel não encontrado. Verifique o número do cadastro digitado.";
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    var builder = new System.Text.StringBuilder();

                    while (ex != null)
                    {
                        builder.Append("<br/>");
                        builder.Append(ex.Message);
                        ex = ex.InnerException;
                    }
                    lbMensagem.Text = builder.ToString();
                    return false;
                }
            }
            // valida CPF ou CNPJ
            txtCpfCnpjRequerente.IsValid = FEESC.Framework.Util.FeescUtil.ValidaCPF(txtCpfCnpjRequerente.Text)
                || FEESC.Framework.Util.FeescUtil.ValidaCNPJ(txtCpfCnpjRequerente.Text);
            if (txtCpfCnpjRequerente.IsValid)
            {
                cpfCnpj = txtCpfCnpjRequerente.Text.Replace(".", "").Replace("-", "").Replace("/", "");
                try
                {
                    requerente = BuscarRequerente(cpfCnpj);
                }
                catch (Exception ex)
                {
                    var builder = new System.Text.StringBuilder();

                    while (ex != null)
                    {
                        builder.Append("<br/>");
                        builder.Append(ex.Message);
                        ex = ex.InnerException;
                    }
                    lbMensagem.Text = builder.ToString();
                    return false;
                }
            }
            else
            {
                return false;
            }
            //Verifica se ocorreu algum erro
            if (lbMensagem.Text == "")
            {
                //Gera Certidao
                try
                {
                    string qtdeDias = spQtdeDias.Text;
                    int idFinalidade = Convert.ToInt32(ddlFinalidade.SelectedItem.Value);
                    int? idTipoCertidao = null;
                    if (ddlTipoCertidao.SelectedItem != null)
                        idTipoCertidao = Convert.ToInt32(ddlTipoCertidao.SelectedItem.Value);

                    Session["OBJ_CND"] = Singleton<WebCNDBLL>.Instance.InsertCND(null, imovel.Id, txtCpfCnpjRequerente.Text,
                        int.Parse(ddlFinalidade.SelectedItem.Value.ToString()), TipoEspecial, idTipoCertidao, qtdeDias);
                    //Session["OBJ_CND"] = FEESC.Framework.Singleton<FEESC.Model.BLL.Siatu.WebCNDBLL>.Instance.SelectByKey(180563);
                    Session["OBJ_IMOVEL"] = imovel;
                    Session["OBJ_PESSOA"] = null;
                    Session["Requerente"] = requerente.Nome + "   (" + FormatacaoUtil.FormataCpfCnpj(requerente.CpfCnpj) + ")";
                    Session["Confirmacao"] = "N";
                    return true;
                    //Response.Redirect("PreImpressaoCND.aspx");
                }
                //catch (ExceptionWebCND er)
                //{
                //    if (er is eCertidaoPositiva)
                //        lbMensagem.Text = GetMensagem(WebCNDMensagem.MSG_CERTIDAO_POSITIVA);
                //    else if (er is eRequerenteComDebitos)
                //        lbMensagem.Text = GetMensagem(WebCNDMensagem.MSG_REQUERENTE_COM_DEBITO);
                //    else if (er is eRequerenteNaoInformado)
                //        lbMensagem.Text = GetMensagem(WebCNDMensagem.MSG_REQUERENTE_NAO_INFORMADO);
                //    else if (er is eServicoIndisponivel)
                //        lbMensagem.Text = GetMensagem(WebCNDMensagem.MSG_SERVICO_INDISPONIVEL);
                //    else
                //        lbMensagem.Text = er.Message;
                //}
                catch (Exception ex)
                {
                    var builder = new System.Text.StringBuilder();

                    var logToken = Global.Log("EmissaoCND", ex);
                    while (ex != null)
                    {
                        builder.Append(ex.Message);
                        ex = ex.InnerException;
                    }
                    lbMensagem.Text = "Token: " + logToken.Token + " Msg: " + builder.ToString();
                }
            }
            return false;
        }

        private ViPessoaTodasCDL BuscarRequerente(string cpfCnpjRequerente)
        {
            try
            {
                return Singleton<ViPessoaTodasBLL>.Instance.SelectToWebCND(cpfCnpjRequerente)[0];
            }
            catch (Exception ex)
            {
                throw new Exception("Ocorreu um erro ao buscar os registros do CPF/CNPJ indicado.", ex);
            }
        }

        private static void ConsultarDebitoProdam(ViPessoaTodasCDL pessoa)
        {
            try
            {
                if (pessoa.Cmc != null)
                {
                    //consulta débitos prodam via webservice
                    WSDebitoPessoaProdam.ConsultaDebito ws = new WSDebitoPessoaProdam.ConsultaDebito();
                    ws.ConsultaDebitoPessoa(Convert.ToInt32(pessoa.Cmc));
                }
            }
            catch (Exception ex)
            {
                string cmc = "CMC is null";
                if (pessoa.Cmc != null)
                {
                    cmc = pessoa.Cmc;
                }
                var logToken = Global.Log("Consulta de Débitos Prodam - CMC: " + cmc, ex);
                //lbMensagem.Text = "Token: " + lt.Token + " Msg: " + GetMensagem(WebCNDMensagem.MSG_SERVICO_INDISPONIVEL);
                //return;
            }
        }

        private bool ValidarCaptcha()
        {
            lbMensagem.Text = "";
            MensagemCaptcha = null;
            if (string.IsNullOrWhiteSpace(CaptchaImageText))
                return false;
            else if (txtCaptcha.Text != CaptchaImageText)
            {
                if (txtCaptcha.Text == "")
                    MensagemCaptcha = "Informe o código da imagem.";
                else
                {
                    MensagemCaptcha = "O Código digitado é diferente da imagem.";//GetMensagem(WebCNDMensagem.MSG_CODIGO_DIF_IMAGEM);
                    CaptchaImageText = GenerateRandomCode();
                }
                return false;
            }
            return true;
        }

        private string GenerateRandomCode()
        {
            var random = new Random();
            string s = "";
            for (int i = 0; i < 6; i++)
                s = String.Concat(s, random.Next(10).ToString());
            return s;
        }

        protected void cbkEmissaoCND_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (ValidarCaptcha())
            {
                bool sucesso = GerarCND();
                cbkEmissaoCND.JSProperties["cp_cndGeradaComSucesso"] = sucesso;
                if (sucesso)
                {
                    cbkEmissaoCND.JSProperties["cp_urlRedirect"] = Page.ResolveUrl("PreImpressaoCND.aspx");
                }
            }
            else
            {
                cbkEmissaoCND.JSProperties["cp_cndGeradaComSucesso"] = true;
                cbkEmissaoCND.JSProperties["cp_urlRedirect"] = HttpContext.Current.Request.Url.AbsoluteUri;
            }

        }

    }
}
