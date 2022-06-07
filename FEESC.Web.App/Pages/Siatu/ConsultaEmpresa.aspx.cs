using FEESC.Framework;
using FEESC.Framework.List;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Siatu
{
    public partial class ConsultaEmpresa : System.Web.UI.Page
    {
        public new Page Master
        {
            get { return (Page)(Page.Master); }
        }

        private readonly Random random = new Random();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Create a random code and store it in the Session object.            
            if (!this.IsPostBack) //(this.Session["CaptchaImageText"] == null) // (!this.IsPostBack) 
                this.Session["CaptchaImageText"] = GenerateRandomCode();

            if (Session["msgCaptcha"] != null)
            {
                Session["msgCaptcha"] = null;
            }

        }

        // Returns a string of six random digits.
        private string GenerateRandomCode()
        {
            string s = "";
            for (int i = 0; i < 6; i++)
                s = String.Concat(s, this.random.Next(10).ToString());
            return s;
        }

        private IPersistentList<WebCNDMensagemCDL> listaWebCNDMsg;
        public String GetMensagem(WebCNDMensagem IdMensagem)
        {
            listaWebCNDMsg = (IPersistentList<WebCNDMensagemCDL>)Session["WebCNDMsg"];
            if (listaWebCNDMsg == null)
            {
                listaWebCNDMsg = Singleton<WebCNDMensagemBLL>.Instance.Select("Id");
                Session["WebCNDMsg"] = listaWebCNDMsg;
            }
            return listaWebCNDMsg[(int)IdMensagem - 1].Descricao;
        }

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            IList<ViPessoaTodasCDL> pes = null;

            #region Validação do Captcha
            Session["msgCaptcha"] = null;
            if (this.Session["CaptchaImageText"] == null)
            {
                Session["CaptchaImageText"] = GenerateRandomCode();
                return;
            }
            else if (txtCapcha.Text != this.Session["CaptchaImageText"].ToString())
            {
                if (txtCapcha.Text == "")
                    Master.MostrarAviso("Informe o código da imagem");
                else
                {
                    Master.MostrarAviso("Codigo do CAPTCHA errado");
                    Session["CaptchaImageText"] = GenerateRandomCode();
                    return;
                }
            }
            #endregion

            #region CPF/CNPJ
            if (txtCpfCnpj.Text == "")
            {
                Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_REQUERENTE_NAO_INFORMADO));
                return;
            }
            else if (txtCpfCnpj.Text.Length != 11 && txtCpfCnpj.Text.Length != 14)
            {
                Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_REQUERENTE_INVALIDO));
                return;
            }
            else
            {
                try
                {
                    if (!string.IsNullOrEmpty(txtCpfCnpj.Text))
                        pes = Singleton<ViPessoaTodasBLL>.Instance.SelectToWebCND(txtCpfCnpj.Text.Replace(".", "").Replace("/", ""));


                    if ((pes == null) || !pes.Any())
                        if (!string.IsNullOrWhiteSpace(txtCadastro.Text))
                            pes = Singleton<ViPessoaTodasBLL>.Instance.SelectPessoa("", "", txtCadastro.Text);
                        else
                        {
                            Master.MostrarAviso("Digite o CMC ou CNPJ");
                            return;
                        }
                }
                catch (Exception ex)
                {
                    Master.MostrarAviso("Houve um problema ao pesquisar o contribuinte. Token: " + Global.Log("ConsultaEmpresa - BuscaPessoas", ex).Token.ToString());
                    return;
                }


                if ((!pes.Any()) || (pes == null))
                {
                    Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_CPF_CNPJ_NAO_ENCONTRADO));
                    return;
                }


                if (pes.Any(x => x.Tipo.Contains("PF") || x.Tipo.Contains("PFC")))
                {
                    Master.MostrarAviso("Apenas pessoa juridica!");
                    return;
                }


            }
            #endregion


            byte[] rel;
            ViPessoaTodasCDL pessoa = pes.FirstOrDefault();


            PessoaPjContribuinteCDL pessoaJuridica = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(pessoa.Id);
            if (pessoaJuridica == null)
            {
                Master.MostrarAviso("O cadastro não é válido. Não é uma Pessoa Juridica Contribuinte.");
                return;
            }

            try
            {

                rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                {
                    CpfCnpj = pessoa.CpfCnpj,
                    IdPessoa = pessoa.Id,
                }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaComprovanteInscricaoSituacao);


                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Comprovante de Inscrição e de Situação Cadastral - " + (!string.IsNullOrWhiteSpace(pessoa.Cmc) ? pessoa.Cmc : pessoa.CpfCnpj) + ".pdf");

                Response.BinaryWrite(rel);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                Master.MostrarAviso("Houve um problema ao emitir a declaração. Token: " + Global.Log("ConsultaEmpresa - Emissao", ex).Token.ToString());
            }


        }
    }
}