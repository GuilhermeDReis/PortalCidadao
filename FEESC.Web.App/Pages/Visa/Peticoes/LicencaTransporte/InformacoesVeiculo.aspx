<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Visa/Peticoes/LicencaTransporte/LicencaTransporte.master" AutoEventWireup="true" CodeBehind="InformacoesVeiculo.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte.InformacoesVeiculo" %>

<%@ MasterType VirtualPath="~/Pages/Visa/Peticoes/LicencaTransporte/LicencaTransporte.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <style type="text/css">
    .auto-style1 {
        height: 21px;
    }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div>
        
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Preencha as informações do seu veículo:" Theme="Office2010Blue">
        </dx:ASPxLabel>
        <br />
        <table>
            <tr>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Placa:" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxTextBox ID="tbPlaca" runat="server" Width="170px" Theme="Office2010Blue" OnInit="tbPlaca_Init">
                        <MaskSettings Mask="LLL0000" />
                        <ValidationSettings Display="Dynamic" ValidationGroup="InfoVeicGroup">
                            <RequiredField IsRequired="True" />
                        </ValidationSettings>
                    </dx:ASPxTextBox>
                </td>
            </tr>
             <tr>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Renavam:" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxTextBox ID="tbRenavam" runat="server" Width="170px" Theme="Office2010Blue" OnInit="tbRenavam_Init" MaxLength="40">
                        <ValidationSettings Display="Dynamic" ValidationGroup="InfoVeicGroup">
                            <RequiredField IsRequired="True" />
                        </ValidationSettings>
                    </dx:ASPxTextBox>
                </td>
            </tr>
             <tr>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Marca/Modelo:" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxTextBox ID="tbMarca" runat="server" Width="170px" Theme="Office2010Blue" OnInit="tbMarca_Init" MaxLength="100">
                        <ValidationSettings Display="Dynamic" ValidationGroup="InfoVeicGroup">
                            <RequiredField IsRequired="True" />
                        </ValidationSettings>
                    </dx:ASPxTextBox>
                </td>
            </tr>
             <tr>
                <td class="auto-style1">
                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Nome do Proprietário:" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                </td>
                <td class="auto-style1">
                    <dx:ASPxTextBox ID="tbProprietario" runat="server" Width="170px" Theme="Office2010Blue" OnInit="tbProprietario_Init" MaxLength="200">
                        <ValidationSettings Display="Dynamic" ValidationGroup="InfoVeicGroup">
                            <RequiredField IsRequired="True" />
                        </ValidationSettings>
                    </dx:ASPxTextBox>
                </td>
            </tr>
        </table>
        <br />
    <table>
        <tr>
            <td>
                <dx:aspxbutton ID="btAnterior" runat="server" Text="Anterior" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    OnClick="btAnterior_Click">
                </dx:aspxbutton>
            </td>
            <td>
                &nbsp;&nbsp;&nbsp;
            </td>
            <td>
                <dx:aspxbutton ID="btProximo" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    OnClick="btProximo_Click" ValidationGroup="InfoVeicGroup">
                </dx:aspxbutton>
            </td>
        </tr>
    </table>
    </div>
    
</asp:Content>
