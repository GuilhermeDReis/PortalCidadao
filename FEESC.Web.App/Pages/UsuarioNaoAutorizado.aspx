<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="UsuarioNaoAutorizado.aspx.cs" Inherits="FEESC.Web.App.Pages.UsuarioNaoAutorizado" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Acesso não autorizado" 
    Font-Size="XX-Large" ForeColor="Red">
    </dx:ASPxLabel>
    <br />
    <br />
    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Você tentou acessar uma página não autorizada.">
    </dx:ASPxLabel>
</asp:Content>
