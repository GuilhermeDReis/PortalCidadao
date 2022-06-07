<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="DividasTaxa.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Dividas.novo.DividasTaxa" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Src="../../../../UserControl/Siatu/Selecao/UcSelecaoLancamentoCarneIPTU.ascx"
    TagName="UcSelecaoLancamentoCarneIPTU" TagPrefix="uc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>






<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .titulo {
            font-family: Verdana;
            font-size: 16px;
            padding-bottom: 10px;
        }

        h2 {
            font-family: Verdana;
            font-size: 13px;
            padding-top: 10px;
            color: #1e4b81;
        }

        hr {
            border: solid 1px #8ba0bc;
        }

        .style1 {
            height: 52px;
        }

        .style2 {
            height: 62px;
        }
    </style>
    <div style="margin-left: 220px; padding-right: 15px;">
        <h1 class="titulo">Emissão de Guias - Taxas</h1>
        <ol style="padding-left: 25px; padding-bottom: 15px; list-style-type: decimal; font-size: 13px;">
            <li>Selecione o lançamento desejado;</li>
            <li>Informe a data de vencimento;</li>
            <li>Clique em <i>Emitir</i>;</li>
        </ol>
        <dx:ASPxGridView ID="gridLancamentos" ClientInstanceName="gvLancamentos"
            runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" KeyFieldName="Id" Width="100%">
            <SettingsBehavior AllowSelectByRowClick="True" />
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
	callbackLancamentosIndexChange.PerformCallback();
}" />
            <Columns>
                <dx:GridViewCommandColumn VisibleIndex="0" ShowSelectCheckbox="True" Width="50px">
                </dx:GridViewCommandColumn>
                <dx:GridViewDataTextColumn FieldName="Id" Visible="false" VisibleIndex="1">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Exercício" FieldName="Exercicio" VisibleIndex="3">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Valor" FieldName="TotalAberto" VisibleIndex="7">
                    <PropertiesTextEdit DisplayFormatString="c">
                    </PropertiesTextEdit>
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Origem" FieldName="Origem" VisibleIndex="5">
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
        <dx:ASPxCallback ID="callbackLancamentosIndexChange" runat="server"
            ClientInstanceName="callbackLancamentosIndexChange"
            OnCallback="callbackLancamentosIndexChange_Callback">
            <ClientSideEvents CallbackComplete="function(s, e) {
		btEmitir.SetEnabled(true);
		dataVencimento.SetEnabled(true);

}"
 />
        </dx:ASPxCallback>
        <table cellspacing="10px" width="100%">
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
                    <div style="float: left; padding-right: 10px;">
                        <dx:ASPxButton ID="btEmitir" runat="server" Text="Emitir" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                            ClientEnabled="False" ClientInstanceName="btEmitir" AutoPostBack="False">
                            <ClientSideEvents Click="function(s, e) {
	callbackEmitir.PerformCallback();
}" />
                        </dx:ASPxButton>
                    </div>
                    <dx:ASPxCallback ID="callbackEmitir" runat="server" ClientInstanceName="callbackEmitir"
                        OnCallback="callbackEmitir_Callback">
                        <ClientSideEvents BeginCallback="function(s, e) {
	loadingPanel.Show();
}"
                            CallbackComplete="function(s, e) {

}"
                            EndCallback="function(s, e) {
	loadingPanel.Hide();
}" />
                    </dx:ASPxCallback>
                    <dx:ASPxLoadingPanel ID="loadingPanel" runat="server" ClientInstanceName="loadingPanel"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        ImageSpacing="5px" Modal="True" Text="Gerando o boleto, por favor aguarde&amp;hellip;">
                        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </Image>
                    </dx:ASPxLoadingPanel>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
