using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using System.Text;

namespace FEESC.Web.App.Pages.Siatu.Mobiliario.ConfirmacaoAlvara
{
    public partial class ConfirmaAlvara : System.Web.UI.Page
    {
        private Random random = new Random();
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((!this.IsPostBack) || (this.Session["CaptchaImageText"] == null)) // (!this.IsPostBack) 
                this.Session["CaptchaImageText"] = GenerateRandomCode();

            if (Session["msgCaptcha"] != null)
            {
                lbMensagem.Text = (String)Session["msgCaptcha"];
                Session["msgCaptcha"] = null;
            }
        }

        private string GenerateRandomCode()
        {
            string s = "";
            for (int i = 0; i < 6; i++)
                s = String.Concat(s, this.random.Next(10).ToString());
            return s;
        }

        protected void btBusca_Click(object sender, EventArgs e)
        {
            int idPessoa = 0;

            if (tbCaptcha.Text != this.Session["CaptchaImageText"].ToString())
            {
                if (tbCaptcha.Text == "")
                    lbMensagem.Text = "Informe o código da imagem.";
                else
                {
                    Session["CaptchaImageText"] = GenerateRandomCode();
                    Session["msgCaptcha"] = "Código informado inválido";
                    Response.Redirect("ConfirmaAlvara.aspx");
                    lbMensagem.Text = "O código informado é diferente da imagem.";
                }
            }
            else
            {
                idPessoa = Singleton<PessoaLancamentoAlvaraBLL>.Instance.retornaViaCod(tbNumeroValida.Text);

                if (idPessoa == 0)
                {
                    lbMensagem.Text = "Código de validação incorreto.";
                }
                else
                {
                    ViPessoaPfPjSiatuCDL pessoPFC = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);

                    lbNome.Text = "Nome: " + pessoPFC.Nome;
                    lbEndereco.Text = "Endereço: " + pessoPFC.EnderecoFisico;
                    lbEmitidoPor.Text = "Emitido Por: PREFEITURA MUNICIPAL DE BLUMENAU";
                    lbDataEmissao.Text = "Data Emissão: " + DateTime.Now.ToString("dd/MM/yyyy");
                    lbAtivPrincipal.Text = "Atividade Principal: " + pessoPFC.Atividade;
                    lbSituacaoAlvara.Text = "Situação do Alvará: " + pessoPFC.SituacaoAlvara;

                    IList<PessoaPjContAtivCnaeCDL> ativi = Singleton<PessoaPjContAtivCnaeBLL>.Instance.listaCnaeSecundarioPessoa(idPessoa);
                    StringBuilder str = new StringBuilder();
                    String s = "";
                    int contadorForeach = 0;
                    foreach (PessoaPjContAtivCnaeCDL p in ativi)
                    {
                        s = p.AtividadeCnaeAuxiliar.Codigo + " - " + p.AtividadeEconomicaCnae.Descricao + " - " + p.AtividadeEconomicaCnae.Codigo + "\n";

                        str.Append(p.AtividadeCnaeAuxiliar.Codigo + " - " + p.AtividadeEconomicaCnae.Descricao + " - " + p.AtividadeEconomicaCnae.Codigo + "\n");
                        contadorForeach++;
                        if (contadorForeach < ativi.Count)
                            str.Append(" / ");
                        else
                            str.Append(".");
                    }
                    lbAtivSec.Text = "Atividades Secundárias: " + s;
                }
            }
        }

        protected void tbAtivSecs_TextChanged(object sender, EventArgs e)
        {
        }
    }
}