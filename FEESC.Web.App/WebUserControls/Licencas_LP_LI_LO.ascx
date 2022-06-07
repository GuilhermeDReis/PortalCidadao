<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Licencas_LP_LI_LO.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.Licencas_LP_LI_LO" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Label ID="Label1" runat="server" Text="Licenças prévia, de instalação e operação:"
    Font-Bold="True"></asp:Label>
<div>
    <asp:Label ID="lblLP" runat="server" Text="Licença prévia: "></asp:Label>
    <asp:HyperLink ID="linkLP" runat="server">[linkLP]</asp:HyperLink>
</div>
<div>
    <asp:Label ID="lblLI" runat="server" Text="Licença de instalação: "></asp:Label>
    <asp:HyperLink ID="linkLI" runat="server">[linkLI]</asp:HyperLink>
</div>
<div>
    <asp:Label ID="lblLO" runat="server" Text="Licença de operação: "></asp:Label>
    <asp:HyperLink ID="linkLO" runat="server">[linkLO]</asp:HyperLink>
</div>
<asp:Label ID="lblVazio" runat="server"></asp:Label>
<br />
<asp:Label ID="lblObterLicencas" runat="server" Text="Obter licenças:" Font-Bold="True"></asp:Label>
<br />
<asp:HyperLink ID="linkObterLP" runat="server" Width="100%">Obter licença prévia</asp:HyperLink>
<asp:HyperLink ID="linkObterLI" runat="server" Width="100%">Obter licença de instalação</asp:HyperLink>
<asp:HyperLink ID="linkObterLO" runat="server" Width="100%">Obter licença de operação</asp:HyperLink>
<asp:HyperLink ID="linkObterLPLI" runat="server" Width="100%">Obter licença prévia/instalação</asp:HyperLink>
<asp:HyperLink ID="linkObterLILO" runat="server" Width="100%">Obter licença instalação/operação</asp:HyperLink>
<asp:HyperLink ID="linkObterLPLILO" runat="server" Width="100%">Obter licença prévia/instalação/operação</asp:HyperLink>

<asp:GridView ID="gridLicencas" runat="server" AutoGenerateColumns="False" 
    BorderStyle="None" GridLines="Horizontal" 
    onrowdatabound="gridLicencas_RowDataBound">
    <Columns>
        <asp:TemplateField HeaderText="Licenças ambientais requeridas:">
            <EditItemTemplate>
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </EditItemTemplate>
            <ItemTemplate>
                <dx:ASPxLabel ID="lblNomeLicenca" runat="server" Text="Licença de operação:">
                </dx:ASPxLabel>
                <asp:HyperLink ID="linkLicenca" runat="server">[linkLicenca]</asp:HyperLink>
                <dx:ASPxRadioButton ID="rbObterLicencaConjunta" runat="server" 
                    GroupName="opcoes" Text="Obter licença conjunta">
                </dx:ASPxRadioButton>
                <dx:ASPxRadioButton ID="rbAssinarTermoResponsabilidade" runat="server" 
                    GroupName="opcoes" Text="Assinar termo de responsabilidade">
                </dx:ASPxRadioButton>
                <asp:HiddenField ID="hfLicenca" runat="server" />
            </ItemTemplate>
            <HeaderStyle HorizontalAlign="Left" />
        </asp:TemplateField>
    </Columns>
</asp:GridView>
<asp:Table ID="tableLicencas" runat="server">
</asp:Table>

