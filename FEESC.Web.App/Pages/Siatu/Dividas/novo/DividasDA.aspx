<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="DividasDA.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Dividas.novo.DividasDA" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">
        var gerarBoletos = false;
        var selectionChanged = false;
        function FinalizarGeracaoBoletos() {
            gerarBoletos = false;
            //            else
            gridLancamentos.PerformCallback();
            if (gridCadastros.GetVisible())
                gridCadastros.PerformCallback();

        }
    </script>


    <div style="margin-left: 210px;">
        <h1 class="titulo">Emissão de Carnês/Guias</h1>
        <ol style="padding-left: 25px; padding-bottom: 15px; list-style-type: decimal; font-size: 13px;">
            <li>Selecione o(s) lançamento(s) desejado(s);</li>
            <li>Informe a data de vencimento;</li>
            <li>Informe a quantidade de parcelas;</li>
            <li>Clique em <i>Visualizar parcelas</i>;</li>
            <li>Depois pode escolher <i>Imprimir simulação do parcelamento</i> ou <i>Parcelar e gerar boletos</i>;</li>
        </ol>
        <dx:ASPxGridView ID="gridCadastros" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" DataSourceID="fsdsCadastros"
            KeyFieldName="ID_IMOVEL" ClientInstanceName="gridCadastros">
            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" ColumnResizeMode="NextColumn" />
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
            <SettingsText Title="Cadastros" />
            <ClientSideEvents SelectionChanged="function(s, e) {
	gridLancamentos.PerformCallback();
}" />
            <Columns>
                <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="50px">
                </dx:GridViewCommandColumn>
                <dx:GridViewDataTextColumn Caption="Cadastro" FieldName="NUMERO_CADASTRO" VisibleIndex="1">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Imóvel" FieldName="ID_IMOVEL" Visible="false"
                    VisibleIndex="2">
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
        <cc1:FSqlDataSource ID="fsdsCadastros" runat="server">
        </cc1:FSqlDataSource>
        <br />
        <dx:ASPxCallbackPanel ID="callbackPanel" ClientInstanceName="callbackPanel" runat="server"
            Width="100%" OnCallback="callbackPanel_Callback" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ClientSideEvents EndCallback="function(s,e){if (gerarBoletos) FinalizarGeracaoBoletos();}" />
            <PanelCollection>
                <dx:PanelContent ID="PanelContent1" runat="server">
                    <dx:ASPxGridView ID="gridLancamentos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gridLancamentos"
                        DataSourceID="fsdsLancamentos" KeyFieldName="ID_LANCAMENTO" OnCustomCallback="gridLancamentos_CustomCallback">
                        <SettingsBehavior ColumnResizeMode="NextColumn" />
                        <ClientSideEvents SelectionChanged="function(s,e){selectionChanged = true;callbackPanel.PerformCallback();}" />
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
                        <SettingsText Title="Lançamentos" />
                        <Columns>
                            <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="50px">
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Exercício" FieldName="EXERCICIO" VisibleIndex="1"
                                Width="70px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Principal" FieldName="PRINCIPAL" VisibleIndex="2">
                                <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Princ. atualizado" FieldName="PRINCIPAL_ATUALIZADO"
                                VisibleIndex="3" Width="110px">
                                <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Juros" FieldName="JUROS" VisibleIndex="4">
                                <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Multa" FieldName="MULTA" VisibleIndex="5">
                                <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Desconto" FieldName="DESCONTO" VisibleIndex="6">
                                <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Total" FieldName="TOTAL" VisibleIndex="7">
                                <PropertiesTextEdit DisplayFormatString="{0:N2}">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Situação" FieldName="SITUACAO" VisibleIndex="8"
                                Width="60px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Motivo" FieldName="MOTIVO" VisibleIndex="9" Width="80px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="DATA_EMISSAO" Visible="false">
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
                    <cc1:FSqlDataSource ID="fsdsLancamentos" runat="server">
                    </cc1:FSqlDataSource>
                    <br />
                    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
                        GroupBoxCaptionOffsetY="-19px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="100%" HeaderText="Opções de Pagamento">
                        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
                        <HeaderStyle>
                            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
                        </HeaderStyle>
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Data de vencimento da 1ª parcela">
                                            </dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxDateEdit ID="deDtVenc" runat="server" AllowNull="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Width="110px">
                                                <CalendarProperties>
                                                    <HeaderStyle Spacing="1px" />
                                                </CalendarProperties>
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                            </dx:ASPxDateEdit>
                                        </td>
                                        <td>&nbsp;
                                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Quantidade de parcelas">
                                            </dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxSpinEdit ID="spParc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Height="21px" MaxValue="48" MinValue="1" Number="1"
                                                NumberType="Integer" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Width="50px">
                                                <SpinButtons HorizontalSpacing="0">
                                                </SpinButtons>
                                            </dx:ASPxSpinEdit>
                                        </td>
                                        <td>&nbsp;&nbsp;
                                        </td>
                                        <td>
                                            <dx:ASPxButton ID="ASPxButton1" runat="server" Text="Visualizar parcelas" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                AutoPostBack="False">
                                                <ClientSideEvents Click="function(s,e){callbackPanel.PerformCallback();}" />
                                            </dx:ASPxButton>
                                        </td>
                                    </tr>

                                </table>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxRoundPanel>
                    <br />
                    <dx:ASPxGridView ID="gridParcelas" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Width="100%">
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
                        <SettingsBehavior ColumnResizeMode="NextColumn" />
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
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxButton ID="btImprimirSimul" AutoPostBack="false" runat="server" Text="Imprimir simulação do parcelamento"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <ClientSideEvents Click="function(s,e){callbackPanel.PerformCallback('imprimirSimulacao');}" />
                                </dx:ASPxButton>
                            </td>
                            <td>&nbsp;
                            </td>
                            <td>
                                <dx:ASPxButton ID="btParcelar" AutoPostBack="false" runat="server" Text="Parcelar e gerar boletos"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <ClientSideEvents Click="function(s,e){gerarBoletos = true;callbackPanel.PerformCallback('gerarBoletos');}" />
                                </dx:ASPxButton>
                            </td>
                        </tr>
                    </table>
                </dx:PanelContent>
            </PanelCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxCallbackPanel>
    </div>
</asp:Content>
