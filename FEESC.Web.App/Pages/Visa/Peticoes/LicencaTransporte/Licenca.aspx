<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Licenca.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte.Licenca" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx1" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Src="~/Pages/Visa/Peticoes/AlvaraSanitario/UserControls/AndamentoProcessoVisa.ascx" TagPrefix="uc1" TagName="AndamentoProcessoVisa" %>

<%--<%@ Register Src="../../UserControls/UcLogProcesso.ascx" TagName="uclogprocesso" TagPrefix="uc2" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <script type="text/javascript">
        function OnPCInit() {
            AdjustPCSize();
        }


        function VisualizarAndamentosDoProcessoNaVisa(idProcesso) {
            cbpProcVisa.PerformCallback(idProcesso);
        }

        function AdjustPCSize() {
            var width = _aspxGetDocumentWidth() * 0.9;
            var height = _aspxGetDocumentHeight() * 0.9;
            if (popupHistProc.IsVisible())
                popupHistProc.SetWidth(width);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="padding-left: 220px; padding-right: 15px;">
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Size="Large" ForeColor="#0066FF"
            Text="Licença de Transporte Atuais">
        </dx:ASPxLabel>
        <br />
        <br />
        <div id="info-text" class="grid-texto">
            <dx:ASPxLabel ID="lbTextAvisio0" runat="server" Text="Abaixo são listadas suas licenças de transporte atuais. Fique atento a data de vencimento da licença. É permitida a solicitação de revalidação da licença com até 90(noventa) dias de antecedência, para peticionar uma nova licença, " Theme="Office2010Blue">
            </dx:ASPxLabel>
            &nbsp;<dx:ASPxHyperLink ID="ASPxHyperLink3" runat="server" Text="Clique aqui" NavigateUrl="~/Pages/Visa/Peticoes/LicencaTransporte/LicencaTransporteSelecao.aspx">
               
            </dx:ASPxHyperLink>
            <br />
            <br />
            <%--<dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Para adicionar uma licença de transporte já existente válida, " Theme="Office2010Blue">
            </dx:ASPxLabel>--%>
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Para adicionar uma licença de transporte que não aparece na relação, " Theme="Office2010Blue">
            </dx:ASPxLabel>
            <dx:ASPxHyperLink ID="ASPxHyperLink7" runat="server" NavigateUrl="LicencaSelecao.aspx?mostrarTodos=true" Text="Clique aqui" />
            <br />
           <%-- <dx:ASPxCallback ID="cbNovaLicenca" runat="server" ClientInstanceName="cbNovaLicenca">
            </dx:ASPxCallback>--%>
            <br />
            <dx:ASPxGridView ID="gridPrincipal" ClientInstanceName="gridPrincipal" runat="server" Theme="Office2010Blue" Width="100%" AutoGenerateColumns="False" DataSourceID="ObjectDataSource1" Style="margin-bottom: 3px" KeyFieldName="Id" OnCustomUnboundColumnData="gridPrincipal_CustomUnboundColumnData">
                <ClientSideEvents DetailRowExpanding="function(s, e) {
	hfLicenca.Set('visibleIndex', e.visibleIndex);
}" />
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="RazaoSocial" VisibleIndex="8" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Ativo" VisibleIndex="12" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="NumeroLicencaAno" VisibleIndex="1" Caption="Número da licença" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn FieldName="DocumentacaoEntregue" VisibleIndex="13" Visible="False">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataDateColumn FieldName="DataValidade" VisibleIndex="4" Caption="Data de Validade">
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataDateColumn FieldName="DataPeticao" VisibleIndex="9" Caption="Data de Petição" Visible="False">
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataTextColumn FieldName="Placa" VisibleIndex="5">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Modelo" VisibleIndex="14" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="NomeProprietario" VisibleIndex="15" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Exercicio" VisibleIndex="7" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataDateColumn FieldName="DataEmissao" VisibleIndex="3" Caption="Data de Emissão">
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataTextColumn FieldName="Renavam" VisibleIndex="16" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="NumeroLicencaAno" ReadOnly="True" VisibleIndex="17" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="EhCovs" VisibleIndex="18" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="19" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="StatusLicenca" VisibleIndex="6" Name="Status" UnboundType="String" Caption="Situação">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Processo" VisibleIndex="0" Name="Processo">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Processo.Id" Visible="False" VisibleIndex="20">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Tipo" FieldName="Tipo" UnboundType="String" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                <Templates>
                    <DetailRow>
                        <dx:ASPxLabel ID="lbProprietario" runat="server" Theme="Office2010Blue" OnInit="lbProprietario_Init">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxLabel ID="lbModelo" runat="server" Theme="Office2010Blue" OnInit="lbModelo_Init">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxLabel ID="lbRenavam" runat="server" Theme="Office2010Blue" OnInit="lbRenavam_Init">
                        </dx:ASPxLabel>
                        <br />
                        <br />
                        <span class="grid-texto">
                            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Esta licença autoriza a execução das seguintes atividades:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </span>
                        <dx:ASPxGridView ID="ASPxGridView2" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" KeyFieldName="Id" OnBeforePerformDataSelect="ASPxGridView2_BeforePerformDataSelect"
                            Width="100%">
                            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
                                <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" VisibleIndex="0">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                            <SettingsPager Mode="ShowAllRecords" />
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
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Font-Bold="True" Text="Ações disponíveis para esta licença:" Theme="Office2010Blue">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxHyperLink ID="hlEnvioArq" runat="server" Text="Enviar Arquivo" OnInit="hlEnvioArq_Init" Theme="Office2010Blue" NavigateUrl="~/Pages/Visa/Peticoes/AlvaraSanitario/EnvioArquivo.aspx">
                            <ClientSideEvents Click="function(s, e) {
	cbAcoesLicenca.PerformCallback('Envio');
}" />
                        </dx:ASPxHyperLink>
                        <br />
                        <dx:ASPxHyperLink ID="ASPxHyperLink2" runat="server" Text="Formulário Petição" Theme="Office2010Blue" OnInit="ASPxHyperLink2_Init">
                            <ClientSideEvents Click="function(s, e) {
	cbAcoesLicenca.PerformCallback('Formulario');
}" />
                        </dx:ASPxHyperLink>
                        <br />
                        <dx1:ASPxHyperLink ID="lkSegundaVia" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" Text="Solicitar Segunda Via" OnInit="lkSegundaVia_Init">
                            <DisabledStyle Font-Underline="False">
                            </DisabledStyle>
                        </dx1:ASPxHyperLink>
                        <br />
                        <dx:ASPxHyperLink ID="hlRevalidarLicen" runat="server" Text="Revalidar" Theme="Office2010Blue" NavigateUrl="~/Pages/Visa/Peticoes/LicencaTransporte/RevalidarLicenca.aspx" OnInit="hlRevalidarLicen_Init" />
                        <br />
                        <dx:ASPxHyperLink ID="ASPxHyperLink6" runat="server" Text="Baixar" Theme="Office2010Blue" OnInit="ASPxHyperLink6_Init" />

                        <%--LINK RETIRADO DE ACORDO COM O CHAMADO 885--%>
                        <%--<br />
                        <dx1:ASPxHyperLink ID="lkVisualizarBaixaTec0" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" Text="Visualizar Histórico do Processo">
                            <ClientSideEvents Click="function(s, e) {
	gvHistProc.PerformCallback();
	popupHistProc.Show();
}" />
                            <DisabledStyle Font-Underline="False">
                            </DisabledStyle>
                        </dx1:ASPxHyperLink>--%>
                        <br />
                        <dx1:ASPxButton ID="ASPxButton1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" OnClick="ASPxButton1_Click" RenderMode="Link" Text="Imprimir Resumo" Theme="Office2010Blue">
                        </dx1:ASPxButton>
                        <br />
                        <dx1:ASPxButton ID="btVisualizarAndamento" runat="server" AutoPostBack="false" RenderMode="Link" Text="Visualizar andamento do processo na VISA">
                            <ClientSideEvents Click="function(s, e) {
                                                                 MostrarFLoadingPanel();
                                                                 gridPrincipal.GetRowValues(hfLicenca.Get('visibleIndex'), 'Processo.Id', VisualizarAndamentosDoProcessoNaVisa);
                                                             }" />
                        </dx1:ASPxButton>
                        <br />
                        <dx:ASPxCallback ID="cbAcoesLicenca" runat="server" ClientInstanceName="cbAcoesLicenca">
                        </dx:ASPxCallback>
                    </DetailRow>
                </Templates>
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OnSelecting="ObjectDataSource1_Selecting" SelectMethod="GetListaLicencaAtuaisPorIdPessoa" TypeName="FEESC.Model.BLL.Visa.LicencaTransporteBLL">
                <SelectParameters>
                    <asp:Parameter Name="idPessoa" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <dx:ASPxHiddenField ID="hfLicenca" runat="server" ClientInstanceName="hfLicenca">
            </dx:ASPxHiddenField>
            <dx:ASPxPopupControl ID="popupHistProc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Width="1000px" ClientInstanceName="popupHistProc" HeaderText="Histórico do Processo"
                Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="Office2010Blue" ShowPageScrollbarWhenModal="True">
                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                </LoadingPanelImage>
                <ContentCollection>
                    <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server">
                        <dx:ASPxGridView runat="server" ClientInstanceName="gvHistProc" KeyFieldName="SEQUENCIA" AutoGenerateColumns="False" DataSourceID="FSqlDataSource2" Theme="Office2010Blue" Width="100%" EnableTheming="True" ID="gvHistProc" OnCustomCallback="gvHistProc_CustomCallback" SettingsBehavior-ColumnResizeMode="NextColumn">
                            <ClientSideEvents EndCallback="function(s, e) {
	  popupHistProc.UpdatePosition();
}"></ClientSideEvents>
                            <Columns>
                                <dx:GridViewDataTextColumn FieldName="ID_PROCESSO" Visible="False" VisibleIndex="0">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="DESPACHO" Caption="Observa&#231;&#227;o" VisibleIndex="2" Visible="False">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="SEQUENCIA" ShowInCustomizationForm="False" VisibleIndex="3" Caption="Sequência">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataDateColumn FieldName="DATA" Caption="Data" VisibleIndex="4">
                                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn Caption="Departamento de origem" FieldName="NOME_DEPARTAMENTO_ORIGEM" VisibleIndex="5">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Departamento de destino" FieldName="NOME_DEPARTAMENTO_DESTINO" VisibleIndex="6">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Situação" FieldName="SITUACAO" VisibleIndex="7">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Prazo" FieldName="PRAZO" VisibleIndex="10">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Despacho" FieldName="DESPACHO" VisibleIndex="13">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Horário" FieldName="HORARIO" VisibleIndex="16">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataDateColumn Caption="Data de recebimento" FieldName="DATA_RECEBIMENTO" VisibleIndex="9">
                                    <PropertiesDateEdit DisplayFormatString="">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataDateColumn Caption="Final do prazo" FieldName="FINAL_PRAZO" VisibleIndex="12">
                                    <PropertiesDateEdit DisplayFormatString="">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataDateColumn Caption="Data de Encerramento" FieldName="ENCERRAMENTO" VisibleIndex="15">
                                    <PropertiesDateEdit DisplayFormatString="">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                                <%--                            <dx:GridViewDataTextColumn Caption="Data de suspenção" FieldName="DATA_SUSPENCAO" VisibleIndex="17">
                            </dx:GridViewDataTextColumn>--%>
                            </Columns>
                        </dx:ASPxGridView>
                        <cc1:FSqlDataSource ID="FSqlDataSource2" runat="server" NomeConexao="Aquarium" ProviderName="System.Data.OracleClient">
                        </cc1:FSqlDataSource>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <LoadingPanelStyle ImageSpacing="5px">
                </LoadingPanelStyle>
            </dx:ASPxPopupControl>
            <%--<dx:ASPxPopupControl ID="popupAndamentoProcessoVisa" ShowHeader="true" HeaderText="Andamentos do processo" Theme="Office2010Blue" Width="1000px" ClientInstanceName="popupAndamentoProcessoVisa" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server" Height="400px" MaxHeight="400px" ScrollBars="Auto">
                <ContentCollection>
                    <dx:PopupControlContentControl>
                        <uc2:uclogprocesso runat="server" ID="UcLogProcesso" />
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxPopupControl>--%>
            <uc1:AndamentoProcessoVisa runat="server" ID="AndamentoProcessoVisa" />
        </div>
    </div>
</asp:Content>
