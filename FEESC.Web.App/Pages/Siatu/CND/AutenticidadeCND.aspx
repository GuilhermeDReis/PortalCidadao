<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AutenticidadeCND.aspx.cs"
    Inherits="FEESC.Web.App.Pages.Siatu.CND.AutenticidadeCND" Title="Confirmação de Autenticidade de Certidão" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Confirmação de Autenticidade de Certidão"
            Width="100%" EnableTheming="False" Font-Size="130%"></asp:Label>
        <br />
        <br />
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:Label ID="Label2" runat="server" Text="Número da Certidão" Width="22%"></asp:Label>
                <asp:TextBox
                    ID="tbNumeroCertidao" runat="server" MaxLength="50"></asp:TextBox><br />
                <ajax:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers"
                    TargetControlID="tbNumeroCertidao">
                </ajax:FilteredTextBoxExtender>
                <br />
                <asp:Label ID="Label3" runat="server" Text="Assinatura Digital" Width="22%"></asp:Label>
                <asp:TextBox
                    ID="tbAssinaturaDigital" runat="server" MaxLength="50"></asp:TextBox><br />
                <br />
                <asp:Label ID="Label4" runat="server" Text="Data de Emissão" Width="22%"></asp:Label><asp:TextBox
                    ID="tbDataEmissao" runat="server" MaxLength="10"></asp:TextBox>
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
                <asp:Label ID="Label5" runat="server" Text="Tipo de Certidão" Width="22%"></asp:Label><asp:DropDownList
                    ID="ddlTipoCertidao" runat="server" DataSourceID="ObjectDataSourceTipoWebCND"
                    DataTextField="Descricao" DataValueField="Id" Width="70%">
                </asp:DropDownList>
                <asp:ObjectDataSource ID="ObjectDataSourceTipoWebCND" runat="server" SelectMethod="Select"
                    TypeName="FEESC.Model.BLL.Siatu.TipoWebCNDBLL">
                    <SelectParameters>
                        <asp:Parameter Name="ASort" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <br />
                <br />
                <br />
                <asp:Button ID="btConfirmar" runat="server" OnClick="btConfirmar_Click" Text="Confirmar" /><br />
                <br />
                <asp:Label ID="lbVerificacao" runat="server" Font-Bold="False" ForeColor="Red" Height="23px"
                    Visible="False" Width="100%"></asp:Label>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
        &nbsp;<br />
        <br />
        <br />
        <br />
        &nbsp; &nbsp;&nbsp;<br />
        <br />
        &nbsp;&nbsp;<br />
        <br />
        &nbsp;<br />
        <br />
    </div>
</asp:Content>
