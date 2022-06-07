<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master"
    AutoEventWireup="true" CodeBehind="FormDescricaoAtivRealizada.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.FormDescricaoAtivRealizada" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>




<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <div style="float: left; width: 100%">
        <dx:ASPxRoundPanel ID="rpRequerente" runat="server" Width="100%" Height="195px" HeaderText="Descrição da Atividade Realizada" Theme="Office2010Silver">
            <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px"></ContentPaddings>
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <dx:ASPxMemo ID="memoDescAtiviadade" runat="server" Height="121px" Width="100%" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                        CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ClientInstanceName="memoDescAtiviadade">
                    <ClientSideEvents Init="function(s, e){
                        s.Focus();
                        }" />
                    </dx:ASPxMemo>
                    <br />
                    <br />
                    <div style="padding-top: 10px; padding-left: 8px;">
                        <div style="float: left; padding-right: 8px">
                            <dx:ASPxButton ID="btnVoltar" runat="server" Text="Voltar" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="True" EnableClientSideAPI="True" OnClick="btnVoltar_Click">
                                <ClientSideEvents Click="function(s, e) {
	lp.Show();
}" />
                            </dx:ASPxButton>
                        </div>
                        <div style="float: left">
                            <dx:ASPxButton ID="btProximo" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                OnClick="btProximo_Click">
                                <ClientSideEvents Click="function(s, e) {
	e.processOnServer = false;
	if (memoDescAtiviadade.GetText().trim() == ''){
		alert('Informe a descrição da atividade!');
	} else if (memoDescAtiviadade.GetText().length &lt; 10){
		alert('A descrição da atividade deve\n ter no mínimo 10 caracteres!');
	} else {
		e.processOnServer = true;
		lp.Show();
	}
}" />
                            </dx:ASPxButton>
                        </div>
                        <dx:ASPxLoadingPanel ID="lp" runat="server" ClientInstanceName="lp" Modal="True" Theme="Office2010Silver" Text="Carregando...">
                        </dx:ASPxLoadingPanel>
                    </div>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <br />
    </div>
</asp:Content>
