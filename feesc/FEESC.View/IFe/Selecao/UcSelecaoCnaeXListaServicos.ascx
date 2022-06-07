<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoCnaeXListaServicos.ascx.cs" Inherits="FEESC.View.IFe.Selecao.UcSelecaoCnaeXListaServicos" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<dx:ASPxGridView ID="gvSelecaoCnaeXListaServicos" runat="server" AutoGenerateColumns="False" 
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
    CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" 
    onselectionchanged="gvSelecao_SelectionChanged" Width="100%" >
    <SettingsBehavior ProcessSelectionChangedOnServer="True" />
    <SettingsPager PageSize="5">
    </SettingsPager>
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
    <SettingsText EmptyDataRow="Nenhum registro encontrado" />
    <Columns>
        <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="3px" ShowClearFilterButton="True"/>
        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" 
            VisibleIndex="1" Caption="ID">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Alíquota" FieldName="AliquotaServico" 
            VisibleIndex="4" Width="10px">
        </dx:GridViewDataTextColumn>        
        <dx:GridViewDataTextColumn Caption="Serviço" 
            FieldName="DescricaoServicoGrupo" VisibleIndex="3" 
            Width="300px">
            <Settings AutoFilterCondition="Contains" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Grupo.Serviço" FieldName="CodigoGrupoServico" 
            VisibleIndex="2" Width="15px">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="6" 
            Width="10px" Visible="False">
        </dx:GridViewDataTextColumn>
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
    <SettingsCommandButton>
        <CancelButton Text="Cancelar"/>
        <ClearFilterButton Text="Limpar"/>
    </SettingsCommandButton>
</dx:ASPxGridView>

