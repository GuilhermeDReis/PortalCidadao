<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="VisualizarEndereco.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim.VisualizarEndereco" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="850px" Font-Size="X-Large" Theme="MetropolisBlue" HeaderText="Endereço">
    <ContentPaddings Padding="5px" />
    <HeaderStyle>
        <Paddings PaddingBottom="0px" PaddingLeft="5px" PaddingRight="5px" PaddingTop="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent runat="server">
            <table style="width: 100%">
                <tr>
                    <td style="width: 65px">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Rua" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td colspan="3">
                        <dx:ASPxTextBox ID="tbxRua" ReadOnly="true" runat="server" Width="632px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Nrº" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxNumero" ReadOnly="true" runat="server" Width="100px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Bairro" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxBairro" ReadOnly="true" runat="server" Width="270px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Complemento" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxComplemento" ReadOnly="true" runat="server" Width="270px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="CEP" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCep" ReadOnly="true" runat="server" Width="100px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Área total" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxAreaTotal" ReadOnly="true" runat="server" Width="80px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
<br />
<dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" Width="850px" Font-Size="X-Large" Theme="MetropolisBlue" HeaderText="Endereço de correspondência">
    <ContentPaddings Padding="5px" />
    <HeaderStyle>
        <Paddings PaddingBottom="0px" PaddingLeft="5px" PaddingRight="5px" PaddingTop="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent runat="server">
            <table style="width: 100%">
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Município" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxMunicipioCorrespondencia" ReadOnly="true" runat="server" Width="270px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Estado" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxEstadoCorrespondencia" ReadOnly="true" runat="server" Width="270px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td style="width: 65px">
                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Rua" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td colspan="3">
                        <dx:ASPxTextBox ID="tbxRuaCorrespondencia" ReadOnly="true" runat="server" Width="632px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Nrº" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxNumeroCorrespondencia" ReadOnly="true" runat="server" Width="100px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Bairro" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxBairroCorrespondencia" ReadOnly="true" runat="server" Width="270px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Complemento" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxComplementoCorrespondencia" ReadOnly="true" runat="server" Width="270px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="CEP" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCepCorrespondencia" ReadOnly="true" runat="server" Width="100px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
