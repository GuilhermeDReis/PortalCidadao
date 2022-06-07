<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoSefaz.ascx.cs" Inherits="FEESC.View.Cartografia.Selecao.Consultas.Estabelecer.UcSelecaoSefaz" %>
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
        <dx:GridViewDataTextColumn Caption="Requerente" FieldName="descRequerente" 
            VisibleIndex="2">
            <Settings FilterMode="Value" AutoFilterCondition="Contains" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="descRequerenteCpfCnpj" 
            VisibleIndex="3">
            <Settings FilterMode="Value" AutoFilterCondition="Contains" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Cadastro PMB" FieldName="RequerenteERP" 
            VisibleIndex="4">
            <Settings FilterMode="Value" AutoFilterCondition="Contains" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Contador" FieldName="descContador" 
            VisibleIndex="5">
            <Settings FilterMode="Value" AutoFilterCondition="Contains" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="descContadorCpfCnpj" 
            VisibleIndex="6">
            <Settings FilterMode="Value" AutoFilterCondition="Contains" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Cadastro PMB" FieldName="ContadorERP" 
            VisibleIndex="7">
            <Settings FilterMode="Value" AutoFilterCondition="Contains" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Situação" FieldName="DescricaoSituacao" 
            VisibleIndex="8">
            <Settings FilterMode="Value" AutoFilterCondition="Contains" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Avaliação" FieldName="UsuarioAvaliacao.Nome" 
            VisibleIndex="9">
            <Settings FilterMode="Value" AutoFilterCondition="Contains" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Tipo" FieldName="TipoEmpresa.Descricao" 
            VisibleIndex="10">
            <Settings FilterMode="Value" AutoFilterCondition="Contains" />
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


