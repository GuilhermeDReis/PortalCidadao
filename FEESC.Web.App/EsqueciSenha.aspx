<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="EsqueciSenha.aspx.cs" Inherits="FEESC.Web.App.EsqueciSenha" %>
 
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="margin-left: 210px; margin-right: 10px;">
        <dx:ASPxLabel ID="ASPxLabel2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Font-Bold="True" Font-Size="9pt" Text="Esqueci minha senha">
        </dx:ASPxLabel>
        <hr />
    </div>
    <div style="margin-left: 210px;">
        <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%" DefaultButton="btEnviarSenha">
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <center>
                        <table>
                            <tr>
                                <td colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="E-mail cadastrado" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxTextBox ID="tbxEmail" runat="server" Width="250px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        AutoCompleteType="Email">
                                        <ValidationSettings ValidationGroup="formEmail" Display="Dynamic">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <dx:ASPxLabel ID="lbMsg" Visible="false" ForeColor="Red" runat="server" Text="msg"
                                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="height: 24px">
                                    <center>
                                        <dx:ASPxButton ID="btEnviarSenha" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Text="Enviar Senha" Height="24px" OnClick="btEnviarSenha_Click" ValidationGroup="formEmail"
                                            Width="144px">
                                            <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('formEmail'))
	{ loadEnvSenha.Show(); }
}" />
                                        </dx:ASPxButton>
                                    </center>
                                    <dx:ASPxLoadingPanel ID="loadEnvSenha" runat="server" ClientInstanceName="loadEnvSenha"
                                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                        HorizontalAlign="Center" ImageSpacing="5px" Modal="True" VerticalAlign="Middle">
                                        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                                        </Image>
                                    </dx:ASPxLoadingPanel>
                                </td>
                            </tr>
                        </table>
                    </center>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxPanel>
    </div>
    <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        HeaderText="Não remover">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
</asp:Content>
