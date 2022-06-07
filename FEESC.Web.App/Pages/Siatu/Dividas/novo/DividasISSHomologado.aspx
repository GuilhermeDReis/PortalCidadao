<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="DividasISSHomologado.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Dividas.novo.DividasISSHomologado" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ MasterType VirtualPath="~/Page.Master" %>



<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>



<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">
        var gerarBoletos = false;
        function FinalizarGeracaoBoletos() {
            gerarBoletos = false;
            gridFiscalizacoes.PerformCallback();
            gridNotificacoes.PerformCallback();
        }
    </script>

    <style type="text/css">
        .titulo
        {
            font-family: Verdana;
            font-size: 16px;
            padding-bottom: 10px;
        }
        h2
        {
            font-family: Verdana;
            font-size: 13px;
            padding-top: 10px;
            color: #1e4b81;
        }
        hr
        {
            border: solid 1px #8ba0bc;
        }
    </style>
    <div style="margin-left: 210px; padding-right: 15px;">
        <h1 class="titulo">
            Parcelamento de ISS Homologado
        </h1>
        <div>
            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Selecione uma fiscalização" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Font-Bold="True">
            </dx:ASPxLabel>
        </div>
        <div>
            <dx:ASPxGridView ID="gridFiscalizacoes" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" DataSourceID="fsdsFiscalizacoes"
                KeyFieldName="ID_FISCALIZACAO" ClientInstanceName="gridFiscalizacoes">
                <SettingsBehavior AllowSelectSingleRowOnly="false" ColumnResizeMode="NextColumn" />
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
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
                <SettingsText Title="Fiscalizações" />
                <ClientSideEvents SelectionChanged="function(s, e) {
	gridNotificacoes.PerformCallback();
}" />
                <Columns>
                    <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="40px" Visible="False">
                    </dx:GridViewCommandColumn>
                    <dx:GridViewDataTextColumn Caption="Nro. Processo" FieldName="NUMERO" VisibleIndex="1" Width="90px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Exercício" FieldName="EXERCICIO" VisibleIndex="2"
                        Width="70px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataDateColumn Caption="Data de cadastro" FieldName="DATA_CADASTRO" VisibleIndex="3"
                        Width="110px">
                        <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" Spacing="0">
                        </PropertiesDateEdit>
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataTextColumn Caption="CMC" FieldName="CMC" VisibleIndex="4" Width="50px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Contribuinte" FieldName="NOME" VisibleIndex="5">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Matrícula" FieldName="MATRICULA" VisibleIndex="6"
                        Width="70px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Prazo de entrega" FieldName="PRAZO_ENTREGA" VisibleIndex="7"
                        Width="110px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ID_FISCALIZACAO" Visible="False" VisibleIndex="9">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="NOME_FISCAL" Visible="False" VisibleIndex="8">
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
            <cc1:FSqlDataSource ID="fsdsFiscalizacoes" runat="server">
            </cc1:FSqlDataSource>
        </div>
        <dx:ASPxCallbackPanel ID="callbackPanel1" ClientInstanceName="callbackPanel1" runat="server"
            Width="100%" OnCallback="callbackPanel1_Callback" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue">
            <ClientSideEvents EndCallback="function(s,e){if (gerarBoletos) FinalizarGeracaoBoletos();}" />
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <br />
                    <div>
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Selecione uma ou mais notificações para calcular o parcelamento"
                            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" Font-Bold="True" CssPostfix="Office2010Blue">
                        </dx:ASPxLabel>
                    </div>
                    <div>
                        <dx:ASPxGridView ID="gridNotificacoes" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gridNotificacoes"
                            DataSourceID="fsdsNotificacoes" KeyFieldName="ID_FISCALIZ_NOTIFICACAO" OnCustomCallback="gridNotificacoes_CustomCallback"
                            OnCustomUnboundColumnData="gridNotificacoes_CustomUnboundColumnData">
                            <ClientSideEvents SelectionChanged="function(s,e){callbackPanel1.PerformCallback();}"
                                EndCallback="function(s,e){callbackPanel1.PerformCallback();}" />
                            <SettingsBehavior AllowSort="false" />
                            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                                <Header ImageSpacing="5px" SortingImageSpacing="5px" Wrap="True">
                                </Header>
                                <LoadingPanel ImageSpacing="5px">                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         
                                </LoadingPanel>
                            </Styles>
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
                            <SettingsText Title="Notificações" />
                            <Columns>
                                <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0">
                                </dx:GridViewCommandColumn>
                                <dx:GridViewDataTextColumn Caption="Número / Ano" FieldName="NUMANO" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataDateColumn Caption="Data emissão" FieldName="DATA_EMISSAO" VisibleIndex="2">
                                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" Spacing="0">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn Caption="Alíquota" FieldName="ALIQUOTA" VisibleIndex="3" Visible="false">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataDateColumn FieldName="DATA_ACEITE" Visible="False" VisibleIndex="13">
                                    <PropertiesDateEdit DisplayFormatString="" Spacing="0">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn Caption="Receita" FieldName="RECEITA" UnboundType="Decimal"
                                    VisibleIndex="4">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Imposto" FieldName="IMPOSTO" UnboundType="Decimal"
                                    VisibleIndex="5">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Correção" FieldName="CORRECAO" UnboundType="Decimal"
                                    VisibleIndex="6">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Juros" FieldName="JUROS" UnboundType="Decimal"
                                    VisibleIndex="7">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Multa" FieldName="MULTA" UnboundType="Decimal"
                                    VisibleIndex="8">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Subtotal" FieldName="SUBTOTAL" UnboundType="Decimal"
                                    VisibleIndex="9">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Juros mora" FieldName="JUROS_MORA" UnboundType="Decimal"
                                    VisibleIndex="10">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Total" FieldName="TOTAL" UnboundType="Decimal"
                                    VisibleIndex="11">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Alíquota FH" FieldName="ALIQUOTA_FH" UnboundType="Decimal"
                                    VisibleIndex="12">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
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
                        <cc1:FSqlDataSource ID="fsdsNotificacoes" runat="server">
                        </cc1:FSqlDataSource>
                        <br />
                        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
                            DefaultButton="btGerarParcelas" GroupBoxCaptionOffsetY="-19px" HeaderText="Regras do Parcelamento"
                            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="100%">
                            <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
                            <HeaderStyle>
                                <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
                            </HeaderStyle>
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <table>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Vencimento" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                    CssPostfix="Office2010Blue">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td>
                                                &nbsp;
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Parcelas" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                    CssPostfix="Office2010Blue">
                                                </dx:ASPxLabel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxDateEdit ID="deVencimento" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                    CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                    Width="100px" AllowNull="False">
                                                    <CalendarProperties>
                                                        <HeaderStyle Spacing="1px" />
                                                    </CalendarProperties>
                                                    <ButtonStyle Width="13px">
                                                    </ButtonStyle>
                                                </dx:ASPxDateEdit>
                                            </td>
                                            <td>
                                                &nbsp;
                                            </td>
                                            <td>
                                                <dx:ASPxSpinEdit ID="seParcelas" runat="server" AllowNull="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                    CssPostfix="Office2010Blue" Height="21px" MaxValue="60" MinValue="1" Number="1"
                                                    NumberType="Integer" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                    Width="50px">
                                                    <SpinButtons HorizontalSpacing="0">
                                                    </SpinButtons>
                                                </dx:ASPxSpinEdit>
                                            </td>
                                            <td>
                                                &nbsp;
                                            </td>
                                            <td>
                                                <dx:ASPxButton ID="btGerarParcelas" runat="server" Text="Gerar parcelas" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                    AutoPostBack="false">
                                                    <ClientSideEvents Click="function(s,e){callbackPanel1.PerformCallback();}" />
                                                </dx:ASPxButton>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxRoundPanel>
                    </div>
                    <br />
                    <div>
                        <dx:ASPxGridView ID="gridParcelas" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False">
                            <SettingsBehavior ColumnResizeMode="NextColumn" AllowSort="false" />
                            <SettingsPager PageSize="15">
                            </SettingsPager>
                            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                                </Header>
                                <LoadingPanel ImageSpacing="5px">
                                </LoadingPanel>
                            </Styles>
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
                            <SettingsText Title="Parcelas" />
                            <Columns>
                                <dx:GridViewDataTextColumn Caption="Parcela" FieldName="Numero" VisibleIndex="0"
                                    Width="70px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Valor da parcela" FieldName="Valor" VisibleIndex="4">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="SaldoDevedor" Caption="Saldo devedor" VisibleIndex="2">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataDateColumn Caption="Data de vencimento" FieldName="DataPagamento"
                                    VisibleIndex="1" Width="130px">
                                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" Spacing="0">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn FieldName="Juros" Caption="Juros" VisibleIndex="3">
                                    <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                    </PropertiesTextEdit>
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
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxButton ID="btImprimirSimul" AutoPostBack="false" runat="server" Text="Imprimir simulação do parcelamento"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <ClientSideEvents Click="function(s,e){callbackPanel1.PerformCallback('imprimirSimulacao');}" />
                                </dx:ASPxButton>
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <dx:ASPxButton ID="btParcelar" AutoPostBack="false" runat="server" Text="Parcelar e gerar boletos"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <ClientSideEvents Click="function(s,e){gerarBoletos = true;callbackPanel1.PerformCallback('gerarBoletos');}" />
                                </dx:ASPxButton>
                            </td>
                        </tr>
                    </table>
                </dx:PanelContent>
            </PanelCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxCallbackPanel>
        <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" ImageSpacing="5px" ClientInstanceName="loading" HorizontalAlign="Center"
            Modal="True" VerticalAlign="Middle">
            <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </Image>
        </dx:ASPxLoadingPanel>
    </div>
</asp:Content>
