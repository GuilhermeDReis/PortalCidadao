<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" AutoEventWireup="true" CodeBehind="AlterarParametrosProcesso.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.AlterarParametrosProcesso" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="~/UserControl/Faema/Selecao/LicenciamentoAmbiental/SelecionaConsema.ascx" TagPrefix="uc2" TagName="SelecionaConsema" %>
<%@ Register Src="~/UserControl/Generico/Formularios/FormFactory.ascx" TagPrefix="uc3" TagName="FormFactory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <script type="text/javascript">
        var __QNTDECONSEMAS = 0;
    </script>
    <div style="float: left; padding-left: 9px;">
        <dx:ASPxButton ID="btnVoltar" runat="server" AutoPostBack="false" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Text="Voltar à página do processo" ToolTip="Clique aqui para voltar à página do processo" Theme="Office2010Silver" UseSubmitBehavior="False">
            <Image IconID="actions_reset_16x16gray">
            </Image>
        </dx:ASPxButton>
        <br />
        <br />
        <uc2:SelecionaConsema ID="SelecionaConsema2" runat="server" />
        <br />
        <div>
            <div style="float: right">
                <dx:ASPxButton ID="btnSemConsema" runat="server" Text="Não se aplica CONSEMA" Theme="Office2010Silver"
                    AutoPostBack="false" ToolTip="Clique aqui se a atividade exercida não tem CONSEMA, deverá abrir DILA, CTA ou DCTA">
                    <ClientSideEvents Click="function(s, e) {cbSalvarAlteracaoParametro.PerformCallback('semConsema');}" />
                </dx:ASPxButton>
            </div>
            <div style="float: left">
                <div style="padding-top: 10px;">
                    <dx:ASPxButton ID="ASPxButton1" runat="server" Text="Questões" ToolTip="Escolha os CONSEMAs necessários e clique aqui para carregar as questões referentes aos CONSEMAs selecionados"
                        CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                        SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" AutoPostBack="False" EnableTheming="True" Theme="Office2010Silver">
                        <ClientSideEvents Click="function(s, e) {
	if (lbConsemaSelecionados.GetItemCount() &gt; 0){
	cbpResposta.PerformCallback();
cbpResposta.SetVisible(true);
                    __QNTDECONSEMAS = lbConsemaSelecionados.GetItemCount();

} else {
	alert('Selecione pelo menos um CONSEMA para \ncarregar as questões');
}
}" />
                        <Image IconID="page_parameters_16x16gray">
                        </Image>
                    </dx:ASPxButton>
                </div>
            </div>
        </div>
        <br />
        <br />
        <br />
        <div>
            <dx:ASPxCallbackPanel ID="cbpResposta" runat="server" ClientInstanceName="cbpResposta" HideContentOnCallback="True" LoadingPanelText="Carregando questões, por aguarde..." Theme="Office2010Silver" Width="100%" ClientVisible="false">
                <SettingsLoadingPanel Text="Carregando questões, por aguarde..." />
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <uc3:FormFactory runat="server" ID="UcFormFactory" />
                        <div style="padding-top: 5px;">
                            <dx:ASPxButton ID="btResponder" runat="server" AutoPostBack="false" ClientInstanceName="btnResponder" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Text="Calcular" ToolTip="Após carregar as questões, preencha-as e clique aqui para calcular os dados ">
                                <ClientSideEvents Click="function(s, e){
                                    cbpPorte.PerformCallback();
                                    rpPorte.SetVisible(true);
                                    }" />
                                <Image IconID="scheduling_recurrence_16x16gray">
                                </Image>
                            </dx:ASPxButton>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </div>
        <br />
        <br />
        <div>
            <dx:ASPxRoundPanel ID="rpPorte" ClientInstanceName="rpPorte" runat="server" ShowCollapseButton="false" ClientVisible="false" Width="100%" View="GroupBox" HeaderText="Resultado">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxCallbackPanel ID="cbpPorte" runat="server" ClientInstanceName="cbpPorte" OnCallback="cbpPorte_Callback" HideContentOnCallback="True" LoadingPanelText="Carregando porte e potencial poluídor, por favor aguarde..." Theme="Office2010Silver" Width="100%">
                            <SettingsLoadingPanel Text="Calculando os dados, por favor aguarde..." />
                            <ClientSideEvents EndCallback="function(s, e){
                                if (s.cpMostraMensagem){
                                    MostrarAvisoPopup('ATENÇÃO: Critério(s) de porte informado(s) inferior(es) ao previsto na legislação&lt;br /&gt;vigente para requerimento do licenciamento ambiental.');
                                    rpPorte.SetVisible(false);
                                } else if (s.cpEscondeRound){
                                    rpPorte.SetVisible(false);
                                }
                                btnSalvar.Focus();
                            }" />
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <div style="text-align: right; width: 280px;">
                                        <dx:ASPxLabel ID="lblPorteConsemas" Font-Size="Large" EncodeHtml="false" runat="server" Text="Porte: ">
                                        </dx:ASPxLabel>
                                        <br />
                                        <dx:ASPxLabel ID="lblPotencialPoluidor" Font-Size="Large" EncodeHtml="false" runat="server" Text="Potencial: ">
                                        </dx:ASPxLabel>
                                        <br />
                                        <dx:ASPxLabel ID="lblTaxaComplementar" Font-Size="Large" runat="server" EncodeHtml="false" Text="Taxa complementar: ">
                                        </dx:ASPxLabel>
                                    </div>
                                    <dx:ASPxHiddenField ID="hfPortePotencial" ClientInstanceName="hfPortePotencial" SyncWithServer="true" runat="server"></dx:ASPxHiddenField>
                                    <dx:ASPxHiddenField ID="hfTaxaDiferenca" ClientInstanceName="hfTaxaDiferenca" SyncWithServer="true" runat="server"></dx:ASPxHiddenField>
                                    <dx:ASPxHiddenField ID="hfRespostas" ClientInstanceName="hfRespostas" SyncWithServer="true" runat="server"></dx:ASPxHiddenField>
                                    <br />
                                    <br />
                                    <div style="text-align: center;">
                                        <dx:ASPxButton ID="btnSalvar" runat="server" ClientInstanceName="btnSalvar" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Text="Salvar alterações" AutoPostBack="False" UseSubmitBehavior="False" ToolTip="Verifique se os dados foram preenchidos corretamente e clique aqui para salvar as alterações">
                                            <ClientSideEvents Click="function(s, e) {
                                             if (lbConsemaSelecionados.GetItemCount() != __QNTDECONSEMAS){
                                                    rpPorte.SetVisible(false);
                                                    cbpResposta.SetVisible(false);
                                                    MostrarAvisoPopup('Foi verificado que os CONSEMAs foram alterados, por favor responda novamente as questões.');
                                                    return;
                                                }
    cbSalvarAlteracaoParametro.PerformCallback();
}" />
                                            <Image IconID="actions_apply_16x16gray">
                                            </Image>
                                        </dx:ASPxButton>
                                    </div>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxCallbackPanel>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
        </div>
        <dx:ASPxLoadingPanel ID="lp" runat="server" ClientInstanceName="lp" Modal="True" Theme="Office2010Silver" Text="Salvando alterações, por favor aguarde...&lt;br /&gt;Se tudo der certo você será redirecionado&lt;br /&gt;automaticamente para a página do processo." HorizontalAlign="Center" VerticalAlign="Middle">
        </dx:ASPxLoadingPanel>
        <dx:ASPxCallback ID="cbSalvarAlteracaoParametro" runat="server" OnCallback="cbSalvarAlteracaoParametro_Callback" ClientInstanceName="cbSalvarAlteracaoParametro">
            <ClientSideEvents BeginCallback="function(s, e){ lp.Show(); }"
                EndCallback="function (s, e){ 
                                            lp.Hide(); 
                                            if (s.cpMsg != null && s.cpMsg != ''){ 
                                                MostrarAvisoPopup(s.cpMsg); 
                                                delete s.cpMsg;
                                            }
                                            }" />
        </dx:ASPxCallback>
    </div>
    <dx:ASPxHiddenField ID="hfIdGnProcesso" runat="server" SyncWithServer="true"></dx:ASPxHiddenField>
</asp:Content>
