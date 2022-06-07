<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelecionaAtos.ascx.cs"
    Inherits="FEESC.Web.App.Controls.TabelaAlvara" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Selecione a(s) atividades a serem desenvolvidas pela sua empresa:"></asp:Label>
<asp:CheckBoxList ID="CheckBoxListAto" runat="server" OnSelectedIndexChanged="CheckBoxListAto_SelectedIndexChanged">
</asp:CheckBoxList>
<br />
<asp:Label ID="lblAux" runat="server" Font-Bold="True" Text="Label" Visible="False"></asp:Label>
<br />
<br />
<ext:Panel ID="Panelqtdade" runat="server" Height="95px" 
    Title="Indique a quantidade para vistoria">
    <Body>
        <asp:Label ID="lblAtencao" runat="server" Font-Bold="True" Font-Size="Large" 
            ForeColor="#FF3300" Text="ATENÇÃO" Visible="true"></asp:Label>
            <br />
        <asp:Label ID="lblqtdade" runat="server" 
            Text="Digite a quantidade que deseja a licença:" Visible="true"></asp:Label>
            <br />
        <asp:TextBox ID="txtQtdade" runat="server" AutoCompleteType="Disabled" 
            AutoPostBack="True" Text="0" Width="65px"></asp:TextBox>
    </Body>
</ext:Panel>
</p>
