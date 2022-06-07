<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcCampoArquivo.ascx.cs"
    Inherits="FEESC.View.Siatu.Display.UcCampoArquivo" %>
<%@ Register Src="../../Generico/Imagem/PopupEnvioArquivos.ascx" TagName="PopupEnvioArquivos"
    TagPrefix="uc1" %>
<asp:LinkButton ID="linkArquivo" runat="server" OnClick="linkArquivo_Click">LinkButton</asp:LinkButton>
<uc1:PopupEnvioArquivos ID="UcPopupEnvioArquivos" runat="server" />
