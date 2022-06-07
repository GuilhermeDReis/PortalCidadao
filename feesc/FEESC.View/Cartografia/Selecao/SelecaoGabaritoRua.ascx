<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelecaoGabaritoRua.ascx.cs"
    Inherits="FEESC.View.Cartografia.Selecao.SelecaoGabaritoRua" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<dx:ASPxGridView ID="gvSelecao" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" OnSelectionChanged="gvSelecao_SelectionChanged"
    Width="100%">
    <SettingsBehavior ProcessSelectionChangedOnServer="True" />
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
    <Columns>
        <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" Width="3px">
        </dx:GridViewCommandColumn>
        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Logradouro" FieldName="DescricaoLogradouro" VisibleIndex="2">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Início" FieldName="NumeroInicio" VisibleIndex="3">
            <CellStyle HorizontalAlign="Center">
            </CellStyle>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Fim" FieldName="NumeroFim" VisibleIndex="4">
            <CellStyle HorizontalAlign="Center">
            </CellStyle>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Localização" FieldName="Localizacao" VisibleIndex="5">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Largura (m)" FieldName="Largura" VisibleIndex="6">
            <CellStyle HorizontalAlign="Center">
            </CellStyle>
        </dx:GridViewDataTextColumn>                
        <dx:GridViewDataTextColumn Caption="Largura pista(m)" FieldName="Pista" VisibleIndex="9">
            <CellStyle HorizontalAlign="Center">
            </CellStyle>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Assimetria" FieldName="Assimetria" VisibleIndex="10">
            <CellStyle HorizontalAlign="Center">
            </CellStyle>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Variável conforme projeto" FieldName="VariavelConformeProjeto" VisibleIndex="11">
            <CellStyle HorizontalAlign="Center">
            </CellStyle>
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
