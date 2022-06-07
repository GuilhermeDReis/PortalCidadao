<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AcessoContribuinteContador.aspx.cs" Inherits="FEESC.Web.App.AcessoContribuinteContador" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="IDENTIFICAÇÃO DE ACESSO" Theme="MetropolisBlue" Width="80%" ClientInstanceName="__rndIdentificacaoAcesso" Height="100%">
        <ContentPaddings Padding="15px" />
        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
        <PanelCollection>
            <dx:PanelContent runat="server">
                <div style="text-align: center; padding-bottom: 22px;">
                    <dx:ASPxButton ID="btnAcessarContribuinte" runat="server" AutoPostBack="False" ClientInstanceName="__btnAcessarContribuinte" Font-Bold="True" Font-Size="Large" Height="50px" Text="CONTRIBUINTE" Theme="MetropolisBlue" UseSubmitBehavior="False" Width="200px" ImagePosition="Top" ToolTip="Se você é um contribuinte clique aqui para entrar com seu CPF/CNPJ">
                        <Image IconID="view_card_32x32devav">
                        </Image>
                        <ClientSideEvents Click="function(s, e){
                                __rndAcessoContribuinte.SetVisible(true);
                                __rndIdentificacaoAcesso.SetVisible(false);
                                __txtCpfCnpj.Focus();
                            }" />
                    </dx:ASPxButton>
                </div>
                <div style="text-align: center">
                    <dx:ASPxButton ID="btnAcessarContador" runat="server" AutoPostBack="False" ClientInstanceName="__btnAcessarContador" Font-Bold="True" Font-Size="Large" Height="50px" Text="CONTADOR" Theme="MetropolisBlue" UseSubmitBehavior="False" Width="200px" ImagePosition="Top" ToolTip="Se você é contador clique aqui para entrar">
                        <ClientSideEvents Click="function(s, e) {
window.location.href = 'PageLoginNovo.aspx';	
}" />
                        <Image IconID="mail_contact_32x32office2013">
                        </Image>
                    </dx:ASPxButton>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <dx:ASPxCallbackPanel ID="cbpAcessarContribuinte" runat="server" Width="100%" Theme="MetropolisBlue" ClientInstanceName="__cbpAcessarContribuinte" OnCallback="cbpAcessarContribuinte_Callback">
        <ClientSideEvents EndCallback="function(s, e){ __rndAcessoContribuinte.SetVisible(true); }" />
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" ClientInstanceName="__rndAcessoContribuinte" ClientVisible="false" HeaderText="ACESSO CONTRIBUINTE" Theme="MetropolisBlue" Width="80%">
                    <ContentPaddings Padding="15px" />
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <div style="text-align: center">
                                <div style="margin: 0 auto; width: 250px;">
                                    <dx:ASPxTextBox ID="txtCpfCnpj" runat="server" Caption="CPF/CNPJ" Font-Size="Medium" ClientInstanceName="__txtCpfCnpj" Height="30px" MaxLength="14" NullText="Somente números" Theme="MetropolisBlue" Width="250px">
                                        <CaptionSettings Position="Top" RequiredMarkDisplayMode="Required" />
                                        <CaptionStyle Font-Bold="True">
                                        </CaptionStyle>
                                        <ValidationSettings Display="Dynamic" ErrorTextPosition="Bottom" ValidateOnLeave="False">
                                            <ErrorImage ToolTip="Insira um CPF/CNPJ"></ErrorImage>
                                            <RequiredField IsRequired="true" ErrorText="Insira um CPF/CNPJ" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </div>
                                <br />
                                <div style="margin: 0 auto; width: 250px">
                                    <dx:ASPxCaptcha ID="cptCodigo" runat="server" EnableTheming="True" Theme="MetropolisBlue" ClientInstanceName="__cptCaptcha" ToolTip="Insira o código para prosseguir" Width="300px">
                                        <TextBoxStyle Width="150px" />
                                        <TextBox LabelText="Insira o código da imagem acima:" Position="Bottom" />
                                        <ValidationSettings ErrorDisplayMode="ImageWithText" Display="Dynamic">
                                            <RequiredField IsRequired="true" ErrorText="Insira o código!" />
                                        </ValidationSettings>
                                    </dx:ASPxCaptcha>
                                </div>
                                <br />
                                <div style="float: left;">
                                    <dx:ASPxButton ID="btnVoltarIdentificacaoAcesso" runat="server" AutoPostBack="False" Font-Bold="True" Font-Size="Large" Height="30px" ImagePosition="Left" ImageSpacing="20px" Text="VOLTAR" Theme="MetropolisBlue" UseSubmitBehavior="False" Width="150px">
                                        <Image IconID="navigation_backward_32x32office2013">
                                        </Image>
                                        <ClientSideEvents Click="function(s, e){
                                __rndAcessoContribuinte.SetVisible(false);
                                __rndIdentificacaoAcesso.SetVisible(true);
                            }" />
                                    </dx:ASPxButton>
                                </div>
                                <div style="display: inline-flex; margin-right: 150px;">
                                    <dx:ASPxButton ID="btnContinuarAcessoContribuinte" runat="server" AutoPostBack="False" Font-Bold="True" Font-Size="Large" Height="30px" ImagePosition="Right" ImageSpacing="20px" Text="CONTINUAR" Theme="MetropolisBlue" UseSubmitBehavior="False" Width="200px">
                                        <Image IconID="navigation_forward_32x32office2013">
                                        </Image>
                                        <ClientSideEvents Click="function(s, e){
                                if (__txtCpfCnpj.GetIsValid()) {
                                    __cbpAcessarContribuinte.PerformCallback();
                                }
                                
                            }" />
                                    </dx:ASPxButton>
                                </div>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</asp:Content>
