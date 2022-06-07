<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LiberarNovaConsulta.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControls.LiberarNovaConsulta" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>






<script type="text/javascript">
    var idArquivoUpload = 0;
    var statusConsulta = -1;
    // -1 (Nenhuma verificada)
    // 0  (Não encontrada)
    // 1  (Não está com a situação Adequada/Aguardando Pagamento)
    // 2  (Encontrada)
    function VerificaSeEhNumero(n) {
        return !isNaN(parseFloat(n)) && isFinite(n);
    }
</script>
<dx:ASPxPopupControl ID="popupLiberarConsulta" ClientInstanceName="popupLiberarConsulta" runat="server" HeaderText="Liberar consulta" Theme="MetropolisBlue" Width="830px" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="True">
    <ClientSideEvents PopUp="function(s, e) {
                                 if (tbxNumConsulta.GetText() != '') {
                                     tbxNumConsulta.SetText('');    
                                     callbackPanelNumConsulta.PerformCallback();
                                 }
                                 memoMotivoLiberacao.SetText('');
                             }" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxPanel ID="panelLiberarConsulta" DefaultButton="btLiberar" runat="server" Width="100%">
                <PanelCollection>
                    <dx:PanelContent>
                        <dx:ASPxCallbackPanel ID="callbackPanelNumConsulta" ClientInstanceName="callbackPanelNumConsulta" runat="server" Width="100%" OnCallback="callbackPanelNumConsulta_Callback" ShowLoadingPanel="False" ShowLoadingPanelImage="False">
                            <ClientSideEvents BeginCallback="function(s, e) {
                                                                 loadLibConsulta.SetText('Verificando consulta');
                                                                 loadLibConsulta.Show();
                                                             }"
                                EndCallback="function(s, e) {
                                                 statusConsulta = s.cpStatusConsulta;
                                                 loadLibConsulta.Hide();
                                             }"
                                CallbackError="function(s, e) {loadLibConsulta.Hide();}" />
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <table style="width: 100%">
                                        <tr>
                                            <td style="width: 170px">
                                                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Número da consulta" Font-Bold="True" Font-Size="Medium" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td style="width: 190px">
                                                <dx:ASPxTextBox ID="tbxNumConsulta" ClientInstanceName="tbxNumConsulta" runat="server" Width="190px" Theme="MetropolisBlue" NullText="Informe o número da consulta">
                                                    <ClientSideEvents LostFocus="function(s, e) {
                                                                                     callbackPanelNumConsulta.PerformCallback();
                                                                                 }" />
                                                    <NullTextStyle ForeColor="#999999">
                                                    </NullTextStyle>
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td>
                                                <table style="width: 100%">
                                                    <tr>
                                                        <td style="width: 16px">
                                                            <dx:ASPxImage ID="imgStatusConsulta" runat="server">
                                                                <EmptyImage IconID="actions_remove_16x16">
                                                                </EmptyImage>
                                                            </dx:ASPxImage>
                                                        </td>
                                                        <td>
                                                            <dx:ASPxLabel ID="lblStatusConsulta" runat="server" Text="Nenhuma consulta verificada" Theme="MetropolisBlue">
                                                            </dx:ASPxLabel>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxCallbackPanel>
                        <table style="width: 100%">
                            <tr>
                                <td style="width: 170px">
                                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Anexo" Font-Bold="True" Font-Size="Medium" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxUploadControl ID="uploadControlAnexo" ClientInstanceName="uploadControlAnexo" runat="server" UploadMode="Standard" Width="100%" Theme="MetropolisBlue" OnFileUploadComplete="uploadControlAnexo_FileUploadComplete">
                                        <ClientSideEvents FileUploadComplete="function(s, e) {
                                                                                  if (VerificaSeEhNumero(e.callbackData)) {
                                                                                      idArquivoUpload = e.callbackData;
                                                                                  } else {
                                                                                      loadLibConsulta.Hide(); 
                                                                                      popupLiberarConsulta.Hide();
                                                                                      MostrarAvisoPopup(e.callbackData);
                                                                                  }
                                                                              }"
                                            FilesUploadComplete="function(s, e) {
                                                                     if (idArquivoUpload != 0)
                                                                         callbackLiberarConsulta.PerformCallback(idArquivoUpload);
                                                                 }" />
                                    </dx:ASPxUploadControl>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Motivo da liberação" Font-Bold="True" Font-Size="Medium" Theme="MetropolisBlue"></dx:ASPxLabel>
                                    <dx:ASPxMemo ID="memoMotivoLiberacao" ClientInstanceName="memoMotivoLiberacao" runat="server" Height="80px" Width="100%" Theme="MetropolisBlue">
                                        <ValidationSettings Display="Dynamic" ValidationGroup="gpLiberarConsulta">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxMemo>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <div align="center">
                                        <dx:ASPxButton ID="btCancelar" runat="server" Text="Cancelar" Theme="MetropolisBlue" RenderMode="Link" Width="120px" AutoPostBack="false">
                                            <ClientSideEvents Click="function(s, e) {popupLiberarConsulta.Hide();}" />
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="btLiberar" runat="server" Text="Liberar" Theme="MetropolisBlue" Width="120px" AutoPostBack="false">
                                            <ClientSideEvents Click="function(s, e) {
                                                                         if (statusConsulta == -1)
                                                                             MostrarAvisoPopup('Favor informar uma consulta');
                                                                         else if (statusConsulta == 0)
                                                                             MostrarAvisoPopup('A consulta informada não foi encontrada');
                                                                         else if (statusConsulta == 1)
                                                                             MostrarAvisoPopup('A consulta informada não está com a situação Adequada/Aguardando Pagamento');
                                                                         else if (uploadControlAnexo.GetText() == '')
                                                                             MostrarAvisoPopup('Favor anexar um arquivo');
                                                                         else if (statusConsulta == 2 && ASPxClientEdit.ValidateGroup('gpLiberarConsulta')) {
                                                                             loadLibConsulta.SetText('Liberando consulta para BICIM');
                                                                             loadLibConsulta.Show();
                                                                             uploadControlAnexo.Upload();
                                                                         }
                                                                     }" />
                                            <Image IconID="content_checkbox_16x16">
                                            </Image>
                                        </dx:ASPxButton>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxCallback ID="callbackLiberarConsulta" ClientInstanceName="callbackLiberarConsulta" runat="server" OnCallback="callbackLiberarConsulta_Callback">
    <ClientSideEvents CallbackComplete="function(s, e) {
                              gridConsultas.Refresh();
                              loadLibConsulta.Hide();
                              popupLiberarConsulta.Hide();
                              MostrarAvisoPopup(e.result);
                          }"
        EndCallback="function(s, e) {loadLibConsulta.Hide();}"
        CallbackError="function(s, e) {loadLibConsulta.Hide();}" />
</dx:ASPxCallback>
<dx:ASPxLoadingPanel ID="loadLibConsulta" ClientInstanceName="loadLibConsulta" Modal="true" runat="server" Theme="MetropolisBlue"></dx:ASPxLoadingPanel>
