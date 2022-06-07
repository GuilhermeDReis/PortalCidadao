<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GridImagens.ascx.cs"
    Inherits="FEESC.View.Generico.Imagem.GridImagens" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<dx:ASPxDataView ID="DataView" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" ItemSpacing="21px" PagerPanelSpacing="0px" 
    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
    onitemcommand="DataView_ItemCommand">
    <LoadingPanelStyle ImageSpacing="5px">
    </LoadingPanelStyle>
    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
    </LoadingPanelImage>
    <DisabledStyle ForeColor="#B2B7BD">
    </DisabledStyle>
    <ItemTemplate>
        <div>
            <dx:ASPxBinaryImage ID="ASPxBinaryImage1" Value='<%# GetThumbnail(Eval("Arquivo")) %>'
                runat="server">
            </dx:ASPxBinaryImage>
        </div>
        <asp:LinkButton ID="LinkButton1" runat="server" CommandName="Remover" CommandArgument='<%# Eval("Id") %>'>Remover</asp:LinkButton>
    </ItemTemplate>
</dx:ASPxDataView>
