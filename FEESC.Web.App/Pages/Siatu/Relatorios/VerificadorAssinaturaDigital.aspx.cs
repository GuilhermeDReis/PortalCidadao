using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Siatu.Relatorios
{
    public partial class VerificadorAssinaturaDigital : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btConfirmar_Click(object sender, EventArgs e)
        {
            DateTime dtEmissao = Convert.ToDateTime(tbDataEmissao.Text, CultureInfo.GetCultureInfo("pt-BR"));

            AssinaturaDigitalCDL assinatura = Singleton<AssinaturaDigitalBLL>.Instance.RetornaAssinaturaPorAssinatura(tbAssinaturaDigital.Text);

            if (assinatura.DataEmissao.ToShortDateString() == dtEmissao.ToShortDateString())
            {
                Session["assinatura"] = assinatura.Id;
                lbMensagem.Text = "Assinatura Confirmada! Deseja baixar novamente?";
                bntDownload.ClientVisible = true;
            }
            else
            {
                lbMensagem.Text = "Não foi possivel confirmar autenticidade da assinatura. Tente novamente";

            }
        }

        protected void bntDownload_Click(object sender, EventArgs e)
        {
            byte[] bytes = null;
            string nomeArquivo = "";

            if (Session["assinatura"] != null)
            {
                AssinaturaDigitalCDL assinatura = Singleton<AssinaturaDigitalBLL>.Instance.SelectByKey(Convert.ToInt32(Session["assinatura"]));
                Session["assinatura"] = null;

                if (assinatura.Observacao.Contains("DAM"))
                {
                    nomeArquivo = "Declaraco de Quitacao ITBI " + assinatura.Observacao + " - Confirmacao Assinatura Digital";
                    bytes = ApiSiatuDocumentos.Instance.RetornaRelatorio(ApiSiatuDocumentos.EnumRelatoriosApiSiatuDocumentos.DeclaracaoQuitacaoGuia, 
                        "idItbi=" + assinatura.Observacao.Substring(4,assinatura.Observacao.Length - 4) + "&idAssinatura=" + assinatura.Id);
                }
            }
            else
            {
                lbMensagem.Text = "Por favor verificar assinatura novamente.";
            }

            if (bytes != null)
            {

                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + nomeArquivo + ".pdf");

                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();

            }
        }
    }
}