<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCPracaEmpEndereco.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControls.UCPracaEmpEndereco" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<link rel="stylesheet" type="text/css" href="../../../Utils/Tooltip.css">




<dx:ASPxRoundPanel ID="ASPxRoundPanel1" ClientVisible="false" ClientInstanceName="rpEndereco" runat="server" Width="100%" HeaderText="Endereço" Theme="MetropolisBlue">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxPanel ID="panelUnicoEndereco" ClientInstanceName="panelUnicoEndereco" runat="server" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <table style="width: 100%">
                            <tr>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel1" ClientInstanceName="lblRuaLocalizacao" runat="server" Text="Rua para localização" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel2" ClientInstanceName="lblNumeroEndereco" runat="server" Text="Nrº" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxComboBox ID="cbxLogradouro" ClientInstanceName="cbxLogradouro" runat="server" ValueType="System.Int32" Theme="MetropolisBlue" Width="100%" DataSourceID="odsLogradouro" TextField="Descricao" ValueField="Id" IncrementalFilteringMode="Contains">
                                        <ClientSideEvents ValueChanged="function(s, e) {
	cbxBairro.PerformCallback();
    if (cbxUsarEnderecoFisico.GetChecked())
        PreencherComEnderecoFisico();
}" />
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxComboBox>
                                </td>
                                <td style="width: 100px">
                                    <dx:ASPxTextBox ID="tbxNumeroEndereco" ClientInstanceName="tbxNumeroEndereco" MaxLength="8" runat="server" Width="100px" Theme="MetropolisBlue">
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                        <ClientSideEvents LostFocus="function(s, e) {
                                                                                     if (cbxUsarEnderecoFisico.GetChecked())
                                                                                         PreencherComEnderecoFisico();
                                                                                 }" />
                                    </dx:ASPxTextBox>
                                </td>
                            </tr>
                        </table>
                        <table style="width: 100%">
                            <tr>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel3" ClientInstanceName="lblBairroLocalizacao" runat="server" Text="Bairro para localização" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="lblComplementoLocalizacaoEndereco" ForeColor="Silver" ClientInstanceName="lblComplementoLocalizacaoEndereco" runat="server" Text="Complemento" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel5" ClientInstanceName="lblCep" runat="server" Text="CEP" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxComboBox ID="cbxBairro" ClientInstanceName="cbxBairro" runat="server" ValueType="System.Int32" Theme="MetropolisBlue" Width="100%" DataSourceID="odsBairro" IncrementalFilteringMode="Contains" TextField="Descricao" ValueField="Id" OnCallback="cbxBairro_Callback">
                                        <ClientSideEvents ValueChanged="function(s, e) {
                                                                                        if (cbxUsarEnderecoFisico.GetChecked())
                                                                                            PreencherComEnderecoFisico();
                                                                                    }" />
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxComboBox>
                                </td>
                                <td>
                                    <dx:ASPxTextBox ID="tbxComplementoLocalizacao" ClientInstanceName="tbxComplementoLocalizacao" runat="server" Width="100%" Theme="MetropolisBlue">
                                        <ClientSideEvents LostFocus="function(s, e) {
                                                                                     if (cbxUsarEnderecoFisico.GetChecked())
                                                                                         PreencherComEnderecoFisico();
                                                                                 }" />
                                    </dx:ASPxTextBox>
                                </td>
                                <td style="width: 100px">
                                    <dx:ASPxTextBox ID="tbxCep" ClientInstanceName="tbxCep" runat="server" Width="100px" Theme="MetropolisBlue">
                                        <ClientSideEvents LostFocus="function(s, e) {
                                                                                     if (cbxUsarEnderecoFisico.GetChecked())
                                                                                         PreencherComEnderecoFisico();
                                                                                 }" />
                                    </dx:ASPxTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <dx:ASPxLabel ID="ASPxLabel6" ClientInstanceName="lblAreaTotal" runat="server" Text="Área total utilizada:" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <table>
                                        <tr>
                                            <td>
                                                <dx:ASPxSpinEdit ID="spinAreaTotal" ClientInstanceName="spinAreaTotal" runat="server" Number="0" HorizontalAlign="Right" MaxValue="99999999999" NullText="0" Theme="MetropolisBlue" Width="90px" AllowMouseWheel="False">
                                                    <SpinButtons ShowIncrementButtons="False">
                                                    </SpinButtons>
                                                </dx:ASPxSpinEdit>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel7" ClientInstanceName="lblM2" runat="server" Text="m²"></dx:ASPxLabel>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
            <div class="tooltip">
                <span class="tooltiptext">Selecione o imóvel principal</span>
                <dx:ASPxGridView ID="gvEnderecos" ClientVisible="false" ClientInstanceName="gvEnderecos" runat="server" AutoGenerateColumns="False" EnableTheming="True" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%">
                    <Columns>
                        <dx:GridViewCommandColumn ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="0" Width="50px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Rua" FieldName="Logradouro.Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Width="70px" Caption="Nrº" FieldName="Numero" ShowInCustomizationForm="True" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Bairro" FieldName="Bairro.Descricao" ShowInCustomizationForm="True" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Complemento" FieldName="Complemento" ShowInCustomizationForm="True" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Width="70px" Caption="CEP" FieldName="Cep" ShowInCustomizationForm="True" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Logradouro.Id" FieldName="Logradouro.Id" Visible="false">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Bairro.Id" FieldName="Bairro.Id" Visible="false">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" ColumnResizeMode="NextColumn" />
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Endereços da Consulta" />
                </dx:ASPxGridView>
            </div>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
<asp:ObjectDataSource ID="odsLogradouro" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.LogradouroCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="GetLogadourosAtivos" TypeName="FEESC.Model.BLL.Siatu.LogradouroBLL" UpdateMethod="Update"></asp:ObjectDataSource>
<asp:ObjectDataSource ID="odsBairro" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.BairroCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="getBairroLogradouros" TypeName="FEESC.Model.BLL.Siatu.BairroBLL" UpdateMethod="Update" OnSelecting="odsBairro_Selecting">
    <SelectParameters>
        <asp:Parameter Name="idLogradouro" Type="Int32" />
    </SelectParameters>
</asp:ObjectDataSource>
