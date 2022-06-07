<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="PageLoginNovo.aspx.cs" Inherits="FEESC.Web.App.PageLoginNovo" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="margin-left: 210px; margin-right: 10px;">
        <dx:ASPxLabel ID="ASPxLabel3" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Font-Bold="True" Font-Size="9pt" 
            Text="Login de Contadores">
        </dx:ASPxLabel>
        <hr />
    </div>
    <div>
        <center>
            <table>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Width="50px" Text="Usuário:" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue">
                        </dx:ASPxLabel>
                    </td>
                    <td align="left">
                        <dx:ASPxTextBox ID="tbxLogin" runat="server" Width="200px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <ValidationSettings Display="Dynamic" ValidationGroup="loginGroup">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Senha:" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue">
                        </dx:ASPxLabel>
                    </td>
                    <td align="left">
                        <dx:ASPxTextBox ID="tbxSenha" Password="True" runat="server" Width="200px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <ValidationSettings Display="Dynamic" ValidationGroup="loginGroup">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <dx:ASPxLabel ForeColor="Red" ID="lbMsg" runat="server" Text="lbMsg" Visible="False" EncodeHtml="False">
                        </dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="right">
                        <center>
                            <dx:ASPxButton ID="btEntrar" runat="server" Text="Entrar" OnClick="btEntrar_Click"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
                                ValidationGroup="loginGroup">
                                <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('loginGroup'))
	{ loadLogin.Show(); }
}" />
                            </dx:ASPxButton>
                            <dx:ASPxLoadingPanel ID="loadLogin" runat="server" 
                                ClientInstanceName="loadLogin" 
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                                CssPostfix="Office2010Blue" ImageSpacing="5px" HorizontalAlign="Center" 
                                Modal="True" VerticalAlign="Middle">
                                <image url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                                </image>
                            </dx:ASPxLoadingPanel>
                        </center>
                    </td>
                </tr>
            </table>
        </center>
    </div>
    <br />
    <center>
        <div>
            <dx:ASPxHyperLink ID="ASPxHyperLink1" NavigateUrl="EsqueciSenha.aspx" runat="server"
                Text="Esqueci minha senha" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" />
            <br />
            <dx:ASPxHyperLink ID="SolicitarAcesso" NavigateUrl="SolicitacaoAcesso.aspx" runat="server"
                Text="Como solicitar acesso?" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" />
        </div>
    </center>
</asp:Content>
