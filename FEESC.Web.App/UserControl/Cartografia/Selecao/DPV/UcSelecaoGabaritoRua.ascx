<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoGabaritoRua.ascx.cs"
    Inherits="FEESC.View.Cartografia.Selecao.DPV.UcSelecaoGabaritoRua" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<dx:ASPxGridView ID="gvSelecao" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" 
    Width="100%" DataSourceID="odsGabaritoRua">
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
    <SettingsEditing Mode="EditForm" />
    <Columns>
        <dx:GridViewCommandColumn ShowEditButton="true" VisibleIndex="0" ShowNewButton="True"/>
        <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="16" Visible="false">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="CodigoLogradouro" VisibleIndex="4">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="ObservacaoInterna" VisibleIndex="1">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataDateColumn FieldName="DataAlteracao" VisibleIndex="2">
            <PropertiesDateEdit Spacing="0">
            </PropertiesDateEdit>
        </dx:GridViewDataDateColumn>
        <dx:GridViewDataCheckColumn FieldName="VariavelConformeProjeto" VisibleIndex="3">
        </dx:GridViewDataCheckColumn>
        
        <dx:GridViewDataTextColumn FieldName="TipoLogradouro" VisibleIndex="5">
        </dx:GridViewDataTextColumn>
        
        <dx:GridViewDataTextColumn FieldName="NumeroInicio" VisibleIndex="7">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="NumeroFim" VisibleIndex="8">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Localizacao" VisibleIndex="9">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Largura" VisibleIndex="10">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="PasseioEsquerdo" VisibleIndex="11">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Pista" VisibleIndex="12">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="PasseioDireito" VisibleIndex="13">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Observacao" VisibleIndex="14">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataCheckColumn FieldName="Variavel" VisibleIndex="15">
        </dx:GridViewDataCheckColumn>
    </Columns>
    <StylesPager>
        <PageNumber ForeColor="#3E4846">
        </PageNumber>
        <Summary ForeColor="#1E395B">
        </Summary>
    </StylesPager>
    <Settings ShowFilterRow="True" />
    <StylesEditors ButtonEditCellSpacing="0">
        <ProgressBar Height="21px">
        </ProgressBar>
    </StylesEditors>    
</dx:ASPxGridView>
<asp:ObjectDataSource ID="odsGabaritoRua" runat="server" 
    DataObjectTypeName="FEESC.Model.CDL.Cartografia.Consultas.Geral.CaGabaritoRuaCDL" 
    DeleteMethod="Delete" InsertMethod="Insert" SelectMethod="Select" 
    TypeName="FEESC.Model.BLL.Cartografia.Consultas.Geral.CaGabaritoRuaBLL" 
    UpdateMethod="Update"></asp:ObjectDataSource>

