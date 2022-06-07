<%@ Page Language="C#" MasterPageFile="~/Page.Master" Title="Portal Cidadão - Impressão de documentos de arrecadação"
    AutoEventWireup="true" CodeBehind="ImpressaoTaxasPROCON.aspx.cs" Inherits="FEESC.Web.App.Pages.Procon.ImpressaoTaxasProcon"
    EnableEventValidation="true" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
            <asp:View ID="ViewTaxas" runat="server">
                <asp:GridView ID="GridViewLancamento" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="Id" AllowPaging="True" PageSize="5"
                    Width="554px" SelectedRowStyle-BackColor="#d4d0c8" BorderWidth="1px">
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" ButtonType="Image" CancelText="Cancelar"
                            DeleteText="Excluir" EditText="Editar" InsertText="Inserir" NewText="Novo" SelectImageUrl="~/Images/icoSelecionar.gif"
                            SelectText="Selecionar" UpdateText="Atualizar" />
                        <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id" Visible="False" />
                        <asp:BoundField DataField="Exercicio" HeaderText="Exercicio" SortExpression="Exercicio" />
                        <asp:BoundField DataField="ValorLancamento" HeaderText="Valor Lancamento" SortExpression="ValorLancamento"
                            DataFormatString="{0:C2}" />
                        <asp:BoundField DataField="ValorAtualizado" HeaderText="Valor Atualizado" SortExpression="ValorAtualizado"
                            DataFormatString="{0:C2}" />
                        <asp:BoundField DataField="DataEmissao" DataFormatString="{0:d}" HeaderText="Vencimento"
                            SortExpression="DataEmissao" />
                        <asp:BoundField DataField="Tributo" HeaderText="Tributo" SortExpression="Tributo" />
                        <asp:BoundField DataField="LancSituacao" HeaderText="Situa&#231;&#227;o" SortExpression="LancamentoSituacao" />
                        <asp:BoundField DataField="Processo" HeaderText="Processo" />
                    </Columns>
                    <EmptyDataTemplate>
                        <asp:Label ID="Label1" runat="server" Text="Não possui lancamentos em aberto."
                            Width="387px"></asp:Label>
                    </EmptyDataTemplate>
                    <SelectedRowStyle BackColor="#D4D0C8" />
                </asp:GridView>
                <br />
                <asp:Panel ID="Panel1" runat="server" HorizontalAlign="Center">
                    <asp:Button ID="btnEmiteDocArrecadaaco" runat="server" OnClick="btnEmiteDocArrecadaaco_Click"
                        Text="Emitir documento de arrecadação" />
                </asp:Panel>
            </asp:View>
            <asp:View ID="ViewBoleto" runat="server">
                &nbsp;<asp:PlaceHolder ID="PlaceHolderBoleto" runat="server"></asp:PlaceHolder>
                &nbsp;
                <br />
                <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Anterior" /></asp:View>
        </asp:MultiView>
    </div>
</asp:Content>
