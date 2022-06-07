<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ConfirmaProcesso.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.ConfirmaProcesso.ConfirmaProcesso" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="margin-left: auto; margin-right: auto" align="center">
        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#0072C6" Text="Conferir processo" Theme="MetropolisBlue">
        </dx:ASPxLabel>
        <br />
        <br />
        <dx:ASPxTextBox ID="tbCodigoProc" runat="server" Width="200px" Caption="Código do processo:" Theme="MetropolisBlue" ClientInstanceName="tbCodigoProc">
            <CaptionSettings Position="Top" RequiredMark="" />
            <ValidationSettings Display="Dynamic" ErrorText="Campo obrigatório" ValidationGroup="grupoConfere">
                <RequiredField ErrorText=" " IsRequired="True" />
            </ValidationSettings>
        </dx:ASPxTextBox>
        <br />
        <dx:ASPxCaptcha ID="cCodigo" runat="server" CodeLength="8" Theme="MetropolisBlue" ClientInstanceName="cCodigo">
            <ValidationSettings Display="Dynamic" ErrorText="O código inserido é invalido" ValidationGroup="grupoConfere">
                <RequiredField IsRequired="True" />
            </ValidationSettings>
            <RefreshButton Text="Mostrar outro código">
            </RefreshButton>
            <TextBox LabelText="Digite o código da imagem:" Position="Top" />
            <ChallengeImage ForegroundColor="#000000">
                <BackgroundImage HorizontalPosition="left" />
            </ChallengeImage>
        </dx:ASPxCaptcha>
        <div align="center" style="margin-top: 15px">
            <dx:ASPxButton ID="ASPxButton1" runat="server" Text="Conferir" AutoPostBack="False" Theme="MetropolisBlue">
                <ClientSideEvents Click="function(s, e) {
                    if (ASPxClientEdit.ValidateGroup('grupoConfere')) {
    lbErro.SetVisible(false);
    cbValidaProcesso.PerformCallback();
                    }
}" />
            </dx:ASPxButton>
        </div>
        <div align="center" style="margin-top: 15px">
            <dx:ASPxLabel ID="lbErro" ClientInstanceName="lbErro" ClientVisible="false" runat="server" theme="MetropolisBlue" ForeColor="Red" Text=""></dx:ASPxLabel>
        </div>
        <dx:ASPxCallback ID="cbValidaProcesso" ClientInstanceName="cbValidaProcesso" runat="server" OnCallback="cbValidaProcesso_Callback">
            <ClientSideEvents CallbackComplete="function(s, e) {
    if(e.result)
    {
	    lbErro.SetText(e.result);
        lbErro.SetVisible(true);
    }
    cCodigo.Refresh();

}" />
        </dx:ASPxCallback>
    </div>
</asp:Content>
