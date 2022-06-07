using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.CooliteTool.MessageFactory;

namespace FEESC.Web.App.Pages.Siatu.Mobiliario {
    public partial class RenovacaoAlvara : System.Web.UI.Page {
        protected void Page_Load(object sender, EventArgs e) {
            if (!IsPostBack) {
                if (Session["Contador"] != Singleton<PessoaLogada>.Instance.GetPessoaLogada()) {                    
                    ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                    lbNomeEmpresa.Text = pessoa.Nome;
                    lbCNPJ.Text = pessoa.CpfCnpj;
                    if (pessoa.Tipo.Equals("PFC")) {
                        //Pessoa física                
                        Session["empresa"] = Singleton<PessoaPfContribuinteBLL>.Instance.RetornaPessoaPF(pessoa.Id);
                        if (Session["empresa"] != null)
                        {
                            txtArea.Text = string.Empty;
                            txtNumeroFunc.Text = ((PessoaPfContribuinteCDL)Session["empresa"]).NumeroEmpregados.ToString();
                        } else { }
                        //Pessoa jurídica
                    } else if (pessoa.Tipo.Equals("PJC")) {
                        Session["empresa"] = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPJ(pessoa.Id);
                        if (Session["empresa"] != null)
                        {
                            txtArea.Text = ((PessoaPjContribuinteCDL)Session["empresa"]).AreaUtilizada.ToString();
                            txtNumeroFunc.Text = ((PessoaPjContribuinteCDL)Session["empresa"]).NumeroEmpregados.ToString();
                        } else { }
                    }
                } else {
                    Response.Redirect("~/PageLogin.aspx");
                }
            }
        }

        protected void btGravar_Click(object sender, EventArgs e) {
            if (Session["empresa"] != null)
            {
                ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

                //Grava alterações na pessoa física
                if (pessoa.Tipo.Equals("PFC")) {

                    PessoaPfContribuinteCDL pf = (PessoaPfContribuinteCDL)Session["empresa"];
                    if (!string.IsNullOrEmpty(txtNumeroFunc.Text)) {
                        try {
                            pf.NumeroEmpregados = Convert.ToInt32(txtNumeroFunc.Text);
                            try {
                                Singleton<PessoaPfContribuinteBLL>.Instance.Update(pf);
                            } catch (Exception ex) {
                                throw new ApplicationException(ex.Message);
                            }
                        } catch {
                            CooliteMsg.ShowMessageErro("Favor, informar somente números nos campos.");
                        }
                    } else
                        CooliteMsg.ShowMessageAviso("Informe um valor para o campo \"Número de funcionários\" ");
                } else
                    //Grava alterações na pessoa jurídica
                    if (pessoa.Tipo.Equals("PFJ")) {
                        PessoaPjContribuinteCDL pj = (PessoaPjContribuinteCDL)Session["empresa"];
                        if (!string.IsNullOrEmpty(txtNumeroFunc.Text)) {
                            if (!string.IsNullOrEmpty(txtArea.Text)) {
                                try {
                                    pj.NumeroEmpregados = Convert.ToInt32(txtNumeroFunc.Text);
                                    pj.AreaUtilizada = Convert.ToInt32(txtArea.Text);

                                    try {
                                        Singleton<PessoaPjContribuinteBLL>.Instance.Update(pj);
                                    } catch (Exception ex) {
                                        throw new ApplicationException(ex.Message);
                                    }
                                } catch {
                                    CooliteMsg.ShowMessageErro("Favor, informar somente números nos campos.");
                                }
                            } else {
                                CooliteMsg.ShowMessageAviso("Informe um valor para o campo \"Área utilizada pelo estabelecimento\" ");
                            }
                        } else
                            CooliteMsg.ShowMessageAviso("Informe um valor para o campo \"Número de funcionários\" ");
                    }
            }
        }
    }
}
