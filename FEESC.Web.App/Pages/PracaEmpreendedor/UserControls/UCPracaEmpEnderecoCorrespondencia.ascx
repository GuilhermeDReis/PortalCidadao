<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCPracaEmpEnderecoCorrespondencia.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControls.UCPracaEmpEnderecoCorrespondencia" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<script type="text/javascript">

    function TrocarLocalParaPreenchimentoDeEndereco(resideEmBnu) {
        panelNaoResideEmBnu.SetVisible(!resideEmBnu);
        panelEnderecoResideBnu.SetVisible(resideEmBnu);
    }

    function PreencherComEnderecoFisico() {
        //Preenche o endereço com o endeço físico selecionado no UCPracaEmpEndereco.ascx
        cbxLogradouroResideBnu.SetValue(cbxLogradouro.GetValue());
        cbxLogradouroResideBnu.SetText(cbxLogradouro.GetText());
        tbxNumeroEnderecoResideBnu.SetText(tbxNumeroEndereco.GetText());
        cbxBairroResideBnu.SetValue(cbxBairro.GetValue());
        cbxBairroResideBnu.SetText(cbxBairro.GetText());
        tbxCompLocalizResideBnu.SetText(tbxComplementoLocalizacao.GetText());
        tbxCepResideBnu.SetText(tbxCep.GetText());
    }

    function MudarEstadoDosCamposResideBnu(estado) {
        cbxLogradouroResideBnu.SetEnabled(estado);
        cbxBairroResideBnu.SetEnabled(estado);
        tbxNumeroEnderecoResideBnu.SetEnabled(estado);
        tbxCompLocalizResideBnu.SetEnabled(estado);
        tbxCepResideBnu.SetEnabled(estado);

        lblLogradouroResideBnu.SetEnabled(estado);
        lblNumEndResideBnu.SetEnabled(estado);
        lblBairroLocalEnderCorrBnu.SetEnabled(estado);
        lblComplemLocalEnderCorrBnu.SetEnabled(estado);
        lblCepEnderCorrBnu.SetEnabled(estado);
    }

    function MudarEstadoDosCamposNaoResideBnu(estado) {
        tbxLogradouroNaoResideBnu.SetEnabled(estado);
        tbxBairroNaoResideBnu.SetEnabled(estado);
        tbxNumEnderecoNaoResideBnu.SetEnabled(estado);
        tbxComplementoNaoResideBnu.SetEnabled(estado);
        tbxCepNaoResideBnu.SetEnabled(estado);
    }

    function LimparCampos() {
        cbxLogradouroResideBnu.SetValue(null);
        cbxLogradouroResideBnu.SetText('');
        tbxNumeroEnderecoResideBnu.SetText('');
        cbxBairroResideBnu.SetValue(null);
        cbxBairroResideBnu.SetText('');
        tbxCompLocalizResideBnu.SetText('');
        tbxCepResideBnu.SetText('');
    }

</script>
<dx:ASPxRoundPanel ID="rpEnderecoCorrespondencia" ClientInstanceName="rpEnderecoCorrespondencia" ClientVisible="false" runat="server" HeaderText="Endereço de correspondência" Theme="MetropolisBlue" Width="100%">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <table style="width: 380px">
                <tr>
                    <td>
                        <dx:ASPxCheckBox ID="cbxUsarEnderecoFisico" ClientInstanceName="cbxUsarEnderecoFisico" runat="server" Text="Usar o endereço físico" Theme="MetropolisBlue">
                            <ClientSideEvents CheckedChanged="function(s, e) {
                                                                  if (s.GetChecked()) {
                                                                      TrocarLocalParaPreenchimentoDeEndereco(true);
                                                                      PreencherComEnderecoFisico();
                                                                      MudarEstadoDosCamposResideBnu(false);
                                                                      MudarEstadoDosCamposNaoResideBnu(false);
                                                                      cbxResideEmBnu.SetChecked(true);
                                                                  } else {
                                                                      LimparCampos();
                                                                      if (cbxResideEmBnu.GetChecked()) {
                                                                          MudarEstadoDosCamposResideBnu(true);
                                                                          MudarEstadoDosCamposNaoResideBnu(false);
                                                                      }
                                                                      cbxBairroResideBnu.PerformCallback();
                                                                  }
                                                              }" />
                        </dx:ASPxCheckBox>
                    </td>
                    <td>
                        <dx:ASPxCheckBox ID="cbxResideEmBnu" ClientInstanceName="cbxResideEmBnu" runat="server" Text="Reside em Blumenau" Theme="MetropolisBlue" Checked="True" CheckState="Checked">
                            <ClientSideEvents CheckedChanged="function(s, e) {
                                                                  TrocarLocalParaPreenchimentoDeEndereco(s.GetChecked());
                                                                  if (!s.GetChecked()) {
                                                                      cbxUsarEnderecoFisico.SetChecked(false);
                                                                      MudarEstadoDosCamposResideBnu(false);
                                                                      MudarEstadoDosCamposNaoResideBnu(true);
                                                                  } else if (s.GetChecked() && !cbxUsarEnderecoFisico.GetChecked()) {
                                                                      LimparCampos();
                                                                      MudarEstadoDosCamposResideBnu(true);
                                                                      MudarEstadoDosCamposNaoResideBnu(false);
                                                                      cbxBairroResideBnu.PerformCallback();
                                                                  }
                                                              }" />
                        </dx:ASPxCheckBox>
                    </td>
                </tr>
            </table>
            <br />
            <dx:ASPxPanel ID="panelEnderecoResideBnu" runat="server" ClientInstanceName="panelEnderecoResideBnu" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <table style="width: 100%">
                            <tr>
                                <td style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel1" ClientInstanceName="lblLogradouroResideBnu" runat="server" Text="Rua para localização" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                                <td style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel2" ClientInstanceName="lblNumEndResideBnu" runat="server" Text="Nrº" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxComboBox ID="cbxLogradouroResideBnu" ClientInstanceName="cbxLogradouroResideBnu" runat="server" ValueType="System.Int32" Theme="MetropolisBlue" Width="100%" DataSourceID="odsLogradouro" TextField="Descricao" ValueField="Id" IncrementalFilteringMode="Contains">
                                        <ClientSideEvents ValueChanged="function(s, e) {
    if (cbxUsarEnderecoFisico.GetChecked())
        cbxUsarEnderecoFisico.SetChecked(false);
	cbxBairroResideBnu.PerformCallback();
}" />
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxComboBox>
                                </td>
                                <td style="width: 100px">
                                    <dx:ASPxTextBox ID="tbxNumeroEnderecoResideBnu" ClientInstanceName="tbxNumeroEnderecoResideBnu" MaxLength="8" runat="server" Width="100px" Theme="MetropolisBlue">
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                        <ClientSideEvents TextChanged="function(s, e) {
                                                                           if (cbxUsarEnderecoFisico.GetChecked())
                                                                               cbxUsarEnderecoFisico.SetChecked(false);
                                                                       }" />
                                    </dx:ASPxTextBox>
                                </td>
                            </tr>
                        </table>
                        <table style="width: 100%">
                            <tr>
                                <td style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel3" ClientInstanceName="lblBairroLocalEnderCorrBnu" runat="server" Text="Bairro para localização" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                                <td style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel4" ClientInstanceName="lblComplemLocalEnderCorrBnu" runat="server" Text="Complemento" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                                <td style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel5" ClientInstanceName="lblCepEnderCorrBnu" runat="server" Text="CEP" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 330px">
                                    <dx:ASPxComboBox ID="cbxBairroResideBnu" ClientInstanceName="cbxBairroResideBnu" runat="server" ValueType="System.Int32" Theme="MetropolisBlue" Width="100%" DataSourceID="odsBairro" IncrementalFilteringMode="Contains" TextField="Descricao" ValueField="Id" OnCallback="cbxBairroResideBnu_Callback">
                                        <ClientSideEvents ValueChanged="function(s, e) {
                                                                            if (cbxUsarEnderecoFisico.GetChecked())
                                                                                cbxUsarEnderecoFisico.SetChecked(false);
                                                                        }" />
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxComboBox>
                                </td>
                                <td>
                                    <dx:ASPxTextBox ID="tbxCompLocalizResideBnu" ClientInstanceName="tbxCompLocalizResideBnu" runat="server" Width="100%" Theme="MetropolisBlue">
                                        <ClientSideEvents TextChanged="function(s, e) {
                                                                           if (cbxUsarEnderecoFisico.GetChecked())
                                                                               cbxUsarEnderecoFisico.SetChecked(false);
                                                                       }" />
                                    </dx:ASPxTextBox>
                                </td>
                                <td style="width: 100px">
                                    <dx:ASPxTextBox ID="tbxCepResideBnu" ClientInstanceName="tbxCepResideBnu" runat="server" Width="100px" Theme="MetropolisBlue">
                                        <ClientSideEvents TextChanged="function(s, e) {
                                                                           if (cbxUsarEnderecoFisico.GetChecked())
                                                                               cbxUsarEnderecoFisico.SetChecked(false);
                                                                       }" />
                                    </dx:ASPxTextBox>
                                </td>
                            </tr>
                        </table>
                        <asp:ObjectDataSource ID="odsLogradouro" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.LogradouroCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="GetLogadourosAtivos" TypeName="FEESC.Model.BLL.Siatu.LogradouroBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                        <asp:ObjectDataSource ID="odsBairro" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.BairroCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="getBairroLogradouros" TypeName="FEESC.Model.BLL.Siatu.BairroBLL" UpdateMethod="Update" OnSelecting="odsBairro_Selecting">
                            <SelectParameters>
                                <asp:Parameter Name="idLogradouro" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
            <dx:ASPxPanel ID="panelNaoResideEmBnu" runat="server" Width="100%" ClientInstanceName="panelNaoResideEmBnu" Theme="MetropolisBlue" ClientVisible="false">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <table style="width: 100%">
                            <tr>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel6" ClientInstanceName="lblRuaLocalEnderCorrespNResBnu" runat="server" Text="Rua para localização" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel7" ClientInstanceName="lblNumEnderCorrespNResBnu" runat="server" Text="Nrº" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxTextBox ID="tbxLogradouroNaoResideBnu" ClientInstanceName="tbxLogradouroNaoResideBnu" runat="server" Width="100%" Theme="MetropolisBlue">
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </td>
                                <td style="width: 100px">
                                    <dx:ASPxTextBox ID="tbxNumEnderecoNaoResideBnu" ClientInstanceName="tbxNumEnderecoNaoResideBnu" runat="server" Width="100px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                                </td>
                            </tr>
                        </table>
                        <table style="width: 100%">
                            <tr>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel8" ClientInstanceName="lblBairroLocalEnderCorrNaoBnu" runat="server" Text="Bairro para localização" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel9" ClientInstanceName="lblComplemLocalEnderCorrNaoBnu" runat="server" Text="Complemento" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                                <th style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel10" ClientInstanceName="lblCepEnderCorrNaoBnu" runat="server" Text="CEP" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </th>
                            </tr>
                            <tr>
                                <td style="width: 330px">
                                    <dx:ASPxTextBox ID="tbxBairroNaoResideBnu" ClientInstanceName="tbxBairroNaoResideBnu" runat="server" Width="100%" Theme="MetropolisBlue">
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </td>
                                <td>
                                    <dx:ASPxTextBox ID="tbxComplementoNaoResideBnu" ClientInstanceName="tbxComplementoNaoResideBnu" runat="server" Width="100%" Theme="MetropolisBlue"></dx:ASPxTextBox>
                                </td>
                                <td style="width: 100px">
                                    <dx:ASPxTextBox ID="tbxCepNaoResideBnu" ClientInstanceName="tbxCepNaoResideBnu" runat="server" Width="100px" Theme="MetropolisBlue">
                                    </dx:ASPxTextBox>
                                </td>
                            </tr>
                        </table>
                        <table style="width: 100%">
                            <tr>
                                <td style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel11" ClientInstanceName="lblEstadoCorresp" runat="server" Text="Estado"></dx:ASPxLabel>
                                </td>
                                <td style="text-align: left">
                                    <dx:ASPxLabel ID="ASPxLabel12" ClientInstanceName="lblMunicipioCorresp" runat="server" Text="Município"></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 200px">
                                    <dx:ASPxComboBox ID="cbxEstadoNaoResideBnu" runat="server" ValueType="System.Int32" Theme="MetropolisBlue" ClientInstanceName="cbxEstadoNaoResideBnu" DataSourceID="odsEstadoEndCorresp" IncrementalFilteringMode="Contains" TextField="Descricao" ValueField="Id" Width="100%">
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxComboBox>
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="cbxMunicipioNaoResideBnu" runat="server" ValueType="System.Int32" Theme="MetropolisBlue" ClientInstanceName="cbxMunicipioNaoResideBnu" DataSourceID="odsMunicipioEndCorresp" IncrementalFilteringMode="Contains" TextField="Descricao" ValueField="Id" Width="100%">
                                        <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxComboBox>
                                </td>
                            </tr>
                        </table>
                        <asp:ObjectDataSource ID="odsEstadoEndCorresp" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.EstadoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.EstadoBLL" UpdateMethod="Update">
                            <SelectParameters>
                                <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                        <asp:ObjectDataSource ID="odsMunicipioEndCorresp" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.MunicipioCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.MunicipioBLL" UpdateMethod="Update">
                            <SelectParameters>
                                <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>