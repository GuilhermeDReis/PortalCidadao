<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="FEESC.Web.App.Erro" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">   
<div>
    <asp:Label ID="lbErro" runat="server" ForeColor="Red" Text="Erro: "></asp:Label>&nbsp;<br />
    <asp:Literal ID="liStack" runat="server" Visible="False"></asp:Literal></div>
</asp:Content>
