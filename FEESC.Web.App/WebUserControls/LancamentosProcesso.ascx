<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LancamentosProcesso.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.LancamentosProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<style type="text/css">
    .divExpacadoAcima
    {
        padding-top: 10px;
    }
</style>
<asp:GridView ID="gridLancamentos" runat="server" AutoGenerateColumns="False" CellPadding="4"
    EmptyDataText="Não existem lançamentos para este processo" ForeColor="#333333"
    GridLines="Both" OnRowDataBound="gridLancamentos_RowDataBound" ShowHeader="False">
    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
    <Columns>
        <asp:TemplateField HeaderText="Descrição">
            <EditItemTemplate>
                <asp:TextBox ID="TextBox1" runat="server" Width="100" Text=''></asp:TextBox>
            </EditItemTemplate>
            <ItemTemplate>
                <asp:Label ID="lblDescricao" runat="server"  Width="100" Text=''></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="ValorLancamento" HeaderText="Valor" DataFormatString="{0:c}" />
        <asp:BoundField DataField="LancSituacao" HeaderText="Situação"  />
    </Columns>
    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
    <EditRowStyle BackColor="#999999" />
    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
</asp:GridView>
<div class="divExpacadoAcima">
    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="O total de taxas é de ">
    </dx:ASPxLabel>
    <dx:ASPxLabel ID="lblTaxas" runat="server" Text="ASPxLabel" Font-Bold="True">
    </dx:ASPxLabel>
    <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" Text="(Clique aqui para imprimir as taxas)" NavigateUrl="~/Pages/FAEMA/ImpressaoTaxasFaema.aspx">
    </dx:ASPxHyperLink>
</div>
