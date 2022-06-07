<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcNumeroLicenca.ascx.cs" Inherits="FEESC.View.Faema.Selecao.LicenciamentoAmbiental.UcNumeroLicenca" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<style type="text/css">
    .texto{ font-size: 26px; }
</style>
<div>
    <p class="texto">Número da licença</p>
    <br /><br />
    <dx:ASPxLabel ID="labelSubTitulo" runat="server" 
        Text="Informe o número da licença." 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue">
    </dx:ASPxLabel>
    <br /><br />
    <div>
        <div style="float:left">
            <dx:ASPxTextBox ID="txtNumeroLicenca" runat="server" Width="170px">
            </dx:ASPxTextBox>
        </div>
        <div style="float:left; padding-left:8px; height: 22px;">
            <dx:ASPxButton ID="btPesquisarLicenca" Width="16px" runat="server" 
                Text="Pesquisar" Height="21px" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" 
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
                onclick="btPesquisarLicenca_Click">
            </dx:ASPxButton>
        </div>
    </div>
    
</div>