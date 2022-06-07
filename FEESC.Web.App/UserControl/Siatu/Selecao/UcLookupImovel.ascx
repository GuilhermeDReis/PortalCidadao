<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcLookupImovel.ascx.cs"
    Inherits="FEESC.View.Siatu.Selecao.UcLookupImovel" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<dx:ASPxPopupControl ID="popup" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" EnableHotTrack="False" Modal="True" PopupHorizontalAlign="WindowCenter"
    PopupVerticalAlign="WindowCenter" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
    Width="600px" HeaderText="Pesquisa">
    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
    </LoadingPanelImage>
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <dx:ASPxGridView ID="gvSelecao" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" OnSelectionChanged="gvSelecao_SelectionChanged"
                        Width="100%">
                        <Settings ShowFilterRow="true" />
                        <SettingsBehavior ProcessSelectionChangedOnServer="True" />
                        <Columns>
                            <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" Width="3px">
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Bairro" FieldName="BairroImovel" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Logradouro" FieldName="LogradouroImovel" VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Número" FieldName="NumeroImovel" VisibleIndex="4">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Inscrição Cadastral" FieldName="InscricaoCadastral"
                                VisibleIndex="5">
                            </dx:GridViewDataTextColumn>
                        </Columns>
                        <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanelOnStatusBar>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </Images>
                        <ImagesFilterControl>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </ImagesFilterControl>
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                            <Header ImageSpacing="5px" SortingImageSpacing="5px">
                            </Header>
                            <LoadingPanel ImageSpacing="5px">
                            </LoadingPanel>
                        </Styles>
                        <StylesPager>
                            <PageNumber ForeColor="#3E4846">
                            </PageNumber>
                            <Summary ForeColor="#1E395B">
                            </Summary>
                        </StylesPager>
                        <StylesEditors ButtonEditCellSpacing="0">
                            <ProgressBar Height="21px">
                            </ProgressBar>
                        </StylesEditors>
                    </dx:ASPxGridView>
                </ContentTemplate>
            </asp:UpdatePanel>
            <ul style="padding: 0px 0px 10px 0px; list-style: none;">
                <li style="float: left; padding-right: 10px;">
                    <dx:ASPxButton ID="btSelecionar" runat="server" Text="Selecionar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" OnClick="btSelecionar_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    </dx:ASPxButton>
                </li>
                <li style="float: left; padding-right: 10px;">
                    <dx:ASPxButton ID="btLimpar" runat="server" Text="Limpar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" OnClick="btLimpar_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    </dx:ASPxButton>
                </li>
            </ul>
        </dx:PopupControlContentControl>
    </ContentCollection>
    <LoadingPanelStyle ImageSpacing="5px">
    </LoadingPanelStyle>
</dx:ASPxPopupControl>
<asp:LinkButton ID="link" runat="server" OnClick="link_Click">Selecionar</asp:LinkButton>
