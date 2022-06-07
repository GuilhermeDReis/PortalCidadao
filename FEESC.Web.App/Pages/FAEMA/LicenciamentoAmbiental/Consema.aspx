<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master"
    AutoEventWireup="true" CodeBehind="Consema.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.Consema" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../../UserControl/Faema/Selecao/LicenciamentoAmbiental/SelecionaConsema.ascx"
    TagName="SelecionaConsema" TagPrefix="uc2" %>
<%@ Register Src="../../../UserControl/Generico/Formularios/FormFactory.ascx" TagName="FormFactory"
    TagPrefix="uc3" %>


<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <script type="text/javascript">
        var __QNTDECONSEMAS = 0;
        function btnQuestoes_Click(s, e) {
            __QNTDECONSEMAS = lbConsemaSelecionados.GetItemCount();
            if (__QNTDECONSEMAS > 0) {
                var aplicaConsema = false;

                for (var i = 0; i < __QNTDECONSEMAS; i++) {
                    if (aplicaConsema) {
                        i = __QNTDECONSEMAS;
                        break;
                    } else {
                        var value = lbConsemaSelecionados.GetSelectedItems()[i].value;
                        switch (value) {
                            case 299:
                            case 313:
                            case 314:
                            case 315:
                            case 316:
                            case 670:
                            case 668:
                            case 672:
                            case 674:
                            case 673:
                            case 680:
                            case 681:
                            case 671:
                                break;
                            default:
                                aplicaConsema = true;
                                break;
                        }
                    }
                }

                if (aplicaConsema) {
                    cbpResposta.PerformCallback();
                    window.scrollTo(0, document.body.scrollHeight);
                    rpQuestoes.SetVisible(true);
                } else {
                    rpQuestoes.SetVisible(false);
                    ApresentarMensagemPopup('Para o(s) CONSEMA(S) selecionado(s), é recomendável que use a opção "Não se aplica CONSEMA" abaixo.', 'Informação', 400, 'informação');
                }
            } else {
                ApresentarMensagemPopup('Selecione pelo menos um CONSEMA para carregar as questões.', 'Informação', 400, 'informação');
            }
        } 
    </script>
    <div style="float: left; width: 100%;">
        <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" Width="100%" HeaderText="Questões do CONSEMA selecionado" Theme="Office2010Silver">
            <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px"></ContentPaddings>
            <PanelCollection>
                <dx:PanelContent ID="PanelContent1" runat="server">
                    <uc2:SelecionaConsema ID="SelecionaConsema2" runat="server" />
                    <br />
                    <div style="padding-top: 10px; float: left">
                        <dx:ASPxButton ID="ASPxButton1" runat="server" Text="Questões"
                            CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                            SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" AutoPostBack="False" EnableTheming="True" Theme="Office2010Silver">
                            <ClientSideEvents Click="btnQuestoes_Click" />
                        </dx:ASPxButton>
                    </div>
                    <div style="text-align: right; display: inline-block; padding-top: 10px; float: right;">
                        <dx:ASPxButton ID="btnSemConsema" runat="server" Text="Não se aplica CONSEMA >" Theme="Office2010Silver" OnClick="btnSemConsema_Click" ToolTip="Clique aqui se a atividade exercida não tem CONSEMA, deverá abrir DANC, CTA ou DCTA">
                            <ClientSideEvents Click="function(s, e) {
	lp.Show();
}" />
                        </dx:ASPxButton>
                    </div>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" ClientInstanceName="rpQuestoes" ClientVisible="false" Width="100%" HeaderText="Questões do CONSEMA selecionado" Theme="Office2010Silver">
            <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px"></ContentPaddings>
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <dx:ASPxCallbackPanel ID="cbpResposta" runat="server" ClientInstanceName="cbpResposta" HideContentOnCallback="True" LoadingPanelText="Carregando questões, por aguarde..." Theme="Office2010Silver" Width="100%">
<SettingsLoadingPanel Text="Carregando quest&#245;es, por aguarde..."></SettingsLoadingPanel>
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <uc3:FormFactory ID="UcFormFactory" runat="server" />
                                <dx:ASPxButton ID="btResponder" runat="server" AutoPostBack="false" ClientInstanceName="btnResponder" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Text="Responder" Visible="False">
                                    <ClientSideEvents Click="function(s, e){
                                    cbpPorte.PerformCallback();
                                    window.scrollTo(0, document.body.scrollHeight);
                                    rpPorte.SetVisible(true);
                                    }" />
                                </dx:ASPxButton>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <dx:ASPxRoundPanel ID="rpPorte" runat="server" ClientInstanceName="rpPorte" ClientVisible="false" Width="100%" HeaderText="Porte/Potencial do(s) CONSEMAS selecionados" Theme="Office2010Silver">
            <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px"></ContentPaddings>
            <PanelCollection>
                <dx:PanelContent ID="PanelContent2" runat="server">
                    <dx:ASPxCallbackPanel ID="cbpPorte" runat="server" ClientInstanceName="cbpPorte" OnCallback="cbpPorte_Callback" OnCustomJSProperties="cbpPorte_CustomJSProperties" HideContentOnCallback="True" LoadingPanelText="Carregando porte e potencial poluídor, por favor aguarde..." Theme="Office2010Silver" Width="100%">
<SettingsLoadingPanel Text="Carregando porte e potencial polu&#237;dor, por favor aguarde..."></SettingsLoadingPanel>

                        <ClientSideEvents EndCallback="function(s, e){
                                if (s.cpMostraMensagem){
                                    ppcAvisoConsema.Show();
                                    rpPorte.SetVisible(true);
                                } else if (s.cpEscondeRound){
                                    rpPorte.SetVisible(false);
                                }
                                btnProximo.Focus();
                            }" />
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <dx:ASPxLabel ID="lblPorteConsemas" runat="server" Text="Porte:">
                                </dx:ASPxLabel>
                                <br />
                                <dx:ASPxLabel ID="lblPotencialPoluidor" runat="server" Text="Potencial:">
                                </dx:ASPxLabel>
                                <br />
                                <div style="padding-top: 10px;">
                                    <div style="float: left">
                                        <dx:ASPxButton ID="btProximo" runat="server" ClientInstanceName="btnProximo" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver" OnClick="btProximo_Click" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Text="Próximo">
                                            <ClientSideEvents Click="function(s, e) {
                                                if (lbConsemaSelecionados.GetItemCount() != __QNTDECONSEMAS){
                                                    e.processOnServer = false;
                                                    rpPorte.SetVisible(false);
                                                    rpQuestoes.SetVisible(false);
                                                    MostrarAvisoPopup('Foi verificado que os CONSEMAs foram alterados, por favor responda novamente as questões.');
                                                    return;
                                                }
	lp.Show();
}" />
                                        </dx:ASPxButton>
                                    </div>
                                    <dx:ASPxLoadingPanel ID="lp" runat="server" ClientInstanceName="lp" Modal="True" Theme="Office2010Silver" Text="Carregando...">
                                    </dx:ASPxLoadingPanel>
                                </div>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <br />
        <div>

            <dx:ASPxButton ID="btnVoltar" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver" EnableClientSideAPI="True" OnClick="btnVoltar_Click" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Text="Voltar">
                <ClientSideEvents Click="function(s, e) {
	lp.Show();
}" />
            </dx:ASPxButton>
        </div>
        <br />
        <br />
        <dx:ASPxPopupControl ID="ppcAvisoConsema" runat="server" HeaderText="Aviso"
            Width="500px" Modal="True" PopupVerticalAlign="WindowCenter" ClientInstanceName="ppcAvisoConsema"
            PopupHorizontalAlign="WindowCenter" CloseAction="CloseButton" Theme="Office2010Silver">
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                    <p style="font-size: small;">
                        ATENÇÃO: Critério(s) de porte informado(s) inferior(es) ao previsto na legislação vigente 
                    para requerimento do licenciamento ambiental. Caso o porte informado esteja correto, recomendamos requerer 
                    Declaração de Isenção de Licenciamento Ambiental – DANC. Caso o porte informado esteja errado, recomendamos 
                    rever o porte e dar seguimento à solicitação de licenciamento ambiental.
                    </p>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
    </div>
</asp:Content>
