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
using FEESC.Model.BLL.ITBI;
using FEESC.Framework.List;
using System.Collections.Generic;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using System.Threading.Tasks;

namespace FEESC.Web.App.Pages.Siatu.CND
{
    public partial class EmissaoCNDITBIRenovar : System.Web.UI.Page
    {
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
                Page.SetFocus(txtITBI);
                Session["OBJ_CND"] = null;

                lbTitulo.Text = "Emissão de Certidão Normal";
            }
            if (!IsCallback)
            {
                if ((!this.IsPostBack) || (string.IsNullOrWhiteSpace(CaptchaImageText)))
                    CaptchaImageText = GenerateRandomCode();

                if (!string.IsNullOrWhiteSpace(MensagemCaptcha))
                {
                    lbMensagem.Text = MensagemCaptcha;
                    MensagemCaptcha = null;
                }
            }
        }

        private DaParcelamentoCDL RetornaITBIRenovar()
        {
            return Singleton<DaParcelamentoBLL>.Instance.GetParcelamentoRenovarITBI2019(int.Parse(txtITBI.Text));
        }

        private IList<ParcelaCDL> ParcelasRenovar(int idDaParcelamento)
        {
            return Singleton<ParcelaBLL>.Instance.GetParcelasRefisPorParcelamento(22, idDaParcelamento);
        }

        private bool GerarCND()
        {
            if (String.IsNullOrEmpty(txtITBI.Text.Trim()))
            {
                MensagemCaptcha = "Informe o número da guia ITBI!";
                lbMensagem.Text = MensagemCaptcha;
                return false;
            }
            int qtdParcelasRenovarAberta = 0;
            var guiaITBI = RetornaITBIRenovar();
            if (guiaITBI != null)
            {
                try
                {
                    /*3-CANCELADO; 4-EXCLUIDO*/
                    if (guiaITBI.DaParcSituacao.Id == 3 || guiaITBI.DaParcSituacao.Id == 4)
                    {
                        MensagemCaptcha = "Número da guia ITBI não encontrado!";
                        lbMensagem.Text = MensagemCaptcha;
                        return false;
                    }
                    else if (guiaITBI.DaParcSituacao.Id == 1)/*1-EM ABERTO*/
                    {
                        var listaParcela = ParcelasRenovar(guiaITBI.Id);
                        if (listaParcela[0].DataPagamento == null)
                        {
                            MensagemCaptcha = "Foram encontradas pendências.!";
                            lbMensagem.Text = MensagemCaptcha;
                            return false;
                        }
                        qtdParcelasRenovarAberta = listaParcela.Count - 1;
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
                    MensagemCaptcha = builder.ToString();
                }
            }
            else
            {
                MensagemCaptcha = "Número da guia ITBI não encontrado!";
                lbMensagem.Text = MensagemCaptcha;
                return false;
            }

            if (lbMensagem.Text == "")
            {
                try
                {
                    var listaPessoaITBI = Singleton<ITBIAdquirenteBLL>.Instance.GetPessoaPropeietariosITBI(txtITBI.Text);

                    int idCND = Singleton<WebCNDBLL>.Instance.InsertCNDITBIRenovar(int.Parse(txtITBI.Text), 90, listaPessoaITBI, qtdParcelasRenovarAberta);

                    var cndCdl = Singleton<WebCNDBLL>.Instance.SelectByKey(idCND);

                    Session["OBJ_CND"] = cndCdl;
                    Session["OBJ_IMOVEL"] = null;
                    Session["ITBIRenovar2019"] = txtITBI.Text;
                    Session["OBJ_PESSOA"] = null;
                    Session["Requerente"] = null;
                    Session["Confirmacao"] = "N";

                    return true;
                }
                catch (Exception ex)
                {
                    var builder = new System.Text.StringBuilder();

                    var logToken = Global.Log("EmissaoCNDITBIRenovar", ex);
                    while (ex != null)
                    {
                        builder.Append(ex.Message);
                        ex = ex.InnerException;
                    }
                    lbMensagem.Text = "Token: " + logToken.Token + " Msg: " + builder.ToString();
                    MensagemCaptcha = lbMensagem.Text;
                }
            }
            return false;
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
