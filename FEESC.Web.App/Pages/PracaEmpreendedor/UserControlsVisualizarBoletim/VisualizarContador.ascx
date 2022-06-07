<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="VisualizarContador.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim.VisualizarContador" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="850px" Font-Size="X-Large" Theme="MetropolisBlue" HeaderText="Contador">
    <ContentPaddings Padding="5px" />
    <HeaderStyle>
        <Paddings PaddingBottom="0px" PaddingLeft="5px" PaddingRight="5px" PaddingTop="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent runat="server">
            <table>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Nome" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxNome" runat="server" Width="550px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="CPF/CNPJ" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCpfCnpj" runat="server" Width="184px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="E-mail" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxEmail" runat="server" Width="550px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Telefone" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxTelefone" runat="server" Width="184px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
