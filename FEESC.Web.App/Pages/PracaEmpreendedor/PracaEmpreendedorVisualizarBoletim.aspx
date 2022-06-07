<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PracaEmpreendedorVisualizarBoletim.aspx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorVisualizarBoletim" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Src="~/Pages/PracaEmpreendedor/UserControlsVisualizarBoletim/VisualizarInformacoesBasicas.ascx" TagPrefix="UcInfBasc" TagName="VisualizarInformacoesBasicas" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControlsVisualizarBoletim/VisualizarEndereco.ascx" TagPrefix="UcInfBasc" TagName="VisualizarEndereco" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControlsVisualizarBoletim/VisualizarContador.ascx" TagPrefix="UcInfBasc" TagName="VisualizarContador" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControlsVisualizarBoletim/VisualizarAtividadesEconomicas.ascx" TagPrefix="UcInfBasc" TagName="VisualizarAtividadesEconomicas" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControlsVisualizarBoletim/VisualizarSocios.ascx" TagPrefix="UcInfBasc" TagName="VisualizarSocios" %>
<html>
<head runat="server">
</head>
<body>
    <form id="form1" runat="server">
        <div align="center">
            <UcInfBasc:VisualizarInformacoesBasicas runat="server" ID="userControlVisualizarInformacoesBasicas" />
            <br />
            <UcInfBasc:VisualizarEndereco runat="server" ID="userControlVisualizarEndereco" />
            <br />
            <UcInfBasc:VisualizarContador runat="server" ID="userControlVisualizarContador" />
            <br />
            <UcInfBasc:VisualizarAtividadesEconomicas runat="server" ID="userControlVisualizarAtividadesEconomicas" />
            <br />
            <UcInfBasc:VisualizarSocios runat="server" ID="userControlVisualizarSocios" />
        </div>
    </form>
</body>
</html>
