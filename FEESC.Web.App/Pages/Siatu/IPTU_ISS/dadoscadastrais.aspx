<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="dadoscadastrais.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.IPTU_ISS.dadoscadastrais" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div id="iptuiss">
        <h1 class="DescriptionTitle">Informações cadastrais</h1>
        <table width="600">
            <tr>
                <td>
                    <dx:ASPxLabel ID="lblCadastro" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Cadastro">
                    </dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxLabel ID="lblCadastro0" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Inscrição cadastral">
                    </dx:ASPxLabel>
                </td>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <dx:ASPxTextBox ReadOnly="true" ID="txtCadastro" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="100px">
                    </dx:ASPxTextBox>
                </td>
                <td>
                    <dx:ASPxTextBox ReadOnly="true" ID="txtIncricaoCadastral" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="150px">
                    </dx:ASPxTextBox>
                </td>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td height="20" valign="bottom">
                    <dx:ASPxLabel ID="lblCadastro1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Contribuinte">
                    </dx:ASPxLabel>
                </td>
                <td height="20">&nbsp;
                </td>
                <td height="20" valign="bottom">
                    <dx:ASPxLabel ID="lblCadastro3" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="CPF/CNPJ">
                    </dx:ASPxLabel>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <dx:ASPxTextBox ReadOnly="true" ID="txtContribuinte" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="320px">
                    </dx:ASPxTextBox>
                </td>
                <td style="height: 14px">
                    <dx:ASPxTextBox ReadOnly="true" ID="txtCpfCnpj" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="150px">
                    </dx:ASPxTextBox>
                </td>
            </tr>
            <tr>
                <td height="20" valign="bottom">
                    <dx:ASPxLabel ID="lblCadastro2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Proprietário de direito">
                    </dx:ASPxLabel>
                </td>
                <td height="20">&nbsp;
                </td>
                <td height="20" valign="bottom">
                    <dx:ASPxLabel ID="lblCadastro4" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="CPF/CNPJ">
                    </dx:ASPxLabel>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <dx:ASPxTextBox ReadOnly="true" ID="txtProprietarioDireto" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="320px">
                    </dx:ASPxTextBox>
                </td>
                <td style="height: 14px">
                    <dx:ASPxTextBox ReadOnly="true" ID="txtCpfCnpjProprietarioDireto" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="150px">
                    </dx:ASPxTextBox>
                </td>
            </tr>
        </table>
        <h1 class="DescriptionTitle">Endereço do imóvel</h1>
        <table width="600">
            <tr>
                <td width="325" height="20" valign="bottom">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Logradouro">
                    </dx:ASPxLabel>
                </td>
                <td height="20" valign="bottom">
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Número">
                    </dx:ASPxLabel>
                </td>
                <td height="20" valign="bottom">
                    <dx:ASPxLabel ID="ASPxLabel7" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Complemento">
                    </dx:ASPxLabel>
                </td>
            </tr>
            <tr>
                <td width="325">
                    <dx:ASPxTextBox ReadOnly="true" ID="txtLogradouro" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="320px">
                    </dx:ASPxTextBox>
                </td>
                <td>
                    <dx:ASPxTextBox ReadOnly="true" ID="txtNumero" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="100px">
                    </dx:ASPxTextBox>
                </td>
                <td>
                    <dx:ASPxTextBox ReadOnly="true" ID="txtComplemento" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="150px">
                    </dx:ASPxTextBox>
                </td>
            </tr>
            <tr>
                <td width="325" height="20" valign="bottom">
                    <dx:ASPxLabel ID="ASPxLabel8" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Bairro">
                    </dx:ASPxLabel>
                </td>
                <td height="20" valign="bottom">
                    <dx:ASPxLabel ID="ASPxLabel9" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Cep">
                    </dx:ASPxLabel>
                </td>
                <td height="20" valign="bottom">
                    <dx:ASPxLabel ID="ASPxLabel10" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Caixa postal">
                    </dx:ASPxLabel>
                </td>
            </tr>
            <tr>
                <td width="325">
                    <dx:ASPxTextBox ReadOnly="true" ID="txtBairro" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="320px">
                    </dx:ASPxTextBox>
                </td>
                <td>
                    <dx:ASPxTextBox ReadOnly="true" ID="txtCep" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="100px">
                    </dx:ASPxTextBox>
                </td>
                <td>
                    <dx:ASPxTextBox ReadOnly="true" ID="txtCaixaPostal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="150px">
                    </dx:ASPxTextBox>
                </td>
            </tr>
        </table>

        <br />
        <table>
            <tr>
                <td width="600">
                    <dx:ASPxButton ID="btnConfirmar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="Confirmar" Width="150px" OnClick="btnConfirmar_Click">
                    </dx:ASPxButton>
                </td>
            </tr>
            <tr>
                <td width="330">
                    <asp:Label ID="lblMensagem" runat="server" Font-Bold="True" Font-Size="12px" ForeColor="Black" Text="Ao confirmar as informações, deve-se aguardar alguns instantes para que possa ser gerado o carnê. Devido a grande quantidade de processamentos isto poderá levar alguns minutos. Não clique em nenhum botão antes de estar concluído. Pressione 'Confirmar Informações para Emissão' apenas uma única vez."></asp:Label>

                </td>
            </tr>
        </table>
    </div>
</asp:Content>
