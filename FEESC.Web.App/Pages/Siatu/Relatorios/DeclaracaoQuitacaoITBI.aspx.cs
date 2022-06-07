using FEESC.Framework;
using FEESC.Framework.Util;
using FEESC.Model.BLL.ITBI;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.ITBI;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Siatu.Relatorios
{
    public partial class DeclaracaoQuitacaoITBI : System.Web.UI.Page
    {
        #region Captcha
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

        private string GenerateRandomCode()
        {
            var random = new Random();
            string s = "";
            for (int i = 0; i < 6; i++)
                s = String.Concat(s, random.Next(10).ToString());
            return s;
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

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            #region Captcha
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
            #endregion
        }

        protected void cbkEmissaoCND_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {

        }

        public enum EnumSituacaoITBI
        {
            Aberto = 1,
            Homologado = 2,
            Pendente = 3,
            Pago = 4,
            Cancelado = 5,
            Parcelado = 6
        }


        protected void btPesquisar_Click(object sender, EventArgs e)
        {
            if (ValidarCaptcha())
            {

                if (!string.IsNullOrEmpty(txtITBI.Text))
                {
                    ItbiCDL itbi = Singleton<ItbiBLL>.Instance.RetornaItbiPorIdItbi(Convert.ToInt32(txtITBI.Text));
                    if (itbi != null)
                    {
                        IList<LancamentoCDL> lancamentos = Singleton<LancamentoBLL>.Instance.RetornaLancamentosIdITBI(itbi.Id);
                        if (lancamentos.Count < 1)
                        {
                            lbMensagem.Text = "Não foram encontrados lançamentos e não poderá ser emitida a Declaração.";
                            return;
                        }

                        //LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(2);
                        //LancamentoSituacaoMotivoCDL lancamentoSitiacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(2);
                        bool existeLancamentoPago = false;

                        //var teste = lancamentos.Where(x => x.LancSituacao == "INATIVO/PAGA");
                        
                        
                        foreach (LancamentoCDL lancamento in lancamentos)
                        {
                            if ((lancamento.LancamentoSituacaoMotivo.Id.Equals(2))&&
                                (lancamento.LancamentoSituacao.Id.Equals(2)))
                                
                            {
                                existeLancamentoPago = true;
                            }

                        }

                        if (existeLancamentoPago)
                        {
                            AssinaturaDigitalCDL assinatura = new AssinaturaDigitalCDL();


                            Object IdAssinatura = Singleton<WebCNDBLL>.Instance.CurrentSession.GetNamedQuery("SQAssinaturaDigitalNextval").UniqueResult();
                            assinatura.Id = Convert.ToInt32(IdAssinatura);
                            string numeroAssinaturaDigital = IdAssinatura.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString();
                            assinatura.AssinaturaDigital = numeroAssinaturaDigital + FeescUtil.Modulo11(long.Parse(numeroAssinaturaDigital)).ToString();

                            assinatura.IdUsuarioRequerente = Convert.ToInt32(itbi.Usuario);
                            assinatura.DataEmissao = DateTime.Now;
                            assinatura.Observacao = "DAM " + itbi.Id;
                            Singleton<AssinaturaDigitalBLL>.Instance.Insert(assinatura);
                            
                            byte[] bytes = ApiSiatuDocumentos.Instance.RetornaRelatorio(ApiSiatuDocumentos.EnumRelatoriosApiSiatuDocumentos.DeclaracaoQuitacaoGuia, "idItbi=" + itbi.Id + "&idAssinatura=" + IdAssinatura);
                            Response.Buffer = true;
                            Response.Clear();

                            Response.ContentType = "application/pdf";
                            Response.AddHeader("Content-Disposition", "attachment; filename=Declaracao de Quitacao ITBI DAM " + itbi.Id + " " + DateTime.Now.ToShortDateString() + ".pdf");

                            Response.BinaryWrite(bytes);
                            Response.Flush();
                        }
                        else
                        {
                            lbMensagem.Text = "Existem débitos em aberto e não poderá ser emitida a Declaração.";
                        }
                    }
                }
                else
                    lbMensagem.Text = "Numero de ITBI invalido.";

            }
            else
            {
                lbMensagem.Text = "Captcha incorreto. Por favor digite novamente.";
            }
        }
    }
}