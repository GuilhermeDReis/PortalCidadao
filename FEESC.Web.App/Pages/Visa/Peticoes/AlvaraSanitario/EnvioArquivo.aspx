<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.master"
    AutoEventWireup="true" CodeBehind="EnvioArquivo.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.EnvioArquivo" %>

<%@ MasterType VirtualPath="~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Src="../../../../UserControl/Generico/Imagem/PopupEnvioArquivos.ascx"
    TagName="PopupEnvioArquivos" TagPrefix="uc1" %>








<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">

    <script type="text/javascript">
        //function Show(id) {
        //    idHidden.Set('id', id);
        //    PopupControl.Show();
        //}

        function Show(id) {
            idHidden.Set('id', id);
            popupAddAnexo.Show();
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">

    <div>
        <dx:ASPxLabel ID="lbTitulo" runat="server" Font-Size="Large" ForeColor="#0066FF" ClientInstanceName="lbTitulo" OnInit="lbTitulo_Init">
        </dx:ASPxLabel>
        <br />
        <br />
        <dx:ASPxLabel ID="lbEmAnalise" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Text="Os foram documentos enviados, e estão em análise."
            ClientVisible="False" ClientInstanceName="lbEmAnalise" Font-Bold="True"
            Font-Size="12px" OnInit="lbEmAnalise_Init">
        </dx:ASPxLabel>
    </div>
    <dx:ASPxLabel ID="lbIndef" runat="server" ClientInstanceName="lbIndef" ClientVisible="False" Font-Bold="True" OnInit="lbIndef_Init" Theme="Office2010Blue">
    </dx:ASPxLabel>
    <br />
    <dx:ASPxLabel ID="lbMotivoIndef" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue"
        ClientVisible="False" ClientInstanceName="lbMotivoIndef" Font-Bold="False" OnInit="lbMotivoIndef_Init">
    </dx:ASPxLabel>
    <br />
    <br />
    <div id="info-text" class="grid-texto">
        Os arquivos listados abaixo devem ser enviados para a Vigilância Sanitária para dar continuidade ao processo. Anexe cada arquivo separadamente no documento correspondente conforme a tabela abaixo, e em seguida clique em <i>“Solicitar Análise de Documentos”</i> para que o processo seja enviado para a coordenação responsável para análise.<br />
        <br />
        Após solicitar a análise de documen&nbsp;&nbsp;&nbsp;&nbsp;
                <br />
        tação o envio de arquivos é <b>bloqueado</b> e somente é liberado novamente em caso de a Vigilância Sanitária solicitar correção dos documentos enviados ou necessitar de novos documentos.<br />
        <br />
        <b>Atenção!</b> Somente solicite análise de documentação após anexar toda a documentação necessária para o andamento do processo. Observe que em alguns casos nem todos os documentos necessitam ser anexados.
    </div>
    <br />
    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Para enviar um documento que não está na lista," Theme="Office2010Blue">
    </dx:ASPxLabel>
    <dx:ASPxHyperLink ID="ASPxHyperLink2" runat="server" EnableTheming="True" Text="clique aqui." Theme="Office2010Blue" NavigateUrl="#">
        <ClientSideEvents Click="function(s, e) {
	popupEnviaOutro.Show();
}" />
    </dx:ASPxHyperLink>
    <br />
    <br />
    <dx:ASPxGridView ID="gvDocumentos" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" Width="100%" KeyFieldName="ID" OnHtmlDataCellPrepared="gvDocumentos_HtmlDataCellPrepared"
        OnDetailRowGetButtonVisibility="gvDocumentos_DetailRowGetButtonVisibility"
        OnDetailRowExpandedChanged="gvDocumentos_DetailRowExpandedChanged"
        ClientInstanceName="gvDocumentos" OnCustomCallback="gvDocumentos_CustomCallback" DataSourceID="FSqlDataSource1" OnCustomUnboundColumnData="gvDocumentos_CustomUnboundColumnData">
        <Templates>
            <DetailRow>
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Motivo do indeferimento" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Font-Bold="True">
                </dx:ASPxLabel>
                <dx:ASPxMemo ID="memoMotivoIndeferimento" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Height="71px" ReadOnly="True" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Width="100%">
                </dx:ASPxMemo>
                <br />
                <dx:ASPxHyperLink Cursor="hand" ID="ASPxHyperLink1" runat="server" Text="Visualizar arquivos enviados">
                    <ClientSideEvents Click="function(s,e){gvEnviosAnt.PerformCallback(); popupArqAnt.Show();}" />
                </dx:ASPxHyperLink>
            </DetailRow>
        </Templates>
        <SettingsBehavior ColumnResizeMode="NextColumn" />
        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
            <Header ImageSpacing="5px" SortingImageSpacing="5px">
            </Header>
            <LoadingPanel ImageSpacing="5px">
            </LoadingPanel>
        </Styles>
        <SettingsPager Mode="ShowAllRecords">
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
        <ClientSideEvents DetailRowExpanding="function(s, e) {
	idHiddenExpanded.Set('index', e.visibleIndex);
}" />
        <Columns>
            <dx:GridViewDataTextColumn Caption="Id" FieldName="ID" Visible="False" VisibleIndex="0">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Situação" VisibleIndex="1" Width="140px" Name="Situacao"
                FieldName="Situacao" UnboundType="String">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Documento requerido" FieldName="DESCRICAO" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Name="Arquivo" Caption="Arquivo" VisibleIndex="3" Width="250px" FieldName="Arquivo" UnboundType="String">
                <DataItemTemplate>
                    <dx:ASPxCallbackPanel ID="cbpEnviar" runat="server" OnInit="cbpEnviar_Init" ClientInstanceName="cbpEnviar" Width="100%">
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <dx:ASPxUploadControl ID="ucAnexo" runat="server" ClientInstanceName="ucAnexo" CssPostfix="DevEx" OnFileUploadComplete="ucAnexo_FileUploadComplete" ShowProgressPanel="True" Theme="Office2010Blue" Width="100%" BrowseButton-Text="Procurar...">
                                    <ValidationSettings AllowedFileExtensions=".pdf" MaxFileSize="5242880" MaxFileSizeErrorText="Arquivo inválido! Tamanho máximo de arquivo é de 5 mb!">
                                    </ValidationSettings>
                                    <ClientSideEvents FilesUploadComplete="function(s,e){ASPxCallback1.PerformCallback();}" TextChanged="function(s, e) {
                                                   btAdicionarAnexo.SetEnabled(true);
                                               }" />
                                    <AdvancedModeSettings>
                                        <FileListItemStyle CssClass="pending dxucFileListItem_DevEx">
                                        </FileListItemStyle>
                                    </AdvancedModeSettings>
                                </dx:ASPxUploadControl>
                                <br />
                                <div align="center">
                                    <dx:ASPxButton ID="btAdicionarAnexo" runat="server" AutoPostBack="False" ClientInstanceName="btAdicionarAnexo" EnableTheming="True" RenderMode="Link" Text="Adicionar anexo" Theme="Office2010Blue" Width="162px">
                                        <ClientSideEvents Click="function(s,e){
                    if (ucAnexo.GetText() == '') {
                        MostrarAvisoPopup('Nenhum arquivo para enviar!');
                        return;
                    }
                    ucAnexo.Upload();
                    }" />
                                    </dx:ASPxButton>
                                </div>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                    <dx:ASPxCallbackPanel ID="cbpEnviado" OnInit="cbpEnviado_Init" Theme="Office2010Blue" runat="server" ClientInstanceName="cbpEnviado" Width="200px">
                        <PanelCollection>
                            <dx:PanelContent>
                                <div align="center">
                                    <dx:ASPxLabel ID="lbDataEnvio" runat="server" Theme="Office2010Blue" Text="Enviado em:"></dx:ASPxLabel>
                                </div>
                                <table style="margin-top: 5px; width: 100%">
                                    <tr>
                                        <td align="left">
                                            <dx:ASPxButton ID="btnVisualizarArq" AutoPostBack="false" RenderMode="Link" Theme="Office2010Blue" runat="server" Text="Visualizar arquivo"></dx:ASPxButton>
                                        </td>
                                        <td>
                                            <div style="margin-left: 30px" align="right">
                                                <dx:ASPxButton ID="btnReenviar" AutoPostBack="false" RenderMode="Link" Theme="Office2010Blue" runat="server" Text="Reenviar arquivo"></dx:ASPxButton>
<%--                                                <dx:ASPxCallback ID="cbReenviar" OnCallback="cbReenviar_Callback" ClientInstanceName="cbReenviar" runat="server"></dx:ASPxCallback>--%>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                </DataItemTemplate>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data de envio" FieldName="DATA_ENVIO" Visible="False" VisibleIndex="4">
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
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
    </dx:ASPxGridView>
    <br />
    <dx:ASPxButton ID="btnSolicitar" runat="server" Text="Solicitar Análise de Documentos"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="250px"
        ClientInstanceName="btnSolicitar" OnClick="btnSolicitar_Click" OnLoad="btnSolicitar_Load">
<%--        <ClientSideEvents Click="function(s, e) { 
btnSolicitar.SetEnabled(false);
MostrarFLoadingPanel('Carregando, por favor aguarde...'); 

}" />--%>
    </dx:ASPxButton>
    <dx:ASPxCallback ID="cbSolicitarAnalise" runat="server" ClientInstanceName="cbSolicitarAnalise"
        OnCallback="cbSolicitarAnalise_Callback">
        <ClientSideEvents CallbackComplete="function(s, e) {
	gvDocumentos.PerformCallback();
	btnSolicitar.SetEnabled(false);
	lbEmAnalise.SetVisible(true);
}" />
    </dx:ASPxCallback>
    <cc1:FSqlDataSource ID="FSqlDataSource1" runat="server">
    </cc1:FSqlDataSource>
    <dx:ASPxLoadingPanel ID="loadSolicita" runat="server" ClientInstanceName="loadSolicita"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        HorizontalAlign="Center" ImageSpacing="5px" Modal="True" VerticalAlign="Middle">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
    <dx:ASPxPopupControl ID="popupEnviaOutro" runat="server" Theme="Office2010Blue" Width="400px" HeaderText="Adicionar documento" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ClientInstanceName="popupEnviaOutro">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table style="width: 100%">
                    <tr>
                        <td style="width: 40px">
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Documento:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbNomeDoc" runat="server" Theme="Office2010Blue" Width="100%">
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <dx:ASPxUploadControl ID="upItem" runat="server" Width="100%" Theme="Office2010Blue">
                                <ValidationSettings AllowedFileExtensions=".pdf" MaxFileSize="5242880" MaxFileSizeErrorText="Arquivo inválido! Tamanho máximo de arquivo é de 5 mb!" />
                            </dx:ASPxUploadControl>
                        </td>
                    </tr>
                </table>
                <div align="center">
                    <dx:ASPxButton ID="btnAddOutros" runat="server" AutoPostBack="False" Text="Adicionar" Theme="Office2010Blue" OnClick="btnAddOutros_Click">
                    </dx:ASPxButton>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <br />
    <uc1:PopupEnvioArquivos ID="PopupEnvioArquivos1" runat="server" />
    <dx:ASPxHiddenField ClientInstanceName="idHidden" ID="idHidden" runat="server">
    </dx:ASPxHiddenField>
    <dx:ASPxHiddenField ID="idHiddenExpanded" runat="server" ClientInstanceName="idHiddenExpanded">
    </dx:ASPxHiddenField>
    <dx:ASPxCallback ID="ASPxCallback1" runat="server" ClientInstanceName="ASPxCallback1" OnCallback="ASPxCallback1_Callback">
        <ClientSideEvents CallbackComplete="function(s,e){gvDocumentos.PerformCallback();EsconderFLoadingPanel();btnSolicitar.SetEnabled(true);}" />
    </dx:ASPxCallback>
    <dx:ASPxPopupControl ID="popupArqAnt" runat="server" ClientInstanceName="popupArqAnt"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        EnableHotTrack="False" HeaderText="Arquivos enviados anteriormente" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gvEnviosAnt" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Width="100%" ClientInstanceName="gvEnviosAnt" OnCustomCallback="gvEnviosAnt_CustomCallback"
                    AutoGenerateColumns="False" KeyFieldName="Id" OnCustomButtonCallback="gvEnviosAnt_CustomButtonCallback"
                    OnCustomUnboundColumnData="gvEnviosAnt_CustomUnboundColumnData">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Pessoa" FieldName="Pessoa" UnboundType="String"
                            VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataCheckColumn Caption="Deferido" FieldName="Deferido" VisibleIndex="2"
                            Width="60px">
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição Indeferimento" FieldName="Descricao_deferido"
                            VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Dt. Deferimento" FieldName="Data_deferimento"
                            VisibleIndex="4" Width="110px">
                            <PropertiesDateEdit DisplayFormatString="" Spacing="0">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn Caption="Dt. Envio" FieldName="Data_recebimento" VisibleIndex="5"
                            Width="80px">
                            <PropertiesDateEdit DisplayFormatString="" Spacing="0">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewCommandColumn VisibleIndex="0" Width="120px" ShowClearFilterButton="True">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton ID="visualizarArquivo" Text="Visualizar arquivo">
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsBehavior ColumnResizeMode="NextColumn" />
                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanelOnStatusBar>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </Images>
                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </ImagesFilterControl>
                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
</asp:Content>
