<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AlterarSenhaNovo.aspx.cs" Inherits="FEESC.Web.App.AlterarSenhaNovo" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="margin-left: 210px; margin-right: 10px;">
        <dx:ASPxLabel ID="ASPxLabel4" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Font-Bold="True" Font-Size="9pt" Text="Alterar senha">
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
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Senha atual" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue">
                        </dx:ASPxLabel>
                    </td>
                    <td align="left">
                        <dx:ASPxTextBox ID="tbxSenhaAtual" runat="server" Width="170px" Password="True" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <ValidationSettings Display="Dynamic" ValidationGroup="senhaGroup">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Nova senha" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue">
                        </dx:ASPxLabel>
                    </td>
                    <td align="left">
                        <dx:ASPxTextBox ID="tbxNovaSenha" runat="server" Width="170px" Password="True" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <ValidationSettings Display="Dynamic" ValidationGroup="senhaGroup">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Confirme a nova senha" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue">
                        </dx:ASPxLabel>
                    </td>
                    <td align="left">
                        <dx:ASPxTextBox ID="tbxConfNovaSenha" runat="server" Width="170px" Password="True"
                            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <ValidationSettings Display="Dynamic" ValidationGroup="senhaGroup">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <dx:ASPxLabel ID="lbMsg" runat="server" ForeColor="Red" Visible="false" Text="msg"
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
                    <td>
                        <dx:ASPxButton ID="btAlterarSenha" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                            Text="Alterar Senha" OnClick="btAlterarSenha_Click" ValidationGroup="senhaGroup">
                            <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('senhaGroup'))
	{ loadAltSenha.Show(); }
}" />
                        </dx:ASPxButton>
                    </td>
                    <td>
                        <dx:ASPxButton ID="btCancelar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                            Text="Cancelar" OnClick="btCancelar_Click">
                            <ClientSideEvents Click="function(s, e) {
	loadAltSenha.Show(); 
}" />
                        </dx:ASPxButton>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLoadingPanel ID="loadAltSenha" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" ImageSpacing="5px" ClientInstanceName="loadAltSenha"
                            HorizontalAlign="Center" Modal="True" VerticalAlign="Middle">
                            <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                            </Image>
                        </dx:ASPxLoadingPanel>
                    </td>
                </tr>
            </table>
        </center>
    </div>
    <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Não remover" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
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
