using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using FEESC.Framework.CDL;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Drawing;
using FEESC.Framework.DAL;
using FEESC.Web.App;
using FEESC.Componentes.Generico;
using DevExpress.Web;
using System.Xml.Linq;

public partial class Page : System.Web.UI.MasterPage
{
    public String SetAvisos
    {
        get { return (String)Session["Avisos"]; }
        set
        {
            Session["Avisos"] = string.Empty;
            Session["Avisos"] = value;
        }
    }

    public void AtualizaAvisos()
    {
        if (Session["Avisos"] != null)
            this.lbMensagem.Text = (String)Session["Avisos"];
        this.lbMensagem.DataBind();
    }

    public void MostrarAviso(string msg)
    {
        FPopupAvisoCallback1.MostraAvisoPopupPostback(msg);
    }

    public void MostrarAvisoCallback(string msg, ASPxWebControl webControl)
    {
        FPopupAvisoCallback1.MostraAvisoPopupCallback(msg, webControl);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        AtualizaPessoaLogada();
        MontarMenuDinamico();
        ExibirVersaoDoSistema();
        if (!IsPostBack)
        {
            lblUsuOnLine.Text = "Usuários on-line: " + Convert.ToInt32(Application["UsuariosOnline"]);
        }

    }

    private void MontarMenuDinamico()
    {
        var listaMenusInativos = new List<MenusInativosPorPeriodo>();

        XDocument xmlDoc = XDocument.Load(Server.MapPath("~/menu_portal.xml"), LoadOptions.PreserveWhitespace);
        if (xmlDoc != null)
        {
            XElement elmMenu = xmlDoc.Element("menu");
            if (elmMenu != null && elmMenu.HasElements)
            {
                divMenuPortalDinamico.InnerHtml = string.Empty;
                foreach (XElement elmTitulo in elmMenu.Elements("titulo"))
                {
                    try
                    {
                        var menuAtivo = true;

                        if (listaMenusInativos.Count == 0)
                        {
                            CarregaDoxmlOsMenusInativosPorPeriodo(listaMenusInativos);
                        }

                        if (!elmTitulo.HasElements || !Convert.ToBoolean(elmTitulo.Attribute("visible").Value))
                        {
                            continue;
                        }

                        
                        foreach (var menu in listaMenusInativos)
                        {
                            if (elmTitulo.Attribute("nome").Value == menu.NomeMenu && !VerificaSeMenuEstaVisivelDeAcordoComData(menu.DataSaida, menu.DataVolta))
                                menuAtivo = VerificaSeMenuEstaVisivelDeAcordoComData(menu.DataSaida, menu.DataVolta);
                        }

                        if (!menuAtivo)
                        {
                            continue;
                        }

                        HtmlGenericControl dt = new HtmlGenericControl("dt");
                        HtmlGenericControl a = new HtmlGenericControl("a");
                        a.InnerText = elmTitulo.Attribute("nome").Value;
                        dt.Controls.Add(a);
                        divMenuPortalDinamico.Controls.Add(dt);
                        foreach (XElement elmSubTitulo in elmTitulo.Elements("subtitulo"))
                        {
                            HtmlGenericControl dd = new HtmlGenericControl("dd");
                            if (Convert.ToBoolean(elmSubTitulo.Attribute("visible").Value))
                            {
                                HyperLink link = new HyperLink();
                                link.NavigateUrl = elmSubTitulo.Attribute("url").Value;
                                link.Text = elmSubTitulo.Value;
                                XAttribute tooltip = elmSubTitulo.Attribute("tooltip");
                                if (tooltip != null)
                                {
                                    link.ToolTip = tooltip.Value;
                                }
                                dd.Controls.Add(link);
                                divMenuPortalDinamico.Controls.Add(dd);
                            }
                        }
                    }
                    catch { continue; }
                }
            }
        }
    }

    private IEnumerable<MenusInativosPorPeriodo> CarregaDoxmlOsMenusInativosPorPeriodo(List<MenusInativosPorPeriodo> ListaMenusInativos)
    {
        //IList<string> ListaMenusInativos = new List<string>();

        XDocument xmlDoc = XDocument.Load(Server.MapPath("~/menu_portal.xml"), LoadOptions.PreserveWhitespace);
        if (xmlDoc != null)
        {
            XElement elmMenu = xmlDoc.Element("menu");
            if (elmMenu != null && elmMenu.HasElements)
            {
                foreach (XElement elmTitulo in elmMenu.Elements("titulo"))
                {
                    try
                    {
                        if (elmTitulo.Attribute("nome").Value == "Visibilidade dos Menus")
                        {
                            foreach (XElement elmSubTitulo in elmTitulo.Elements("subtitulo"))
                            {
                                if (!string.IsNullOrEmpty(elmSubTitulo.Attribute("dataSaida").Value) && !string.IsNullOrEmpty(elmSubTitulo.Attribute("dataVolta").Value))
                                {
                                    var dataSaida = Convert.ToDateTime(elmSubTitulo.Attribute("dataSaida").Value);
                                    var dataVolta = Convert.ToDateTime(elmSubTitulo.Attribute("dataVolta").Value);

                                    ListaMenusInativos.Add(new MenusInativosPorPeriodo(elmSubTitulo.Attribute("nome").Value, dataSaida, dataVolta));
                                }

                            }
                        }
                    }
                    catch { continue; }
                }
            }
        }
        return ListaMenusInativos;
    }

    private void ExibirVersaoDoSistema()
    {
        XDocument xmlDoc = XDocument.Load(Server.MapPath("~/versao_sistema.xml"), LoadOptions.PreserveWhitespace);
        if (xmlDoc != null)
        {
            XElement elmentoPai = xmlDoc.Element("portal");
            if (elmentoPai != null && elmentoPai.HasElements)
            {
                //divVersaoSistema.InnerHtml = string.Empty;
                foreach (XElement elmTitulo in elmentoPai.Elements("versao"))
                {
                    try
                    {
                        if (Convert.ToBoolean(elmTitulo.Attribute("visible").Value))
                        {
                            HtmlGenericControl dt = new HtmlGenericControl("dt");
                            HtmlGenericControl a = new HtmlGenericControl("a");

                            a.InnerText = elmTitulo.Attribute("descricao").Value;
                            dt.Controls.Add(a);
                            //adiciona no menu a versao do sistema
                            divMenuPortalDinamico.Controls.Add(dt);
                            foreach (XElement elmNumero in elmTitulo.Elements("numero"))
                            {
                                HtmlGenericControl dd = new HtmlGenericControl("dd");
                                HyperLink linkVersao = new HyperLink();
                                linkVersao.ToolTip = elmNumero.Attribute("valor").Value;
                                linkVersao.Text = elmNumero.Attribute("valor").Value;

                                dd.Controls.Add(linkVersao);
                                divMenuPortalDinamico.Controls.Add(dd);
                            }

                            HtmlGenericControl dt2 = new HtmlGenericControl("dt");
                            HtmlGenericControl a2 = new HtmlGenericControl("a");

                            a2.InnerText = elmTitulo.Attribute("dataDescricao").Value;
                            dt2.Controls.Add(a2);
                            //adiciona no menu a versao do sistema
                            divMenuPortalDinamico.Controls.Add(dt2);
                            foreach (XElement elmDataLiberacao in elmTitulo.Elements("data"))
                            {
                                HtmlGenericControl dd = new HtmlGenericControl("dd");

                                HyperLink linkDataLiberacao = new HyperLink();
                                linkDataLiberacao.ToolTip = elmDataLiberacao.Attribute("dataLiberacao").Value;
                                linkDataLiberacao.Text = elmDataLiberacao.Attribute("dataLiberacao").Value;

                                dd.Controls.Add(linkDataLiberacao);
                                divMenuPortalDinamico.Controls.Add(dd);
                            }
                        }
                    }
                    catch { continue; }
                }
            }
        }
    }


    public bool VerificaSeMenuEstaVisivelDeAcordoComData(DateTime dataSaida, DateTime dataVolta)
    {
        var retorno = true;

        if (DateTime.Now >= dataSaida && DateTime.Now < dataVolta)
        {
            retorno = false;
        }

        return retorno;
    }

    public void AtualizaPessoaLogada()
    {
        lnkLogoutPessoa.Visible = false;
        if (Page.User.Identity.IsAuthenticated)
        {
            long sid = Singleton<SisUsuarioBLL>.Instance.RetornaSidUsuarioLogado();
            if (Session["USUARIO_PRACA"] != null)
            {
                ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoa != null)
                    if (pessoa.Cmc != null)
                        lblLogin.Text = "Usuário da Praça: " + ((SisUsuarioCDL)Session["USUARIO_PRACA"]).Login + ". Logado como: " + pessoa.Nome + " - " + pessoa.CpfCnpjFormatado + " - " + pessoa.Cmc + " (#" + sid + ")";
                    else
                        lblLogin.Text = "Usuário da Praça: " + ((SisUsuarioCDL)Session["USUARIO_PRACA"]).Login + ". Logado como: " + pessoa.Nome + " - " + pessoa.CpfCnpjFormatado + " (#" + sid + ")";
                else
                    lblLogin.Text = "Usuário da Praça: " + ((SisUsuarioCDL)Session["USUARIO_PRACA"]).Login + " (#" + sid + ")";
            }
            else
            {
                ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (Session["Contador"] != null)
                {
                    if (((ViPessoaTodasCDL)Session["Contador"]).Id == pessoa.Id)
                        lblLogin.Text = "Contador: " + ((ViPessoaTodasCDL)Session["Contador"]).Nome + " (#" + sid + ")";
                    else
                        if (pessoa.Cmc != null)
                            lblLogin.Text = "Contador: " + ((ViPessoaTodasCDL)Session["Contador"]).Nome + ". Logado como: " + pessoa.Nome + " - " + pessoa.CpfCnpjFormatado + " - " + pessoa.Cmc + " (#" + sid + ")";
                        else
                            lblLogin.Text = "Contador: " + ((ViPessoaTodasCDL)Session["Contador"]).Nome + ". Logado como: " + pessoa.Nome + " - " + pessoa.CpfCnpjFormatado + " (#" + sid + ")";

                }
                else
                {
                    if (pessoa != null)
                        lblLogin.Text = "Bem Vindo: " + pessoa.Nome + " - " + pessoa.CpfCnpjFormatado + " (#" + sid + ")";
                }
                linkLogoutEmpresaContador.Visible = (Session["Contador"] != null);
                LoginStatus1.Visible = !linkLogoutEmpresaContador.Visible;
            }
            LinkContadores.Visible = false;
        }
        else
        {
            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (pessoa != null)
            {
                lblLogin.Text = "Bem Vindo: " + pessoa.Nome + " - " + pessoa.CpfCnpjFormatado;
                LinkContadores.Visible = false;
                LoginStatus1.Visible = false;
                lnkLogoutPessoa.Visible = true;
            }
        }
    }

    public void MostrarErro(string erro)
    {
        lbMensagem.Text = erro;
        lbMensagem.ForeColor = Color.Red;
        lbMensagem.Visible = true;
    }

    public void MostrarMensagem(string msg)
    {
        lbMensagem.Text = msg;
        lbMensagem.ForeColor = Color.Green;
        lbMensagem.Visible = true;
    }

    public void LimparErro()
    {
        lbMensagem.Text = "";
        lbMensagem.Visible = false;
    }

    protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
    {
        Session.Abandon();
        //FOI ALTERADO, MAS FOI ALTERADO ERRADO, MUDEI PARA 
        //COMO ESTAVA ANTES PARA AO MENOS FUNCIONAR

        //FormsAuthentication.SignOut();
        //Session.Remove("Contador");
        //Session.Remove("USUARIO_PRACA");
        //SubtractUsuariosOnline();
        Response.Redirect("~/Default.aspx");
    }

    //Volta para a tela de seleção das empresas do contador.
    protected void linkLogoutEmpresaContador_Click(object sender, EventArgs e)
    {
        //FOI ALTERADO, MAS FOI ALTERADO ERRADO, MUDEI PARA 
        //COMO ESTAVA ANTES PARA AO MENOS FUNCIONAR

        //FormsAuthentication.SignOut();
        Session["EmpresaLogada"] = null;
        Session["Contador_Acesso"] = null;
        //Session.Remove("Contador");
        //Session.Remove("USUARIO_PRACA");
        //SubtractUsuariosOnline();
        Response.Redirect("~/Default.aspx");
    }

    //void SubtractUsuariosOnline()
    //{
    //    Application["UsuariosOnline"] = Application["UsuariosOnline"] != null ?
    //        Convert.ToInt32(Application["UsuariosOnline"]) - 1 : 0;
    //}

    public FPopupMensagem FPopupMensagem1
    {
        get
        {
            return FPopupMensagemMaster;
        }
    }

    public FPopupAvisoBarra FPopupAvisoBarra1
    {
        get
        {
            return FPopupAvisoBarraMaster;
        }
    }

    public class MenusInativosPorPeriodo
    {
        public string NomeMenu { get; set; }
        public DateTime DataSaida { get; set; }
        public DateTime DataVolta { get; set; }

        public MenusInativosPorPeriodo(string nomeMenu, DateTime dataSaida, DateTime dataVolta)
        {
            NomeMenu = nomeMenu;
            DataSaida = dataSaida;
            DataVolta = dataVolta;
        }
    }
}
