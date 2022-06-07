<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcInformarNumeroConsulta.ascx.cs"
    Inherits="FEESC.View.Cartografia.Selecao.Consultas.UcInformarNumeroConsulta" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<div>
    <dx:ASPxLabel ID="labelCabecalhoNConsulta" runat="server" Text="Número da consulta"
        Font-Size="Large" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
    </dx:ASPxLabel>
    <br />
    <br />
    <br />
    <dx:ASPxLabel ID="labelNConsulta" runat="server" Text="Informe o número da consulta."
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
    </dx:ASPxLabel>
    <br />
    <br />
    <dx:ASPxTextBox ID="txtNumeroConsulta" runat="server" Width="170px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
    </dx:ASPxTextBox>
</div>
