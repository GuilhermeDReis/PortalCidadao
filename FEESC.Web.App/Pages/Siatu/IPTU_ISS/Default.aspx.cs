using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Framework;
using Aquarium.Data;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.List;

namespace FEESC.Web.App.Pages.Siatu.IPTU_ISS
{
    public partial class Default : System.Web.UI.Page
    {
        public new Page Master
        {
            get { return (Page)(Page.Master); }
        }

        private readonly Random random = new Random();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                txtCadastro.Text = "";
                if (Request.Params["alvara"] != null)
                {
                    if (Request.Params["alvara"].ToUpper() == "TRUE")
                    {
                        AlterarMetodo(true);
                        rbTlf.Checked = true;
                        rbIptu.Checked = false;
                    }
                    else
                    {
                        Response.Redirect("~/Default.aspx");
                    }
                }
                else
                {
                    Response.Redirect("~/Default.aspx");
                }
            }
            else
            {

            }
            // Create a random code and store it in the Session object.            
            if (!this.IsPostBack) //(this.Session["CaptchaImageText"] == null) // (!this.IsPostBack) 
                this.Session["CaptchaImageText"] = GenerateRandomCode();

            if (Session["msgCaptcha"] != null)
            {
                Session["msgCaptcha"] = null;
            }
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

        // Returns a string of six random digits.
        private string GenerateRandomCode()
        {
            string s = "";
            for (int i = 0; i < 6; i++)
                s = String.Concat(s, this.random.Next(10).ToString());
            return s;
        }

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            ImovelCDL imovel = null;
            ViPessoaTodasCDL pesIPTU = null;
            IList<ViPessoaTodasCDL> pesTlf = null;
            lblMensagem.Text = "";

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
                    lblMensagem.Text = "Informe o código da imagem.";
                else
                {
                    Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_CODIGO_DIF_IMAGEM));
                    Session["CaptchaImageText"] = GenerateRandomCode();
                    return;
                }
            }
            #endregion

            #region Imovel
            if (txtCadastro.Text == "")
                Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_IMOVEL_NAO_INFORMADO));
            else
            {
                try
                {
                    //imovel = Singleton<VImovelBLL>.Instance.SelectByNumeroCadastro(int.Parse(txtCadastro.Text));
                    imovel = Singleton<ImovelBLL>.Instance.RetornaImovelPorNumeroCadastro(int.Parse(txtCadastro.Text));
                    if ((imovel == null) && (rbIptu.Checked))
                    {
                        Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_IMOVEL_NAO_ENCONTRADO));
                    }
                    else
                    {
                        Session["imovelCDL"] = imovel;
                    }
                }
                catch (Exception erro)
                {
                    Global.Log("Emissao de carnes portal. Area imovel.", erro);
                    Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_ERRO_BANCO));
                    return;
                }
            }
            #endregion

            #region CPF/CNPJ

            ViPessoaTodasCDL pessoa = null;

            try
            {


                if (rbIptu.Checked) //IPTU
                {

                    IList<ImovelProprietarioCDL> proprietarios = Singleton<ImovelProprietarioBLL>.Instance.SelectProprietarios(imovel.Id);
                    pesIPTU = proprietarios.Where(p => p.Principal == "S").FirstOrDefault().Pessoa;

                    if (pesIPTU == null)
                    {
                        Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_CPF_CNPJ_NAO_ENCONTRADO));
                        return;
                    }

                    pessoa = pesIPTU;
                    //if (pessoa.Tipo.Contains("PJ") || pessoa.Tipo.Contains("PJC"))
                    //{
                    //    Master.MostrarAviso("Apenas pessoa fisica!");
                    //    return;
                    //}
                }

                else//ISS/TLF
                {

                    if (txtCpfCnpj.Text == "")
                    {
                        Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_REQUERENTE_NAO_INFORMADO));
                    }
                    else if (txtCpfCnpj.Text.Length != 11 && txtCpfCnpj.Text.Length != 14)
                    {
                        Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_REQUERENTE_INVALIDO));
                    }

                    pesTlf = Singleton<ViPessoaTodasBLL>.Instance.SelectToWebCND(txtCpfCnpj.Text).ToList();

                    if ((pesTlf.Count == 0) || (pesTlf == null))
                    {
                        Master.MostrarAviso(GetMensagem(WebCNDMensagem.MSG_CPF_CNPJ_NAO_ENCONTRADO));
                        return;
                    }

                    pessoa = pesTlf.FirstOrDefault();
                    if (pessoa.Tipo.Contains("PJ") || pessoa.Tipo.Contains("PJC"))
                    {
                        Master.MostrarAviso("Apenas pessoa fisica!");
                        return;
                    }

                }

                Session["viPessoasTodasCDL"] = pessoa;
            }
            catch (Exception ex)
            {
                Global.Log("Emissao de carnes portal. Area pessoas.", ex);
                lblMensagem.Text = GetMensagem(WebCNDMensagem.MSG_ERRO_BANCO);
                return;
            }

            if (pessoa != null)
            {
                Session["carneIPTU"] = rbIptu.Checked;
                Response.Redirect("dadoscadastrais.aspx");
            }

            #endregion
        }

        protected void rbTlf_CheckedChanged(object sender, EventArgs e)
        {
            AlterarMetodo(rbTlf.Checked);
        }

        private void AlterarMetodo(bool ehAlvara)
        {
            if (ehAlvara)
            {
                ASPxLabel2.Text = "CMC";
                rbIptu.Visible = !ehAlvara;
                lblTitulo.Text = "Emissão da 2° ISS/TLF (Alvará)";
                txtCpfCnpj.Visible = ehAlvara;
                lblCpfCnpj.Visible = ehAlvara;

            }
            else
            {
                ASPxLabel2.Text = "Digite o número do cadastro (Somente números)";
                rbTlf.Visible = !ehAlvara;
                lblTitulo.Text = "Emissão da 2° via IPTU";
                txtCpfCnpj.Visible = ehAlvara;
                lblCpfCnpj.Visible = ehAlvara;

            }
        }

        protected void rbIptu_CheckedChanged(object sender, EventArgs e)
        {
        }
    }
}
