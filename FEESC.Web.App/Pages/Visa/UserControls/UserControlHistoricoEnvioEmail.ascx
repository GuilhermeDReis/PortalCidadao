<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UserControlHistoricoEnvioEmail.ascx.cs" Inherits="FEESC.Web.App.Pages.Visa.UserControls.UserControlHistoricoEnvioEmail" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<script type="text/javascript">
    function AbrirHistoricoDeEnvioDeEmailPorIdProcesso(idProcesso) {
        callbackPanelHistoricoEnvioEmail.PerformCallback(idProcesso);
    }

    function VisualizarEmailPorIdEmail(idEmail) {
        callbackPanelVisualizarEmail.PerformCallback(idEmail);
    }
</script>

<dx:ASPxCallbackPanel ID="callbackPanelHistoricoEnvioEmail" ClientInstanceName="callbackPanelHistoricoEnvioEmail" runat="server" SettingsLoadingPanel-Enabled="false" OnCallback="callbackPanelHistoricoEnvioEmail_Callback">
    <SettingsLoadingPanel Enabled="False"></SettingsLoadingPanel>

    <ClientSideEvents EndCallback="function(s, e) { popupHistoricoEnvioEmail.Show(); EsconderFLoadingPanel(); }" />
    <PanelCollection>
        <dx:PanelContent>
            <dx:ASPxPopupControl ID="popupHistoricoEnvioEmail" HeaderText="Histórico de envio de email" ClientInstanceName="popupHistoricoEnvioEmail" runat="server" Width="1000px" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="Office2010Blue" Modal="true">
                <ContentCollection>
                    <dx:PopupControlContentControl>
                        <dx:ASPxGridView ID="gridHistoricoEnvioEmail" ClientInstanceName="gridHistoricoEnvioEmail" runat="server" Theme="Office2010Blue" Width="100%" AutoGenerateColumns="False" KeyFieldName="Id">
                            <ClientSideEvents CustomButtonClick="function(s, e) {
                                                                     if (e.buttonID == 'visualizar_email') {
                                                                         MostrarFLoadingPanel();
                                                                         gridHistoricoEnvioEmail.GetRowValues(e.visibleIndex, 'Id', VisualizarEmailPorIdEmail);
                                                                     }
                                                                 }" />
                            <Columns>
                                <dx:GridViewCommandColumn Caption="#" ShowInCustomizationForm="True" VisibleIndex="0" Width="100px">
                                    <CustomButtons>
                                        <dx:GridViewCommandColumnCustomButton ID="visualizar_email" Text="Visualizar e-mail">
                                        </dx:GridViewCommandColumnCustomButton>
                                    </CustomButtons>
                                </dx:GridViewCommandColumn>
                                <dx:GridViewDataTextColumn Caption="Destinatários" FieldName="Destinatarios" ShowInCustomizationForm="True" VisibleIndex="2">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Assunto" FieldName="Assunto" ShowInCustomizationForm="True" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataDateColumn Caption="Data de envio" FieldName="DataEnvio" ShowInCustomizationForm="True" VisibleIndex="3" Width="100px">
                                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                                    </PropertiesDateEdit>
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn FieldName="DestinatariosCc" ShowInCustomizationForm="True" VisibleIndex="4" Visible="false">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="DestinatariosCco" ShowInCustomizationForm="True" VisibleIndex="5" Visible="false">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Mensagem" ShowInCustomizationForm="True" VisibleIndex="6" Visible="false">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Remetente" ShowInCustomizationForm="True" VisibleIndex="7" Visible="false">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="IdUsuario" ShowInCustomizationForm="True" VisibleIndex="8" Visible="false">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                        </dx:ASPxGridView>
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxPopupControl>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxCallbackPanel>
<dx:ASPxCallbackPanel ID="callbackPanelVisualizarEmail" ClientInstanceName="callbackPanelVisualizarEmail" SettingsLoadingPanel-Enabled="false" runat="server" OnCallback="callbackPanelVisualizarEmail_Callback">
    <SettingsLoadingPanel Enabled="False"></SettingsLoadingPanel>
    <ClientSideEvents EndCallback="function(s, e) { popupVisualizarEmail.Show(); EsconderFLoadingPanel(); }" />
    <PanelCollection>
        <dx:PanelContent>
            <dx:ASPxPopupControl ID="popupVisualizarEmail" Theme="Office2010Blue" ClientInstanceName="popupVisualizarEmail" Width="750px" runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="true" HeaderText="E-mail">
                <ContentCollection>
                    <dx:PopupControlContentControl>
                        <table style="width: 100%">
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Assunto:" Font-Bold="true"></dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="lblAssunto" runat="server" Text=""></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Remetente:" Font-Bold="true"></dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="lblUsuarioQueEnviou" runat="server" Text=""></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Data de envio:" Font-Bold="true"></dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="lblDataEnvio" runat="server" Text=""></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Destinatários:" Font-Bold="true"></dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="lblDestinatarios" runat="server" Text=""></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="lblDestinatariosCcTitulo" runat="server" Text="DestinatáriosCC:" Font-Bold="true"></dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="lblDestinatariosCc" runat="server" Text=""></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 120px">
                                    <dx:ASPxLabel ID="lblDestinatariosCcoTitulo" runat="server" Text="DestinatáriosCCO:" Font-Bold="true"></dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="lblDestinatariosCco" runat="server" Text=""></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Mensagem:" Font-Bold="true"></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <dx:ASPxLabel ID="lblMensagem" runat="server" Text="" EncodeHtml="false"></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <dx:ASPxGridView ID="gridEnvioEmailAnexos" runat="server" Width="100%" AutoGenerateColumns="False" EnableTheming="True" KeyFieldName="Id" Theme="Office2010Blue">
                                        <Settings ShowTitlePanel="True" />
                                        <SettingsText Title="Anexos" />
                                        <Columns>
                                            <dx:GridViewDataTextColumn Caption="Nome do arquivo" FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="1">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn ShowInCustomizationForm="True" VisibleIndex="0" Width="100px">
                                                <DataItemTemplate>
                                                    <div align="center">
                                                        <dx:ASPxButton ID="btDownloadArquivo" runat="server" Text="Download" OnLoad="btDownloadArquivo_Load" RenderMode="Link" AutoPostBack="false"></dx:ASPxButton>
                                                    </div>
                                                </DataItemTemplate>
                                            </dx:GridViewDataTextColumn>
                                        </Columns>
                                    </dx:ASPxGridView>
                                </td>
                            </tr>
                        </table>
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxPopupControl>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxCallbackPanel>
