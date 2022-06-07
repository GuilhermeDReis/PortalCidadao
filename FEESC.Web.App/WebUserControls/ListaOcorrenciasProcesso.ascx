<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ListaOcorrenciasProcesso.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.ListaOcorrenciasProcesso" %>
<asp:Label ID="lblAnalistaResp" runat="server" Text="Analista responsável:"></asp:Label>
<asp:GridView ID="gridOcorrencias" runat="server" EmptyDataText="Não existem ocorrências para este processo"
    CellPadding="4" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False"
    Width="524px">
    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
    <Columns>
        <asp:BoundField DataField="FiscStatusFicalizacao" HeaderText="Ocorrência" />
        <asp:BoundField DataField="DataHoraInicio" HeaderText="Data" />
        <asp:BoundField DataField="DescricaoStatusTipo" HeaderText="Responsável" />
    </Columns>
    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
    <EditRowStyle BackColor="#999999" />
    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
</asp:GridView>
