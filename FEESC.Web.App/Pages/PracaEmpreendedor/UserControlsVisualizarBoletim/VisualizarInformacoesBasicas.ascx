<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="VisualizarInformacoesBasicas.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim.VisualizarInformacoesBasicas" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="850px" Font-Size="X-Large" Theme="MetropolisBlue" HeaderText="Informações básicas">
    <ContentPaddings Padding="5px" />
    <HeaderStyle>
        <Paddings PaddingBottom="0px" PaddingLeft="5px" PaddingRight="5px" PaddingTop="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent runat="server">
            <br />
            <table style="width: 100%">
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Tipo de serviço" Theme="MetropolisBlue" Width="100px">
                        </dx:ASPxLabel>
                    </td>
                    <td colspan="4">
                        <dx:ASPxTextBox ID="tbxTipoDeServico" ReadOnly="true" runat="server" Width="379px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="CMC" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td style="width: 170px">
                        <dx:ASPxTextBox ID="tbxCmc" ReadOnly="true" runat="server" Width="170px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 33px">
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="CNPJ" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCnpj" ReadOnly="true" runat="server" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Razão social" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td colspan="4">
                        <dx:ASPxTextBox ID="tbxRazaoSocial" ReadOnly="true" runat="server" Width="100%" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Nome fantasia" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td colspan="4">
                        <dx:ASPxTextBox ID="tbxNomeFantasia" ReadOnly="true" runat="server" Width="100%" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Data de abertura" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxDataDeAbertura" ReadOnly="true" runat="server" Width="170px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Data de encerramento" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxDataDeEncerramento" ReadOnly="true" runat="server" Width="170px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Tipo de empresa" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxTipoDeEmpresa" ReadOnly="true" runat="server" Width="170px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Nat. jurídica" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="txtNaturezaJuridica" ReadOnly="true" runat="server" Width="170px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxCheckBox ID="cbxEhMei" runat="server" ReadOnly="true" Theme="MetropolisBlue" Text="É MEI"></dx:ASPxCheckBox>
                    </td>
                </tr>
                <tr>

                    <td>
                        <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Telefone" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td colspan="4">
                        <dx:ASPxTextBox ID="tbxNumDeTelefone" ReadOnly="true" runat="server" Width="170px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Observação" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td colspan="5">
                        <dx:ASPxMemo ID="memoObservacao" runat="server" ReadOnly="true" Height="71px" Width="100%" Theme="MetropolisBlue"></dx:ASPxMemo>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Nº de sócios" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxNumeroSocios" ReadOnly="true" runat="server" Width="70px" Theme="MetropolisBlue">
                        </dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxNumeroEmpregados" ReadOnly="true" Caption="Nº de empregados"
                            runat="server" Width="70px" Theme="MetropolisBlue">
                        </dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxTotalPessoasEnvolvidas" ReadOnly="true" Caption="Nº total de pessoas envolvidas"
                            runat="server" Width="70px" Theme="MetropolisBlue">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="E-mail" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td colspan="2">
                        <dx:ASPxTextBox ID="tbxEmail" ReadOnly="true" runat="server" Width="100%" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
