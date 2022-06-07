<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoParcelaRefis.ascx.cs"
    Inherits="FEESC.View.Siatu.Selecao.UcSelecaoParcelaRefis" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Small" Text="Parcelas:"></asp:Label>
<dx:ASPxGridView ID="gvSelecao" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" OnSelectionChanged="gvSelecao_SelectionChanged"
    Width="100%" OnPageIndexChanged="gvSelecao_PageIndexChanged" 
    onhtmlrowcreated="gvSelecao_HtmlRowCreated">
    <SettingsBehavior ProcessSelectionChangedOnServer="True" />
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
    <Columns>
        <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" Width="3px">
        </dx:GridViewCommandColumn>
        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Nro.Parcela" FieldName="NroParcela" VisibleIndex="2">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Dt.Vencimento" FieldName="DataVencimento" VisibleIndex="3">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Valor Parcela" FieldName="ValorParcela" VisibleIndex="4">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Taxa Selic Mês(%)" FieldName="SelicMes" 
            VisibleIndex="5" Visible="False">
            <PropertiesTextEdit DisplayFormatString="n">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Valor Parcela com Selic" FieldName="Total" 
            VisibleIndex="7" Visible="False">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="DataGeracao" Visible="False" VisibleIndex="9">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="IdDaParcelamento" Visible="False" VisibleIndex="10">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="IdIssParcelamento" Visible="False" VisibleIndex="12">
        </dx:GridViewDataTextColumn>
    </Columns>
    <Settings VerticalScrollableHeight="500" />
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
