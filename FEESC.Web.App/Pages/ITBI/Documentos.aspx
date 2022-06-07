<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Documentos.aspx.cs" Inherits="FEESC.Web.App.Pages.ITBI.Documentos" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <table>
        <tr>
            <td>
                <dx:ASPxButton ID="btDownloadItbiReqInicial" Font-Size="Medium" RenderMode="Link" runat="server" Text="Declaração Complementar de Imóveis" OnClick="btDownloadItbiReqInicial_Click"></dx:ASPxButton>
            </td>
        </tr>
        <tr>
            <td>
                <dx:ASPxButton ID="btDownloadDeclaracaoUsoFuturo" Font-Size="Medium" RenderMode="Link" runat="server" Text="Declaração de Uso Futuro" OnClick="btDownloadDeclaracaoUsoFuturo_Click"></dx:ASPxButton>
            </td>
        </tr>
        <tr>
            <td>
                <dx:ASPxButton ID="btDownloadDeclaracaoFatoGerador" Font-Size="Medium" RenderMode="Link" runat="server" Text="Declaração de Fato Gerador" OnClick="btDownloadDeclaracaoFatoGerador_Click"></dx:ASPxButton>
            </td>
        </tr>
        <tr>
            <td>
                <dx:ASPxButton ID="btDownloadRequerimentoDeReavaliacao" Font-Size="Medium" RenderMode="Link" runat="server" Text="Requerimento de Reavaliação" OnClick="btDownloadRequerimentoDeReavaliacao_Click"></dx:ASPxButton>
            </td>
        </tr>
    </table>
</asp:Content>