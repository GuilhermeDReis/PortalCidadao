<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoAlvaraSanitario.ascx.cs" Inherits="FEESC.View.Visa.Selecao.UcSelecaoAlvaraSanitario" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<dx:ASPxGridView ID="gvSelecao" runat="server" AutoGenerateColumns="False" 
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
    CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" 
    onselectionchanged="gvSelecao_SelectionChanged" Width="100%" 
    oncustomunboundcolumndata="gvSelecao_CustomUnboundColumnData">
    <SettingsBehavior ProcessSelectionChangedOnServer="True" 
        AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue">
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
    <Columns>
        <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" 
            Width="3px">
        </dx:GridViewCommandColumn>
        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Número do alvará" FieldName="NroAlvaraAno" 
            VisibleIndex="2">
            <CellStyle HorizontalAlign="Right">
            </CellStyle>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Tipo" FieldName="Tipo" UnboundType="String" 
            VisibleIndex="3">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataDateColumn Caption="Data de emissão" FieldName="DataEmissao" 
            VisibleIndex="4">
            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" Spacing="0">
            </PropertiesDateEdit>
            <CellStyle HorizontalAlign="Center">
            </CellStyle>
        </dx:GridViewDataDateColumn>
        <dx:GridViewDataDateColumn Caption="Data de validade" FieldName="DataValidade" 
            VisibleIndex="5">
            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" Spacing="0">
            </PropertiesDateEdit>
            <CellStyle HorizontalAlign="Center">
            </CellStyle>
        </dx:GridViewDataDateColumn>
        <dx:GridViewDataTextColumn Caption="Processo" FieldName="NumeroProcesso" 
            VisibleIndex="6" UnboundType="String">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" 
            UnboundType="String" VisibleIndex="7">
        </dx:GridViewDataTextColumn>
    </Columns>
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