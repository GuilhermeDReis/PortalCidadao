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

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.ConfirmacaoAlvara
{
    public partial class ConfirmaAlvaraSanit : System.Web.UI.Page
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
            if (tbCaptcha.Text != this.Session["CaptchaImageText"].ToString())
            {
                if (tbCaptcha.Text == "")
                    lbMensagem.Text = "Informe o código da imagem.";
                else
                {
                    Session["CaptchaImageText"] = GenerateRandomCode();
                    Session["msgCaptcha"] = "Código informado inválido";
                    Response.Redirect("ConfirmaAlvaraSanit.aspx");
                    lbMensagem.Text = "O código informado é diferente da imagem.";
                }
            }
            else
            {
                if (!Singleton<HashVisa>.Instance.VerificaHashExistente(tbNumeroValida.Text))
                {
                    lbMensagem.Text = "Número de validação incorreto.";
                }
                else
                {
                    AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvarasPorHash(tbNumeroValida.Text);//Alterar

                    lbNome.Text = "Nome: " + alvara.Pessoa.Nome;
                    lbEndereco.Text = "Endereço: " + alvara.Pessoa.EnderecoFisico;
                    //lbEmitidoPor.Text = "Emitido Por: PREFEITURA MUNICIPAL DE BLUMENAU";
                    lbSituacaoAlvara.Text = "Situação do Alvará: " + (alvara.Ativo.Equals("S") ? "Ativo" : "Inativo");
                    lbDataEmissao.Text = "Data Emissão: " + DateTime.Now.ToString("dd/MM/yyyy");
                    StringBuilder builderAtos = new StringBuilder();
                    foreach (var item in alvara.Atos)
                    {
                        builderAtos.Append("</br>");
                        builderAtos.Append(item.Codigo);
                        builderAtos.Append(" - ");
                        builderAtos.Append(item.Descricao);
                    }
                    lbAtividades.Text = "Atividades: " + builderAtos.ToString();
                }
            }
        }

        protected void tbAtivSecs_TextChanged(object sender, EventArgs e)
        {

        }
    }
}