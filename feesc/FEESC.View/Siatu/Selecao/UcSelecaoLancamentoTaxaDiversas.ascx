<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoLancamentoTaxaDiversas.ascx.cs" 
    Inherits="FEESC.View.Siatu.Selecao.UcSelecaoLancamentoTaxaDiversas" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<dx:ASPxCallback ID="ASPxCallback2" runat="server" ClientInstanceName="Callback">
    <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
</dx:ASPxCallback>
<asp:Label ID="lbTitulo" runat="server" Font-Bold="True" Font-Size="Small" 
    Text="Lançamentos:"></asp:Label>
<dx:ASPxGridView ID="gvSelecaoLancamento" ClientInstanceName="gvSelecaoLanc" runat="server"
    AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" KeyFieldName="Id" Width="100%"
    onpageindexchanged="gvSelecaoLancamento_PageIndexChanged" 
    EnableCallBacks="False" 
    onselectionchanged="gvSelecaoLancamento_SelectionChanged">
    <SettingsBehavior ProcessSelectionChangedOnServer="True" />
    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
        <Header ImageSpacing="5px" SortingImageSpacing="5px">
        </Header>
        <LoadingPanel ImageSpacing="5px">
        </LoadingPanel>
    </Styles>
    <SettingsPager PageSize="10">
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
    <ClientSideEvents SelectionChanged="function(s, e) {
	   Callback.PerformCallback();
       LoadingPanel.Show();
}" />
    <Columns>
        <dx:GridViewCommandColumn VisibleIndex="0" ShowSelectCheckbox="True">
        </dx:GridViewCommandColumn>
        <dx:GridViewDataTextColumn FieldName="Id" Visible="false" VisibleIndex="1">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Exercício" FieldName="Exercicio" 
            VisibleIndex="2">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Valor Lançado" FieldName="ValorLancamento" 
            VisibleIndex="6">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo" 
            VisibleIndex="8">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Descrição Taxa" FieldName="DescricaoTaxa" 
            VisibleIndex="10">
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
<dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" Text="Aguarde..." ClientInstanceName="LoadingPanel"
    Modal="True" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue">
    <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
    </Image>
</dx:ASPxLoadingPanel>

