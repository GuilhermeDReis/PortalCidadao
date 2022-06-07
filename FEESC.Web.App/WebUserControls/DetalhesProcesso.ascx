<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DetalhesProcesso.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.DetalhesProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxLabel ID="lblTipoProcesso" runat="server" Font-Size="Medium" 
    Font-Bold="True" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
    CssPostfix="Office2010Blue">
</dx:ASPxLabel>
<br />
<br />
<asp:Table ID="Table1" runat="server" CellSpacing="3">
</asp:Table>
