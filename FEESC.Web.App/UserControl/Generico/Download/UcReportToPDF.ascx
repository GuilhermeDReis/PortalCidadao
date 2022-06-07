<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcReportToPDF.ascx.cs" Inherits="FEESC.View.Generico.Download.UcReportToPDF" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxButton ID="btGeraPdf" runat="server" Text="Relatório" 
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
    CssPostfix="Office2010Blue" onclick="btGeraPdf_Click" 
    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
</dx:ASPxButton>
