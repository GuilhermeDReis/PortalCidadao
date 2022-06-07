<%@ Page Title="" Language="C#" MasterPageFile="~/DividasTributarias.master" AutoEventWireup="true"
    CodeBehind="DividasISSTLL.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.DividasISSTLL" %>

<%@ Register Src="../../UserControl/Siatu/Selecao/UcSelecaoLancamentoCarneISS.ascx"
    TagName="UcSelecaoLancamentoCarneISS" TagPrefix="uc1" %>
<%@ Register Src="../../UserControl/Siatu/Selecao/UcSelecaoParcela.ascx" TagName="UcSelecaoParcela"
    TagPrefix="uc2" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript" language="javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            lp.Show();
        }
        function EndRequestHandler(sender, args) {
            lp.Hide();
        }
    </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:UcSelecaoLancamentoCarneISS ID="UcSelecaoLancamentoCarneISS2" 
                runat="server" />
            <br />
            <br />
            <uc2:UcSelecaoParcela ID="UcSelecaoParcela1" runat="server" Visible="False" />
            <br />
            <div style="float: right; padding-right: 1px">
                <dx:ASPxButton ID="btnEmitir" runat="server" Text="Emitir" OnClick="btnEmitir_Click">
                </dx:ASPxButton>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <dx:ASPxLoadingPanel ID="lp" runat="server" Text="Aguarde..." ClientInstanceName="lp"
        Modal="True" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
    <dx:ASPxPopupControl ID="PopupControlEmitir" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" Height="90px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="400px" HeaderText="Mensagem" Modal="True" ModalBackgroundStyle-BackColor="Silver"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" AllowDragging="True"
        popupanimationtype="None" CloseAction="CloseButton" EnableViewState="False" LoadingPanelText="Aguarde&amp;hellip;"
        ShowCloseButton="False">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server">
                <br />
                <div style="text-align: center">
                    <dx:ASPxLabel ID="lbMsgEmitir" runat="server" Height="44px" Width="400px" Text="Deseja realmente emitir a parcela?">
                    </dx:ASPxLabel>
                    <br />
                    <div>
                        <div style="float: right">
                            <dx:ASPxButton ID="btnNaoEmitir" runat="server" Text="Não" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                OnClick="btnNaoEmitir_Click">
                            </dx:ASPxButton>
                        </div>
                        <div style="float: right">
                            <dx:ASPxButton ID="btnSimEmitir" runat="server" Text="Sim" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                OnClick="btnSimEmitir_Click">
                            </dx:ASPxButton>
                        </div>
                    </div>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <ModalBackgroundStyle BackColor="Silver">
        </ModalBackgroundStyle>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
</asp:Content>
