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
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using System.Globalization;
using FEESC.Framework.Util;
using FEESC.Framework.List;
using System.Collections.Generic;

namespace FEESC.Web.App.Pages.Siatu.CND {

    public partial class AutenticidadeCND : System.Web.UI.Page {

        private IPersistentList<WebCNDMensagemCDL> listaWebCNDMsg;
        public String GetMensagem(WebCNDMensagem IdMensagem) {
            listaWebCNDMsg = (IPersistentList<WebCNDMensagemCDL>)Session["WebCNDMsg"];
            if (listaWebCNDMsg == null) {
                listaWebCNDMsg = Singleton<WebCNDMensagemBLL>.Instance.Select("Id");
                Session["WebCNDMsg"]=listaWebCNDMsg;
            }
            return listaWebCNDMsg[(int)IdMensagem - 1].Descricao;
        }

        protected void Page_Load(object sender, EventArgs e) {
            Session["OBJ_CND"] = null;
            Page.SetFocus(tbNumeroCertidao);
        }

        protected void btConfirmar_Click(object sender, EventArgs e) {
            
            DateTime dtEmissao = new DateTime();
            bool dtEmissaoValida = true;
            try {
                dtEmissao = Convert.ToDateTime(tbDataEmissao.Text, CultureInfo.GetCultureInfo("pt-BR"));
            } catch {
                dtEmissaoValida = false;
            };

            if (tbAssinaturaDigital.Text.Length != 10) {
                lbVerificacao.Text = GetMensagem(WebCNDMensagem.MSG_ASSINATURA_DIGITAL_INVALIDA);
                lbVerificacao.Visible = true;
            } else if (dtEmissaoValida == false) {
                lbVerificacao.Text = GetMensagem(WebCNDMensagem.MSG_DATA_EMISSAO_INVALIDA);
                lbVerificacao.Visible = true;
            } else {
                try {
                    Convert.ToDateTime(tbDataEmissao.Text, CultureInfo.GetCultureInfo("pt-BR"));
                    WebCNDCDL wcnd = Singleton<WebCNDBLL>.Instance.SelectConfirmacao(tbNumeroCertidao.Text,
                        tbAssinaturaDigital.Text, dtEmissao);             

                    if (wcnd == null) {
                        lbVerificacao.Text = GetMensagem(WebCNDMensagem.MSG_CERTIDAO_NAO_ENCONTRADA);
                        lbVerificacao.Visible = true;
                    } else if (wcnd != null && wcnd.TipoWebCND.Id.ToString() != ddlTipoCertidao.SelectedValue) {
                        lbVerificacao.Text = "Atenção! A Certidão " + wcnd.NumeroCND + " é uma " + wcnd.TipoWebCND.Descricao + ".";
                        lbVerificacao.Visible = true;
                    } else {
                        ViImovelCDL imovel = null;
                        if (wcnd.IdImovel != null)
                            imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(wcnd.IdImovel.ToString());
                        IList<ViPessoaTodasCDL> p = new List<ViPessoaTodasCDL>();
                        if (wcnd.IdPessoa != null)
                            p.Add(Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(wcnd.IdPessoa));
                        String Requerente = null;
                        if (wcnd.IdRequerente != null) {
                            ViPessoaTodasCDL pes = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(wcnd.IdRequerente);
                            Requerente = pes.Nome + "   (" + FormatacaoUtil.FormataCpfCnpj(pes.CpfCnpj) + ")";
                        }

                        Session["OBJ_CND"] = wcnd;
                        Session["OBJ_IMOVEL"] = imovel;
                        Session["OBJ_PESSOA"] = p;
                        Session["Requerente"] = Requerente;
                        Session["Confirmacao"] = "S";  
                  
                        Response.Redirect("PreImpressaoCND.aspx");
                    }
                } catch (Exception) {
                    lbVerificacao.Text = GetMensagem(WebCNDMensagem.MSG_ERRO_BANCO);
                }   
            }
        }
    }
}
