<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcEmiteTaxaConsultaViabilidade.ascx.cs"
    Inherits="FEESC.View.Siatu.EmissaoTaxa.ConsultaViabilidade.UcEmiteTaxaConsultaViabilidade" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxButton ID="btGeraBoleto" runat="server" Text="Gerar boleto" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" OnClick="btGeraBoleto_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
    Width="193px">
</dx:ASPxButton>
