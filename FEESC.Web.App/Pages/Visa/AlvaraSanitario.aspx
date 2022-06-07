<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AlvaraSanitario.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.AlvaraSanitario" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ MasterType VirtualPath="~/Page.Master" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="padding-left: 200px; padding-right: 15px;">
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" Theme="MetropolisBlue" runat="server" ShowCollapseButton="true" Width="100%" HeaderText="Processos">
            <PanelCollection>
                <dx:PanelContent>
                    <dx:ASPxGridView ID="gvProcessos" SettingsText-GroupPanel="Arraste a coluna que deseja agrupar" Settings-ShowGroupPanel="true"
                        Settings-ShowFilterRow="true" OnHtmlRowPrepared="gvProcessos_HtmlRowPrepared" ClientInstanceName="gvProcessos" DataSourceID="FsqlProcesso"
                        runat="server" Theme="MetropolisBlue" Width="100%" KeyFieldName="ID_PROCESSO" SettingsLoadingPanel-Text="Carregando os processos..."
                        SettingsPager-PageSize="20">
                        <Columns>
                            <dx:GridViewCommandColumn SelectAllCheckboxMode="None" Width="25px" ShowSelectCheckbox="true" VisibleIndex="1">
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Processo" Width="80px" Settings-AutoFilterCondition="Contains" FieldName="PROCESSO" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Cmc" Width="60px" Settings-AutoFilterCondition="Contains" FieldName="CMC" VisibleIndex="6">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="ID_PROCESSO" FieldName="ID_PROCESSO" Visible="False" VisibleIndex="12">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="ID_TIPO_PROCESSO" FieldName="ID_TIPO_PROCESSO" Visible="False" VisibleIndex="13">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Tipo do processo" Width="250px" Settings-AutoFilterCondition="Contains" FieldName="TIPO_PROCESSO" VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Dt. emissão" FieldName="DATA_EMISSAO" VisibleIndex="12" Width="50px">
                                <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Dt. validade" FieldName="DATA_VALIDADE" VisibleIndex="13" Width="50px">
                                <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy">
                                </PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Placa" Width="50px" Settings-AutoFilterCondition="Contains" FieldName="VEICULO_PLACA" VisibleIndex="14">
                            </dx:GridViewDataTextColumn>
                        </Columns>
                        <SettingsPager>
                            <PageSizeItemSettings Items="5, 10, 20, 30, 50" Caption="Itens por página:" Visible="True"></PageSizeItemSettings>
                        </SettingsPager>
                        <GroupSummary>
                            <dx:ASPxSummaryItem FieldName="ID" SummaryType="Count" DisplayFormat="Total: {0}" />
                        </GroupSummary>
                    </dx:ASPxGridView>
                    <cc1:FSqlDataSource ID="FsqlProcesso" runat="server">
                    </cc1:FSqlDataSource>
                    <br />
                    <div align="right">
                        <dx:ASPxButton ID="btImprimirSelecionados" runat="server" Text="Imprimir selecionados" AutoPostBack="false" Theme="MetropolisBlue">
                            <ClientSideEvents Click="function(s, e) { MostrarFLoadingPanel('Carregando...'); verificaVencidos.PerformCallback(); }" />
                        </dx:ASPxButton>
                    </div>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <dx:ASPxCallback Theme="MetropolisBlue" ID="cbImprimirMult" OnCallback="cbImprimirMult_Callback" ClientInstanceName="cbImprimirMult" runat="server">
            <ClientSideEvents CallbackComplete="function(s, e) {
                                                    gvProcessos.UnselectRows();
                                                    EsconderFLoadingPanel();

                                                    if(s.cpMensagemErro)
     	                                                 ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');

	                                                //s.cpMensagem = null;
	                                                s.cpMensagemErro = null;
                                                }"
                EndCallback="function(s, e) { 
                                 if(s.cpRedirect)
                                     window.open(s.cpRedirect);

                                 s.cpRedirect = null;
                             }" />
        </dx:ASPxCallback>
        <dx:ASPxCallback Theme="MetropolisBlue" ClientInstanceName="verificaVencidos" ID="verificaVencidos" OnCallback="verificaVencidos_Callback" runat="server">
            <ClientSideEvents CallbackComplete="function(s, e) {
                                                if(s.cpExiste != null && s.cpExiste == 'T') {

                                                    if(confirm('Existem itens vencidos, deseja mesmo imprimir estes itens?'))
                                                        cbImprimirMult.PerformCallback();

                                                } else {
                                                    cbImprimirMult.PerformCallback();
                                                }

                                                delete s.cpExiste;
                                            }" />
        </dx:ASPxCallback>
    </div>
</asp:Content>
