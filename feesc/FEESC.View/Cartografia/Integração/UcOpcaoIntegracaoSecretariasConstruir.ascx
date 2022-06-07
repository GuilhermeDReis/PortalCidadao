<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcOpcaoIntegracaoSecretariasConstruir.ascx.cs"
    Inherits="FEESC.View.Cartografia.Integração.UcOpcaoIntegracaoSecretariasConstruir" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<div>
    <asp:CheckBoxList ID="chklistIntegracao" runat="server" 
        onselectedindexchanged="chklistIntegracao_SelectedIndexChanged" 
        AutoPostBack="True">
    </asp:CheckBoxList>
</div>



