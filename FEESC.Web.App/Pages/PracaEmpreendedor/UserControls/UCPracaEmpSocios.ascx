<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCPracaEmpSocios.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControls.UCPracaEmpSocios" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx1" %>

<style type="text/css">
    .auto-style1 {
        height: 23px;
    }
</style>
<script type="text/javascript">

    function SetEnabledCamposSocios(value) {
        btAdicionarSocioRpSocios.SetEnabled(value);
    }

    function ExcluirSocio(values) {
        hfExcluirSocio.Set('cpf', values[0]);
        lblMsgExcluirSocio.SetText('Deseja realmente excluir o sócio ' + values[1] + '?');
        popupConfirmacaoExcluirSocio.Show();
    }

    function EditarSocio(cpfSocio) {
        hfEdicaoSocio.Set('cpf', cpfSocio);
        callbackEdicaoSocio.PerformCallback(cpfSocio);
    }

    function AtualizarEnderecoCadastroSocio(resideBnu) {
        glLogradouro.SetVisible(resideBnu);
        tbxLogradouro.SetVisible(!resideBnu);
        glBairro.SetVisible(resideBnu);
        tbxBairro.SetVisible(!resideBnu);
        glCidade.SetEnabled(!resideBnu);
        glEstado.SetEnabled(!resideBnu);
        if (resideBnu) {
            glEstado.SetValue(18);
            glCidade.SetValue(4345);
        }
    }

    function LimparFormularioCadastro() {
        cbxSocioAdministrador.SetChecked(false);
        cbxApenasAdministrador.SetChecked(false);
        cbxQualificacao.SetValue(null);
        cbxQualificacao.SetSelectedIndex(-1);
        glLogradouro.SetValue(null);
        glBairro.SetValue(null);
        tbxNomeCadSocio.SetText('');
        tbxNomeMaeCadSocio.SetText('');
        dtNascimentoCadSocio.SetValue(null);
        tbxRGCadSocio.SetText('');
        tbxExpeditorCadSocio.SetText('');
        tbxTelResCadSocio.SetText('');
        tbxEmailCadSocio.SetText('');
        tbxLogradouro.SetText('');
        tbxNumeroEnderecoCadSocio.SetText('');
        tbxComplementoEnderecoCadSocio.SetText('');
        tbxBairro.SetText('');
        tbxCepEndereco.SetText('');
        tbxCpfCadSocio.SetText('');
        rblResideBnu.SetSelectedIndex(0);
        AtualizarEnderecoCadastroSocio(true);
        cbxQualificacao.SetIsValid(true);
        glLogradouro.SetIsValid(true);
        glBairro.SetIsValid(true);
        tbxNomeCadSocio.SetIsValid(true);
        tbxNomeMaeCadSocio.SetIsValid(true);
        dtNascimentoCadSocio.SetIsValid(true);
        tbxRGCadSocio.SetIsValid(true);
        tbxExpeditorCadSocio.SetIsValid(true);
        tbxTelResCadSocio.SetIsValid(true);
        tbxLogradouro.SetIsValid(true);
        tbxNumeroEnderecoCadSocio.SetIsValid(true);
        tbxComplementoEnderecoCadSocio.SetIsValid(true);
        tbxBairro.SetIsValid(true);
        tbxCepEndereco.SetIsValid(true);
        tbxCpfCadSocio.SetIsValid(true);
        rblResideBnu.SetIsValid(true);
        tbxEmailCadSocio.SetIsValid(true);
    }

    function EsconderCamposConformeTipoPessoa(tipoPessoa) {
        var ehPessoaFisica = false;

        if (tipoPessoa == 'fisica')
            ehPessoaFisica = true;

        tbxNomeMaeCadSocio.SetVisible(ehPessoaFisica);
        dtNascimentoCadSocio.SetVisible(ehPessoaFisica);
        tbxRGCadSocio.SetVisible(ehPessoaFisica);
        tbxExpeditorCadSocio.SetVisible(ehPessoaFisica);
        labelNomeMaeCadSocio.SetVisible(ehPessoaFisica);
        labelRGCadSocio.SetVisible(ehPessoaFisica);
        labelExpedidorCadSocio.SetVisible(ehPessoaFisica);
        labelDtNascimentoCadSocio.SetVisible(ehPessoaFisica);
    }

    function EsconderCamposConformeTipoPessoaEdicao(tipoPessoa) {
        var ehPessoaFisica = false;

        if (tipoPessoa == 'fisica')
            ehPessoaFisica = true;

        tbxNomeMaeEdicaoSocio.SetVisible(ehPessoaFisica);
        dtNascimentoEdicaoSocio.SetVisible(ehPessoaFisica);
        tbxRgEdicaoSocio.SetVisible(ehPessoaFisica);
        tbxExpedidorEdicaoSocio.SetVisible(ehPessoaFisica);
        lblNomeMaeEdicaoSocio.SetVisible(ehPessoaFisica);
        lblRgEdicaoSocio.SetVisible(ehPessoaFisica);
        lblExpedidorEdicaoSocio.SetVisible(ehPessoaFisica);
        lblDtNascimentoEdicaoSocio.SetVisible(ehPessoaFisica);
    }

    function AtualizarEnderecoEdicaoSocio(resideBnu) {
        gridLkpLogradouroEdicaoSocio.SetVisible(resideBnu);
        tbxLogradouroEdicaoSocio.SetVisible(!resideBnu);
        gridLkpBairroEdicaoSocio.SetVisible(resideBnu);
        tbxBairroEdicaoSocio.SetVisible(!resideBnu);
        gridLkpCidadeEdicaoSocio.SetEnabled(!resideBnu);
        gridLkpEstadoEdicaoSocio.SetEnabled(!resideBnu);
        if (resideBnu) {
            gridLkpEstadoEdicaoSocio.SetValue(18);
            gridLkpCidadeEdicaoSocio.SetValue(4345);
        }
    }
</script>
<dx:ASPxRoundPanel ID="ASPxRoundPanel1" ClientInstanceName="rpSocios" ClientVisible="false" runat="server" Width="100%" HeaderText="Sócios" Theme="MetropolisBlue">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxButton ID="ASPxButton1" ClientInstanceName="btAdicionarSocioRpSocios" runat="server" Text="Adicionar sócio" Theme="MetropolisBlue" Height="30px" Width="150px" AutoPostBack="false">
                <Image IconID="actions_add_16x16">
                </Image>
                <ClientSideEvents Click="function(s,e){
                                            popupLocalizarPF.Show();
                                            spinPorcenParticipacao.SetText('0');
                                        }" />
            </dx:ASPxButton>
            <br />
            <br />
            <dx:ASPxGridView ID="gvSocios" KeyFieldName="CPF" ClientInstanceName="gvSocios" OnCustomCallback="gvSocios_CustomCallback" runat="server" Width="100%" Theme="MetropolisBlue" AutoGenerateColumns="False" EnableRowsCache="False" OnDataBinding="gvSocios_DataBinding">
                <ClientSideEvents CustomButtonClick="function(s, e) {
                                                         if (e.buttonID == 'editar') {
                                                             loadPanelEditarSocio.Show();
                                                             popupEdicaoSocio.Show();
                                                             s.GetRowValues(e.visibleIndex, 'CPF', EditarSocio);
                                                         } else if (e.buttonID == 'excluir') {
                                                             s.GetRowValues(e.visibleIndex, 'CPF;Nome', ExcluirSocio);  
                                                         }
                                                     }" EndCallback="function(s, e) {cbVerifDadosSocios.PerformCallback();}" />
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="4">
                        <EditFormSettings Visible="False" />
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpjFormatado" ShowInCustomizationForm="True" VisibleIndex="5" Width="150px">
                        <EditFormSettings Visible="False" />
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="CPF" ShowInCustomizationForm="True" Visible="false">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Participacao" Visible="false" ShowInCustomizationForm="True" VisibleIndex="7">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Participação" FieldName="PARTIC_SPIN" ShowInCustomizationForm="True" VisibleIndex="6" Width="80px">
                        <DataItemTemplate>
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxTextBox ID="ASPxTextBox1" Theme="MetropolisBlue" runat="server" Text='<%# Bind("Participacao") %>' HorizontalAlign="Right" MaxLength="5" Width="100%">
                                            <ClientSideEvents LostFocus="function(s, e) {
                                                                            var text = s.GetText().replace(',', '.');
                                                                            if (!isNaN(text)) {
                                                                                var valor = parseFloat(text);
                                                                                if (valor > 100)
                                                                                    s.SetText('100');
                                                                                else if (valor < 0)
                                                                                    s.SetText('0');
                                                                            } else {
                                                                                s.SetText('0');
                                                                            }
                                                                        }" />
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel5" Theme="MetropolisBlue" runat="server" Text="%"></dx:ASPxLabel>
                                    </td>
                                </tr>
                            </table>
                        </DataItemTemplate>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn FieldName="SocioAdministrador" Visible="false" ShowInCustomizationForm="True" VisibleIndex="10">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataCheckColumn FieldName="ApenasAdministrador" Visible="false" ShowInCustomizationForm="True" VisibleIndex="11">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataCheckColumn Caption="Sócio Adm." FieldName="SOCIO_ADM_CHECK" ShowInCustomizationForm="True" VisibleIndex="8" Width="75px">
                        <DataItemTemplate>
                            <dx:ASPxCheckBox ID="cbxSocioAdmColunaGrid" Theme="MetropolisBlue" Checked="<%# Bind('SocioAdministrador') %>" runat="server"></dx:ASPxCheckBox>
                        </DataItemTemplate>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataCheckColumn Caption="Apenas Adm." FieldName="SOCIO_APENAS_ADM" ShowInCustomizationForm="True" VisibleIndex="9" Width="80px">
                        <DataItemTemplate>
                            <dx:ASPxCheckBox ID="cbxSocioApenasAdmColunaGrid" Theme="MetropolisBlue" Checked="<%# Bind('ApenasAdministrador') %>" runat="server"></dx:ASPxCheckBox>
                        </DataItemTemplate>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewCommandColumn Width="100px" Caption="#" VisibleIndex="3">
                        <CustomButtons>
                            <dx:GridViewCommandColumnCustomButton ID="editar" Text="Editar">
                            </dx:GridViewCommandColumnCustomButton>
                            <dx:GridViewCommandColumnCustomButton ID="excluir" Text="Excluir">
                            </dx:GridViewCommandColumnCustomButton>
                        </CustomButtons>
                    </dx:GridViewCommandColumn>
                </Columns>
                <SettingsBehavior ColumnResizeMode="NextColumn" AllowSort="False" />
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <Settings ShowTitlePanel="True" />
                <SettingsText Title="Sócios" CommandEdit="Editar" />
            </dx:ASPxGridView>
            <br />
            <dx:ASPxCallback ID="cbVerifDadosSocios" ClientInstanceName="cbVerifDadosSocios" runat="server" OnCallback="cbVerifDadosSocios_Callback">
                <ClientSideEvents CallbackComplete="function(s, e) {
                                                        lblDadosSocios.SetVisible(e.result != '');
                                                        lblDadosSocios.SetText(e.result);
                                                    }" />
            </dx:ASPxCallback>
            <dx:ASPxLabel ID="lblDadosSocios" runat="server" ClientInstanceName="lblDadosSocios" Text="" Font-Size="Small" ForeColor="Red"></dx:ASPxLabel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
<dx:ASPxPopupControl AllowDragging="true" ID="popupLocalizarPF" runat="server" Theme="MetropolisBlue" Width="800px" HeaderText="Cadastro de Sócio" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ClientInstanceName="popupLocalizarPF">
    <ClientSideEvents PopUp="function(s, e){
                                 btAdicionarSocio.SetEnabled(true);
                                 tbxNomeCadSocio.GetInputElement().readOnly = false;
                                 tbxCpfCadSocio.GetInputElement().readOnly = false;
                                 tbxCpfLocalizar.SetText('');
                                 LimparFormularioCadastro(); 
                             }" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxPanel ID="ASPxPanel2" runat="server" Width="100%" DefaultButton="ASPxButton3">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxCallbackPanel ID="callbackPanelLocalizar" ClientInstanceName="callbackPanelLocalizar" OnCallback="callbackPanelLocalizar_Callback" runat="server" Width="100%" Theme="MetropolisBlue">
                            <ClientSideEvents EndCallback="function(s, e) {
	                                            if (s.cpEncontrouPessoa && s.cpEncontrouPessoa == 'nok') {
                                                    MostrarAvisoPopup('Pessoa não localizada! Preencha os dados da mesma abaixo!');
                                                    s.cpEncontrouPessoa = null;
                                                    rbListTipoPessoa.SetVisible(true);
                                                    lblTipoPessoa.SetVisible(true);
                                                } else {
                                                    rbListTipoPessoa.SetVisible(false);
                                                    lblTipoPessoa.SetVisible(false);
                                                    ASPxClientEdit.ValidateGroup('valCadSocio');
                                                    cbxApenasAdministrador.SetChecked(false);
                                                }
                                                popupLocalizarPF.UpdatePosition();
                                            }" />
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <dx:ASPxPanel ID="ASPxPanel1" DefaultButton="btLocalizarPessoaPorCpf" runat="server" Width="100%">
                                        <PanelCollection>
                                            <dx:PanelContent runat="server">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Informe um CPF/CNPJ para pesquisar" Theme="MetropolisBlue">
                                                            </dx:ASPxLabel>
                                                        </td>
                                                        <td>
                                                            <dx:ASPxTextBox ID="tbxCpfLocalizar" runat="server" ClientInstanceName="tbxCpfLocalizar" MaxLength="18" Theme="MetropolisBlue" Width="150px">
                                                                <ClientSideEvents KeyPress="function(s,e){AplicarMascaraCpfCnpj(s);}" />
                                                            </dx:ASPxTextBox>
                                                        </td>
                                                        <td>
                                                            <dx:ASPxButton ID="btLocalizarPessoaPorCpf" runat="server" AutoPostBack="False" Text="Pesquisar" Theme="MetropolisBlue">
                                                                <ClientSideEvents Click="function(s,e){callbackPanelLocalizar.PerformCallback();}" />
                                                                <Image IconID="find_find_16x16gray">
                                                                </Image>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td>
                                                            <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text=" ou informe os dados do sócio nos campos abaixo" Theme="MetropolisBlue">
                                                            </dx:ASPxLabel>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </dx:PanelContent>
                                        </PanelCollection>
                                    </dx:ASPxPanel>
                                    <br />
                                    <table style="width: 100%">
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="lblTipoPessoa" runat="server" ClientInstanceName="lblTipoPessoa" ClientVisible="False" Text="Tipo de pessoa" Theme="MetropolisBlue">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxRadioButtonList ID="rbListTipoPessoa" runat="server" ClientInstanceName="rbListTipoPessoa" ClientVisible="False" ItemSpacing="10px" RepeatDirection="Horizontal" SelectedIndex="0" Theme="MetropolisBlue">
                                                    <ClientSideEvents ValueChanged="function(s, e) {
                                                                            EsconderCamposConformeTipoPessoa(s.GetValue());
                                                                        }" />
                                                    <Items>
                                                        <dx:ListEditItem Selected="True" Text="Física" Value="fisica" />
                                                        <dx:ListEditItem Text="Jurídica" Value="juridica" />
                                                    </Items>
                                                </dx:ASPxRadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 144px">
                                                <dx:ASPxLabel ID="ASPxLabel4" ClientInstanceName="ASPxLabel4" Theme="MetropolisBlue" runat="server" Text="Percentual de participação" Width="144px"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <dx:ASPxSpinEdit ID="spinPorcenParticipacao" runat="server" AllowMouseWheel="False" ClientInstanceName="spinPorcenParticipacao" HorizontalAlign="Right" MaxLength="5" MaxValue="100" MinValue="0" Number="0" Theme="MetropolisBlue" Width="50px">
                                                                <SpinButtons Enabled="False" ShowIncrementButtons="False">
                                                                </SpinButtons>
                                                                <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                                    <RequiredField IsRequired="True" />
                                                                </ValidationSettings>
                                                            </dx:ASPxSpinEdit>
                                                        </td>
                                                        <td>
                                                            <dx:ASPxLabel ID="ASPxLabel5" ClientInstanceName="ASPxLabel5" runat="server" Text="%" Theme="MetropolisBlue">
                                                            </dx:ASPxLabel>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td colspan="2">
                                                <dx:ASPxCheckBox ID="cbxSocioAdministrador" ClientInstanceName="cbxSocioAdministrador" runat="server" Text="Sócio Administrador" Theme="MetropolisBlue" TextAlign="Left" CheckState="Unchecked"></dx:ASPxCheckBox>
                                            </td>
                                            <td colspan="2">
                                                <dx:ASPxCheckBox ID="cbxApenasAdministrador" ClientInstanceName="cbxApenasAdministrador" Text="Apenas Administrador" Theme="MetropolisBlue" TextAlign="Left" CheckState="Unchecked" runat="server">
                                                    <ClientSideEvents CheckedChanged="function(s, e) {
                                                                                          spinPorcenParticipacao.SetText('0');
                                                                                          spinPorcenParticipacao.SetEnabled(!s.GetChecked());
                                                                                          ASPxLabel5.SetEnabled(!s.GetChecked());
                                                                                          ASPxLabel4.SetEnabled(!s.GetChecked());
                                                                                          cbxSocioAdministrador.SetChecked(false);
                                                                                          cbxSocioAdministrador.SetEnabled(!s.GetChecked());
                                                                                          cbxQualificacao.SetIsValid(s.GetChecked());
                                                                                          if (s.GetChecked())
                                                                                              cbxQualificacao.SetValue(5);
                                                                                          else
                                                                                              cbxQualificacao.SetValue(null);
                                                                                      }" />
                                                </dx:ASPxCheckBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Qualificação" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td colspan="5">
                                                <dx:ASPxComboBox ID="cbxQualificacao" runat="server" ValueType="System.Int32" Theme="MetropolisBlue" Width="100%" ClientInstanceName="cbxQualificacao" DataSourceID="odsQualificacao" TextField="Descricao" ValueField="Id" IncrementalFilteringMode="Contains">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>
                                                <asp:ObjectDataSource ID="odsQualificacao" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.PessoaQualificacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.PessoaQualificacaoBLL" UpdateMethod="Update">
                                                    <SelectParameters>
                                                        <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                                                    </SelectParameters>
                                                </asp:ObjectDataSource>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Nome" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td colspan="5">
                                                <dx:ASPxTextBox ID="tbxNome" ClientInstanceName="tbxNomeCadSocio" runat="server" Width="100%" Theme="MetropolisBlue">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="labelNomeMae" ClientInstanceName="labelNomeMaeCadSocio" runat="server" Text="Nome da mãe" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td colspan="5">
                                                <dx:ASPxTextBox ID="tbxNomeMae" ClientInstanceName="tbxNomeMaeCadSocio" runat="server" Width="100%" Theme="MetropolisBlue">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="labelDtNascimento" runat="server" ClientInstanceName="labelDtNascimentoCadSocio" Text="Data de nascimento" Theme="MetropolisBlue">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxDateEdit ID="dtNascimento" runat="server" ClientInstanceName="dtNascimentoCadSocio" Theme="MetropolisBlue" UseMaskBehavior="True">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxDateEdit>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="labelRG" runat="server" ClientInstanceName="labelRGCadSocio" Text="RG" Theme="MetropolisBlue">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxTextBox ID="tbxRG" runat="server" ClientInstanceName="tbxRGCadSocio" Theme="MetropolisBlue" Width="170px" MaxLength="15">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="labelExpedidor" runat="server" ClientInstanceName="labelExpedidorCadSocio" Text="Expedidor" Theme="MetropolisBlue">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxTextBox ID="tbxExpedidor" runat="server" ClientInstanceName="tbxExpeditorCadSocio" Theme="MetropolisBlue" Width="170px" MaxLength="10">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="CPF/CNPJ" Theme="MetropolisBlue">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td style="width: 120px">
                                                <dx:ASPxTextBox ID="tbxCpf" MaxLength="18" ClientInstanceName="tbxCpfCadSocio" runat="server" Width="170px" Theme="MetropolisBlue">
                                                    <ClientSideEvents KeyPress="function(s, e){AplicarMascaraCpfCnpj(s);}"
                                                        Validation="function(s, e) {
                                                                                        var text = s.GetText().replace('.', '').replace('/', '').replace('-', '').trim();
                                                                                        if (text == '') {
                                                                                            e.isValid = false;
                                                                                            e.errorText = '*';  
                                                                                        } else {
                                                                                            e.isValid = true;
                                                                                        }
                                                                                    }" />
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Telefone" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxTextBox ID="tbxTelRes" runat="server" ClientInstanceName="tbxTelResCadSocio" MaxLength="15" Theme="MetropolisBlue" Width="170px">
                                                    <ClientSideEvents Validation="function(s, e) {
                                                                                var text = s.GetText().replace('(', '').replace(')', '').replace('-', '').trim();
                                                                                if (text == '') {
                                                                                    e.isValid = false;
                                                                                    e.errorText = '*';  
                                                                                } else {
                                                                                    e.isValid = true;
                                                                                }
                                                                            }" />
                                                    <MaskSettings IncludeLiterals="None" Mask="(00) CCCCCCCCCC" PromptChar=" " />
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="E-mail" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td colspan="5">
                                                <dx:ASPxTextBox ID="tbxEmail" ClientInstanceName="tbxEmailCadSocio" runat="server" Width="100%" Theme="MetropolisBlue">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="6">
                                                <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" Width="100%" Theme="MetropolisBlue" HeaderText="Endereço físico">
                                                    <HeaderStyle Font-Size="Medium" />
                                                    <PanelCollection>
                                                        <dx:PanelContent runat="server">
                                                            <table style="width: 100%">
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Reside em Blumenau:" Theme="MetropolisBlue">
                                                                        </dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxRadioButtonList ID="rblResideBnu" runat="server" ClientInstanceName="rblResideBnu" ItemSpacing="20px" RepeatDirection="Horizontal" SelectedIndex="0" Theme="MetropolisBlue" ValueType="System.Int32">
                                                                            <ClientSideEvents SelectedIndexChanged="function(s, e) {
                                                                                                                        var resideBnu = s.GetSelectedIndex() == 0;
                                                                                                                        AtualizarEnderecoCadastroSocio(resideBnu);
                                                                                                                    }" />
                                                                            <Items>
                                                                                <dx:ListEditItem Selected="True" Text="Sim" Value="1" />
                                                                                <dx:ListEditItem Text="Não" Value="2" />
                                                                            </Items>
                                                                            <Border BorderStyle="None" />
                                                                        </dx:ASPxRadioButtonList>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 120px">
                                                                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Logradouro:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxGridLookup OnInit="glLogradouro_Init" ID="glLogradouro" ClientInstanceName="glLogradouro" runat="server" Width="100%" Theme="MetropolisBlue" AutoGenerateColumns="False" DataSourceID="odsLogradouro" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" KeyFieldName="Id">
                                                                            <ClientSideEvents GotFocus="function(s, e) {s.ShowDropDown();}"
                                                                                ValueChanged="function(s, e) {
                                                                                                  callbackPanelBairros.PerformCallback();
                                                                                              }" />
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                            <GridViewProperties>
                                                                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True"></SettingsBehavior>
                                                                            </GridViewProperties>
                                                                            <Columns>
                                                                                <dx:GridViewDataTextColumn Caption="Logradouro" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="0">
                                                                                </dx:GridViewDataTextColumn>
                                                                            </Columns>
                                                                        </dx:ASPxGridLookup>
                                                                        <dx:ASPxTextBox ID="tbxLogradouro" ClientInstanceName="tbxLogradouro" runat="server" Width="100%" Theme="MetropolisBlue" ClientVisible="False">
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                        <asp:ObjectDataSource ID="odsLogradouro" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.LogradouroCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="SelectClasseSimples" TypeName="FEESC.Model.BLL.Siatu.LogradouroBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Número:" Theme="MetropolisBlue">
                                                                        </dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxTextBox ID="tbxNumeroEndereco" runat="server" ClientInstanceName="tbxNumeroEnderecoCadSocio" Theme="MetropolisBlue" Width="100px">
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Complemento:" Theme="MetropolisBlue">
                                                                        </dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxTextBox ID="tbxComplementoEndereco" runat="server" ClientInstanceName="tbxComplementoEnderecoCadSocio" Theme="MetropolisBlue" Width="100%">
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel16" runat="server" Text="Bairro:" Theme="MetropolisBlue">
                                                                        </dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxCallbackPanel ID="callbackPanelBairros" runat="server" ClientInstanceName="callbackPanelBairros" OnCallback="callbackPanelBairros_Callback" ShowLoadingPanel="False" Theme="MetropolisBlue" Width="100%">
                                                                            <ClientSideEvents BeginCallback="function(s, e) {glBairro.SetEnabled(false);glBairro.SetText('Carregando...');}"
                                                                                EndCallback="function(s, e) {
                                                                                                 if (glBairro.GetGridView().GetVisibleRowsOnPage() == 1) {
                                                                                                     glBairro.SetValue(glBairro.GetGridView().GetRowKey(0));
                                                                                                 } else if (glBairro.GetValue() == null) {
                                                                                                     glBairro.SetText('');
                                                                                                 }
                                                                                                 glBairro.SetEnabled(true);
                                                                                             }" />
                                                                            <PanelCollection>
                                                                                <dx:PanelContent runat="server">
                                                                                    <dx:ASPxGridLookup ID="glBairro" runat="server" AutoGenerateColumns="False" ClientInstanceName="glBairro" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" KeyFieldName="Id" OnInit="glBairro_Init" Theme="MetropolisBlue" Width="100%" OnDataBinding="glBairro_DataBinding">
                                                                                        <GridViewProperties>
                                                                                            <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" />
                                                                                        </GridViewProperties>
                                                                                        <Columns>
                                                                                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                                                                            </dx:GridViewDataTextColumn>
                                                                                        </Columns>
                                                                                        <ClientSideEvents GotFocus="function(s, e) {s.ShowDropDown();}" />
                                                                                        <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                                                            <RequiredField IsRequired="True" />
                                                                                        </ValidationSettings>
                                                                                    </dx:ASPxGridLookup>
                                                                                </dx:PanelContent>
                                                                            </PanelCollection>
                                                                        </dx:ASPxCallbackPanel>
                                                                        <dx:ASPxTextBox ID="tbxBairro" runat="server" ClientInstanceName="tbxBairro" ClientVisible="False" Theme="MetropolisBlue" Width="100%">
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Cidade:" Theme="MetropolisBlue">
                                                                        </dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxGridLookup ID="glCidade" runat="server" AutoGenerateColumns="False" ClientInstanceName="glCidade" DataSourceID="odsMunicipios" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" KeyFieldName="Id" OnInit="glCidade_Init" Theme="MetropolisBlue" Width="100%">
                                                                            <GridViewProperties>
                                                                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" />
                                                                            </GridViewProperties>
                                                                            <Columns>
                                                                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                                                                </dx:GridViewDataTextColumn>
                                                                            </Columns>
                                                                            <ValidationSettings ErrorDisplayMode="ImageWithText" Display="Dynamic" ValidationGroup="valCadSocio">
                                                                                <RequiredField IsRequired="True" ErrorText="Selecione uma cidade existente na lista." />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxGridLookup>
                                                                        <asp:ObjectDataSource ID="odsMunicipios" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.MunicipioCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.MunicipioBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="Estado:" Theme="MetropolisBlue">
                                                                        </dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxGridLookup ID="glEstado" runat="server" AutoGenerateColumns="False" ClientInstanceName="glEstado" DataSourceID="odsEstados" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" KeyFieldName="Id" OnInit="glEstado_Init" Theme="MetropolisBlue" Width="200px">
                                                                            <GridViewProperties>
                                                                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" />
                                                                            </GridViewProperties>
                                                                            <Columns>
                                                                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                                                                </dx:GridViewDataTextColumn>
                                                                            </Columns>
                                                                            <ValidationSettings ErrorDisplayMode="ImageWithText" Display="Dynamic" ValidationGroup="valCadSocio">
                                                                                <RequiredField IsRequired="True" ErrorText="Selecione um estado existente na lista." />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxGridLookup>
                                                                        <asp:ObjectDataSource ID="odsEstados" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.EstadoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.EstadoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel19" runat="server" Text="CEP:" Theme="MetropolisBlue">
                                                                        </dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxTextBox ID="tbxCepEndereco" runat="server" ClientInstanceName="tbxCepEndereco" Theme="MetropolisBlue" Width="80px">
                                                                            <MaskSettings Mask="00000-000" />
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valCadSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </dx:PanelContent>
                                                    </PanelCollection>
                                                </dx:ASPxRoundPanel>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxCallbackPanel>
                        <br />
                        <div style="text-align: center;">
                            <dx:ASPxButton ID="ASPxButton3" ClientInstanceName="btAdicionarSocio" runat="server" AutoPostBack="False" Text="Adicionar sócio" Theme="MetropolisBlue" ValidationGroup="valCadSocio">
                                <Image IconID="actions_apply_16x16">
                                </Image>
                                <ClientSideEvents Click="function(s, e) {
                                                             s.SetEnabled(false);

                                                             if (ASPxClientEdit.ValidateGroup('valCadSocio')) {
                                                                 loadPanelCadastrarSocio.Show();
                                                                 callbackCadastrarSocio.PerformCallback();
                                                             } else {
                                                                 s.SetEnabled(true);
                                                             }
                                                         }" />
                            </dx:ASPxButton>
                            &nbsp;&nbsp;
                            <dx:ASPxButton ID="ASPxButton4" RenderMode="Link" AutoPostBack="False" Theme="MetropolisBlue" runat="server" Text="Cancelar">
                                <ClientSideEvents Click="function(s,e){popupLocalizarPF.Hide();}" />
                            </dx:ASPxButton>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
            <dx:ASPxCallback ID="callbackCadastrarSocio" ClientInstanceName="callbackCadastrarSocio" OnCallback="callbackCadastrarSocio_Callback" runat="server">
                <ClientSideEvents CallbackComplete="function(s, e) {
                                                        if (e.result != 'erro') {
                                                            popupLocalizarPF.Hide();
                                                            gvSocios.PerformCallback();
                                                        }
                                                    }"
                    EndCallback="function(s, e) {loadPanelCadastrarSocio.Hide();btAdicionarSocio.SetEnabled(true);}"
                    CallbackError="function(s, e) {loadPanelCadastrarSocio.Hide();}" />
            </dx:ASPxCallback>
            <dx:ASPxLoadingPanel ID="loadPanelCadastrarSocio" Theme="MetropolisBlue" ClientInstanceName="loadPanelCadastrarSocio" Modal="true" Text="Adicionando sócio..." runat="server"></dx:ASPxLoadingPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxPopupControl AllowDragging="true" ID="popupEdicaoSocio" runat="server" Theme="MetropolisBlue" Width="800px" HeaderText="Edição de Sócio" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ClientInstanceName="popupEdicaoSocio">
    <ClientSideEvents PopUp="function(s, e) {
                                 tbxNomeEdicaoSocio.GetInputElement().readOnly = false;
                                 tbxCpfCnpjEdicaoSocio.GetInputElement().readOnly = false;
                             }" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxPanel ID="ASPxPanel3" runat="server" Width="100%" DefaultButton="btAtualizarSocioEdicao">
                <PanelCollection>
                    <dx:PanelContent>
                        <dx:ASPxCallbackPanel ID="callbackEdicaoSocio" ClientInstanceName="callbackEdicaoSocio" OnCallback="callbackEdicaoSocio_Callback" runat="server" Width="100%" ShowLoadingPanel="false" Theme="MetropolisBlue">
                            <ClientSideEvents EndCallback="function(s, e) {
                                                               AtualizarEnderecoEdicaoSocio(rbListResideBnuEdicaoSocio.GetSelectedIndex() == 0);
                                                               if (rbListResideBnuEdicaoSocio.GetSelectedIndex() == 0)
                                                                   callbackPanelBairrosEdicaoSocio.PerformCallback();
                                                               EsconderCamposConformeTipoPessoaEdicao(rbListTipoPessoaEdicaoSocio.GetValue());  
                                                               loadPanelEditarSocio.Hide();
                                                           }" />
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <table style="width: 100%">
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel10" ClientInstanceName="lblTipoPessoa" ClientVisible="false" runat="server" Text="Tipo de pessoa" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxRadioButtonList ID="rbListTipoPessoaEdicaoSocio" ClientInstanceName="rbListTipoPessoaEdicaoSocio" ClientVisible="false" runat="server" ValueType="System.String" ItemSpacing="10px" RepeatDirection="Horizontal" SelectedIndex="0" Theme="MetropolisBlue">
                                                    <ClientSideEvents ValueChanged="function(s, e) {
                                                                            EsconderCamposConformeTipoPessoaEdicao(s.GetValue());
                                                                        }" />
                                                    <Items>
                                                        <dx:ListEditItem Selected="True" Text="Física" Value="fisica" />
                                                        <dx:ListEditItem Text="Jurídica" Value="juridica" />
                                                    </Items>
                                                </dx:ASPxRadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 144px">
                                                <dx:ASPxLabel ID="ASPxLabel20" ClientInstanceName="ASPxLabel20" Theme="MetropolisBlue" runat="server" Text="Percentual de participação" Width="144px"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <table>
                                                    <tr>
                                                        <td class="auto-style1">
                                                            <dx:ASPxSpinEdit ID="spinPorcenParticipacaoEdicaoSocio" ClientInstanceName="spinPorcenParticipacaoEdicaoSocio" runat="server" Number="0" AllowMouseWheel="False" HorizontalAlign="Right" Theme="MetropolisBlue" Width="50px" MaxValue="100" MinValue="0" MaxLength="5">
                                                                <SpinButtons Enabled="False" ShowIncrementButtons="False">
                                                                </SpinButtons>
                                                                <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                                    <RequiredField IsRequired="True" />
                                                                </ValidationSettings>
                                                            </dx:ASPxSpinEdit>
                                                        </td>
                                                        <td class="auto-style1">
                                                            <dx:ASPxLabel ID="ASPxLabel21" ClientInstanceName="ASPxLabel21" Theme="MetropolisBlue" runat="server" Text="%"></dx:ASPxLabel>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td colspan="2">
                                                <dx:ASPxCheckBox ID="cbxSocioAdministradorEdicaoSocio" ClientInstanceName="cbxSocioAdministradorEdicaoSocio" runat="server" Text="Sócio Administrador" Theme="MetropolisBlue" TextAlign="Left"></dx:ASPxCheckBox>
                                            </td>
                                            <td colspan="2">
                                                <dx:ASPxCheckBox ID="cbxApenasAdministradorEdicaoSocio" Text="Apenas Administrador" Theme="MetropolisBlue" TextAlign="Left" runat="server">
                                                    <ClientSideEvents CheckedChanged="function(s, e) {
                                                                                          spinPorcenParticipacaoEdicaoSocio.SetText('0');
                                                                                          spinPorcenParticipacaoEdicaoSocio.SetEnabled(!s.GetChecked());
                                                                                          ASPxLabel21.SetEnabled(!s.GetChecked());
                                                                                          ASPxLabel20.SetEnabled(!s.GetChecked());
                                                                                          cbxSocioAdministradorEdicaoSocio.SetChecked(false);
                                                                                          cbxSocioAdministradorEdicaoSocio.SetEnabled(false);
                                                                                          cbxQualificacaoEdicaoSocio.SetIsValid(s.GetChecked());
                                                                                          if (s.GetChecked())
                                                                                              cbxQualificacaoEdicaoSocio.SetValue(5);
                                                                                          else
                                                                                              cbxQualificacaoEdicaoSocio.SetValue(null);
                                                                                      }" />
                                                </dx:ASPxCheckBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Qualificação" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td colspan="5">
                                                <dx:ASPxComboBox ID="cbxQualificacaoEdicaoSocio" runat="server" ValueType="System.Int32" Theme="MetropolisBlue" Width="100%" ClientInstanceName="cbxQualificacaoEdicaoSocio" DataSourceID="odsQualificacaoEdicaoSocio" TextField="Descricao" ValueField="Id" IncrementalFilteringMode="Contains">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>
                                                <asp:ObjectDataSource ID="odsQualificacaoEdicaoSocio" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.PessoaQualificacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.PessoaQualificacaoBLL" UpdateMethod="Update">
                                                    <SelectParameters>
                                                        <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                                                    </SelectParameters>
                                                </asp:ObjectDataSource>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel22" runat="server" Text="Nome" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td colspan="5">
                                                <dx:ASPxTextBox ID="tbxNomeEdicaoSocio" ClientInstanceName="tbxNomeEdicaoSocio" runat="server" Width="100%" Theme="MetropolisBlue">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel23" ClientInstanceName="lblNomeMaeEdicaoSocio" runat="server" Text="Nome da mãe" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td colspan="5">
                                                <dx:ASPxTextBox ID="tbxNomeMaeEdicaoSocio" ClientInstanceName="tbxNomeMaeEdicaoSocio" runat="server" Width="100%" Theme="MetropolisBlue">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel24" ClientInstanceName="lblDtNascimentoEdicaoSocio" runat="server" Text="Data de nascimento" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxDateEdit ID="dtNascimentoEdicaoSocio" UseMaskBehavior="true" ClientInstanceName="dtNascimentoEdicaoSocio" runat="server" Theme="MetropolisBlue">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxDateEdit>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel25" ClientInstanceName="lblRgEdicaoSocio" runat="server" Text="RG" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxTextBox ID="tbxRgEdicaoSocio" ClientInstanceName="tbxRgEdicaoSocio" runat="server" Width="170px" Theme="MetropolisBlue" MaxLength="15">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel26" ClientInstanceName="lblExpedidorEdicaoSocio" runat="server" Text="Expedidor" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxTextBox ID="tbxExpedidorEdicaoSocio" ClientInstanceName="tbxExpedidorEdicaoSocio" runat="server" Width="170px" Theme="MetropolisBlue" MaxLength="10">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel27" runat="server" Text="CPF/CNPJ" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td style="width: 120px">
                                                <dx:ASPxTextBox ID="tbxCpfCnpjEdicaoSocio" MaxLength="18" ClientInstanceName="tbxCpfCnpjEdicaoSocio" runat="server" Width="170px" Theme="MetropolisBlue">
                                                    <ClientSideEvents KeyPress="function(s,e){AplicarMascaraCpfCnpj(s);}"
                                                        Validation="function(s, e) {
                                                                                        var text = s.GetText().replace('.', '').replace('/', '').replace('-', '').trim();
                                                                                        if (text == '') {
                                                                                            e.isValid = false;
                                                                                            e.errorText = '*';  
                                                                                        } else {
                                                                                            e.isValid = true;
                                                                                        }
                                                                                    }" />
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel28" runat="server" Text="Telefone" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxTextBox ID="tbxTelefoneEdicaoSocio" ClientInstanceName="tbxTelefoneEdicaoSocio" MaxLength="15" runat="server" Width="170px" Theme="MetropolisBlue">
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
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel29" runat="server" Text="E-mail" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td colspan="5">
                                                <dx:ASPxTextBox ID="tbxEmailEdicaoSocio" ClientInstanceName="tbxEmailEdicaoSocio" runat="server" Width="100%" Theme="MetropolisBlue">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="6">
                                                <dx:ASPxRoundPanel ID="ASPxRoundPanel3" runat="server" Width="100%" Theme="MetropolisBlue" HeaderText="Endereço físico">
                                                    <HeaderStyle Font-Size="Medium" />
                                                    <PanelCollection>
                                                        <dx:PanelContent runat="server">
                                                            <table style="width: 100%">
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel30" runat="server" Text="Reside em Blumenau:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxRadioButtonList Border-BorderStyle="None" ID="rbListResideBnuEdicaoSocio" ClientInstanceName="rbListResideBnuEdicaoSocio" runat="server" ValueType="System.Int32" ItemSpacing="20px" RepeatDirection="Horizontal" Theme="MetropolisBlue">
                                                                            <Items>
                                                                                <dx:ListEditItem Text="Sim" Value="1" Selected="true" />
                                                                                <dx:ListEditItem Text="Não" Value="2" />
                                                                            </Items>
                                                                            <ClientSideEvents SelectedIndexChanged="function(s,e){
                                                                    var resideBnu = s.GetSelectedIndex() == 0;
                                                                    AtualizarEnderecoEdicaoSocio(resideBnu);
                                                                    }" />

                                                                            <Border BorderStyle="None"></Border>
                                                                        </dx:ASPxRadioButtonList>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 120px">
                                                                        <dx:ASPxLabel ID="ASPxLabel31" runat="server" Text="Logradouro:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxGridLookup OnInit="gridLkpLogradouroEdicaoSocio_Init" ID="gridLkpLogradouroEdicaoSocio" ClientInstanceName="gridLkpLogradouroEdicaoSocio" runat="server" Width="100%" Theme="MetropolisBlue" AutoGenerateColumns="False" DataSourceID="odsLogradouroEdicaoSocio" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" KeyFieldName="Id">
                                                                            <ClientSideEvents GotFocus="function(s, e) {s.ShowDropDown();}"
                                                                                ValueChanged="function(s, e) {callbackPanelBairrosEdicaoSocio.PerformCallback();}" />
                                                                            <GridViewProperties>
                                                                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True"></SettingsBehavior>
                                                                            </GridViewProperties>
                                                                            <Columns>
                                                                                <dx:GridViewDataTextColumn Caption="Logradouro" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="0">
                                                                                </dx:GridViewDataTextColumn>
                                                                            </Columns>
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxGridLookup>
                                                                        <dx:ASPxTextBox ID="tbxLogradouroEdicaoSocio" ClientInstanceName="tbxLogradouroEdicaoSocio" runat="server" Width="100%" Theme="MetropolisBlue" ClientVisible="false">
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                        <asp:ObjectDataSource ID="odsLogradouroEdicaoSocio" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.LogradouroCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="SelectClasseSimples" TypeName="FEESC.Model.BLL.Siatu.LogradouroBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel32" runat="server" Text="Número:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxTextBox ID="tbxNumEnderecoEdicaoSocio" ClientInstanceName="tbxNumEnderecoEdicaoSocio" runat="server" Width="100px" Theme="MetropolisBlue">
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel33" runat="server" Text="Complemento:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxTextBox ID="tbxCompEnderecoEdicaoSocio" ClientInstanceName="tbxCompEnderecoEdicaoSocio" runat="server" Width="100%" Theme="MetropolisBlue">
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel34" runat="server" Text="Bairro:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxCallbackPanel ID="callbackPanelBairrosEdicaoSocio" ClientInstanceName="callbackPanelBairrosEdicaoSocio" OnCallback="callbackPanelBairrosEdicaoSocio_Callback" runat="server" Width="100%" ShowLoadingPanel="False">
                                                                            <ClientSideEvents BeginCallback="function(s, e) {
                                                                                                                 if (gridLkpBairroEdicaoSocio.GetValue() == null) {
                                                                                                                     gridLkpBairroEdicaoSocio.SetEnabled(false);
                                                                                                                     gridLkpBairroEdicaoSocio.SetText('Carregando...');
                                                                                                                 }
                                                                                                             }"
                                                                                EndCallback="function(s, e) {
                                                                                                 if (gridLkpBairroEdicaoSocio.GetGridView().GetVisibleRowsOnPage() == 1) {
                                                                                                     gridLkpBairroEdicaoSocio.SetValue(gridLkpBairroEdicaoSocio.GetGridView().GetRowKey(0));
                                                                                                 } else if (gridLkpBairroEdicaoSocio.GetValue() == null) {
                                                                                                     gridLkpBairroEdicaoSocio.SetText('');
                                                                                                 }
                                                                                                 gridLkpBairroEdicaoSocio.SetEnabled(true);
                                                                                             }"/>
                                                                            <PanelCollection>
                                                                                <dx:PanelContent runat="server">
                                                                                    <dx:ASPxGridLookup ID="gridLkpBairroEdicaoSocio" OnInit="gridLkpBairroEdicaoSocio_Init" ClientInstanceName="gridLkpBairroEdicaoSocio" runat="server" Width="100%" Theme="MetropolisBlue" AutoGenerateColumns="False" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" KeyFieldName="Id" OnDataBinding="gridLkpBairroEdicaoSocio_DataBinding">
                                                                                        <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                                                            <RequiredField IsRequired="True" />
                                                                                        </ValidationSettings>
                                                                                        <ClientSideEvents GotFocus="function(s, e) {s.ShowDropDown();}" />
                                                                                        <GridViewProperties>
                                                                                            <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True"></SettingsBehavior>
                                                                                        </GridViewProperties>
                                                                                        <Columns>
                                                                                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                                                                            </dx:GridViewDataTextColumn>
                                                                                        </Columns>
                                                                                    </dx:ASPxGridLookup>
                                                                                </dx:PanelContent>
                                                                            </PanelCollection>
                                                                        </dx:ASPxCallbackPanel>
                                                                        <dx:ASPxTextBox ID="tbxBairroEdicaoSocio" ClientInstanceName="tbxBairroEdicaoSocio" runat="server" Width="100%" Theme="MetropolisBlue" ClientVisible="false">
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel35" runat="server" Text="Cidade:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxGridLookup OnInit="gridLkpCidadeEdicaoSocio_Init" ID="gridLkpCidadeEdicaoSocio" ClientInstanceName="gridLkpCidadeEdicaoSocio" runat="server" Width="100%" Theme="MetropolisBlue" AutoGenerateColumns="False" DataSourceID="odsCidadeEdicaoSocio" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" KeyFieldName="Id">
                                                                            <ValidationSettings ErrorDisplayMode="ImageWithText" Display="Dynamic" ValidationGroup="valEditSocio">
                                                                                <RequiredField IsRequired="True" ErrorText="Selecione uma cidade existente na lista." />
                                                                            </ValidationSettings>
                                                                            <GridViewProperties>
                                                                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True"></SettingsBehavior>
                                                                            </GridViewProperties>
                                                                            <Columns>
                                                                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                                                                </dx:GridViewDataTextColumn>
                                                                            </Columns>
                                                                        </dx:ASPxGridLookup>
                                                                        <asp:ObjectDataSource ID="odsCidadeEdicaoSocio" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.MunicipioCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.MunicipioBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel36" runat="server" Text="Estado:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxGridLookup OnInit="gridLkpEstadoEdicaoSocio_Init" ID="gridLkpEstadoEdicaoSocio" ClientInstanceName="gridLkpEstadoEdicaoSocio" runat="server" Width="200px" Theme="MetropolisBlue" AutoGenerateColumns="False" DataSourceID="odsEstadoEdicaoSocio" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" KeyFieldName="Id">
                                                                            <ValidationSettings ErrorDisplayMode="ImageWithText" Display="Dynamic" ValidationGroup="valEditSocio">
                                                                                <RequiredField IsRequired="True" ErrorText="Selecione um estado existente na lista." />
                                                                            </ValidationSettings>
                                                                            <GridViewProperties>
                                                                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True"></SettingsBehavior>
                                                                            </GridViewProperties>
                                                                            <Columns>
                                                                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                                                                </dx:GridViewDataTextColumn>
                                                                            </Columns>
                                                                        </dx:ASPxGridLookup>
                                                                        <asp:ObjectDataSource ID="odsEstadoEdicaoSocio" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.EstadoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.EstadoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <dx:ASPxLabel ID="ASPxLabel37" runat="server" Text="CEP:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                    </td>
                                                                    <td>
                                                                        <dx:ASPxTextBox ID="tbxCepEdicaoSocio" ClientInstanceName="tbxCepEdicaoSocio" runat="server" Width="80px" Theme="MetropolisBlue">
                                                                            <MaskSettings Mask="00000-000" />
                                                                            <ValidationSettings Display="Dynamic" ValidationGroup="valEditSocio">
                                                                                <RequiredField IsRequired="True" />
                                                                            </ValidationSettings>
                                                                        </dx:ASPxTextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </dx:PanelContent>
                                                    </PanelCollection>
                                                </dx:ASPxRoundPanel>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxCallbackPanel>
                        <br />
                        <div style="text-align: center;">
                            <dx:ASPxButton ID="btAtualizarSocioEdicao" ClientInstanceName="btAtualizarSocioEdicao" runat="server" AutoPostBack="false" Text="Atualizar sócio" Theme="MetropolisBlue" ValidationGroup="valEditSocio">
                                <Image IconID="actions_refresh2_16x16">
                                </Image>
                                <ClientSideEvents Click="function(s, e) {
                                                             s.SetEnabled(false);
                                                             if (ASPxClientEdit.ValidateGroup('valEditSocio')) {
                                                                 loadPanelAtualizarSocio.Show();
                                                                 callbackAtualizarSocio.PerformCallback();
                                                             } else {
                                                                 s.SetEnabled(true);
                                                             }
                                                         }" />
                            </dx:ASPxButton>
                            &nbsp;&nbsp;
                            <dx:ASPxButton ID="ASPxButton6" RenderMode="Link" AutoPostBack="false" Theme="MetropolisBlue" runat="server" Text="Cancelar">
                                <ClientSideEvents Click="function(s,e){popupEdicaoSocio.Hide();}" />
                            </dx:ASPxButton>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
            <dx:ASPxCallback ID="callbackAtualizarSocio" ClientInstanceName="callbackAtualizarSocio" OnCallback="callbackAtualizarSocio_Callback" runat="server">
                <ClientSideEvents CallbackComplete="function(s, e) {
                                                        if (e.result != 'erro') {
                                                            popupEdicaoSocio.Hide();
                                                            gvSocios.PerformCallback();
                                                        }
                                                    }"
                    EndCallback="function(s, e) {loadPanelAtualizarSocio.Hide();btAtualizarSocioEdicao.SetEnabled(true);}"
                    CallbackError="function(s, e) {loadPanelAtualizarSocio.Hide();}" />
            </dx:ASPxCallback>
            <dx:ASPxLoadingPanel ID="loadPanelAtualizarSocio" Theme="MetropolisBlue" ClientInstanceName="loadPanelAtualizarSocio" Modal="true" Text="Atualizando sócio..." runat="server"></dx:ASPxLoadingPanel>
            <dx:ASPxHiddenField ID="hfEdicaoSocio" ClientInstanceName="hfEdicaoSocio" runat="server"></dx:ASPxHiddenField>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxLoadingPanel ID="loadPanelEditarSocio" ClientInstanceName="loadPanelEditarSocio" Modal="true" Text="Carregando sócio para edição" runat="server" Theme="MetropolisBlue"></dx:ASPxLoadingPanel>
<dx:ASPxPopupControl ID="popupConfirmacaoExcluirSocio" runat="server" Modal="True" ShowHeader="False" Theme="MetropolisBlue" Width="400px" ClientInstanceName="popupConfirmacaoExcluirSocio" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <div align="center">
                <table style="width: 100%">
                    <tr>
                        <td colspan="2">
                            <dx:ASPxLabel ID="lblMsgExcluirSocio" ClientInstanceName="lblMsgExcluirSocio" runat="server" Text="Deseja realmente excluir o sócio " Theme="MetropolisBlue" Font-Size="Medium">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2"><br /></td>
                    </tr>
                    <tr>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="btExcluirSocio" ClientInstanceName="btExcluirSocio" AutoPostBack="false" runat="server" Text="Excluir" Theme="MetropolisBlue" Width="100px" Height="30px">
                                    <ClientSideEvents Click="function(s, e) {callbackExcluirSocio.PerformCallback(hfExcluirSocio.Get('cpf'));}" />
                                    <Image IconID="actions_apply_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="btCancelarExclusao" runat="server" AutoPostBack="false" Text="Cancelar" Theme="MetropolisBlue" RenderMode="Link" Width="80px">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 popupConfirmacaoExcluirSocio.Hide();
                                                                 hfExcluirSocio.Clear();
                                                             }" />
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
            <dx:ASPxHiddenField ID="hfExcluirSocio" ClientInstanceName="hfExcluirSocio" runat="server"></dx:ASPxHiddenField>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxCallback ID="callbackExcluirSocio" ClientInstanceName="callbackExcluirSocio" runat="server" OnCallback="callbackExcluirSocio_Callback">
    <ClientSideEvents BeginCallback="function(s, e) {
                                         loadPanelExcluirSocio.Show();
                                     }"
                      CallbackComplete="function(s, e) {
                                            gvSocios.PerformCallback();
                                            loadPanelExcluirSocio.Hide();
                                            hfExcluirSocio.Clear();
                                            popupConfirmacaoExcluirSocio.Hide();
                                        }"
                      CallbackError="function(s, e) {
                                            loadPanelExcluirSocio.Hide();
                                            hfExcluirSocio.Clear();
                                            popupConfirmacaoExcluirSocio.Hide();
                                        }" />
</dx:ASPxCallback>
<dx:ASPxLoadingPanel ID="loadPanelExcluirSocio" ClientInstanceName="loadPanelExcluirSocio" Modal="true" Text="Excluindo sócio..." runat="server" Theme="MetropolisBlue"></dx:ASPxLoadingPanel>