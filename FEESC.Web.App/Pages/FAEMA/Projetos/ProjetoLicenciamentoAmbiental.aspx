<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ProjetoLicenciamentoAmbiental.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.Projetos.ProjetoLicenciamentoAmbiental" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register src="../../../UserControl/Siatu/Pesquisa/UcPesquisaImovelSIATU.ascx" tagname="UcPesquisaImovelSIATU" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

<div style="padding-left:30%; padding-top:2%">
    
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="View1" runat="server">
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="ASPxLabel">
            </dx:ASPxLabel>
            <uc1:UcPesquisaImovelSIATU ID="UcPesquisaImovelSIATU1" runat="server" />
        </asp:View>
        
    </asp:MultiView>

</div>

</asp:Content>
