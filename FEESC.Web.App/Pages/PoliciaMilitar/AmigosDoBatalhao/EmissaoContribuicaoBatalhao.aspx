<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="EmissaoContribuicaoBatalhao.aspx.cs" Inherits="FEESC.Web.App.Pages.PoliciaMilitar.AmigosDoBatalhao.EmissaoContribuicaoBatalhao" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server" ID="head">
    <style type="text/css">
        #container {
            padding: 15px;
            margin-left: 210px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div id="container">
        <h1>Amigos do 10º Batalhão de Polícia Militar de Blumenau</h1>
        <table>
            <tr>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Contribuinte:"></dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxLabel ID="lblContribuinte" runat="server" Text="ASPxLabel"></dx:ASPxLabel>
                </td>
            </tr>
            <tr>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Valor:"></dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxLabel ID="lblValor" runat="server" Text="ASPxLabel"></dx:ASPxLabel>
                </td>
            </tr>
            <tr>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Exercício:"></dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxLabel ID="lblExercício" runat="server" Text="2014"></dx:ASPxLabel>
                </td>
            </tr>
            <tfoot>
                <tr>
                    <td colspan="2"></td>
                </tr>
            </tfoot>
        </table>
        <dx:ASPxButton ID="linkContribuir" runat="server" Text="Clique aqui para imprimir a guia de recolhimento da contribuição" RenderMode="Link" Font-Size="Medium" OnClick="linkContribuir_Click"></dx:ASPxButton>
    </div>
</asp:Content>
