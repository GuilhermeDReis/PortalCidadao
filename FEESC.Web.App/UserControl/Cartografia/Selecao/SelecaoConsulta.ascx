<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelecaoConsulta.ascx.cs"
    Inherits="FEESC.View.Cartografia.Selecao.SelecaoConsulta" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>


<dx:ASPxGridView runat="server" EnableCallBacks="False" KeyFieldName="Id" 
    AutoGenerateColumns="False" ID="gvConsulta" 
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
    CssPostfix="Office2010Blue" 
    onselectionchanged="gvConsulta_SelectionChanged" Width="100%" 
    onpageindexchanged="gvConsulta_PageIndexChanged">
    <SettingsBehavior ProcessSelectionChangedOnServer="True" 
        AllowSelectSingleRowOnly="True" />
    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue">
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
        <dx:GridViewCommandColumn ShowSelectCheckbox="True" Width="3px" VisibleIndex="0">
        </dx:GridViewCommandColumn>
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
        <dx:GridViewDataTextColumn FieldName="DescTipoConsulta" 
            ReadOnly="True" Caption="Tipo"
            VisibleIndex="5">
            <Settings AllowAutoFilter="True" AutoFilterCondition="Contains"></Settings>
        </dx:GridViewDataTextColumn>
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
    </Columns>    
    <StylesPager>
        <PageNumber ForeColor="#3E4846">
        </PageNumber>
        <Summary ForeColor="#1E395B">
        </Summary>
    </StylesPager>
    <Settings ShowFilterRow="True"></Settings>
    <StylesEditors ButtonEditCellSpacing="0">
        <ProgressBar Height="21px">
        </ProgressBar>
    </StylesEditors>
</dx:ASPxGridView>

