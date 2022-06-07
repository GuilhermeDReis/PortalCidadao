<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="ListaLicenciamentos.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.ListaLicenciamentos" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>





<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .linhaEndereco
        {
            padding: 25px 0px 0px 0px;
            font-size: 14px;
        }
        .linhaCabecalho
        {
            font-size: 11px;
        }
        .linhaLicenca
        {
            font-size: 11px;
            padding-left: 15px;
            padding-top: 15px;
        }
        .celulaLinhaLicenca
        {
            padding-left: 4px;
            padding-top: 10px;
            vertical-align: middle;
        }
        .divConteudo2
        {
            margin-left: 50px;
        }
    </style>
    <div class="divConteudo2">
            <dx:ASPxCallbackPanel ID="Callback" runat="server" Width="200px" ClientInstanceName="Callback"
                ShowLoadingPanel="False">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                    </dx:PanelContent>
                </PanelCollection>
                <ClientSideEvents BeginCallback="function(s, e) {
	LoadingPanel.Show();
}" />
            </dx:ASPxCallbackPanel>
        <asp:Label ID="lblTitulo" runat="server" Text="Processos de licenciamento abertos:"
            Font-Bold="False" Font-Size="Medium"></asp:Label>
        <asp:Table ID="tableLicencas" runat="server" EnableTheming="False">
            <asp:TableRow runat="server">
                <asp:TableCell runat="server" CssClass="linhaEndereco">Não existem processos de 
                licenciamentos abertos</asp:TableCell>
            </asp:TableRow>
        </asp:Table>
        <br />
        <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" ClientInstanceName="LoadingPanel"
            Modal="true" Text="Aguarde...&hellip;" />
        </dx:ASPxLoadingPanel>
    </div>
</asp:Content>
