<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ConsultaImovel.aspx.cs"
    Inherits="FEESC.Web.App.Pages.Siatu.ConsultaImovel.ConsultaImovel" Title="Consulta de Imóvel" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Consulta de Imóvel"
            Width="100%" EnableTheming="False" Font-Size="130%"></asp:Label>
        <br />
        <br />
        <table>
            <tr>
                <td>
                    <asp:Label ID="lbTipoPesquisa" runat="server" Text="Número de Cadastro:"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtNumeroCadastro" runat="server" Width="60px" MaxLength="8"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label3" runat="server" Text="Inscrição Cadastral:"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtInscricaoCadastral" runat="server" Width="120px" MaxLength="20"></asp:TextBox>
                    <ajax:MaskedEditExtender ID="MaskedEditExtender4" runat="server" Mask="9,9,99,9999,9999,999"
                        TargetControlID="txtInscricaoCadastral" ClearMaskOnLostFocus="false">
                    </ajax:MaskedEditExtender>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label7" runat="server" Text="Bairro:"></asp:Label>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="DropDownListBairro" runat="server" DataTextField="Descricao"
                                DataValueField="Id" Width="400px" AutoPostBack="True" OnSelectedIndexChanged="DropDownListBairro_SelectedIndexChanged">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label8" runat="server" Text="Logradouro:"></asp:Label>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="DropDownListDescLograd" runat="server" DataTextField="DescricaoLogradouro"
                                DataValueField="Id" Width="400px">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label10" runat="server" Text="Número:"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtNumeroInicial" runat="server" Width="60px"></asp:TextBox>
                    <ajax:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Mask="99999" TargetControlID="txtNumeroInicial">
                    </ajax:MaskedEditExtender>
                    <asp:Label ID="Label2" runat="server" Text="  a  "></asp:Label>
                    <asp:TextBox ID="txtNumeroFinal" runat="server" Width="60px"></asp:TextBox>
                    <ajax:MaskedEditExtender ID="MaskedEditExtender3" runat="server" Mask="99999" TargetControlID="txtNumeroFinal">
                    </ajax:MaskedEditExtender>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label9" runat="server" Text="CEP:"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtCep" runat="server" Width="60px"></asp:TextBox>
                    <ajax:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="99999-999"
                        MaskType="Number" TargetControlID="txtCep" ClearMaskOnLostFocus="false">
                    </ajax:MaskedEditExtender>
                </td>
            </tr>
        </table>
        <br />
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Consultar"
            Width="125px" />
        <br />
        <br />
        <ext:Store ID="StoreImoveis" runat="server">
            <Reader>
                <ext:JsonReader ReaderID="Id">
                    <Fields>
                        <ext:RecordField Name="Id" />
                        <ext:RecordField Name="NumeroCadastro" />
                        <ext:RecordField Name="InscricaoCadastral" />
                        <ext:RecordField Name="LogradouroImovel" />
                        <ext:RecordField Name="NumeroImovel" />
                        <ext:RecordField Name="ComplementoImovel" />
                        <ext:RecordField Name="BairroImovel" />
                        <ext:RecordField Name="CepImovel" />
                    </Fields>
                </ext:JsonReader>
            </Reader>
        </ext:Store>
        <ext:GridPanel runat="server" ID="GridPanelProcessos" StoreID="StoreImoveis" Title="Imóveis"
            AutoExpandColumn="LogradouroImovel" Height="480" Width="550" Visible="false">
            <ColumnModel ID="ColumnModel1" runat="server">
                <Columns>
                    <ext:Column DataIndex="Id" Header="IdImovel" Hidden="true">
                        <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                        </PrepareCommand>
                    </ext:Column>
                      <ext:Column DataIndex="NumeroCadastro" Header="Nro Cadastro" Width="60">
                        <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                        </PrepareCommand>
                    </ext:Column>
                    <ext:Column DataIndex="InscricaoCadastral" Header="Inscrição Cadastral" Width="120">
                        <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                        </PrepareCommand>
                    </ext:Column>
                    <ext:Column ColumnID="LogradouroImovel" DataIndex="LogradouroImovel" Header="Logradouro"
                        Width="150">
                        <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                        </PrepareCommand>
                    </ext:Column>
                    <ext:Column DataIndex="NumeroImovel" Header="Número" Width="50">
                        <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                        </PrepareCommand>
                    </ext:Column>
                    <ext:Column DataIndex="ComplementoImovel" Header="Complemento" Width="100">
                        <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                        </PrepareCommand>
                    </ext:Column>
                </Columns>
            </ColumnModel>
            <SelectionModel>
                <ext:RowSelectionModel ID="RowSelectionModel1" runat="server" />
            </SelectionModel>
            <BottomBar>
                <ext:PagingToolbar ID="PagingToolBar1" runat="server" PageSize="15" StoreID="StoreImoveis"
                    DisplayInfo="true" DisplayMsg="Exibindo {0} - {1} de {2} itens" EmptyMsg="Nenhum Imóvel" />
            </BottomBar>
        </ext:GridPanel>
        <br />
        <br />
        <asp:Button ID="btnSelecionar" runat="server" Text="Ver Dados do Imóvel" Width="175px"
            OnClick="btnSelecionar_Click" Visible="false" />
    </div>
</asp:Content>
