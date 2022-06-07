<%@ Page Title="" Language="C#" MasterPageFile="~/DividasTributarias.master" AutoEventWireup="true" CodeBehind="NaoDisponivel.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Dividas.NaoDisponivel" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxLabel ID="lbMensagem" runat="server" Font-Bold="True" Font-Size="16pt" 
        ForeColor="Red" 
        Text="Emissão de carnês/guias indisponível no momento para esse tributo.">
    </dx:ASPxLabel>
</asp:Content>
