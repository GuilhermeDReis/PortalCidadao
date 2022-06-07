<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcNumeroConsulta.ascx.cs" Inherits="FEESC.Web.App.UserControl.Faema.Selecao.LicenciamentoAmbiental.ucNumeroConsulta" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>






<style type="text/css">
    .texto {
        font-size: 26px;
    }
</style>
<div style="width: 100%;">
    <dx:ASPxCallbackPanel ID="cbpNumeroConsulta" runat="server" OnCustomJSProperties="cbpNumeroConsulta_CustomJSProperties" OnCallback="cbpNumeroConsulta_Callback" ClientInstanceName="cbpNumeroConsulta" HideContentOnCallback="True" LoadingPanelText="Pesquisando consulta, por favor aguarde..." Theme="Office2010Silver" Width="100%">       
<SettingsLoadingPanel Text="Pesquisando consulta, por favor aguarde..."></SettingsLoadingPanel>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <p class="texto">Número da consulta</p>
                <dx:ASPxLabel ID="labelSubTitulo" runat="server"
                    Text="* Informe o número da consulta."
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
                <br />
                <div>
                    <div style="float: left; display: inline; padding: 2px 5px 0px 0px;">
                        <dx:ASPxTextBox ID="txtNumeroConsulta" runat="server" Width="170px">
                        </dx:ASPxTextBox>
                    </div>
                    <div>
                        <dx:ASPxButton ID="btPesquisarConsulta" Width="16px" runat="server"
                            Text="Pesquisar" Height="21px" AutoPostBack="false"
                            CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                            CssPostfix="Office2010Silver"
                            SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                            <ClientSideEvents Click="function(s, e){
                                cbpNumeroConsulta.SetLoadingPanelText('Pesquisando consulta, por favor aguarde...');
                                cbpNumeroConsulta.PerformCallback('pesquisar');
                                }" />
                        </dx:ASPxButton>
                    </div>
                </div>
                <br />
                *Consultas para estabelecer válidas emitidas pelo sistema apartir de 31/12/2015.
                <br />
                <div id="validade" runat="server">
                    <br />
                    <dx:ASPxLabel ID="labelValidade" runat="server">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="labelValidadeAtividadeFAEMA" runat="server" Font-Bold="True">
                    </dx:ASPxLabel>
                    <br />
                    <br />
                </div>
                <dx:ASPxButton ID="btLimpar" runat="server" Text="Limpar" Width="16px"
                    CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                    CssPostfix="Office2010Silver"
                    SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Height="22px" AutoPostBack="False">
                    <ClientSideEvents Click="function(s, e){
                        cbpNumeroConsulta.SetLoadingPanelText('Limpando a consulta, por favor aguarde...');
                        cbpNumeroConsulta.PerformCallback('limpar');
                        }" />
                </dx:ASPxButton>
                <br />
                <br />
                <dx:ASPxHyperLink ID="lnkAbrirConsultaViabilidade" Cursor="pointer" runat="server" Theme="Office2003Silver" Text="Não possui uma consulta? Clique aqui para abrir uma.">
                    <ClientSideEvents Click="function(s, e){
                        window.open('http://www.blumenau.sc.gov.br/cartografiaweb/default.aspx', '_blank');
                        }" />
                </dx:ASPxHyperLink>
                <br />
                <dx:ASPxCheckBox ID="cbEmAnexo" runat="server"
                    Text="Tenho uma consulta Impressa e vou encaminha-lá em anexo."
                    CheckState="Unchecked" ClientInstanceName="chkEmAnexo"
                    CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                    CssPostfix="Office2010Silver"
                    SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                </dx:ASPxCheckBox>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</div>
