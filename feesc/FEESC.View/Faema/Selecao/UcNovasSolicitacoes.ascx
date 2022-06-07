<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcNovasSolicitacoes.ascx.cs" Inherits="FEESC.View.Faema.Selecao.UcNovasSolicitacoes" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>








<dx:ASPxGridView ID="gdvItensNovaSolicitacao" runat="server" OnHtmlRowCreated="gdvItensNovaSolicitacao_HtmlRowCreated" ClientInstanceName="gdvNovasSolicitacoes" Theme="Office2010Blue"
    AutoGenerateColumns="False" KeyFieldName="Id" Width="100%">
    <Columns>
        <dx:GridViewDataTextColumn Caption="idItem" FieldName="Id" Visible="False" VisibleIndex="0">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Solicitação" FieldName="Descricao" VisibleIndex="2" Width="55%">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn VisibleIndex="3" FieldName="DataEnvioUsuPortal" Caption=" Atender solicitação" Width="45%">
            <DataItemTemplate>
                <dx:ASPxLabel ID="idItem" runat="server" ClientVisible="false" Text='<%# Bind("Id") %>' />
                <dx:ASPxCallbackPanel ID="cbpAtendida" OnCallback="cbpAtendida_Callback" runat="server" ClientInstanceName="cbpAtendida" HideContentOnCallback="True" Theme="Office2010Blue" Width="100%">
                    <ClientSideEvents EndCallback="function(s, e){
                            gdvNovasSolicitacoes.SetEnabled(true);
                        }" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxLabel ID="lblAtendida" ClientVisible="false" runat="server" Text="Enviando em:" Theme="Office2010Blue"></dx:ASPxLabel>
                            <div style="float: left; display: inline; padding-right: 10px;">
                                <dx:ASPxUploadControl ID="upcArquivo" runat="server" AddUploadButtonsSpacing="1px" FileUploadMode="OnPageLoad" OnFileUploadComplete="upcArquivoSolicitacao_FileUploadComplete" ShowProgressPanel="True" Theme="Office2010Blue" Width="250px">
                                    <ValidationSettings AllowedFileExtensions=".pdf" GeneralErrorText="Ocorre um erro desconhecido ao tentar enviar o arquivo" NotAllowedFileExtensionErrorText="Permitido apenas arquivos PDF">
                                    </ValidationSettings>
                                    <BrowseButton Text="Procurar">
                                    </BrowseButton>
                                </dx:ASPxUploadControl>
                            </div>
                            <div>
                                <dx:ASPxHyperLink ID="lnkAtendida" Theme="Office2010Blue" runat="server" Cursor="pointer" Text="Atendida">
                                </dx:ASPxHyperLink>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </DataItemTemplate>
        </dx:GridViewDataTextColumn>
    </Columns>
    <SettingsText EmptyDataRow="Nenhum documento encontrado." />
</dx:ASPxGridView>
<dx:ASPxHiddenField ID="hfId" SyncWithServer="true" ClientInstanceName="hfId" runat="server"></dx:ASPxHiddenField>
