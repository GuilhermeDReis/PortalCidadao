<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ArquivoUpload.aspx.cs"
    Inherits="FEESC.Web.App.Pages.ArquivoUpload" Title="Arquivo Upload" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<%@ Register Src="../WebUserControls/UploadArquivosCMSDK.ascx" TagName="UploadArquivosCMSDK"
    TagPrefix="uc1" %>
<%@ MasterType VirtualPath="~/Page.Master" %>

<script runat="server">
    
    public object GetValue(object obj)
    {
        if (obj == null)
            return 0;
        else
            return obj;
    }    
</script>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <br />
        <asp:MultiView ID="MultiView1" runat="server">
            <asp:View ID="View1" runat="server">
                <uc1:UploadArquivosCMSDK ID="Upload" runat="server" />
            </asp:View>
        </asp:MultiView>
        <br />
    </div>
</asp:Content>
