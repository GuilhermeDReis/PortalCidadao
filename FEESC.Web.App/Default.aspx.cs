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
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Framework;
using System.Collections.Generic;
using System.IO;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Erp;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.Text;
using FEESC.Model.CDL.Erp;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.IFe;
using Coolite.Ext.Web;
using DevExpress.Web;

namespace FEESC.Web.App
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ASPxDataPosterior.MinDate = DateTime.Today;
                ASPxDataPosterior.MaxDate = DateTime.Today.AddDays(30);
                ASPxDataPosterior.Date = DateTime.Today.AddDays(30);
                Session["DataPosterior"] = ASPxDataPosterior.Date.ToString("dd/MM/yyyy");
                btnLimparFiltro2.Enabled = false;
                lkDesvincular.Visible = false;
                lkLogar.Visible = false;

                //Verifica se a pessoa logada é contador e popula o grid com as empresas sob sua responsabilidade
                if (Session["Contador"] != null)
                {
                    Session["EmissaoAlvara"] = null;
                    Session["USUARIO_CIDADAO"] = null;
                    MultiViewLoginContador.ActiveViewIndex = 0;
                    if (Session["EmpresasContador"] == null)
                    {
                        ViPessoaTodasCDL pessoa = (ViPessoaTodasCDL)Session["Contador"];

                        Session[ConstantesIFe.SessaoIfDesDifPessoa] = pessoa.Id;

                        //    IList<ViPessoaTodasCDL> lista = Singleton<UserManagerPortal>.Instance.GetEmpresasContadorTodas(pessoa.ChaveErp.ToString());
                        //IList<ViPessoaTodasCDL> lista = Singleton<UserManagerPortal>.Instance.GetEmpresasContador(pessoa.ChaveErp.ToString());
                        /* GridViewEmpresasContador.DataSource = lista;
                         GridViewEmpresasContador.DataBind();
                         Session["EmpresasContador"] = lista;*/
                    }
                    /* else
                     {
                         GridViewEmpresasContador.DataSource = (IList<ViPessoaTodasCDL>)Session["EmpresasContador"];
                         GridViewEmpresasContador.DataBind();
                     }*/
                }
                else
                {
                    tbCpf.Text = "";
                    tbCpf.ClientEnabled = true;
                    tbCmc.Text = "";
                    tbCmc.ClientEnabled = true;
                    btnPesquisa.Enabled = true;
                    if (Session["USUARIO_PRACA"] != null)
                    {
                        Session["EmissaoAlvara"] = null;
                        int idGrupo = 0;
                        IList<SisGrupoUsuarioCDL> listaGrupos = ((SisUsuarioCDL)Session["USUARIO_PRACA"]).Grupos;
                        foreach (var item in listaGrupos)
                        {//Distribuitor de Títulos
                            if (item.Id == 57)
                            {
                                idGrupo = item.Id;
                                break;
                            }
                        }
                        if (idGrupo == 57)//Distribuitor de Títulos
                        {
                            Response.Redirect("~/Pages/Siatu/Mobiliario/CDAProtestoDistribuidor.aspx");
                        }
                        else
                        {
                            Session["USUARIO_CIDADAO"] = null;
                            MultiViewLoginContador.ActiveViewIndex = 2;
                        }
                    }
                    else if (Session["USUARIO_CIDADAO"] != null)
                    {
                        Session["EmissaoAlvara"] = null;
                        IList<ViPessoaPfPjSiatuCDL> ListaPessoas = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoasAtivasPorCpfCnpj(((ViPessoaTodasCDL)Session["USUARIO_CIDADAO"]).CpfCnpj, null);
                        if (ListaPessoas.Count > 1)
                        {
                            MultiViewLoginContador.ActiveViewIndex = 2;
                            tbCpf.Text = ((ViPessoaTodasCDL)Session["USUARIO_CIDADAO"]).CpfCnpj;
                            tbCmc.Text = ((ViPessoaTodasCDL)Session["USUARIO_CIDADAO"]).Cmc;
                            tbCmc.ClientEnabled = false;
                            tbCpf.ClientEnabled = false;
                            btnPesquisa.Enabled = false;
                            PesquisaCPF_CNPJ();
                        }
                    }
                    else if (Session["EmissaoAlvara"] != null)
                    {
                        MultiViewLoginContador.ActiveViewIndex = 2;
                    }
                }
            }
            btDeslogarContador.Visible = (Session["Contador"] != null);
            grid.DataSource = Session["EmpresasContador"];
            grid.DataBind();
            grid.Visible = (Session["EmpresasContador"] != null);
        }

        //Desloga a como contador matando a sessão contador e abandona a sessão de usuário
        protected void btDeslogarContador_Click(object sender, EventArgs e)
        {
            Session.Remove("EmpresasContador");
            Session["Contador"] = null;
            Session["Contador_Acesso"] = null;
            Session["USUARIO_PRACA"] = null;
            Session["USUARIO_CIDADAO"] = null;
            Session["EmpresaLogada"] = null;
            Session["EmissaoAlvara"] = null;

            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect("Default.aspx");
        }

        //Muda a pessoa logada para a pessoa selecionada pelo contador
        protected void GridViewEmpresasContador_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*   Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
               lkDesvincular.Enabled = true;
               lkLogar.Enabled = true;*/
        }

        [AjaxMethod]
        public void Desvincular()
        {
            lkDesvincular.Visible = false;
            lkLogar.Visible = false;
            // PessoaCDL empresa = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(GridViewEmpresasContador.SelectedValue));

            int idPessoa = 0;
            foreach (int x in grid.GetSelectedFieldValues("Id"))
            {
                idPessoa = x;
            }
            PessoaCDL empresa = Singleton<PessoaBLL>.Instance.SelectByKey(idPessoa);
            if ((empresa.PessoaTipo == 3) || (empresa.PessoaTipo == 4))
            {
                if (!Singleton<ViPessoaTodasBLL>.Instance.DesvinculaEmpresaContador(empresa))
                    CooliteMsg.ShowMessageAviso("Ocorreu um erro para desvincular a empresa " + empresa.Nome + "!");
            }
            Limpa();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            PesquisaCPF_CNPJ();
        }

        private void PesquisaCPF_CNPJ()
        {
            GridView1.DataBind();
            if (GridView1.Rows.Count == 0)
            {
                CooliteMsg mensagem = new CooliteMsg("Essa empresa não posssui cadastro Ativo. Favor contatar a Praça do Cidadão", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Convert.ToInt32(GridView1.SelectedValue));
            int ChaveErp = 0;
            if (pessoa.ChaveErp == 0)
            {
                PessoaCDL p = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id);
                Singleton<PessoaBLL>.Instance.Update(p);
                ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
            }
            else
                ChaveErp = pessoa.ChaveErp;

            if (ChaveErp == -1)
            {//caso a chaveerp retorne -1 significa que a pessoa do alvará possui mais de uma chave de acesso ao erp
                CooliteMsg mensagem = new CooliteMsg("Problemas no cadastro da prefeitura.Verificar se a pessoa possui duplicidade ERP", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else
            {
                if (pessoa.ChaveErp == 0)
                {
                    pessoa.ChaveErp = ChaveErp;
                }
                if ((ChaveErp != 0) && (pessoa.ChaveErp != 0))
                {
                    Singleton<PessoaLogada>.Instance.SetPessoaLogada(pessoa);
                    lbAvisoContador.Text = "Você está logado com a empresa: " + pessoa.Nome + " - " + pessoa.Cmc + "<br /> As ações executadas no portal serão realizadas para esta empresa.";
                    Session["EmpresaLogada"] = pessoa.Id;
                    //Response.Redirect("~/Pages/Siatu/Dividas/novo/DividasTributarias.aspx"); //Diego Paulin 14/04/2014 ->redirecionar para a nova amissão de débitos online.
                    //Response.Redirect("~/BemVindo.aspx");
                    string urlRetorno = Request.QueryString["returnUrl"];
                    if (!string.IsNullOrEmpty(urlRetorno))
                    {
                        Response.Redirect("~" + urlRetorno);
                    }
                    else
                    {
                        Response.Redirect("~/BemVindo.aspx");

                    }
                }
            }
        }

        protected void TabContainerAlvara_ActiveTabChanged(object sender, EventArgs e)
        {
            TabContainerParcelamentos.Visible = TabContainerAlvara.ActiveTabIndex == 1;
            TabContainerParcela.Visible = TabContainerParcelamentos.Visible;

        }

        protected void GridViewEmpresasContador_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            /*     if (e.Row.RowType == DataControlRowType.DataRow)
                 {
                     //ViPessoaTodasCDL pessoa = (ViPessoaTodasCDL)e.Row.DataItem;
                     ViEmpresaContadorCDL pessoacont = (ViEmpresaContadorCDL)e.Row.DataItem;
                     ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(pessoacont.Id);

                     if (pessoa.IdPessoaSituacaoAlvara != 1)
                         e.Row.Enabled = false;

                 }*/
            /*

                            if (pessoa.IdPessoaSituacaoAlvara == 1)
                            {
                                AlvaraSanitarioCDL UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(pessoa);
                                int ChaveErp = 0;
                                if (pessoa.ChaveErp == 0)
                                    ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                                else
                                    ChaveErp = pessoa.ChaveErp;
                                int pendenciasDocumentos = Singleton<AlvaraSanitarioBLL>.Instance.PendenciasDocumentosPessoa(pessoa.Id);
                                int pendenciasAlvara = Singleton<AlvaraSanitarioBLL>.Instance.PendenciaAlvarasPessoa(pessoa.Id);
                                int pendenciasLancamentoSemParcelamento = Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentosPessoa(pessoa.Id);
                                int pendenciasParcelamentoVencidas = Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentoParcelamentoPessoa(pessoa.Id, 1);
                                int pendenciasParcelamentoNVencidas = Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentoParcelamentoPessoa(pessoa.Id, 2);

                                if (UltimoAlvara != null)
                                {
                                    if (UltimoAlvara.AlvaraVencido())
                                    {
                                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0x99, 0xFF, 0x99);
                                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                                    }
                                }

                                if (pendenciasLancamentoSemParcelamento > 0)
                                {
                                    e.Row.Cells[0].BackColor = System.Drawing.Color.Red;
                                    e.Row.Cells[0].ForeColor = System.Drawing.Color.White;
                                }
                                else
                                    if ((pendenciasParcelamentoNVencidas > 0) && (pendenciasParcelamentoVencidas == 0))
                                    {
                                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0x66, 0x99, 0xFF);
                                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                                    }
                                    else if ((pendenciasParcelamentoNVencidas == 0) && (pendenciasParcelamentoVencidas > 0))
                                    {
                                        e.Row.Cells[0].BackColor = System.Drawing.Color.Red;
                                        e.Row.Cells[0].ForeColor = System.Drawing.Color.White;
                                    }
                                    else if ((pendenciasParcelamentoNVencidas > 0) && (pendenciasParcelamentoVencidas > 0))
                                    {
                                        e.Row.Cells[0].BackColor = System.Drawing.Color.Red;
                                        e.Row.Cells[0].ForeColor = System.Drawing.Color.White;
                                    }
                                    else if (pendenciasAlvara > 0)
                                    {
                                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0x99, 0xFF, 0x99);
                                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                                    }
                                    else if (pendenciasDocumentos > 0)
                                    {
                                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0xFF, 0x80, 0x00);
                                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                                    }

                                if (ChaveErp <= 0)
                                {
                                    Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                                    PessoaCDL p = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id);
                                    Singleton<PessoaBLL>.Instance.Update(p);

                                    ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                                    if (ChaveErp <= 0)
                                    {
                                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0xFF, 0xFF, 0x93);
                                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                                    }
                                }
                            }
                            else
                            {
                                e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0xCC, 0x99, 0xFF);
                                e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                                e.Row.Enabled = false;
                            }
                        }

                        /*
                                 if (e.Row.RowType == DataControlRowType.DataRow) {
                            ViPessoaTodasCDL pessoa = (ViPessoaTodasCDL)e.Row.DataItem;
                            if (pessoa.Tipo == "PFC") {
                                PessoaPfContribuinteCDL pfc = Singleton<PessoaPfContribuinteBLL>.Instance.RetornaPessoaPF(pessoa.Id);
                                Label lb = (Label)e.Row.FindControl("lbArea");
                                lb.Text = "0";
                                lb.DataBind();
                            } else if (pessoa.Tipo == "PJC") {
                                PessoaPjContribuinteCDL pjc = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPJ(pessoa.Id);
                                Label lbA = (Label)e.Row.FindControl("lbArea");
                                lbA.Text = pjc.AreaUtilizada.ToString();
                                lbA.DataBind();
                                Label lbQ = (Label)e.Row.FindControl("lbQtdFun");
                                lbQ.Text = pjc.NumeroEmpregados.ToString();
                                lbQ.DataBind();
                            }
                        }
                         */
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            var paraTestarComOradev = 1;

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                ViPessoaPfPjSiatuCDL pes = (ViPessoaPfPjSiatuCDL)e.Row.DataItem;

                ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(pes.IdPessoa);

                AlvaraSanitarioCDL UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(pessoa);
                int ChaveErp = 0;
                if (pessoa.ChaveErp == 0)
                    ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                else
                    ChaveErp = pessoa.ChaveErp;
                int pendenciasDocumentos = Singleton<AlvaraSanitarioBLL>.Instance.PendenciasDocumentosPessoa(pessoa.Id);
                int pendenciasAlvara = Singleton<AlvaraSanitarioBLL>.Instance.PendenciaAlvarasPessoa(pessoa.Id);
                int pendenciasLancamentoSemParcelamento = paraTestarComOradev == 0 ? paraTestarComOradev : Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentosPessoa(pessoa.Id);
                int pendenciasParcelamentoVencidas = paraTestarComOradev == 0 ? paraTestarComOradev : Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentoParcelamentoPessoa(pessoa.Id, 1);
                int pendenciasParcelamentoNVencidas = paraTestarComOradev == 0 ? paraTestarComOradev : Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentoParcelamentoPessoa(pessoa.Id, 2);

                if (UltimoAlvara != null)
                {
                    if (UltimoAlvara.AlvaraVencido())
                    {
                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0x99, 0xFF, 0x99);
                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                    }
                }

                if (pendenciasLancamentoSemParcelamento > 0)
                {
                    e.Row.Cells[0].BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[0].ForeColor = System.Drawing.Color.White;
                }
                else
                    if ((pendenciasParcelamentoNVencidas > 0) && (pendenciasParcelamentoVencidas == 0))
                    {
                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0x66, 0x99, 0xFF);
                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                    }
                    else if ((pendenciasParcelamentoNVencidas == 0) && (pendenciasParcelamentoVencidas > 0))
                    {
                        e.Row.Cells[0].BackColor = System.Drawing.Color.Red;
                        e.Row.Cells[0].ForeColor = System.Drawing.Color.White;
                    }
                    else if ((pendenciasParcelamentoNVencidas > 0) && (pendenciasParcelamentoVencidas > 0))
                    {
                        e.Row.Cells[0].BackColor = System.Drawing.Color.Red;
                        e.Row.Cells[0].ForeColor = System.Drawing.Color.White;
                    }
                    else if (pendenciasAlvara > 0)
                    {
                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0x99, 0xFF, 0x99);
                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                    }
                    else if (pendenciasDocumentos > 0)
                    {
                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0xFF, 0x80, 0x00);
                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                    }

                if (ChaveErp <= 0)
                {
                    Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                    PessoaCDL p = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id);

                    p.IntegradoErp = "S"; // nao encontrou chave ERP, altera este campo para fazer a integração chamado-2597;
                    Singleton<PessoaBLL>.Instance.Update(p);

                    ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                    if (ChaveErp <= 0)
                    {
                        e.Row.Cells[0].BackColor = System.Drawing.Color.FromArgb(0xFF, 0xFF, 0x93);
                        e.Row.Cells[0].ForeColor = System.Drawing.Color.Black;
                        e.Row.Enabled = false;
                    }
                }
                if (ChaveErp > 0)
                    e.Row.Enabled = pes.SituacaoAlvara != "INATIVO/BAIXADO";
            }
        }

        public void Limpa()
        {
            lkDesvincular.Visible = false;
            lkLogar.Visible = false;
            btnLimparFiltro2.Enabled = false;
            //GridViewEmpresasContador.SelectedIndex = -1;
            grid.Selection.UnselectAll();
            txtFiltro.Text = "";
            /*if (txtFiltro.Text != "")
            {
                //GridViewEmpresasContador.DataSource = (IList<ViPessoaTodasCDL>)Session["EmpresasContador"];
                /* GridViewEmpresasContador.DataSource = (IList<ViEmpresaContadorCDL>)Session["EmpresasContador"];
                 GridViewEmpresasContador.DataBind();*/

            /*  grid.DataSource = Session["EmpresasContador"];
              grid.DataBind();
              txtFiltro.Text = "";
          }*/
        }

        protected void GridViewEmpresasContador_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            /* GridViewEmpresasContador.PageIndex = e.NewPageIndex;
             GridViewEmpresasContador.DataSource = (IList<ViPessoaTodasCDL>)Session["EmpresasContador"];
             GridViewEmpresasContador.DataBind();
             GridViewEmpresasContador.SelectedIndex = -1;*/
        }

        protected void lkLogar_Click(object sender, EventArgs e)
        {
            LogarEmpresa();
        }

        private void LogarEmpresa()
        {
            lkDesvincular.Visible = false;
            lkLogar.Visible = false;

            int idPessoa = 0;
            foreach (int x in grid.GetSelectedFieldValues("Id"))
            {
                idPessoa = x;
            }
            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idPessoa);
            ViPessoaTodasCDL pessoativa = Singleton<UserManagerPortal>.Instance.GetEmpresaContadorAtiva(pessoa.Id);
            if (pessoativa != null)
            {
                int ChaveErp = 0;
                if (pessoa.ChaveErp == 0)
                {
                    ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                }
                else
                    ChaveErp = pessoa.ChaveErp;
                if (ChaveErp == -1)
                {//caso a chaveerp retorne -1 significa que a pessoa do alvará possui mais de uma chave de acesso ao erp
                    CooliteMsg mensagem = new CooliteMsg("Problemas no cadastro da prefeitura.Verificar se a pessoa possui duplicidade ERP", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();
                }
                else
                {
                    if (pessoa.ChaveErp == 0)
                    {
                        pessoa.ChaveErp = ChaveErp;
                    }

                    grid.Selection.UnselectAll();
                    //GridViewEmpresasContador.SelectedIndex = -1;
                    Singleton<PessoaLogada>.Instance.SetPessoaLogada(pessoa);
                    lbAvisoContador.Text = "Você está logado com a empresa: " + pessoa.Nome + " - " + pessoa.Cmc + "<br /> As ações executadas no portal serão realizadas para esta empresa.";


                    //MultiViewLoginContador.ActiveViewIndex = 1; Diego Paulin 01/04/2014 - Não deve ir para emissão antiga de débitos                   
                    Master.AtualizaPessoaLogada();
                    VerificaPendenciasPessoaLogada(pessoa);
                    Session["EmpresaLogada"] = pessoa.Id;
                    //Response.Redirect("~/Pages/Siatu/Dividas/novo/DividasTributarias.aspx"); //Diego Paulin 02/04/2014 ->redirecionar para a nova amissão de débitos online.
                    //Response.Redirect("~/BemVindo.aspx");
                    string urlRetorno = Request.QueryString["returnUrl"];
                    if (!string.IsNullOrEmpty(urlRetorno))
                    {
                        Response.Redirect("~" + urlRetorno);
                    }
                    else
                    {
                        Response.Redirect("~/BemVindo.aspx");

                    }
                }
            }
            else
            {
                CooliteMsg mensagem = new CooliteMsg("Problemas com o cadastro do Contribuinte.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
        }

        protected void lkDesvincular_Click(object sender, EventArgs e)
        {
            Session["CPFCNPJEmpresaContador"] = 0;
            // if (GridViewEmpresasContador.SelectedValue != null)
            if (grid.GetSelectedFieldValues("Id").Count != null)
            {
                lkDesvincular.Visible = false;
                lkLogar.Visible = false;
                int idPessoa = 0;
                foreach (int x in grid.GetSelectedFieldValues("Id"))
                {
                    idPessoa = x;
                }
                PessoaCDL empresa = Singleton<PessoaBLL>.Instance.SelectByKey(idPessoa);
                Session["CPFCNPJEmpresaContador"] = empresa.CpfCnpj.ToString();
                Response.Redirect("~/Pages/Visa/Publico/VinculoEmpresaContador.aspx");
            }

            /* CooliteMsg mensage = new CooliteMsg("Deseja realmente desvincular a " + empresa.Nome + " de sua contabilidade?", "IMPORTANTE!", Coolite.Ext.Web.MessageBox.Button.YESNO, Coolite.Ext.Web.MessageBox.Icon.QUESTION);
             mensage.AdicionaBotao("Sim", "Desvincular()", TipoBotao.Yes);
             mensage.AdicionaBotao("Não", TipoBotao.No);
             mensage.ShowMessage();*/

            // Desvincular();

        }

        protected void btnFiltrar2_Click(object sender, EventArgs e)
        {
            lkDesvincular.Visible = false;
            lkLogar.Visible = false;
            //GridViewEmpresasContador.SelectedIndex = -1;
            grid.Selection.UnselectAll();
            IList<ViPessoaTodasCDL> lista = new List<ViPessoaTodasCDL>();
            if (txtFiltro.Text.Trim() != "")
            {
                lista = Singleton<UserManagerPortal>.Instance.GetEmpresasContadorByCpfCnpj(txtFiltro.Text.Trim());
                grid.Visible = lista.Count > 0;
                if (lista.Count > 0)
                {
                    Session["EmpresasContador"] = lista;
                    grid.DataSource = lista;
                    grid.DataBind();
                    // GridViewEmpresasContador.DataSource = lista;
                    // GridViewEmpresasContador.DataBind();
                }
                else
                {
                    CooliteMsg.ShowMessageAviso("CPF/CNPJ informado não retornou nenhum resultado!");
                    Limpa();
                }
            }
            else
                CooliteMsg.ShowMessageAviso("Informe o campo CPF/CNPJ!");
            btnLimparFiltro2.Enabled = (lista.Count > 0);
        }

        protected void btnLimparFiltro2_Click(object sender, EventArgs e)
        {
            Limpa();
        }

        protected void btnTodasEmpresas2_Click(object sender, EventArgs e)
        {
            Limpa();
            BuscaEmpresaContador();
            // if (Session["EmpresasContador"] == null)
            // {
            // ViPessoaTodasCDL pessoa = (ViPessoaTodasCDL)Session["Contador"];

            // Session[ConstantesIFe.SessaoIfDesDifPessoa] = pessoa.Id;
            // Singleton<ViPessoaTodasBLL>.Instance.CurrentSession.Clear();
            //IList<ViPessoaTodasCDL> lista = Singleton<UserManagerPortal>.Instance.GetEmpresasContadorTodas(pessoa.ChaveErp.ToString());
            //  IList<ViEmpresaContadorCDL> lista = Singleton<UserManagerPortal>.Instance.BuscaEmpresasContador(pessoa.ChaveErp.ToString());
            //GridViewEmpresasContador.DataSource = null;
            //GridViewEmpresasContador.DataBind();
            // Session["EmpresasContador"] = lista;
            // grid.DataSource = lista;
            // grid.DataBind();
            /*   }
               else
               {
                   //GridViewEmpresasContador.DataSource = (IList<ViPessoaTodasCDL>)Session["EmpresasContador"];
   //                GridViewEmpresasContador.DataSource = (IList<ViEmpresaContadorCDL>)Session["EmpresasContador"];
                   //GridViewEmpresasContador.DataBind();
                   grid.DataSource = Session["EmpresasContador"];
                   grid.DataBind();
               }*/
        }

        public void BuscaEmpresaContador()
        {
            ViPessoaTodasCDL pessoa = (ViPessoaTodasCDL)Session["Contador"];
            Session[ConstantesIFe.SessaoIfDesDifPessoa] = pessoa.Id;
            Singleton<ViPessoaTodasBLL>.Instance.CurrentSession.Clear();
            IList<ViEmpresaContadorCDL> lista = Singleton<UserManagerPortal>.Instance.BuscaEmpresasContador(pessoa.ChaveErp.ToString());
            Session["EmpresasContador"] = lista;
            grid.DataSource = lista;
            grid.DataBind();
            grid.Visible = lista.Count > 0;
            grid.Selection.UnselectAll();
        }

        protected void btnPesquisa_Click(object sender, EventArgs e)
        {
            PesquisaCPF_CNPJ();
        }

        protected void grid_SelectionChanged(object sender, EventArgs e)
        {
            VerificaSituacaoPessoa();
        }

        protected void grid_PageIndexChanged(object sender, EventArgs e)
        {
            grid.Selection.UnselectAll();
        }

        protected void grid_HtmlRowCreated(object sender, ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex >= 0)
            {
                if (grid.GetRowValues(e.VisibleIndex, "Situacao") != null)
                    if (grid.GetRowValues(e.VisibleIndex, "Situacao").ToString() != "ATIVO/NORMAL")
                        e.Row.Enabled = false;
            }
        }

        public bool VerificaSituacaoPessoa()
        {
            bool ok = false;
            lkDesvincular.Visible = false;
            lkLogar.Visible = false;
            string situacao = "";
            foreach (string x in grid.GetSelectedFieldValues("Situacao"))
            {
                situacao = x;
            }

            if (situacao == "ATIVO/NORMAL")
            {
                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                lkDesvincular.Visible = true;
                lkLogar.Visible = true;
                ok = true;

                LogarEmpresa();
            }
            else
                grid.Selection.UnselectAll();

            return ok;
        }

        public bool VerificaPendenciaUltimoAlvara(ViPessoaTodasCDL pessoa)
        {
            bool pendencia = false;
            AlvaraSanitarioCDL UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(pessoa);
            if (UltimoAlvara != null)
                pendencia = UltimoAlvara.AlvaraVencido();
            return pendencia;
        }

        public bool VerificaPendenciaDocumentos(ViPessoaTodasCDL pessoa)
        {
            return Singleton<AlvaraSanitarioBLL>.Instance.PendenciasDocumentosPessoa(pessoa.Id) > 0;
        }

        public bool VerificaPendenciaLancamentoSemParcelamento(ViPessoaTodasCDL pessoa)
        {
            return Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentosPessoa(pessoa.Id) > 0;
        }

        public bool VerificaPendenciaParcelasVencidas(ViPessoaTodasCDL pessoa)
        {
            return Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentoParcelamentoPessoa(pessoa.Id, 1) > 0;
        }

        public bool VerificaPendenciaParcelasNaoVencidas(ViPessoaTodasCDL pessoa)
        {
            return Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentoParcelamentoPessoa(pessoa.Id, 2) > 0;
        }

        public bool VerificaPendenciaInscricaoERP(ViPessoaTodasCDL pessoa)
        {
            int ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
            if (ChaveErp <= 0)
            {
                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                PessoaCDL p = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id);
                Singleton<PessoaBLL>.Instance.Update(p);

                ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
            }

            return ChaveErp <= 0;
        }

        public void VerificaPendenciasPessoaLogada(ViPessoaTodasCDL pessoa)
        {
            lbProblemaERP.Visible = VerificaPendenciaInscricaoERP(pessoa);
            lbProblemaLancamento.Visible = ((VerificaPendenciaLancamentoSemParcelamento(pessoa))
                || (VerificaPendenciaParcelasVencidas(pessoa) != false || (VerificaPendenciaParcelasNaoVencidas(pessoa)))
                || (VerificaPendenciaParcelasVencidas(pessoa) || (VerificaPendenciaParcelasNaoVencidas(pessoa) != false)));
            lbProblemaDocumento.Visible = VerificaPendenciaDocumentos(pessoa);
            lbProblemaParcelaNaoVencida.Visible = ((VerificaPendenciaParcelasNaoVencidas(pessoa)) && (VerificaPendenciaParcelasVencidas(pessoa) != false));
            lbProblemaAlvaraVencido.Visible = VerificaPendenciaUltimoAlvara(pessoa);
            /*
                        int pendenciasDocumentos = 0;
                        int pendenciasAlvara = 0;
                        int pendenciasLancamentoSemParcelamento = 0;
                        int pendenciasParcelamentoVencidas = 0;
                        int pendenciasParcelamentoNVencidas = 0;
                        AlvaraSanitarioCDL UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(pessoa);
                        int ChaveErp = 0;
                        if (pessoa.ChaveErp == 0)
                            ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                        else
                            ChaveErp = pessoa.ChaveErp;
                        pendenciasDocumentos = Singleton<AlvaraSanitarioBLL>.Instance.PendenciasDocumentosPessoa(pessoa.Id);
                        pendenciasAlvara = Singleton<AlvaraSanitarioBLL>.Instance.PendenciaAlvarasPessoa(pessoa.Id);
                        pendenciasLancamentoSemParcelamento = Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentosPessoa(pessoa.Id);
                        pendenciasParcelamentoVencidas = Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentoParcelamentoPessoa(pessoa.Id, 1);
                        pendenciasParcelamentoNVencidas = Singleton<AlvaraSanitarioBLL>.Instance.PendenciasLancamentoParcelamentoPessoa(pessoa.Id, 2);

                        if (UltimoAlvara != null)
                        {
                            if (UltimoAlvara.AlvaraVencido())
                                lbProblemaAlvaraVencido.Visible = true;

                        }
                        else
                            if (pendenciasLancamentoSemParcelamento > 0)
                            {
                                lbProblemaLancamento.Visible = true;
                            }
                            else
                                if ((pendenciasParcelamentoNVencidas > 0) && (pendenciasParcelamentoVencidas == 0))
                                {
                                    lbProblemaParcelaNaoVencida.Visible = true;
                                }
                                else if ((pendenciasParcelamentoNVencidas == 0) && (pendenciasParcelamentoVencidas > 0))
                                {
                                    lbProblemaLancamento.Visible = true;
                                }
                                else if ((pendenciasParcelamentoNVencidas > 0) && (pendenciasParcelamentoVencidas > 0))
                                {
                                    lbProblemaLancamento.Visible = true;
                                }
                                else if (pendenciasAlvara > 0)
                                {
                                    lbProblemaAlvaraVencido.Visible = true;
                                }
                                else if (pendenciasDocumentos > 0)
                                {
                                    lbProblemaDocumento.Visible = true;
                                }

                        if (ChaveErp <= 0)
                        {
                            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                            PessoaCDL p = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id);
                            Singleton<PessoaBLL>.Instance.Update(p);

                            ChaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                            if (ChaveErp <= 0)
                            {
                                lbProblemaERP.Visible = true;
                            }
                        }*/
        }

        protected void ASPxDataPosterior_DateChanged(object sender, EventArgs e)
        {
            Session["DataPosterior"] = ASPxDataPosterior.Date.ToString("dd/MM/yyyy");
        }

        protected void ASPxDataPosterior_ValueChanged(object sender, EventArgs e)
        {
            Session["DataPosterior"] = ASPxDataPosterior.Date.ToString("dd/MM/yyyy");
        }

        protected void objEmpresa_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["CpfCnpj"] = String.IsNullOrEmpty(tbCpf.Text) ? "" : tbCpf.Text;
            e.InputParameters["Cmc"] = String.IsNullOrEmpty(tbCmc.Text) ? "" : tbCmc.Text;
        }

        protected void btnManualBICIM_Click(object sender, EventArgs e)
        {
            string filePath = Server.MapPath("~/Manual/ManualBICIM.pdf");
            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            Response.Buffer = true;
            Response.Clear();


            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Manual_BICIM.pdf");

            Response.BinaryWrite(fileBytes);
            Response.Flush();


            Response.End();
        }
    }
}