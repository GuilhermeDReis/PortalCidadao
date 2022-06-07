<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoConsultaEstabelecer.ascx.cs" Inherits="FEESC.View.Cartografia.Selecao.Consultas.Estabelecer.UcSelecaoConsultaEstabelecer" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<dx:ASPxGridView ID="gvSelecao" runat="server" AutoGenerateColumns="False" 
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
    CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" 
    onselectionchanged="gvSelecao_SelectionChanged" Width="100%">
    <SettingsBehavior ProcessSelectionChangedOnServer="True" />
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
        <dx:GridViewDataTextColumn FieldName="NumeroConsulta"
            Caption="Nro. consulta" VisibleIndex="3">
            <Settings AllowAutoFilter="True" AutoFilterCondition="Contains"></Settings>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataDateColumn FieldName="DataConsulta" 
            Caption="Data" VisibleIndex="4">
            <PropertiesDateEdit Spacing="0" DisplayFormatString="dd/MM/yyyy HH:mm">
            </PropertiesDateEdit>            
            <Settings AllowAutoFilter="True" FilterMode="Value" AutoFilterCondition="Contains"></Settings>
        </dx:GridViewDataDateColumn>        
        <dx:GridViewDataTextColumn FieldName="Situacao.Descricao" 
            ReadOnly="True" Caption="Situação"
            VisibleIndex="5">
            <Settings AllowAutoFilter="True" AutoFilterCondition="Contains"></Settings>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="desc_Oficial" 
            ReadOnly="True" Caption="Oficial"
            VisibleIndex="6">
            <Settings AllowAutoFilter="True" AutoFilterCondition="Contains"></Settings>
        </dx:GridViewDataTextColumn>        
        <dx:GridViewDataTextColumn FieldName="ObjetivoConsulta.Descricao" 
            ReadOnly="True" Caption="Objetivo"
            VisibleIndex="6">
            <Settings AllowAutoFilter="True" AutoFilterCondition="Contains"></Settings>
        </dx:GridViewDataTextColumn>        
        <dx:GridViewDataTextColumn FieldName="Lancamento.LancSituacao" 
            ReadOnly="True" Caption="Taxa"
            VisibleIndex="7">
            <Settings AllowAutoFilter="True" AutoFilterCondition="Contains"></Settings>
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
    <SettingsPager PageSize="20"></SettingsPager>
</dx:ASPxGridView>


