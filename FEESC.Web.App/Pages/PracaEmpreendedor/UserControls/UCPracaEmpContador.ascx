<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCPracaEmpContador.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControls.UCPracaEmpContador" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<script type="text/javascript">
    function SetEnabledCamposContador(value){
        tbxCpfLocalizarContador.SetEnabled(value);
        btLocalizarContadorCpf.SetEnabled(value);
        lblLocalizarContador.SetEnabled(value);
        lblLocalizarContador2.SetEnabled(value);
        lblNomeContador.SetEnabled(value);
        lblCpfCnpjContador.SetEnabled(value);
        tbxNomeContador.SetEnabled(value);
        tbxCnpjCpfContador.SetEnabled(value);
        lblEmailContador.SetEnabled(value);
        lblTelefoneContador.SetEnabled(value);
        tbxContadorEmail.SetEnabled(value);
        tbxContadorTelefones.SetEnabled(value);
    }
</script>


<dx:ASPxRoundPanel ID="ASPxRoundPanel1" ClientInstanceName="rpContador" ClientVisible="false" runat="server" Width="100%" HeaderText="Contador" Theme="MetropolisBlue">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxCallbackPanel ID="callbackPanelContador" ClientInstanceName="callbackPanelContador" runat="server" Width="100%" OnCallback="callbackPanelContador_Callback">
                <ClientSideEvents EndCallback="function(s, e) {AplicarMascaraCpfCnpj(tbxCnpjCpfContador);}" />
                <PanelCollection>
                    <dx:PanelContent>
                        <dx:ASPxPanel DefaultButton="btLocalizarContadorCpf" ID="panelLocalizarContador" runat="server" Width="100%">
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <table style="width: 100%">
                                        <tr>
                                            <td style="width: 190px">
                                                <dx:ASPxLabel ID="ASPxLabel5" ClientInstanceName="lblLocalizarContador" runat="server" Theme="MetropolisBlue" Text="Localizar contador por CNPJ / CPF:"></dx:ASPxLabel>
                                            </td>
                                            <td style="width: 140px">
                                                <dx:ASPxTextBox ID="tbxCpfLocalizarContador" ClientInstanceName="tbxCpfLocalizarContador" runat="server" Theme="MetropolisBlue" Width="130px" MaxLength="18">
                                                    <ClientSideEvents KeyPress="function(s,e){AplicarMascaraCpfCnpj(s);}" />
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td style="width: 90px;">
                                                <dx:ASPxButton AutoPostBack="false" ID="btLocalizarContadorCpf" ClientInstanceName="btLocalizarContadorCpf" runat="server" Text="Localizar" Theme="MetropolisBlue">
                                                    <Image IconID="find_find_16x16gray">
                                                    </Image>
                                                    <ClientSideEvents Click="function(s,e){callbackPanelContador.PerformCallback();}" />
                                                </dx:ASPxButton>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel6" ClientInstanceName="lblLocalizarContador2" runat="server" Theme="MetropolisBlue" Text=" ou informe os dados do contador abaixo."></dx:ASPxLabel>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxPanel>
                        <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%">
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <table style="width: 100%">
                                        <tr>
                                            <th style="text-align: left">
                                                <dx:ASPxLabel ID="ASPxLabel1" ClientInstanceName="lblNomeContador" runat="server" Text="Nome" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </th>
                                            <th style="text-align: left">
                                                <dx:ASPxLabel ID="ASPxLabel2" ClientInstanceName="lblCpfCnpjContador" runat="server" Text="CPF/CNPJ" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </th>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxTextBox ID="tbxNomeContador" ClientInstanceName="tbxNomeContador" runat="server" Width="100%" Theme="MetropolisBlue" MaxLength="100">
                                                    <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td style="width: 200px">
                                                <dx:ASPxTextBox ID="tbxCnpjCpfContador" ClientInstanceName="tbxCnpjCpfContador" runat="server" Width="100%" Theme="MetropolisBlue" MaxLength="18">
                                                    <ClientSideEvents KeyPress="function(s,e){AplicarMascaraCpfCnpj(s);}"
                                                        LostFocus="function(s, e) {
                                                                       s.SetIsValid(true);
                                                                   }" />
                                                    <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                    </table>
                                    <table style="width: 100%">
                                        <tr>
                                            <th style="text-align: left">
                                                <dx:ASPxLabel ID="ASPxLabel3" ClientInstanceName="lblEmailContador" runat="server" Text="E-mail" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </th>
                                            <th style="text-align: left">
                                                <dx:ASPxLabel ID="ASPxLabel4" ClientInstanceName="lblTelefoneContador" runat="server" Text="Telefone" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </th>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxTextBox ID="tbxContadorEmail" ClientInstanceName="tbxContadorEmail" runat="server" Width="100%" Theme="MetropolisBlue" MaxLength="200">
                                                    <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                                        <RequiredField ErrorText="*" IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td style="width: 250px">
                                                <dx:ASPxTextBox ID="tbxContadorTelefones" ClientInstanceName="tbxContadorTelefones" runat="server" Width="100%" Theme="MetropolisBlue" MaxLength="15">
                                                    <ClientSideEvents Validation="function(s, e) {
                                                                                var text = s.GetText().replace('(', '').replace(')', '').replace('-', '').trim();
                                                                                if (text == '') {
                                                                                    e.isValid = false;
                                                                                    e.errorText = '*';  
                                                                                } else {
                                                                                    e.isValid = true;
                                                                                }
                                                                            }" />
                                                    <MaskSettings Mask="(00) CCCCCCCCCC" IncludeLiterals="None" PromptChar=" " />
                                                    <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxPanel>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
