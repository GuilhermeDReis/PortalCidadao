<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcCadastroTipoEmpreendimento.ascx.cs" Inherits="FEESC.View.Faema.Selecao.LicenciamentoAmbiental.UcCadastroTipoEmpreendimento" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<div>
    
    <dx:ASPxLabel ID="labelCabecalhoTipo" runat="server" 
        Text="Tipo de empreendimento" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" Font-Size="Large">
    </dx:ASPxLabel>
    <br />
    <br />
    <br />
    <dx:ASPxLabel ID="labelTipoEmpreendimento" runat="server" 
        Text="Selecione o tipo de empreendimento para o cadastro." 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" />
    <br /><br />
    <dx:ASPxRadioButtonList ID="rbtlTipoEmpreendimento" runat="server" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" 
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
    </dx:ASPxRadioButtonList>
    
</div>
