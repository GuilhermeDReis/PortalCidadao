<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="VerificadorAssinaturaDigital.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Relatorios.VerificadorAssinaturaDigital" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">

    <dx:ASPxLabel ID="lblTitulo" runat="server" Text="Verificador de Assinatura Digital" Font-Bold="True" Font-Size="12pt"></dx:ASPxLabel>

    <br />
    <br />

    <asp:Label ID="Label3" runat="server" Text="Assinatura Digital" Width="22%" Font-Size="10pt"></asp:Label><br />
    <asp:TextBox ID="tbAssinaturaDigital" runat="server" MaxLength="100" Font-Size="10pt"></asp:TextBox><br />
    <br />


    <asp:Label ID="Label4" runat="server" Text="Data de Emissão" Width="22%" Font-Size="10pt"></asp:Label>
    <br />
    <asp:TextBox
        ID="tbDataEmissao" runat="server" MaxLength="10" Font-Size="10pt"></asp:TextBox>
    <asp:ImageButton ID="imgCalendario" runat="Server" AlternateText="Click to show calendar"
        ImageUrl="~/Images/Calendar_scheduleHS.png" />
    <ajax:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="99/99/9999"
        MaskType="Date" TargetControlID="tbDataEmissao">
    </ajax:MaskedEditExtender>
    <ajax:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="tbDataEmissao"
        PopupPosition="BottomRight" PopupButtonID="imgCalendario">
    </ajax:CalendarExtender>


    <br />
    <br />
    <br />

    <dx:ASPxButton ID="btConfirmar" runat="server" OnClick="btConfirmar_Click" Text="Confirmar" Font-Size="10pt"></dx:ASPxButton>

    <br />
    <br />
    <br />

    <dx:ASPxLabel ID="lbMensagem" runat="server" Text="" ForeColor="Red" ClientVisible="true"></dx:ASPxLabel>
    <br />

    <dx:ASPxButton ID="bntDownload" runat="server" Text="Download" ClientVisible="false" OnClick="bntDownload_Click" Font-Size="10pt"></dx:ASPxButton>
</asp:Content>
