<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCContribuinte.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls.UCContribuinte" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="800px" HeaderText="Contribuinte" Theme="MetropolisBlue">
    <HeaderStyle Font-Size="X-Large" />
    <PanelCollection>
        <dx:PanelContent>
            <table style="width: 100%">
                <tr>
                    <td colspan="2">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Razão social" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td style="width: 150px">
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="CNPJ" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <dx:ASPxTextBox ID="tbxRazaoSocial" runat="server" Width="100%" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCnpj" runat="server" Width="100%" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Nome fantasia" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <dx:ASPxTextBox ID="tbxNomeFantasia" runat="server" Width="100%" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Email do contribuinte" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <dx:ASPxTextBox ID="tbxEmailRequerente" NullText="Digite um email válido." runat="server" ClientInstanceName="tbxEmailRequerente" Width="100%" Theme="MetropolisBlue" ReadOnly="false">
                            <ValidationSettings ValidationGroup="vgBoletim" ValidateOnLeave="False" CausesValidation="True">
                                <RequiredField IsRequired="True" ErrorText="Digite um e-mail para poder receber as informações da baixa (e-mail do requerente é obrigatório)." />
                            </ValidationSettings>
                            <ClientSideEvents TextChanged="function(s,e){
                                    console.log(!tbxEmailRequerente.GetText());
                                    if(tbxEmailRequerente.GetText()){
                                        btGravarBoletim.SetEnabled(true);
                                    }else{
                                         btGravarBoletim.SetEnabled(false);
                                    }
                                }" />
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td style="width: 170px">
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Data de abertura" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Situação do alvará" Theme="MetropolisBlue"></dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td style="width: 170px">
                        <dx:ASPxTextBox ID="tbxDataDeAbertura" runat="server" Width="170px" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxSituacaoDoAlvara" runat="server" Width="300px" Theme="MetropolisBlue" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
