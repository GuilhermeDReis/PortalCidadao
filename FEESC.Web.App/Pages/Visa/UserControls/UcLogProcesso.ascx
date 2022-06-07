<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcLogProcesso.ascx.cs" Inherits="FEESC.Web.App.Pages.Visa.UserControls.UcLogProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<dx:ASPxCallbackPanel ID="callbackPanelGridAndamentosProcesso" SettingsLoadingPanel-Enabled="false" ClientInstanceName="callbackPanelGridAndamentosProcesso" runat="server" Width="100%" OnCallback="callbackPanelGridAndamentosProcesso_Callback">
<SettingsLoadingPanel Enabled="False"></SettingsLoadingPanel>

    <ClientSideEvents EndCallback="function(s, e) { popupAndamentoProcessoVisa.Show(); EsconderFLoadingPanel(); }" />
    <PanelCollection>
        <dx:PanelContent>
            <dx:ASPxGridView runat="server" ClientInstanceName="gvAndamentosProc" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Theme="MetropolisBlue" Width="100%" EnableTheming="True" ID="gvAndamentosProc" KeyFieldName="Id" OnCustomUnboundColumnData="gvAndamentosProc_CustomUnboundColumnData">
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <SettingsBehavior ColumnResizeMode="NextColumn" />
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px"></ProgressBar>
                </StylesEditors>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846"></PageNumber>
                    <Summary ForeColor="#1E395B"></Summary>
                </StylesPager>
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="12"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="IdUsuario" ShowInCustomizationForm="True" Width="65px" Visible="false" VisibleIndex="11"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Usuario" UnboundType="String" ShowInCustomizationForm="True" Caption="Usuário" Width="230px" Visible="true" VisibleIndex="2"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Observacao" ShowInCustomizationForm="True" Caption="Observação" VisibleIndex="4"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="DataLog" ShowInCustomizationForm="True" Width="120px" Caption="Data de execução" VisibleIndex="1"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Processo" ShowInCustomizationForm="True" Visible="false" Width="80px" VisibleIndex="10">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ProcessoStr" UnboundType="String" ShowInCustomizationForm="True" Width="70px" Caption="Processo" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Operacao" ShowInCustomizationForm="True" Caption="Operação" VisibleIndex="3">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <Styles CssPostfix="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css">
                    <Header SortingImageSpacing="5px" ImageSpacing="5px"></Header>
                    <LoadingPanel ImageSpacing="5px"></LoadingPanel>
                </Styles>
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanelOnStatusBar>

                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                </Images>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                </ImagesFilterControl>
            </dx:ASPxGridView>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxCallbackPanel>


