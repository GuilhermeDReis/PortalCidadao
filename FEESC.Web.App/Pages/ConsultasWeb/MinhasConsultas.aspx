<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="MinhasConsultas.aspx.cs" Inherits="FEESC.Web.App.Pages.ConsultasWeb.MinhasConsultas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .divConteudo2
        {
            padding-left: 200px;
            font-size: 1.2em;
        }        
    </style>
    <div class="divConteudo2">
        <iframe id="ifMinhasConsultas" runat="server" height="860px" width="99%"></iframe>
    </div>
</asp:Content>
