<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSolicitacaoNovaERegularizacao.ascx.cs"
    Inherits="FEESC.View.Faema.Selecao.LicenciamentoAmbiental.UcNovaSolicitacao" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<div>
    <dx:ASPxLabel ID="labelCabecalhoTipo" runat="server" Text="Nova construção ou regularização"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        Font-Size="Large">
    </dx:ASPxLabel>
    <br />
    <br />
    <br />
    <dx:ASPxLabel ID="labelTipoSolicitacao" runat="server" Text="Selecione o tipo de solicitação."
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
    </dx:ASPxLabel>
    <br />
    <br />
    <dx:ASPxRadioButtonList ID="rbtlTipoSolicitacao" runat="server" SelectedIndex="0"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" OnSelectedIndexChanged="rbtlTipoSolicitacao_SelectedIndexChanged">
    </dx:ASPxRadioButtonList>
    <br />
    <asp:LinkButton ID="linkSolicitacao" runat="server" OnClick="linkSolicitacao_Click"></asp:LinkButton>
</div>
