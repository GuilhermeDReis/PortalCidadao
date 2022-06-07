<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="DividasIPTU.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Dividas.novo.DividasIPTU" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Src="../../../../UserControl/Siatu/Selecao/UcSelecaoLancamentoCarneIPTU.ascx"
    TagName="UcSelecaoLancamentoCarneIPTU" TagPrefix="uc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>






<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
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
        .style1
        {
            height: 52px;
        }
        .style2
        {
            height: 62px;
        }
    </style>
    <div style="margin-left: 220px; padding-right: 15px;">
        <h1 class="titulo">
            Emissão de Carnês/Guias - IPTU</h1>
        <ol style="padding-left: 25px; padding-bottom: 15px;list-style-type: decimal; font-size: 13px;">
            <li>Selecione um lançamento;</li>
            <li>Selecione o tipo de documento a ser emitido:
                <ul style="list-style-type: circle;padding-left: 25px; padding-bottom: 10px;">
                    <li><i>Carnê</i> para emitir uma única parcela por vez;</li>
                    <li><i>Guia de recolhimento</i> para unificar várias parcelas em um único boleto;</li>
                </ul>
            </li>
            <li>Informe a data de vencimento desejada (somente para guia de recolhimento);</li>
            <li>Selecione a(s) parcelas;</li>
            <li>Clique em <i>Emitir</i>;</li>
        </ol>
        <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" 
            ClientInstanceName="loadingPanelGridLancamentos" 
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
            CssPostfix="Office2010Blue" ImageSpacing="5px" 
            Text="Carregando parcelas&amp;hellip;" Modal="True">
            <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </Image>
        </dx:ASPxLoadingPanel>
        <dx:ASPxGridView ID="gridLancamentosIPTU" ClientInstanceName="gvLancamentosIPTU"
            runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" KeyFieldName="Id" Width="100%" 
            oncustomunboundcolumndata="gridLancamentosIPTU_CustomUnboundColumnData">
            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                </Header>
                <LoadingPanel ImageSpacing="5px">
                </LoadingPanel>
            </Styles>
            <SettingsPager PageSize="5">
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
            <SettingsText Title="Lançamentos" />
            <ClientSideEvents SelectionChanged="function(s, e) {
	btEmitir.SetEnabled(false);
	gridParcelas.PerformCallback();
//	loadingPanelGridLancamentos.ShowInElementByID(s.GetMainElement());
	loadingPanelGridLancamentos.Show();
}" />
            <Columns>
                <dx:GridViewCommandColumn VisibleIndex="0" ShowSelectCheckbox="True" Width="50px">
                </dx:GridViewCommandColumn>
                <dx:GridViewDataTextColumn FieldName="Id" Visible="false" VisibleIndex="1">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Exercício" FieldName="Exercicio" VisibleIndex="3">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Saldo de Parcelas" FieldName="TotalAberto" VisibleIndex="7">
                    <PropertiesTextEdit DisplayFormatString="c">
                    </PropertiesTextEdit>
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Cadastro" FieldName="NumeroCadastro" VisibleIndex="5">
                </dx:GridViewDataTextColumn>
            </Columns>
            <Settings VerticalScrollableHeight="500" ShowTitlePanel="True" />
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
        <br />
        <table cellspacing="10px" width="100%">
            <tr>
                <td class="style2">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Tipo de documento">
                    </dx:ASPxLabel>
                    <dx:ASPxRadioButtonList ID="rbTipoDocumento" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        ItemSpacing="20px" RepeatColumns="2" SelectedIndex="0">
                        <Items>
                            <dx:ListEditItem Text="Carnê" Value="0" Selected="True" />
                            <dx:ListEditItem Text="Guia de Recolhimento" Value="1" />
                        </Items>
                        <ClientSideEvents SelectedIndexChanged="function(s, e) {
	var selecionado = s.GetValue();
	if(selecionado == 0)
	{
		dataVencimento.SetEnabled(false);
	}
	else
	{
		dataVencimento.SetEnabled(true);
	}
	gridParcelas.PerformCallback();
	//cbp.PerformCallback();
}" />
                    </dx:ASPxRadioButtonList>
                </td>
            </tr>
            <tr>
                <td id="celulaDataVencimento" runat="server" style="vertical-align: top;" class="style1">
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Data de vencimento">
                    </dx:ASPxLabel>
                    <dx:ASPxDateEdit ID="dataVencimento" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        ClientInstanceName="dataVencimento" ClientEnabled="False">
                        <ButtonStyle Width="13px">
                        </ButtonStyle>
                        <CalendarProperties>
                            <HeaderStyle Spacing="1px" />
                        </CalendarProperties>
                    </dx:ASPxDateEdit>
                </td>
            </tr>
            <tr>
                <td>
                    <dx:ASPxGridView runat="server" ClientInstanceName="gridParcelas" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" KeyFieldName="Id" AutoGenerateColumns="False" Width="100%"
                        ID="gridParcelas" OnCustomCallback="gridParcelas_CustomCallback" 
                        OnPageIndexChanged="gridParcelas_PageIndexChanged" 
                        oncustomunboundcolumndata="gridLancamentosIPTU_CustomUnboundColumnData">
                        <SettingsText Title="Parcelas" />
                        <ClientSideEvents SelectionChanged="function(s, e) {
	if(gridParcelas.GetSelectedRowCount() &gt; 0)
		btEmitir.SetEnabled(true);
	else
		btEmitir.SetEnabled(false);
}" EndCallback="function(s, e) {
	loadingPanelGridLancamentos.Hide();
}" />
                        <Columns>
                            <dx:GridViewCommandColumn ShowSelectCheckbox="True" Width="3px" VisibleIndex="0" ShowClearFilterButton="True"/>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Parcela" Caption="N&#250;mero" 
                                VisibleIndex="2" UnboundType="String">
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="DataVencimento" Caption="Data de Vencimento"
                                VisibleIndex="3">
                                <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="ValorParcela" Caption="Valor" VisibleIndex="4">
                                <PropertiesTextEdit DisplayFormatString="c">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                        </Columns>
                        <SettingsBehavior AllowDragDrop="False" AllowSort="False"></SettingsBehavior>
                        <SettingsPager PageSize="5">
                        </SettingsPager>
                        <Settings VerticalScrollableHeight="500" ShowTitlePanel="True"></Settings>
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
                        <Styles CssPostfix="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css">
                            <Header SortingImageSpacing="5px" ImageSpacing="5px">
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
                </td>
            </tr>
            <tr>
                <td>
                    <dx:ASPxButton ID="btEmitir" runat="server" Text="Emitir" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        ClientEnabled="False" ClientInstanceName="btEmitir" AutoPostBack="False">
                        <ClientSideEvents Click="function(s, e) {
	callbackEmitir.PerformCallback();
}" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="callbackEmitir" runat="server" ClientInstanceName="callbackEmitir"
                        OnCallback="callbackEmitir_Callback">
                        <ClientSideEvents BeginCallback="function(s, e) {
	loadingPanel.Show();
}" CallbackComplete="function(s, e) {

}" EndCallback="function(s, e) {
	loadingPanel.Hide();
}" />
                    </dx:ASPxCallback>
                    <dx:ASPxLoadingPanel ID="loadingPanel" runat="server" ClientInstanceName="loadingPanel"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        ImageSpacing="5px" Modal="True" 
                        Text="Gerando o boleto, por favor aguarde&amp;hellip;">
                        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </Image>
                    </dx:ASPxLoadingPanel>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
