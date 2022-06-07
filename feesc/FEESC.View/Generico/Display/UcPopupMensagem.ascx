<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcPopupMensagem.ascx.cs"
    Inherits="FEESC.View.Generico.Display.UcPopupMensagem" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<dx:ASPxPopupControl ID="PopupControl" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" EnableHotTrack="False" Height="150px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
    Width="400px" AllowDragging="True" HeaderText="Mensagem" Modal="True" PopupHorizontalAlign="WindowCenter"
    PopupVerticalAlign="WindowCenter" EnableClientSideAPI="True" ClientIDMode="AutoID">
    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
    </LoadingPanelImage>
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <br />
            <div style="text-align: center">
                <dx:ASPxLabel ID="lbMensagem" runat="server" Height="150px" Width="400px">
                </dx:ASPxLabel>
                <br />
                <div>
                    <div style="float: right">
                        <dx:ASPxButton ID="btnao" runat="server" OnClick="btnao_Click" Text="Não" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                            CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css">
                        </dx:ASPxButton>
                    </div>
                    <div style="float: right">
                        <dx:ASPxButton ID="btSim" runat="server" Text="Sim" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                            OnClick="btSim_Click">
                        </dx:ASPxButton>
                    </div>
                </div>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
    <LoadingPanelStyle ImageSpacing="5px">
    </LoadingPanelStyle>
</dx:ASPxPopupControl>
