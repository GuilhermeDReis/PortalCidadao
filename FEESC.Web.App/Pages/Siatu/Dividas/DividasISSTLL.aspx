<%@ Page Title="" Language="C#" MasterPageFile="~/DividasTributarias.master" AutoEventWireup="true"
    CodeBehind="DividasISSTLL.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Dividas.DividasISSTLL" %>

<%@ Register Src="../../../UserControl/Siatu/Selecao/UcSelecaoLancamentoCarneISS.ascx"
    TagName="UcSelecaoLancamentoCarneISS" TagPrefix="uc1" %>
<%@ Register Src="../../../UserControl/Siatu/Selecao/UcSelecaoParcela.ascx" TagName="UcSelecaoParcela"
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
            <uc1:UcSelecaoLancamentoCarneISS ID="UcSelecaoLancamentoCarneISS2" runat="server" />
            <br />
            <div id="Div1" style="clear: both" runat="server">
                <div style="float: left; padding-right: 1px">
                    <asp:Label ID="lbTipoDocumento" runat="server" Font-Bold="True" Font-Size="Small"
                        Text="Tipo Documento" Visible="False"></asp:Label>
                    <dx:ASPxRadioButtonList ID="rbTipoOperacao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" OnSelectedIndexChanged="rbTipoOperacao_SelectedIndexChanged"
                        RepeatDirection="Horizontal" SelectedIndex="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="304px" Visible="False" AutoPostBack="True" Height="28px">
                        <Items>
                            <dx:ListEditItem Selected="True" Text="Carnê" Value="0" />
                            <dx:ListEditItem Text="Guia Recolhimento" Value="1" />
                            <dx:ListEditItem Text="Guia" Value="2" />
                        </Items>
                    </dx:ASPxRadioButtonList>
                </div>
                <div id="DivVencimento" runat="server" visible="false" style="float: left; padding-right: 1px">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Data Vencimento" Font-Bold="True">
                    </dx:ASPxLabel>
                    <br />
                    <br />
                    <dx:ASPxDateEdit ID="DateEdit" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Height="22px" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="114px" AutoPostBack="True">
                        <ButtonStyle Width="13px">
                        </ButtonStyle>
                        <CalendarProperties>
                            <HeaderStyle Spacing="1px" />
                        </CalendarProperties>
                    </dx:ASPxDateEdit>
                </div>
            </div>
            <div style="clear: both">
            </div>
            <br />
            <uc2:UcSelecaoParcela ID="UcSelecaoParcela1" runat="server" Visible="False" />
            <br />
            <div style="float: right; padding-right: 1px; height: 22px;">
                <dx:ASPxButton ID="btnAlvara" runat="server" Text="Alvará" OnClick="btnAlvara_Click">
                </dx:ASPxButton>
            </div>
            <div style="float: right; padding-right: 1px; height: 22px;">
                <dx:ASPxButton ID="btnEmitir" runat="server" Text="Emitir" OnClick="btnEmitir_Click">
                </dx:ASPxButton>
            </div>
            <div style="float: left; padding-right: 1px; height: 22px;">
                <dx:ASPxButton ID="btnSelecionar" runat="server" Visible="false" Text="Selecionar Todas" OnClick="btnSelecionar_Click"
                    Width="113px">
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
                    <dx:ASPxLabel ID="lbMsgEmitir" runat="server" Height="44px" Width="400px" Text="Deseja realmente emitir?">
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
