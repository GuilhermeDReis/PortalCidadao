<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="EmissaoParcelasRefis2013.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Mobiliario.EmissaoParcelasRefis2013" %>

<%@ Register Assembly="DevExpress.Web.ASPxScheduler.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxScheduler.Controls" TagPrefix="dxwschsc" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Src="../../../UserControl/Siatu/Selecao/UcSelecaoParcRefisAberto.ascx"
    TagName="UcSelecaoParcRefisAberto" TagPrefix="uc1" %>
<%@ Register Src="../../../UserControl/Siatu/Selecao/UcSelecaoParcelaRefis.ascx"
    TagName="UcSelecaoParcelaRefis" TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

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
            <asp:MultiView ID="MultiView1" runat="server">
                <asp:View ID="ViewRefisBloqueado" runat="server">
                    <center>
                        <asp:Label ID="lbAcesso" runat="server" Font-Bold="True" Font-Size="Medium" Text="ACESSO NEGADO!"
                            ForeColor="Red"></asp:Label>
                    </center>
                </asp:View>
                <asp:View ID="ViewLancRefis" runat="server">
                    <div class="alinhamentoCentralizado">
                        <fieldset style="width: 99%">
                            <center>
                                <asp:Label ID="lbRefis" runat="server" Font-Bold="True" Font-Size="Medium" Text="Programa de Recuperação Fiscal - RENOVAR BLUMENAU"></asp:Label>
                            </center>
                        </fieldset>
                    </div>
                    <br>
                    <br>
                    <div class="alinhamentoCentralizado">
                        <div style="clear: both">
                        </div>
                        <asp:Label ID="lbSelecioneParcelamento" runat="server" Font-Bold="True" Text="Selecione o parcelamento para emitir a(s) parcela(s)"
                            Visible="true" Font-Size="Small"></asp:Label>
                        <br>
                        <br>
                        <asp:Label ID="lbParcelamentos" runat="server" Font-Bold="True" Text="Parcelamento(s) em aberto por tributo"
                            Visible="true" Font-Size="Small"></asp:Label>
                        <div style="clear: both">
                            <uc1:UcSelecaoParcRefisAberto ID="UcSelecaoParcRefisAberto1" runat="server" />
                        </div>
                        <br>
                        <div id="divParc" runat="server" visible="false">
                            <uc2:UcSelecaoParcelaRefis ID="UcSelecaoParcelaRefis1" runat="server" />
                            <div style="clear: both">
                                <div style="float: right; padding-right: 1px">
                                    <dx:ASPxButton ID="btnEmitir" runat="server" Enabled="false" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        Text="Emitir Parcela" OnClick="btnEmitir_Click" Width="126px">
                                    </dx:ASPxButton>
                                </div>
                                <div style="float: right; padding-right: 5px">
                                    <dx:ASPxButton ID="btnTermo" runat="server" Visible="false" Enabled="true" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        Text="Emitir Termo" OnClick="btnEmitirTermo_Click" Width="126px">
                                    </dx:ASPxButton>
                                </div>
                            </div>
                            <br>
                            <br>
                        </div>
                </asp:View>
            </asp:MultiView>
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
            <dx:ASPxPopupControl ID="PopupControlSucesso" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Height="82px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Width="200px" HeaderText="Mensagem" Modal="True" ModalBackgroundStyle-BackColor="Silver"
                PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" AllowDragging="True"
                popupanimationtype="None" CloseAction="CloseButton" EnableViewState="False" LoadingPanelText="Aguarde&amp;hellip;"
                ShowCloseButton="False">
                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                </LoadingPanelImage>
                <ContentCollection>
                    <dx:PopupControlContentControl ID="PopupControlContentControl4" runat="server">
                        <br />
                        <div style="text-align: center">
                            <dx:ASPxLabel ID="lbSucesso" runat="server" Height="44px" Width="419px">
                            </dx:ASPxLabel>
                            <br />
                            <div>
                                <div style="float: right">
                                    <dx:ASPxButton ID="btnOkSucesso" runat="server" Text="OK" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        OnClick="btnOkSucesso_Click">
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
