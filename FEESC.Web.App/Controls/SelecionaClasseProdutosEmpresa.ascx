<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelecionaClasseProdutosEmpresa.ascx.cs"
    Inherits="FEESC.Web.App.Controls.SelecionaClasseProdutosEmpresa" %>
<asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Classe de produtos que a empresa irá trabalhar:"></asp:Label>
<asp:CheckBoxList ID="CheckBoxListClasseProdutos" runat="server">
</asp:CheckBoxList>
<br />
<asp:CheckBox ID="cbOutros" runat="server" Text="Outros" AutoPostBack="True" 
    oncheckedchanged="cbOutros_CheckedChanged" />
<br />
<asp:TextBox ID="txtOutros" runat="server" MaxLength="100" 
    TextMode="MultiLine" Width="416px" 
    Height="33px" Visible="False"></asp:TextBox>

