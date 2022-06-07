<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AndamentoProcessoVisa.ascx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.UserControls.AndamentoProcessoVisa" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<dx:ASPxPopupControl ID="popupAndamento" runat="server" Theme="MetropolisBlue" ClientInstanceName="popupAndamento" HeaderText="Andamento do processo no Visa" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="1000px">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cbpProcVisa" runat="server" Width="100%" ClientInstanceName="cbpProcVisa" OnCallback="cbpProcVisa_Callback" Theme="MetropolisBlue" Height="400px" ScrollBars="Vertical">
                <ClientSideEvents EndCallback="function(s, e) {
	popupAndamento.UpdatePosition();
    EsconderFLoadingPanel();
}" />
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Font-Bold="True" Font-Size="Small" Text="Análise de documentação" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxLabel ID="lbAnaliseObs" runat="server" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                        <dx:ASPxGridView ID="gridAnaliseDocumentacao" ClientInstanceName="gridAnaliseDocumentacao" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" OnCustomUnboundColumnData="gridAnaliseDocumentacao_CustomUnboundColumnData" OnCustomCallback="gridAnaliseDocumentacao_CustomCallback">
                            <Columns>
                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Processo" FieldName="AnaliseDocumentacao.Processo.Id" ShowInCustomizationForm="True" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Processo" FieldName="AnaliseDocumentacao.Processo" ShowInCustomizationForm="True" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataDateColumn Caption="Data de Solicitação" FieldName="DataSolicitacao" ShowInCustomizationForm="True" VisibleIndex="2">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataDateColumn Caption="Data de Conclusão" FieldName="DataConclusao" ShowInCustomizationForm="True" VisibleIndex="3">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataCheckColumn Caption="Aprovado" FieldName="Aprovado" UnboundType="Boolean" ShowInCustomizationForm="True" VisibleIndex="9">
                                </dx:GridViewDataCheckColumn>
                                <dx:GridViewDataTextColumn Caption="Setor" FieldName="SETOR" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="5">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Usuários" FieldName="Fiscal" UnboundType="String" Visible="false" ShowInCustomizationForm="True" VisibleIndex="6">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Observação" FieldName="AnaliseDocumentacao.Observacao" Visible="false" ShowInCustomizationForm="True" VisibleIndex="8">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                            <SettingsBehavior ColumnResizeMode="NextColumn" AllowSort="false" />
                            <SettingsText Title="Análise de documentação" EmptyDataRow="Não foram localizadas análises para este processo" />
                        </dx:ASPxGridView>

                        <br />
                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Font-Bold="True" Font-Size="Small" Text="Fiscalizações" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxLabel ID="lbFiscObs" runat="server" Theme="MetropolisBlue">
                        </dx:ASPxLabel>

                        <dx:ASPxGridView ID="gridFiscalizacao" ClientInstanceName="gridFiscalizacao" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" OnCustomUnboundColumnData="gridFiscalizacao_CustomUnboundColumnData" OnCustomCallback="gridFiscalizacao_CustomCallback" KeyFieldName="Id">
                            <ClientSideEvents EndCallback="function(s, e) {
	popupAndamento.UpdatePosition();
}" />
                            <Columns>
                                <dx:GridViewDataDateColumn FieldName="DataInclusão" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataDateColumn Caption="Data de Conclusão" FieldName="DataConclusao" ShowInCustomizationForm="True" VisibleIndex="4">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="9" Visible="false">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Parecer" ShowInCustomizationForm="True" VisibleIndex="11" Visible="False">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataCheckColumn FieldName="AnaliseAtual" ShowInCustomizationForm="True" Visible="False" VisibleIndex="12">
                                </dx:GridViewDataCheckColumn>
                                <dx:GridViewDataDateColumn FieldName="DataParecer" ShowInCustomizationForm="True" Visible="False" VisibleIndex="13">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataDateColumn FieldName="DataDeferimento" ShowInCustomizationForm="True" Visible="False" VisibleIndex="14">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="15">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Processo" FieldName="Fiscalizacao.Processo" ShowInCustomizationForm="True" VisibleIndex="2">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Fiscalizacao.Processo.Numero" Visible="false">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Fiscalizacao.Processo.Exercicio" Visible="false" VisibleIndex="0">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor.Descricao" VisibleIndex="7">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Fiscais" FieldName="Fiscais" Visible="false" ShowInCustomizationForm="True" VisibleIndex="10" UnboundType="String">
                                    <DataItemTemplate>
                                        <asp:Table ID="tbFiscalData" runat="server">
                                        </asp:Table>
                                    </DataItemTemplate>
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataComboBoxColumn Caption="Situação" FieldName="Status" ShowInCustomizationForm="True" VisibleIndex="5">
                                    <PropertiesComboBox>
                                        <Items>
                                            <dx:ListEditItem Text="Aguardando envio para o fiscal" Value="0" />
                                            <dx:ListEditItem Text="Enviado para o fiscal" Value="1" />
                                            <dx:ListEditItem Text="Aguardando aprovação do coordenador" Value="2" />
                                            <dx:ListEditItem Text="Deferido pelo coordenador" Value="3" />
                                            <dx:ListEditItem Text="Indeferido pelo coordenador" Value="4" />
                                            <dx:ListEditItem Text="Deferido pelo setor administrativo" Value="5" />
                                            <dx:ListEditItem Text="Indeferido pelo setor administrativo" Value="6" />
                                        </Items>
                                    </PropertiesComboBox>
                                </dx:GridViewDataComboBoxColumn>
                            </Columns>
                            <SettingsBehavior ColumnResizeMode="NextColumn" AllowSort="false" />
                            <SettingsText Title="Fiscalização" EmptyDataRow="Não localizado fiscalizações para este processo." />
                            <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                            <Templates>
                                <DetailRow>
                                    <dx:ASPxLabel ID="lbParecer" runat="server" ClientInstanceName="lbParecer" Theme="MetropolisBlue" OnInit="lbParecer_Init">
                                    </dx:ASPxLabel>
                                </DetailRow>
                            </Templates>
                        </dx:ASPxGridView>
                        <br />
                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Font-Bold="True" Font-Size="Small" Text="Setor administrativo (Impressão/Assinatura/Retirada)" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxLabel ID="lbAdmObs" runat="server" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                        <dx:ASPxGridView ID="gridProcAdm" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gridProcAdm" OnCustomCallback="gridProcAdm_CustomCallback" OnCustomUnboundColumnData="gridProcAdm_CustomUnboundColumnData">
                            <Columns>
                                <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="2">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Processo" FieldName="ProcessoNum" ShowInCustomizationForm="True" VisibleIndex="1" UnboundType="String">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataDateColumn Caption="Data de assinatura" FieldName="DataAssinatura" ShowInCustomizationForm="True" VisibleIndex="4">
                                    <PropertiesDateEdit DisplayFormatString="">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataDateColumn Caption="Data de retirada" FieldName="DataRetirada" ShowInCustomizationForm="True" VisibleIndex="6">
                                    <PropertiesDateEdit DisplayFormatString="">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                            </Columns>
                            <SettingsText Title="Processo administrativo" EmptyDataRow="Não foi encontrado item no setor administrativo para este processo" />
                            <SettingsBehavior AllowSort="false" />
                        </dx:ASPxGridView>
                        <br />
                        <dx:ASPxHiddenField ID="hfIdProcesso" ClientInstanceName="hfIdProcesso" runat="server"></dx:ASPxHiddenField>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
