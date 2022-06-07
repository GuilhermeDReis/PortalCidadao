<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoParcelamentosDA.ascx.cs"
    Inherits="FEESC.View.Siatu.Selecao.UcSelecaoParcelamentosDA" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<dx:ASPxGridView ID="gvSelecao" ClientInstanceName="gvSelecaoParc" runat="server" AutoGenerateColumns="False"
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
    KeyFieldName="Id" OnSelectionChanged="gvSelecao_SelectionChanged" Width="100%"
    OnPageIndexChanged="gvSelecao_PageIndexChanged" EnableCallBacks="False">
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
    <ClientSideEvents SelectionChanged="function(s, e) {
	Callback.PerformCallback();
    LoadingPanel.Show();
}" />
    <Columns>
        <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0">
            <HeaderTemplate>
                <dx:ASPxCheckBox ID="SelectAllCheckBox" runat="server" ToolTip="Marcar/Desmarcar Todos da Página"
                    ClientSideEvents-CheckedChanged="function(s, e) { gvSelecaoParc.SelectAllRowsOnPage(s.GetChecked()); }" />
            </HeaderTemplate>
            <HeaderStyle HorizontalAlign="Center" />
        </dx:GridViewCommandColumn>
        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Tributo" FieldName="Tributo" VisibleIndex="2">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Tipo" FieldName="Tipo" VisibleIndex="3">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Termo Confissão" FieldName="Confissao" VisibleIndex="4">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Exercícios/Notif./Editais/Multas" FieldName="Exercicios"
            VisibleIndex="5">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Valor parcelamento" FieldName="RealTotal" VisibleIndex="6">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="idTributo" FieldName="idTributo" VisibleIndex="8"
            Visible="False">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Saldo devedor parcelas" FieldName="SaldoParcela"
            VisibleIndex="7">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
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
