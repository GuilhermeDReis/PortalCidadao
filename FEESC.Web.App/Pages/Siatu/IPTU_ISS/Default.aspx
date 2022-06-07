<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.IPTU_ISS.Default" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div id="iptuiss">
        <dx:ASPxLabel ID="ASPxTextBox1" Text="Emissão da 2° via IPTU e ISS/TLF (Alvará)" CssClass="DescriptionTitle" runat="server" Width="500px" Font-Bold="True"></dx:ASPxLabel>

        <table width="600">
            <tr>
                <td style="height: 14px" width="330">
                    <dx:ASPxLabel ID="lblTitulo" runat="server" Text="Selecione o tributo que deseja emitir o carnê: "
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    </dx:ASPxLabel>
                </td>
                <td style="height: 14px"></td>
            </tr>
            <tr>
                <td width="330">
                    <dx:ASPxRadioButton ID="rbIptu" runat="server" AutoPostBack="true" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="IPTU" Checked="True" GroupName="iptu" OnCheckedChanged="rbIptu_CheckedChanged">
                    </dx:ASPxRadioButton>
                </td>
                <td>
                    <dx:ASPxRadioButton ID="rbTlf" runat="server" AutoPostBack="true" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="ISS/TLF (Alvará)" GroupName="iptu" OnCheckedChanged="rbTlf_CheckedChanged">
                    </dx:ASPxRadioButton>
                </td>
            </tr>
            <tr>
                <td width="330">&nbsp;
                </td>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td width="330">
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Digite o número do cadastro (Somente números)"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    </dx:ASPxLabel>
                </td>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td height="30" valign="top" width="330">
                    <dx:ASPxSpinEdit ID="txtCadastro" runat="server" AllowMouseWheel="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Height="21px" MaxLength="10" Number="0" Spacing="0"
                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="200px">
                        <SpinButtons Enabled="False" HorizontalSpacing="0" ShowIncrementButtons="False">
                        </SpinButtons>
                    </dx:ASPxSpinEdit>
                </td>
                <td style="height: 14px" height="30"></td>
            </tr>
            <tr>
                <td width="330">
                    <dx:ASPxLabel ID="lblCpfCnpj" runat="server" Text="Digite o CPF/CNPJ (Somente números)"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Visible="False">
                    </dx:ASPxLabel>
                </td>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td height="30" valign="top" width="330">
                    <dx:ASPxTextBox ID="txtCpfCnpj" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" MaxLength="14" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="200px" Visible="False">
                    </dx:ASPxTextBox>
                </td>
                <td height="30">&nbsp;
                </td>
            </tr>
            <tr>
                <td width="330">
                    <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Digite os números ao lado" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue">
                    </dx:ASPxLabel>
                </td>
                <td style="height: 15px">&nbsp;
                </td>
            </tr>
            <tr>
                <td height="30" valign="top" width="330">
                    <dx:ASPxTextBox ID="txtCapcha" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" MaxLength="6" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="200px">
                    </dx:ASPxTextBox>
                </td>
                <td rowspan="2" height="30">
                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Pages/CaptchaJpegImage.aspx" />
                </td>
            </tr>
            <tr>
                <td width="330">&nbsp;
                </td>
            </tr>
            <tr>
                <td width="330">
                    <dx:ASPxButton ID="btnConfirmar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="Confirmar" Width="150px" OnClick="btnConfirmar_Click">
                    </dx:ASPxButton>
                </td>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td width="330">
                    <asp:Label ID="lblMensagem" runat="server" Font-Bold="True" Font-Size="12px"
                        ForeColor="Red"></asp:Label>
                </td>
                <td>&nbsp;</td>
            </tr>
        </table>
    </div>
</asp:Content>
