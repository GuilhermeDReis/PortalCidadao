<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SolicitacaoIsencao.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.SolicitacaoIsencao" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<dx:ASPxCheckBox ID="chkSolicitarIsencao" runat="server" AutoPostBack="True" 
    oncheckedchanged="chkSolicitarIsencao_CheckedChanged" 
    Text="Solicitar isenção da taxa para análise do processo">
</dx:ASPxCheckBox>
<asp:Panel ID="pnlTermo" runat="server" Visible="False">
    <dx:ASPxMemo ID="memoTermo" runat="server" Height="271px" 
    Width="100%" ReadOnly="True" Text="TEXTO PARA COMPROCAR A ISENÇÃO" 
        HorizontalAlign="Justify">
    </dx:ASPxMemo>
    <dx:ASPxCheckBox ID="chkAceite" runat="server" AutoPostBack="True" 
        Text="Li e aceito os termos acima descritos">
    </dx:ASPxCheckBox>
</asp:Panel>
