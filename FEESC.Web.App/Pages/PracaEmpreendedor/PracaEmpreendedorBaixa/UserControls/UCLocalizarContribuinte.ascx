<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCLocalizarContribuinte.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls.UCLocalizarContribuinte" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Novo BICIM para baixa de contribuinte" Theme="MetropolisBlue" Width="800px">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%" DefaultButton="btLocalizarContribuinte">
                <PanelCollection>
                    <dx:PanelContent>
                        <table>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Localize um contribuinte pelo CMC" Theme="MetropolisBlue" Font-Bold="True" Font-Size="Medium">
                                    </dx:ASPxLabel>
                                </td>
                                <td><pre>   </pre></td>
                                <td>
                                    <dx:ASPxSpinEdit ID="spinCmc" ClientInstanceName="spinCmc" runat="server" AllowNull="True" MaxLength="6" MaxValue="999999" NullText="0" NumberType="Integer" Theme="MetropolisBlue" Width="70px" Font-Size="12pt" Height="28px" AllowMouseWheel="False">
                                        <ClientSideEvents Init="function(s, e) { s.Focus(); }"
                                            GotFocus="function(s, e) {
                                                          if (s.GetText() == '0') {
                                                              s.SetText('');
                                                          }
                                                      }" />
                                        <SpinButtons ShowIncrementButtons="False">
                                        </SpinButtons>
                                    </dx:ASPxSpinEdit>
                                </td>
                                <td>
                                    <dx:ASPxButton ID="btLocalizarContribuinte" runat="server" Text="Localizar" Theme="MetropolisBlue" Width="90px" AutoPostBack="false" Height="28px" ImageSpacing="5px">
                                        <ClientSideEvents Click="function(s, e) {
                                                                     
                                                                     if (spinCmc.GetText() != '' && spinCmc.GetText() != '0') {
                                                                         callbackBuscarContribuinte.PerformCallback();
                                                                     } else {
                                                                         //ApresentarMensagemPopup('Favor digitar um CMC', 'Aviso', 250, 'erro');
                                                                         MostrarAvisoPopupBarra('Favor digitar um CMC', '#FF0000', 'white', 5000);   
                                                                     }
                                                                 }" />
                                        <Image IconID="zoom_zoom_16x16">
                                        </Image>
                                    </dx:ASPxButton>
                                </td>
                            </tr>
                        </table>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
