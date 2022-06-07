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
using Aquarium.Data;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.List;
using System.Collections.Generic;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using System.Threading.Tasks;

namespace FEESC.Web.App.Pages.Siatu.CND
{
    public partial class EmissaoCND : System.Web.UI.Page
    {
        /// <summary>
        /// Para impressão de CND da prefeitura, tipo deve ser 'S'
        /// </summary>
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
            if (!IsPostBack)
            {
                Page.SetFocus(txtCpfCnpj);
                Session["OBJ_CND"] = null; //mexer aqui
                var sisUser = (SisUsuarioCDL)Session["USUARIO_PRACA"];
                bool temPermissaoCertidaoEspecial = false;
                if (sisUser != null)
                    temPermissaoCertidaoEspecial = Singleton<UsuarioBLL>.Instance.VerificaPermissaoUsuarioEmissaoCnd(sisUser.Login);
                //temPermissaoCertidaoEspecial = true;

                if (hlEmissaoEspecial.Visible = temPermissaoCertidaoEspecial)
                    hlEmissaoEspecial.NavigateUrl = "EmissaoCND.aspx?Especial=S";
                TipoEspecial = Page.Master.Request.Params["Especial"];
                lbTitulo.Text = "Emissão de Certidão Normal";
                if ((TipoEspecial == "S") || (TipoEspecial == "P"))
                {
                    lbTitulo.Text = lbTitulo.Text + " (Especial)";

                    if (!Page.User.Identity.IsAuthenticated)
                    {
                        Response.Redirect("~/PageLogin.aspx?ReturnUrl=" + Request.AppRelativeCurrentExecutionFilePath);
                    }
                    else if (!temPermissaoCertidaoEspecial)
                    {
                        Response.Redirect("~/PageLogin.aspx?ReturnUrl=" + Request.AppRelativeCurrentExecutionFilePath);
                    }
                    ddlTipoCertidao.Visible = true;
                    spQtdeDias.Visible = ddlTipoCertidao.Visible;
                    txtObservacoes.Visible = ddlTipoCertidao.Visible;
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
            // Validação do Captcha
            var sisUser = (SisUsuarioCDL)Session["USUARIO_PRACA"];

            IList<ViPessoaTodasCDL> listaPessoas = null;

            #region Validação CPF/CNPJ e obter lista pessoas
            // valida CPF ou CNPJ
            txtCpfCnpj.IsValid = FEESC.Framework.Util.FeescUtil.ValidaCPF(txtCpfCnpj.Text)
                || FEESC.Framework.Util.FeescUtil.ValidaCNPJ(txtCpfCnpj.Text);

            string cpfCnpj = "0";

            if (txtCpfCnpj.IsValid)
            {
                try
                {
                    cpfCnpj = txtCpfCnpj.Text.Replace(".", "").Replace("-", "").Replace("/", "");

                    //Caso for o CNPJ da prefeitura, deve-se gerar uma CND diferente
                    if ((cpfCnpj == "83108357000115") && (TipoEspecial == "S"))
                        listaPessoas = Singleton<ViPessoaTodasBLL>.Instance.RetornaPessoaPrefeitura();
                    else
                        listaPessoas = Singleton<ViPessoaTodasBLL>.Instance.SelectToWebCND(cpfCnpj);

                    if ((listaPessoas == null) || (listaPessoas.Count < 1))
                        return GerarMensagemErro(null, "Não foi encontrado cadastros válidos para o CPF/CNPJ informado.");

                }
                catch (Exception ex)
                {
                    return GerarMensagemErro(ex, "Ocorreu um erro ao buscar os dados do CPF/CNPJ informado.");
                }
            }
            else
            {
                MensagemCaptcha = "CPF/CNPJ não é válido!";
                return false;
            }
            #endregion

            try
            {
                foreach (var pessoa in listaPessoas)
                {
                    if (!string.IsNullOrEmpty(pessoa.Cmc))
                        ConsultarDebitoProdam(pessoa);
                }
            }
            catch (Exception ex)
            {
                return GerarMensagemErro(ex, "Erro ao consultar debitos Prodam do CMC " + listaPessoas[0].Cmc);
            }

            string qtdeDias = spQtdeDias.Text;
            int idFinalidade = Convert.ToInt32(ddlFinalidade.SelectedItem.Value);
            int? idTipoCertidao = null;
            string observacoes = txtObservacoes.Text;
            if (ddlTipoCertidao.SelectedItem != null)
                idTipoCertidao = Convert.ToInt32(ddlTipoCertidao.SelectedItem.Value);

            //var cndValida = Singleton<WebCNDBLL>.Instance.RetornaCNDValidaPorTipoEspecial(cpfCnpj, TipoEspecial);
            WebCNDCDL cndValida = null;

            if (cndValida != null)
            {
                Session["OBJ_CND"] = cndValida;
            }
            else
            {
                if ((cpfCnpj == "83108357000115") && (TipoEspecial == "S"))
                {
                    try
                    {
                        Session["OBJ_CND"] = Singleton<WebCNDBLL>.Instance.CndMunicipal(0, idFinalidade, idTipoCertidao, qtdeDias, observacoes);
                    }
                    catch (Exception ex)
                    {
                        return GerarMensagemErro(ex, "Erro ao gerar certidão da PMB, CMC = " + listaPessoas[0].Cmc);
                    }
                }
                else
                {
                    try
                    {
                        Session["OBJ_CND"] = Singleton<WebCNDBLL>.Instance.InsertCND(cpfCnpj, 0, null, idFinalidade, TipoEspecial, idTipoCertidao, qtdeDias, observacoes);
                    }
                    catch (Exception ex)
                    {
                        return GerarMensagemErro(ex, "Erro ao gerar certidão do CMC " + listaPessoas[0].Cmc);
                    }
                }
            }



            Session["OBJ_IMOVEL"] = null;
            Session["OBJ_PESSOA"] = listaPessoas;
            Session["Requerente"] = null;
            Session["Confirmacao"] = "N";
            return true;
        }

        /// <summary>
        /// Coloca a msg de erro no label abaixo do botão emitir e retorna false
        /// </summary>
        /// <param name="ex">Opcional</param>
        /// <param name="mensagem">Opcional - Mensagem amigavel do erro</param>
        /// <returns></returns>
        private bool GerarMensagemErro(Exception ex = null, string mensagem = "")
        {
            var builder = new System.Text.StringBuilder();

            builder.Append(mensagem);

            if (ex != null)
            {
                while (ex != null)
                {
                    builder.Append("<br/>");
                    builder.Append(ex.Message);
                    ex = ex.InnerException;
                }

                builder.Append("<br/>");
                builder.Append("Token: " + Global.Log(mensagem, ex));
            }


            lbMensagem.Text = builder.ToString();
            MensagemCaptcha = GenerateRandomCode();
            return false;
        }

        /// <summary>
        /// Consulta débitos prodam via webservice
        /// </summary>
        /// <param name="pessoa">Irá usar o CMC da pessoa.</param>
        private static void ConsultarDebitoProdam(ViPessoaTodasCDL pessoa)
        {
            try
            {
                if (pessoa.Cmc != null)
                {
                    WSDebitoPessoaProdam.ConsultaDebito ws = new WSDebitoPessoaProdam.ConsultaDebito();
                    ws.ConsultaDebitoPessoa(Convert.ToInt32(pessoa.Cmc));
                }
            }
            catch (Exception ex)
            {
                var logToken = Global.Log("Consulta de Débitos Prodam - CMC: " + pessoa.Cmc, ex);
            }
        }

        private bool ValidarCaptcha()
        {
            lbMensagem.Text = "";
            MensagemCaptcha = null;
            if (string.IsNullOrWhiteSpace(CaptchaImageText))
                return false;
            else if (tbCaptcha.Text != CaptchaImageText)
            {
                if (tbCaptcha.Text == "")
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

        //Metodo disparado pelo botão EMITIR CERTIDAO
        protected void cbkEmissaoCND_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (ValidarCaptcha())
            {
                if (GerarCND())
                {
                    cbkEmissaoCND.JSProperties["cp_cndGeradaComSucesso"] = true;

                    //Chama o PreImpressão para confirmar os dados e depois o ConsultaCND para download da cnd
                    cbkEmissaoCND.JSProperties["cp_urlRedirect"] = Page.ResolveUrl("PreImpressaoCND.aspx");
                }
            }
            else
            {
                cbkEmissaoCND.JSProperties["cp_cndGeradaComSucesso"] = true;
                cbkEmissaoCND.JSProperties["cp_urlRedirect"] = HttpContext.Current.Request.Url.AbsoluteUri;
            }

        }

        protected void btPesquisar_Click(object sender, EventArgs e)
        {

        }
    }
}
