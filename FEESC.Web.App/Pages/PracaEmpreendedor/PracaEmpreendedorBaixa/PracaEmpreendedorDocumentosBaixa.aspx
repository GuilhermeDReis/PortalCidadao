<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedorDocumentosBaixa.aspx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.PracaEmpreendedorDocumentosBaixa" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <script type="text/javascript">
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">

    <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" Height="50px" Width="800px" Theme="MetropolisBlue" HeaderText="Praça do Empreendedor - Envio de Documentos">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxTrackBar ID="ASPxTrackBar1" runat="server" Step="1" Theme="Moderno" EnableTheming="True" LargeTickEndValue="3" MaxValue="3" PositionEnd="3" Width="100%" AllowMouseWheel="False" DragHandleToolTip="Estágio" LargeTickInterval="1" ReadOnly="True" ScaleLabelHighlightMode="HandlePosition" ScalePosition="RightOrBottom" ShowChangeButtons="False" SmallTickFrequency="2">
                    <Items>
                        <dx:TrackBarItem Text="Aguardando envio <br>de documentos" ToolTip="Aguardando envio de documentos" Value="1" />
                        <dx:TrackBarItem Text="Aguardando análise <br>de documentos" ToolTip="Aguardando análise de documentos" Value="2" />
                        <dx:TrackBarItem Text="Aguardando retificação <br>de documentos" ToolTip="Aguardando retificação de documentos" Value="3" />
                        <dx:TrackBarItem Text="Empreendimento Inscrito" ToolTip="Empreendimento Inscrito" Value="4" />
                        <dx:TrackBarItem Text="Cancelado" ToolTip="Cancelado" Value="5" />
                        <dx:TrackBarItem Text="Salvo como Rascunho" ToolTip="Salvo como Rascunho" Value="6" />
                        <dx:TrackBarItem Text="Aguardando análise" ToolTip="Aguardando análise" Value="7" />
                        <dx:TrackBarItem Text="Processo concluído" ToolTip="Processo concluído" Value="8" />
                    </Items>
                </dx:ASPxTrackBar>

                <br />
                <br />
                <br />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>

    <br />
    <dx:ASPxRoundPanel ClientVisible="false" ID="rpParecer" HeaderText="Parecer" runat="server" Width="800px" Theme="MetropolisBlue" BackColor="#FDD156" ShowHeader="False">
        <HeaderStyle Font-Size="Large" BackColor="#F5D36E" ForeColor="Black" />
        <PanelCollection>
            <dx:PanelContent runat="server">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="&lt;b&gt;Atenção!&lt;/b&gt; Um ou mais documentos enviados juntos a este BICIM foram indeferidos ou é necessário o envio de mais documentos. &lt;br/&gt; Veja abaixo o parecer dados pela Praça do Empreendedor:" EncodeHtml="False">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="labelParecer" runat="server" Text="">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                </table>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>

    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="800px" HeaderText="Documentos para baixa" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <table style="width: 100%">

                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Documentos necessários para envio: " Font-Bold="False" Font-Size="10pt" Theme="MetropolisBlue" ForeColor="#666666">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding-left: 7px">
                            <dx:ASPxLabel ID="lbldocInativacao" runat="server" Text="- Documentos que comprovam a inatividade da empresa" Font-Bold="False" Font-Size="10pt" Theme="MetropolisBlue" ForeColor="#666666">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding-left: 7px">
                            <dx:ASPxLabel ID="lbldeclImposto" runat="server" Text="- Declaração de imposto de renda" Font-Bold="False" Font-Size="10pt" Theme="MetropolisBlue" ForeColor="#666666">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding-left: 7px">
                            <dx:ASPxLabel ID="lblBICIM" runat="server" Text="- BICIM Assinado" Font-Bold="False" Font-Size="10pt" Theme="MetropolisBlue" ForeColor="#666666">
                            </dx:ASPxLabel>
                            <br />
                            <br />
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <dx:ASPxButton ID="btDownloadRelatorio" AutoPostBack="false" runat="server" Text="Baixe aqui o BICIM para assinar" RenderMode="Link" Font-Size="X-Small" Font-Underline="True" ForeColor="Blue"></dx:ASPxButton>
                            <br />

                        </td>
                    </tr>

                    <tr>
                        <td>
                            <dx:ASPxButton ID="btMulta" AutoPostBack="false" runat="server" Text="Download Boleto Multa" RenderMode="Link" Font-Size="X-Small" Font-Underline="True" ForeColor="Blue"></dx:ASPxButton>
                            <br />

                        </td>
                    </tr>

                    <tr>
                        <td>
                            <dx:ASPxButton ID="btTaxasDiversas" AutoPostBack="false" runat="server" Text="Download Boleto Taxa" RenderMode="Link" Font-Size="X-Small" Font-Underline="True" ForeColor="Blue"></dx:ASPxButton>
                            <br />
                        </td>
                    </tr>


                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Clique no botão &lt;i&gt;Selecionar documentos&lt;/i&gt; para procurar os arquivos necessários para enviar" Font-Bold="True" Theme="MetropolisBlue" Font-Size="10pt" EncodeHtml="False">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxUploadControl ID="uploadControlDocumentos" ClientInstanceName="uploadControlDocumentos" runat="server" UploadMode="Advanced" Width="400px" Theme="MetropolisBlue" OnFileUploadComplete="uploadControlDocumentos_FileUploadComplete" ShowTextBox="False">
                                <ClientSideEvents FilesUploadComplete="function(s, e) { callbackPanelDocumentos.PerformCallback(); }" />
                                <ValidationSettings AllowedFileExtensions=".docx,.doc,.pdf">
                                </ValidationSettings>
                                <AddButton Text="Adicionar mais um documento">
                                </AddButton>
                                <BrowseButton Text="Selecionar documentos">
                                </BrowseButton>
                                <RemoveButton Text="Remover">
                                </RemoveButton>
                                <UploadButton Text="Anexar">
                                </UploadButton>
                                <CancelButton Text="Cancelar">
                                </CancelButton>
                                <AdvancedModeSettings EnableFileList="True" EnableMultiSelect="True" EnableDragAndDrop="true" DropZoneText="Arraste arquivos aqui">
                                </AdvancedModeSettings>
                            </dx:ASPxUploadControl>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div align="right">
                                <dx:ASPxButton ID="btEnviarDocumentos" runat="server" Text="Enviar documentos" Theme="MetropolisBlue" Height="25px" Width="150px" AutoPostBack="false">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 if (uploadControlDocumentos.GetText() != '') {
                                                                     loadPanelCarregAnalise.Show();
                                                                     uploadControlDocumentos.Upload();
                                                                 } else {
                                                                     MostrarAvisoPopupBarra('Selecione pelo menos um arquivo para enviar', '#2660FF', 'white', 2300)
                                                                 }
                                                             }" />
                                    <Image IconID="actions_apply_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>

    <dx:ASPxPopupControl ID="popupObservacoesDocumentos" ClientInstanceName="popupObservacoesDocumentos" runat="server" HeaderText="Documentos" Theme="MetropolisBlue"
        Width="750px" Height="500px" PopupHorizontalOffset="10" PopupVerticalOffset="10" AllowDragging="true"
        PopupHorizontalAlign="WindowCenter" howMaximizeButton="True" ShowCollapseButton="True" ScrollBars="Vertical" PopupVerticalAlign="WindowCenter" CloseAction="CloseButton" Modal="True">
        <ClientSideEvents Closing="function(s, e) { callbackLimparDocumentos.PerformCallback(); }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Favor escrever uma observação para cada documento. &lt;b&gt;(Não obrigatório)&lt;/b&gt;" EncodeHtml="False" Font-Size="11pt" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            FAZERR RETORNO
                            <dx:ASPxCallbackPanel ID="callbackPanelDocumentos" Theme="MetropolisBlue" ClientInstanceName="callbackPanelDocumentos" runat="server" Width="100%" OnCallback="callbackPanelDocumentos_Callback">
                                <ClientSideEvents EndCallback="function(s, e) { popupObservacoesDocumentos.Show(); loadPanelCarregAnalise.Hide(); }"  />
                                <PanelCollection>
                                    <dx:PanelContent>
                                        <dx:ASPxHiddenField ID="hiddenFieldMemoObservacoes" ClientInstanceName="hiddenFieldMemoObservacoes" runat="server"></dx:ASPxHiddenField>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxCallbackPanel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div align="center">
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxButton ID="btCancelar" runat="server" Text="Cancelar" Theme="MetropolisBlue" Height="25px" Width="100px" AutoPostBack="false">
                                                <ClientSideEvents Click="function(s, e) { popupObservacoesDocumentos.Hide(); }" />
                                                <Image IconID="actions_cancel_16x16">
                                                </Image>
                                            </dx:ASPxButton>
                                        </td>
                                        <td>
                                            <dx:ASPxButton ID="btnEnviarParaAnalise" ClientInstanceName="btnEnviarParaAnalise" runat="server" Text="Enviar para análise" AutoPostBack="false" ValidationGroup="docUpload" Theme="MetropolisBlue" Height="25px" Width="150px">
                                                <ClientSideEvents Click="function(s, e) {
	                                                                        if (ASPxClientEdit.ValidateGroup('docUpload')){
		                                                                        var idsAspxMemo = hiddenFieldMemoObservacoes.Get('ids').split('|');
		                                                                        var idsAspxCombos = hiddenFieldMemoObservacoes.Get('idsCombos').split('|');
		                                                                        var textosAspxMemo = '';
		                                                                        for (var i = 0; i < idsAspxMemo.length; i++) {
			                                                                        textosAspxMemo += idsAspxMemo[i] + ',' + eval(idsAspxMemo[i] + '.GetText()') + ',' + eval(idsAspxCombos[i] + '.GetValue()') + '|';                                                                            
		                                                                        }
		                                                                        loadPanelCarregAnalise.Show();
		                                                                        callbackEnviarParaAnalise.PerformCallback(textosAspxMemo);
	                                                                        }else{
                                                                                MostrarAvisoPopupBarra('Selecione o Tipo do Documento!', '#FF6347', 'white', 5000);
                                                                            }
                                                                        }" />
                                                <Image IconID="actions_apply_16x16">
                                                </Image>
                                            </dx:ASPxButton>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                </table>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxLoadingPanel ID="loadPanelCarregAnalise" Theme="MetropolisBlue" ClientInstanceName="loadPanelCarregAnalise" Modal="true" Text="Carregando, por favor aguarde..." runat="server"></dx:ASPxLoadingPanel>
    <dx:ASPxCallback ID="callbackEnviarParaAnalise" ClientInstanceName="callbackEnviarParaAnalise" runat="server" OnCallback="callbackEnviarParaAnalise_Callback">
        <ClientSideEvents CallbackComplete="function(s, e) {
                                                if (e.result != null && e.result != '') {
                                                    popupObservacoesDocumentos.Hide();
                                                    loadPanelCarregAnalise.Hide();
                                                    ApresentarMensagemPopup(e.result, 'Erro', 500, 'erro');
                                                } else {
                                                    location.href = '../PracaEmpreendedorConsulta.aspx';
                                                }
                                            }" />
    </dx:ASPxCallback>
    <dx:ASPxCallback ID="callbackLimparDocumentos" ClientInstanceName="callbackLimparDocumentos" runat="server" OnCallback="callbackLimparDocumentos_Callback">
        <ClientSideEvents BeginCallback="function(s, e) { loadPanelCarregAnalise.Show(); }" EndCallback="function(s, e) { loadPanelCarregAnalise.Hide(); }" />
    </dx:ASPxCallback>
</asp:Content>
