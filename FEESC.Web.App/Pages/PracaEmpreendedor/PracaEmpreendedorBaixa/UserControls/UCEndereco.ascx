<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCEndereco.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls.UCEndereco" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Endereço" Theme="MetropolisBlue" Width="800px">
    <HeaderStyle Font-Size="X-Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <table style="width: 100%">
                <tr>
                    <td colspan="2">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Logradouro" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td style="width: 80px">
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Número" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <dx:ASPxTextBox ID="tbxLogradouro" runat="server" Width="100%" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxNumero" runat="server" Width="100%" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Bairro" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td style="width: 350px">
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Complemento" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="CEP" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxTextBox ID="tbxBairro" runat="server" Width="100%" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxComplemento" runat="server" Width="100%" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCep" runat="server" Width="100%" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Área total" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxTextBox ID="tbxAreaTotal" runat="server" Width="90px" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
