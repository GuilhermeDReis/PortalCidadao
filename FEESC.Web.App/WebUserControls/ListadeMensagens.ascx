<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ListadeMensagens.ascx.cs" Inherits="FEESC.Web.App.WebUserControls.ListadeMensagens" %>
  <%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<dx:ASPxPopupControl ID="PopupControl" runat="server" 
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
    CssPostfix="Office2010Blue" EnableHotTrack="False" Height="142px" 
    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
    Width="554px" AllowDragging="True" HeaderText="Ocorrências" Modal="True" 
    PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
    </LoadingPanelImage>
    <ContentCollection>
<dx:PopupControlContentControl runat="server">
  <div>
</div>
  <div>
 
<asp:GridView ID="gridListaMensagen" runat="server" 
    EmptyDataText="Não existem ocorrências para este processo" 
    CellPadding="4" ForeColor="#333333" GridLines="None" 
    AutoGenerateColumns="False" Width="524px">
    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
    <EditRowStyle BackColor="#999999" />
    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
</asp:GridView>

  </div>
<br />

  <div>
</div>


</dx:PopupControlContentControl>
</ContentCollection>
    <LoadingPanelStyle ImageSpacing="5px">
    </LoadingPanelStyle>
</dx:ASPxPopupControl>
