<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ListaDocsRequeridosProcesso.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.ListaDocsRequeridosProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Documentação requerida">
</dx:ASPxLabel>
<asp:Table ID="tableDocumentos" runat="server">
</asp:Table>
