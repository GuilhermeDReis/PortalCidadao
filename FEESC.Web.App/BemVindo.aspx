<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="BemVindo.aspx.cs"
    Inherits="FEESC.Web.App.BemVindo" EnableEventValidation="true" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Assembly="DevExpress.Web.ASPxScheduler.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxScheduler.Controls" TagPrefix="dxwschsc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxCallback ID="ASPxCallback2" runat="server" ClientInstanceName="Callback">
        <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
    </dx:ASPxCallback>
     <center>
    <asp:Label ID="Label1" runat="server" Text="Seja bem vindo ao Portal do Cidadão. </br > &nbsp; Selecione a opção desejada no menu esquerdo."
        Font-Size="14px" Font-Bold="True" ForeColor="#666666"></asp:Label>
    </center>
    <br />
    <br />
    <br />
    <br />
    <center>
        <div class="alinhamentoCentralizado" style="padding-top=200px">
            <asp:Label ID="Label8" runat="server" Text="ATENÇÃO CONTADORES!"
                Font-Size="12px" Font-Bold="True" ForeColor="Red" Visible="False"></asp:Label>
            <br />
            <asp:Label ID="Label9" runat="server" Text="A forma de efetuar o login mudou."
                Font-Size="12px" Font-Bold="True" ForeColor="Red" Visible="False"></asp:Label>
            <br />
            <dx:ASPxHyperLink ID="SolicitarAcesso" NavigateUrl="SolicitacaoAcesso.aspx" runat="server"
                Text="Maiores informações clique aqui!" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Visible="False" />
        </div>
    </center>
    &nbsp;
    <br />
    <asp:MultiView ID="MultiViewLoginContador" runat="server">
    </asp:MultiView>
    <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" Text="Aguarde..." ClientInstanceName="LoadingPanel"
        Modal="True" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
