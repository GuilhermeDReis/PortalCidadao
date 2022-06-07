<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="EmissaoTaxaProcon.aspx.cs" Inherits="FEESC.Web.App.Pages.Procon.EmissaoTaxaProcon" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>




<%@ MasterType VirtualPath="~/Page.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script src="../../Javascript/JSUtils.js" type="text/javascript"></script>
    <div style="margin-left: 25%;">
        <div style="text-align: center;">
            <dx:ASPxLabel ID="ASPxLabel1" Theme="Office2010Silver" runat="server" Text="EMITIR DOCUMENTO DE ARRECADAÇÃO - PROCON" Font-Bold="True" Font-Size="Medium" ForeColor="#191919" />
        </div>
        <br />
        <br />
        <dx:ASPxCallbackPanel ID="cbpEmitirArrecadacao" ClientInstanceName="cbpEmitirArrecadacao" Theme="Office2010Silver" runat="server" Width="100%" OnCallback="cbpEmitirArrecadacao_Callback" OnCustomJSProperties="cbpEmitirArrecadacao_CustomJSProperties" HideContentOnCallback="True" LoadingPanelText="Gerando documento de arrecadação.&lt;br /&gt; Por favor aguarde..">
            <ClientSideEvents EndCallback="function(s, e){
                if (s.cpDocEmitido){
                    window.open('../../Pages/Visa/Publico/ImpressaoBoleto.aspx', '_blank');
                }
                }" />
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Informe o nº da multa:" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                    <div>
                        <dx:ASPxTextBox ID="txtNumeroMulta" ClientInstanceName="txtNumeroMulta" Theme="Office2010Silver" runat="server" Width="150px">
                            <ClientSideEvents KeyPress="function(s, e){
                    SomenteNumeros(e);
                    }" />
                            <ValidationSettings ValidateOnLeave="false" ValidationGroup="valEmiteArrecadacao">
                                <RequiredField IsRequired="true" ErrorText="Informe o número da multa!" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                    </div>
                    <br />
                    <div>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Theme="Office2010Silver" Text="Informe o CPF/CNPJ:" />
                        <dx:ASPxTextBox ID="txtCPFCNPJ" ClientInstanceName="txtCPFCNPJ" Theme="Office2010Silver" ToolTip="Informe somente números" runat="server" Width="150px" TabIndex="1">
                            <ClientSideEvents KeyPress="function(s, e){
                    SomenteNumeros(e);
                    }" />
                            <ValidationSettings ValidateOnLeave="false" ValidationGroup="valEmiteArrecadacao">
                                <RequiredField IsRequired="true" ErrorText="Informe o CPF/CNPJ!" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                    </div>
                    <br />
                    <div>
                        <dx:ASPxCaptcha ID="captcha" runat="server" CharacterSet="abcdefghijklmnopqrstuvwxyz123456789" ClientInstanceName="captcha_validator" EnableTheming="True" Font-Bold="False" Theme="Office2010Silver" ToolTip="Informe o código que está na imagem" TabIndex="2">
                            <ValidationSettings ErrorText="O código informado está incorreto" SetFocusOnError="True">
                            </ValidationSettings>
                            <RefreshButton Text="Carregar outro código">
                            </RefreshButton>
                            <TextBox LabelText="Informe o código da imagem:" Position="Top" />
                            <ChallengeImage BorderWidth="0" FontFamily="Impact" ForegroundColor="#ACACAC" Height="60">
                            </ChallengeImage>
                        </dx:ASPxCaptcha>
                    </div>
                    <br />
                    <br />
                    <div>
                        <dx:ASPxButton ID="btnEmitirArrecadacao" AutoPostBack="false" UseSubmitBehavior="False" ClientInstanceName="btnEmitirArrecadacao" runat="server" Text="Emitir documento" ValidationGroup="valEmiteArrecadacao" Theme="Office2010Silver" TabIndex="3">
                            <ClientSideEvents Click="function(s, e){
                                txtCPFCNPJ.Validate();
                                txtNumeroMulta.Validate();
                    if (ASPxClientEdit.AreEditorsValid()){
                                cbpEmitirArrecadacao.PerformCallback();
                    }
                    }" />
                        </dx:ASPxButton>
                    </div>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxCallbackPanel>
    </div>
</asp:Content>
