<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCEscolhaTipoBaixa.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls.UCEscolhaTipoBaixa" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<script type="text/javascript">

    function DefineLabelDescricao(tipoServico) {
        console.log('enviada versao dia 30/04/2019 - 11:03');
        var baixaNormal = 'Baixa Normal - Não há pendências no município ou débitos parcelados.';
        var baixaRetroativa = 'Baixa Retroativa - Inatividade ou alteração das atividades para outro município.';

        if (tipoServico == 7) {
            lblDescricaoBaixa.SetText(baixaNormal);
        } else {
            lblDescricaoBaixa.SetText(baixaRetroativa);
            linkConsultaDebitos.SetVisible(true);
            linkReEmitirBoletos.SetVisible(true);
        }
    }

    function SelecionaRadioButton(valor) {
        rblTipoServico.SetValue(valor);
        DefineLabelDescricao(valor);
    }

</script>
<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Tipo de Baixa" Theme="MetropolisBlue" Width="800px">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%" DefaultButton="btLocalizarContribuinte">
                <PanelCollection>
                    <dx:PanelContent>
                        <table>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="lblTipoServico" runat="server" Text="Escolha o Tipo de Serviço" Theme="MetropolisBlue" Font-Bold="True" Font-Size="Medium">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxRadioButtonList ID="rblTipoServico" ClientInstanceName="rblTipoServico" runat="server" ValueType="System.Int32" ItemSpacing="5px" RepeatDirection="Horizontal" Theme="MetropolisBlue">
                                        <ClientSideEvents
                                            SelectedIndexChanged="function(s, e) { 
                                                linkConsultaDebitos.SetVisible(false);
                                                linkReEmitirBoletos.SetVisible(false);
                                                DefineLabelDescricao(rblTipoServico.GetValue());
                                                if(rblTipoServico.GetValue() == 7){
                                                    cbVerificaPendencias.PerformCallback();
                                                }
                                            }" />

                                        <Items>
                                            <dx:ListEditItem Text="Baixa Normal" Value="7" />
                                            <%--<dx:ListEditItem Text="Baixa Retroativa" Value="8" />--%>
                                        </Items>
                                        <ValidationSettings Display="Dynamic" ValidationGroup="vgBoletim" SetFocusOnError="True">
                                            <RequiredField IsRequired="True" ErrorText="Escolha um tipo para baixa (Obrigatório)." />
                                        </ValidationSettings>
                                        <CaptionStyle Font-Size="Larger">
                                        </CaptionStyle>
                                    </dx:ASPxRadioButtonList>
                                </td>

                                <td>
                                    <pre>     </pre>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="lblDescricaoBaixa" ClientInstanceName="lblDescricaoBaixa" runat="server" Theme="MetropolisBlue" Font-Bold="false" Font-Size="Medium" ForeColor="#575757">
                                    </dx:ASPxLabel>
                                    <br />  <%--~/Pages/Siatu/Dividas/Novo/DividasTributarias.aspx?login=novo--%>  <%--~/Pages/Siatu/EmissaoGuiasAtualizadas/GuiasAtualizadas.aspx--%>
                                    <dx:ASPxHyperLink ID="linkConsultaDebitos" ClientInstanceName="linkConsultaDebitos" runat="server" ClientVisible="false" Text="Clique aqui para verificar os débitos." Target="_blank"  NavigateUrl="~/Pages/Siatu/Dividas/Novo/DividasTributarias.aspx?login=novo">
                                    </dx:ASPxHyperLink>
                                    <br />
                                    <dx:ASPxHyperLink ID="linkReEmitirBoletos" ClientInstanceName="linkReEmitirBoletos" runat="server" ClientVisible="false" Text="Clique aqui para reemitir as guias dos débitos." Target="_blank" NavigateUrl="~/Pages/Siatu/EmissaoGuiasAtualizadas/GuiasAtualizadas.aspx">
                                    </dx:ASPxHyperLink>
                                
                                </td>
                                
                            </tr>
                        </table>

                        <dx:ASPxCallback ID="cbVerificaPendencias" ClientInstanceName="cbVerificaPendencias" runat="server" OnCallback="cbVerificaPendencias_Callback">
                            <ClientSideEvents CallbackComplete="function(s, e) {
                                                 btGravarBoletim.SetEnabled(true);
                                                if (e.result) {
                                                   // Descomentar quando for colocar a baixa retroativa no ar.
                                                   // SelecionaRadioButton(8);
                                                   // linkConsultaDebitos.SetVisible(true);
                                                   // linkReEmitirBoletos.SetVisible(true);
                                                    btGravarBoletim.SetEnabled(false);  
                                                    ApresentarMensagemPopup(e.result, 'Aviso', 500, 'alerta');
                                                }
                                }" />
                        </dx:ASPxCallback>

                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
