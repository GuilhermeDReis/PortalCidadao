<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="DividasTributarias.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Dividas.novo.DividasTributarias" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .titulo {
            font-family: Verdana;
            font-size: 16px;
            padding-bottom: 10px;
        }
    </style>
    <div style="margin-left: 220px; padding-right: 15px;">
        <h1 class="titulo">Emissão de Carnês/Guias</h1>
        <div style="font-size: 13px; padding-bottom: 15px;">
            Abaixo estão listados os tributos com valores em aberto. Clique em um tributo para
            ver os lançamentos.
        </div>
        <div>
            <dx:ASPxHyperLink ID="lnkVoltarSelecionarPessoa" runat="server" Text="Voltar ao menu de seleção de pessoa" NavigateUrl="~/Default.aspx" />
            <br />
            <br />
        </div>



                                    <asp:Label ID="Label1" runat="server" style="color: #FF0000; font-size: medium" Text="Favor aguardar 30 minutos após a emissão para que o sistema possa registrar o boleto"></asp:Label>
        <span style="color: rgb(255, 0, 0); font-family: &quot;Bitstream Vera Sans&quot;, Verdana, Tahoma, &quot;Sans serif&quot;; font-size: 12px; font-style: normal; font-variant-ligatures: normal; font-variant-caps: normal; font-weight: 700; letter-spacing: normal; orphans: 2; text-align: left; text-indent: 0px; text-transform: none; white-space: normal; widows: 2; word-spacing: 0px; -webkit-text-stroke-width: 0px; background-color: rgb(255, 255, 255); text-decoration-style: initial; text-decoration-color: initial; display: inline !important; float: none;" __designer:mapid="24"><br />
        <br />
        </span>
        <br />
        <div id="divParcelamento" runat="server">
            <dx:ASPxGridView ID="gridTributos" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Width="500px"
                OnHtmlRowPrepared="gridTributos_HtmlRowPrepared">
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </ImagesFilterControl>
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanelOnStatusBar>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </Images>
                <SettingsText Title="Tributos disponíveis para parcelamento/pagamento à vista online" />
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Tributo" VisibleIndex="0"
                        FieldName="Descricao" Width="180px">
                        <CellStyle Font-Size="X-Small">
                        </CellStyle>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn VisibleIndex="1" Caption=" " FieldName="link">
                        <DataItemTemplate>
                            <dx:ASPxHyperLink ID="link" runat="server" Cursor="pointer"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Font-Bold="False" Text="Clique aqui para ver/parcelar" />
                        </DataItemTemplate>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846">
                    </PageNumber>
                    <Summary ForeColor="#1E395B">
                    </Summary>
                </StylesPager>
                <Settings ShowTitlePanel="True" />
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px">
                    </ProgressBar>
                </StylesEditors>
            </dx:ASPxGridView>
        </div>
        <br />

        <div id="divParcelados" runat="server">
            <dx:ASPxGridView ID="gridTributosParcelados" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Width="500px"
                OnHtmlRowPrepared="gridTributosParcelados_HtmlRowPrepared">
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </ImagesFilterControl>
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanelOnStatusBar>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </Images>
                <SettingsText Title="Tributos disponíveis online para emissão de carnê 2ª via ou guia" />
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Tributo" VisibleIndex="0"
                        FieldName="Descricao" Width="180px">
                        <CellStyle Font-Size="X-Small">
                        </CellStyle>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn VisibleIndex="1" Caption=" " FieldName="link">
                        <DataItemTemplate>
                            <dx:ASPxHyperLink ID="link1" runat="server" Cursor="pointer"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Font-Bold="False" Text="Clique aqui para ver/emitir" />
                        </DataItemTemplate>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846">
                    </PageNumber>
                    <Summary ForeColor="#1E395B">
                    </Summary>
                </StylesPager>
                <Settings ShowTitlePanel="True" />
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px">
                    </ProgressBar>
                </StylesEditors>
            </dx:ASPxGridView>
        </div>
        <br />
        <div id="divRenovarBlumenau" runat="server">
            <dx:ASPxGridView ID="gridTributosRenovar" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Width="500px"
                OnHtmlRowPrepared="gridTributosRenovar_HtmlRowPrepared">
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </ImagesFilterControl>
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanelOnStatusBar>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </Images>
                <SettingsText Title="Parcelamentos Renovar Blumenau" />
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Tributo" VisibleIndex="0"
                        FieldName="Descricao" Width="180px">
                        <CellStyle Font-Size="X-Small">
                        </CellStyle>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn VisibleIndex="1" Caption=" " FieldName="link">
                        <DataItemTemplate>
                            <dx:ASPxHyperLink ID="link2" runat="server" Cursor="pointer"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Font-Bold="False" Text="Clique aqui para ver/emitir" />
                        </DataItemTemplate>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846">
                    </PageNumber>
                    <Summary ForeColor="#1E395B">
                    </Summary>
                </StylesPager>
                <Settings ShowTitlePanel="True" />
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px">
                    </ProgressBar>
                </StylesEditors>
            </dx:ASPxGridView>
        </div>
        <br />
        <div id="divDemaisTributos" runat="server">
            <dx:ASPxGridView ID="gridTributosTodos" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Width="500px" OnPageIndexChanged="gridTributosTodos_PageIndexChanged">
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </ImagesFilterControl>
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanelOnStatusBar>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </Images>
                <SettingsText Title="Demais tributos pendentes não disponíveis para emissão online" />
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Tributo" VisibleIndex="0"
                        FieldName="TRIBUTO" Width="180px">
                        <CellStyle Font-Size="X-Small">
                        </CellStyle>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn VisibleIndex="1" Caption=" Situações" FieldName="MOTIVOS">
                        <CellStyle Font-Size="X-Small">
                        </CellStyle>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846">
                    </PageNumber>
                    <Summary ForeColor="#1E395B">
                    </Summary>
                </StylesPager>
                <Settings ShowTitlePanel="True" />
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px">
                    </ProgressBar>
                </StylesEditors>
            </dx:ASPxGridView>
            <cc1:FSqlDataSource ID="FSqlDs" runat="server">
            </cc1:FSqlDataSource>
            <br />
            <style>
                #banner-container {
                    margin-top: 40px;
                    text-align: center;
                    width: 100%;
                }
            </style>
            <dx:ASPxPanel ID="pnlBannerPM" runat="server" Width="100%" OnLoad="pnlBannerPM_Load">
                <PanelCollection>
                    <dx:PanelContent>
                        <div id="banner-container">
                            <a href="../../../PoliciaMilitar/AmigosDoBatalhao/Apresentacao.aspx">
                                <img alt="Cota de contribuição facultativa do 10º Batalhão de Polícia Militar" id="banner" src="../../../../Images/AmigosDoBatalhao/banner-horizontal.jpg" />
                            </a>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
        </div>
    </div>
</asp:Content>
