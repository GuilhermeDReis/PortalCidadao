<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UploadArquivosFaema.ascx.cs"
    Inherits="FEESC.View.Faema.Selecao.UploadArquivosFaema" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>


<dx:ASPxGridView ID="gridDocumentos" ClientInstanceName="gridDocumentos" runat="server"
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
    AutoGenerateColumns="False" KeyFieldName="ID" OnHtmlRowCreated="gridDocumentos_HtmlRowCreated" Width="100%">
    <SettingsText EmptyDataRow="Nenhum documento encontrado." />
    <Columns>
        <dx:GridViewDataTextColumn VisibleIndex="0" FieldName="ID" Visible="false">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn VisibleIndex="1" FieldName="ID_GN_PROCESSO" Visible="false">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn VisibleIndex="3" FieldName="DESCRICAO" Caption="Documento" Width="50%">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn VisibleIndex="4" FieldName="DATA_RECEBIMENTO" Caption="Recebimento" Width="35%">
            <DataItemTemplate>
                <dx:ASPxLabel ID="lblIdGnDocProcesso" runat="server" ClientVisible="false" Text='<%# Bind("Id") %>'>
                </dx:ASPxLabel>
                <dx:ASPxCallbackPanel ID="cbpEnviar" runat="server" OnCustomJSProperties="cbpEnviar_CustomJSProperties" OnCallback="cbpEnviar_Callback" Width="100%" Theme="Office2010Blue" HideContentOnCallback="True" LoadingPanelText="Atualizando documento...">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxLabel ID="lblDataEnvio" runat="server" Text="ASPxLabel">
                            </dx:ASPxLabel>
                            <br />
                            <br />
                            <div style="float: left; width: 80px; text-align: left;">
                                <dx:ASPxHyperLink ID="lnkArquivoEnviado" runat="server" ClientInstanceName="lnkArquivoEnviado" Cursor="pointer" Text="Ver arquivo" Theme="Office2010Blue" ToolTip="Visualizar o arquivo anexado" />
                            </div>
                            <div style="float: right; text-align: right; margin-left: 20%; display: inline;">
                                <dx:ASPxHyperLink ID="lnkReenviar" runat="server" ClientInstanceName="lnkReenviar" Cursor="pointer" Text="Reenviar arquivo" Theme="Office2010Blue" ToolTip="Se você enviou o arquivo errado ou deseja enviar outro arquivo, clique aqui e reenvie o arquivo desejado">
                                </dx:ASPxHyperLink>
                            </div>
                            <dx:ASPxUploadControl ID="uploadControl" runat="server"
                                BrowseButton-Text="Procurar" EnableTheming="False" Height="5px" ShowProgressPanel="True" FileUploadMode="OnPageLoad"
                                Width="100%" ShowUploadButton="True" UploadButton-Text="Enviar documento" OnFileUploadComplete="uploadControl_FileUploadComplete"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" UploadMode="Standard"
                                CssPostfix="Office2010Blue" AddUploadButtonsSpacing="0px" AddUploadButtonsHorizontalPosition="Center"
                                ValidationSettings-MaxFileSize='<%# Convert.ToInt64(Eval("MAXUPLOAD")) %>'>
                                <ValidationSettings AllowedFileExtensions=".PDF" FileDoesNotExistErrorText="Arquivo não encontrado"
                                    GeneralErrorText="Erro ao enviar o arquivo"
                                    NotAllowedFileExtensionErrorText="Extensão do arquivo inválida. Somente PDF."
                                    MaxFileSizeErrorText="Tamanho máximo de arquivo excedido. Máx. {0} bytes">
                                </ValidationSettings>
                                <UploadButton Text="Enviar documento">
                                </UploadButton>
                                <BrowseButton Text="Procurar">
                                </BrowseButton>
                                <AdvancedModeSettings TemporaryFolder="" />
                                <ButtonStyle Cursor="pointer">
                                </ButtonStyle>
                            </dx:ASPxUploadControl>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </DataItemTemplate>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn VisibleIndex="6" FieldName="OBRIGATORIO" Caption="Requerido" Width="7%">
            <DataItemTemplate>
                <dx:ASPxButton ID="btnNaoRequerido" runat="server"
                    Text="N/R" ToolTip="Não Requerido - Documento não obrigatório na licença. Opcional"
                    AutoPostBack="false" Theme="Office2010Blue">
                </dx:ASPxButton>
            </DataItemTemplate>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn VisibleIndex="5" FieldName="DEFERIDO" Caption="Deferido" Width="8%">
        </dx:GridViewDataTextColumn>
    </Columns>
    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
        </LoadingPanelOnStatusBar>
        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
        </LoadingPanel>
    </Images>
    <SettingsPager AlwaysShowPager="True" PageSize="300" Visible="False">
    </SettingsPager>
    <ImagesFilterControl>
        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
        </LoadingPanel>
    </ImagesFilterControl>
    <Styles CssPostfix="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css">
        <Header ImageSpacing="5px" SortingImageSpacing="5px">
        </Header>
        <LoadingPanel ImageSpacing="5px">
        </LoadingPanel>
    </Styles>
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
<br />
<br />
<dx:ASPxHyperLink ID="hlEnviaDoc" runat="server" Text="Clique aqui para enviar documentos adicionais" Cursor="pointer">
    <ClientSideEvents Click="function(s, e) {
	popupDocs.Show();
	txtDescricaoDocumento.SetValue(&quot;&quot;);
}" />
</dx:ASPxHyperLink>
<dx:ASPxPopupControl ID="popupDocs" runat="server" Width="800px" ClientInstanceName="popupDocs" Theme="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" HeaderText="Envio de Documento" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxPanel ID="pnlDocsAdicionais" runat="server" ClientInstanceName="pnlDocsAdicionais" EnableClientSideAPI="True" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxLabel ID="lblDescricaoDocumento" runat="server" Font-Bold="True" Text="Descrição do documento: ">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="Label1" runat="server" Text=" (Campo Obrigatório, a descrição deve conter mais de 6 caracteres e no máximo 30 caracteres).">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxTextBox ID="txtDescricaoDocumento" runat="server" MaxLength="30" Width="418px" ClientInstanceName="txtDescricaoDocumento">
                            <ValidationSettings>
                                <RequiredField ErrorText="A descrição do documento deve ser preenchida. Verifique" IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Bold="True" Text="Documentos adicionais:">
                        </dx:ASPxLabel>
                        <dx:ASPxUploadControl ID="uploadAdicionais" runat="server" AddUploadButtonsHorizontalPosition="Center" AddUploadButtonsSpacing="2px" FileUploadMode="OnPageLoad" OnFileUploadComplete="uploadAdicionais_FileUploadComplete"
                            ShowProgressPanel="True" ShowUploadButton="True" Width="418px" Theme="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue">
                            <ValidationSettings AllowedFileExtensions=".pdf" GeneralErrorText="Falha ao enviar documento" MaxFileSizeErrorText="Tamanho máximo de arquivo excedido, permitido até {0}MB" NotAllowedFileExtensionErrorText="Extensão do arquivo inválida. Somente PDF.">
                            </ValidationSettings>
                            <ClientSideEvents FileUploadComplete="function(s, e){
				popupDocs.Hide();
                gridDocumentos.PerformCallback();        
        }"
                                FileUploadStart="function(s,e)                                  
                                {                                 
                                    if (txtDescricaoDocumento.GetText().length &#60; 7)
                                    {
                                       alert('A descrição do documento deverá ter no minimo 6 caractáres.'); 
                                       e.cancel=true; 
                                     }
                                }" />
                            <BrowseButton Text="Procurar">
                            </BrowseButton>
                            <RemoveButton Text="Remover documento">
                            </RemoveButton>
                            <UploadButton Text="Enviar documentos">
                            </UploadButton>
                        </dx:ASPxUploadControl>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxHiddenField ID="hfId" SyncWithServer="true" ClientInstanceName="hfId" runat="server"></dx:ASPxHiddenField>
<br />
<cc1:FSqlDataSource ID="FsqlDsdocumentos" runat="server">
</cc1:FSqlDataSource>
