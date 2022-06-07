<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcLicencaOnline.ascx.cs" Inherits="FEESC.View.Faema.Selecao.LicenciamentoAmbiental.UcLicencaOnline" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<style type="text/css">
    .texto{ font-size: 26px; }
</style>
<div>
    <dx:ASPxLabel ID="labelLicencaOnline" runat="server" 
        Text="Possui número de licença online?" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" Font-Size="Medium">
    </dx:ASPxLabel>
    <br /><br />
    <dx:ASPxRadioButtonList ID="rblLicencaOnline" runat="server" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" 
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
        onselectedindexchanged="rblLicencaOnline_SelectedIndexChanged">
        <Items>
            <dx:ListEditItem Text="Sim" Value="1" />
            <dx:ListEditItem Text="Não" Value="0" />
        </Items>
    </dx:ASPxRadioButtonList>
</div>