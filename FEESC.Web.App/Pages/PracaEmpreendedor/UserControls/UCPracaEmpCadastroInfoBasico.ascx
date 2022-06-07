<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCPracaEmpCadastroInfoBasico.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControls.UCPracaEmpCadastroInfoBasico" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<style>
    td {
        padding-right: 2px;
    }
</style>
<script type="text/javascript">

    function exibeMensagensaviso(txto) {             
        insereTextoAviso('info', txto);
        escondeMostraElemento('avisos');
    }

    function insereTextoAviso(el, texto) {
        //console.log(el);
        //console.log(texto);
        document.getElementById(el).innerHTML = texto;
    }

    function escondeMostraElemento(el) {
        
        var display = document.getElementById(el).style.display;
        if (display == "none")
            document.getElementById(el).style.display = 'block';
        else
            document.getElementById(el).style.display = 'none';

        console.log(display);
    }

</script>
<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Theme="MetropolisBlue" HeaderText="Informações Básicas" ClientVisible="false" ClientInstanceName="rpInfoBasico" Width="100%">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">

             <div class="container atividades">
                <div class="row">
                    <div class="col-sm-12">
                        <div id="avisos" style="display: none">
                            <div id="" class="alert alert-warning" role="alert">
                                <h3 id="info">-</h3>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

            <table style="width: 100%">
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel100" ClientInstanceName="lblSpinCmcInfBasc" runat="server" Theme="MetropolisBlue" Text="CMC" />
                    </td>
                     <td>
                        <dx:ASPxLabel ID="ASPxLabel1" ClientInstanceName="lblSpinProtocoloREginInfBasic" runat="server" Theme="MetropolisBlue" Text="Protocolo Regin" />
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel200" ClientInstanceName="lblCpfCnpjInfBasc" runat="server" Theme="MetropolisBlue" Text="CNPJ" />
                    </td>
                     <td>
                        <dx:ASPxLabel ID="ASPxLabel2" ClientInstanceName="lblSpinProtocoloLegalizacao" runat="server" Theme="MetropolisBlue" Text="Protocolo Legalização Regin" />
                    </td>
                </tr>
                <tr>
                    <td style="width: 80px">
                        <dx:ASPxSpinEdit ID="spinCmc" ClientInstanceName="spinCmc" runat="server" AllowMouseWheel="False" MaxLength="6" EnableTheming="True" NumberType="Integer" Theme="MetropolisBlue" Width="100%">
                            <ClientSideEvents GotFocus="function(s, e){ exibeMensagensaviso('Se você iniciou o processo pela Junta Comercial, pesquise por Protocolo, pois o processo sera encaminhado automaticamente.');}"
                               
                                
                                 LostFocus="function(s, e) {
                                  escondeMostraElemento('avisos');
                                                                if (rblTipoServico.GetValue() == 6 && s.GetValue().toString() != '') {
                                                                    loadPanelVerifEmpresaReativacao.Show();
                                                                    cbVerificaEmpresaParaReativacao.PerformCallback(s.GetValue().toString());
                                                                } else if (rblTipoServico.GetValue() != 1 && s.GetValue().toString() != '') {
                                                                    cpTudo.PerformCallback('true');
                                                                }
                               
                                                            }" />
                            <SpinButtons Enabled="False" ShowIncrementButtons="False">
                            </SpinButtons>
                        </dx:ASPxSpinEdit>
                    </td>
                    <td>
                          <dx:ASPxTextBox ID="txtProtocoloRegin" ClientInstanceName="txtProtocoloRegin" ClientEnabled="false" runat="server" AllowMouseWheel="False"  EnableTheming="True" NumberType="Integer" Theme="MetropolisBlue" Width="100%">
                            <ClientSideEvents 
                                GotFocus="function(s, e){ exibeMensagensaviso('Se você iniciou o processo diretamente no municipio de Blumenau, pesquise por cmc.');}"
                               
                                LostFocus="function(s, e) {
                                  escondeMostraElemento('avisos');
                                                                if (rblTipoServico.GetValue() == 6 && s.GetValue().toString() != '') {
                                                                    loadPanelVerifEmpresaReativacao.Show();
                                                                    cbVerificaEmpresaParaReativacao.PerformCallback(s.GetValue().toString());
                                                                } else if (rblTipoServico.GetValue() != 1 && s.GetValue().toString() != '') {
                                                                    cpTudo.PerformCallback('true');
                                                                }
                               escondeMostraElemento('avisos');
                                                            }" />                           
                        </dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCnpjCpf" ClientInstanceName="tbxCnpjCpf" Theme="MetropolisBlue" runat="server" Width="120px" MaxLength="18">
                            <ClientSideEvents KeyPress="function(s,e){AplicarMascaraCnpj(s);}"
                                LostFocus="function(s, e) {
                                               s.SetIsValid(true);
                                               if (rblTipoServico.GetValue() == 1 && s.GetText() != '') {
                                                   loadPanelVerificaCnpj.Show();
                                                   if (cnpjEhValido(s.GetText())) {
                                                       cbVerificaCnpj.PerformCallback(s.GetText());
                                                   } else {
                                                       loadPanelVerificaCnpj.Hide();
                                                       MostrarAvisoPopup('O CNPJ informado é inválido, favor informar outro.');
                                                   }
                                               }
                                           }" />
                            <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                        <dx:ASPxLoadingPanel ID="loadPanelVerificaCnpj" ClientInstanceName="loadPanelVerificaCnpj" Theme="MetropolisBlue" Text="Validando CNPJ" Modal="true" runat="server"></dx:ASPxLoadingPanel>
                        <dx:ASPxCallback ID="cbVerificaCnpj" ClientInstanceName="cbVerificaCnpj" runat="server" OnCallback="cbVerificaCnpj_Callback">
                            <ClientSideEvents CallbackComplete="function(s, e) {
                                                                    if (e.result) {
                                                                        if (e.result == 'bicimExistente') {
                                                                            MostrarAvisoPopup('Já existe um boletim de inclusão em aberto para este CNPJ.');
                                                                        } else {
                                                                            MostrarAvisoPopup('Este estabelecimento (' + tbxCnpjCpf.GetText() + ') já está inscrito na Prefeitura Municipal de Blumenau sob o CMC ' + e.result.trim() + '.');
                                                                        }
                                                                    }
                                                                }"
                                EndCallback="function(s, e) {loadPanelVerificaCnpj.Hide();}" />
                        </dx:ASPxCallback>
                    </td>

                      <td>
                           
                          <dx:ASPxTextBox ID="txtProtocoloLegalizacao" ClientInstanceName="txtProtocoloLegalizacao" ClientEnabled="false" runat="server" AllowMouseWheel="False"  EnableTheming="True" NumberType="Integer" Theme="MetropolisBlue" Width="100%">
               <%--             <ClientSideEvents 
                                GotFocus="function(s, e){ exibeMensagensaviso('Se você iniciou o processo diretamente no municipio de Blumenau, pesquise por cmc.');}"
                               
                                LostFocus="function(s, e) {
                                  escondeMostraElemento('avisos');
                                                                if (rblTipoServico.GetValue() == 6 && s.GetValue().toString() != '') {
                                                                    loadPanelVerifEmpresaReativacao.Show();
                                                                    cbVerificaEmpresaParaReativacao.PerformCallback(s.GetValue().toString());
                                                                } else if (rblTipoServico.GetValue() != 1 && s.GetValue().toString() != '') {
                                                                    cpTudo.PerformCallback('true');
                                                                }
                               escondeMostraElemento('avisos');
                                                            }" />    --%>                       
                        </dx:ASPxTextBox>
                   
                      </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <th style="text-align: left">
                        <dx:ASPxLabel ID="lblRazSocialInfBasico" ClientInstanceName="lblRazSocialInfBasico" runat="server" Text="Razão social" Theme="MetropolisBlue" />
                    </th>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxTextBox ID="tbxRazaoSocial" ClientInstanceName="tbxRazaoSocial" runat="server" Width="100%" Theme="MetropolisBlue" MaxLength="100">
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
                        <dx:ASPxLabel ID="ASPxLabel300" ClientInstanceName="lblNomeFantasiaInfBasc" runat="server" Text="Nome fantasia" Theme="MetropolisBlue" />
                    </th>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxTextBox ID="tbxNomeFantasia" ClientInstanceName="tbxNomeFantasia" runat="server" Width="100%" Theme="MetropolisBlue" MaxLength="100">
                            <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                <RequiredField IsRequired="false" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <th style="text-align: left">
                        <dx:ASPxLabel ID="lblRazSocialAntInfBasico" ClientInstanceName="lblRazSocialAntInfBasico" runat="server" Theme="MetropolisBlue" Text="Razão social anterior (Somente no caso de alteração)" />
                    </th>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxTextBox ID="tbxRazaoSocialAnterior" ClientInstanceName="tbxRazaoSocialAnterior" Theme="MetropolisBlue" runat="server" Width="100%" MaxLength="100"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <th style="text-align: left">
                        <dx:ASPxLabel ID="ASPxLabel400" ClientInstanceName="lblDtAberturaInfBasc" runat="server" Theme="MetropolisBlue" Text="Data de abertura" />
                    </th>
                    <th style="text-align: left">
                        <dx:ASPxLabel ID="ASPxLabel500" ClientInstanceName="lblDtEncerramentoInfBasc" runat="server" Theme="MetropolisBlue" Text="Data de encerramento" />
                    </th>
                    <th style="text-align: left">
                        <dx:ASPxLabel runat="server" ID="lblNaturezaJuridica" ClientInstanceName="lblNaturezaJuridica" Theme="MetropolisBlue" Text="Natureza jurídica" />
                    </th>
                    <th></th>
                    <th style="text-align: left">
                        <dx:ASPxLabel runat="server" ClientVisible="false" ClientInstanceName="labelCnpjMatriz" ID="labelCnpjMatriz" Theme="MetropolisBlue" Text="CNPJ Matriz" />
                    </th>
                </tr>
                <tr>
                    <td style="width: 170px">
                        <dx:ASPxDateEdit UseMaskBehavior="true" ID="dtAbertura" ClientInstanceName="dtAbertura" runat="server" Theme="MetropolisBlue">
                            <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxDateEdit>
                    </td>
                    <td style="width: 170px">
                        <dx:ASPxDateEdit UseMaskBehavior="true" ID="dtEncerramento" ClientInstanceName="dtEncerramento" AllowNull="true" runat="server" Theme="MetropolisBlue">
                        </dx:ASPxDateEdit>
                    </td>
                    <td style="width: 225px">
                        <dx:ASPxGridLookup ID="gridLkpNaturezaJuridica" runat="server" ClientInstanceName="gridLkpNaturezaJuridica" Width="100%"
                            KeyFieldName="Id" AutoGenerateColumns="False" DataSourceID="odsNaturezaJuridica" OnLoad="gridLkpNaturezaJuridica_Load"
                            MultiTextSeparator="-" TextFormatString="{0} - {1}" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" Theme="MetropolisBlue">
                            <ClientSideEvents GotFocus="function(s, e) { s.ShowDropDown(); }"
                                ValueChanged="function(s, e) {
                                                  cbxEhMei.SetVisible(s.GetValue().startsWith('2135'));
                                                  if (cbxEhMei.GetChecked())
                                                      cbxEhMei.SetChecked(!s.GetValue().startsWith('2135'));
                                              }" />
                            <GridViewProperties>
                                <Settings ShowFilterRow="true" />
                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" EnableRowHotTrack="True"></SettingsBehavior>
                                <SettingsPager PageSize="6">
                                </SettingsPager>
                            </GridViewProperties>
                            <Columns>
                                <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" ShowInCustomizationForm="True" VisibleIndex="0" Width="50px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                            <ValidationSettings Display="Dynamic" ValidationGroup="grupoboletim">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxGridLookup>
                        <asp:ObjectDataSource ID="odsNaturezaJuridica" runat="server" DataObjectTypeName="FEESC.Model.CDL.SiatuWeb.PessoaNaturezaJuridicaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.SiatuWeb.PessoaNaturezaJuridicaBLL" UpdateMethod="Update">
                            <SelectParameters>
                                <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                        <%--<dx:ASPxTextBox ID="txtNaturezaJuridica" ReadOnly="true" runat="server" Width="170px"></dx:ASPxTextBox>--%>
                    </td>
                    <td style="width: 65px">
                        <dx:ASPxCheckBox ID="cbxEhMei" ClientInstanceName="cbxEhMei" Text="É MEI" ClientVisible="false" runat="server" Theme="MetropolisBlue"></dx:ASPxCheckBox>
                    </td>
                    <td style="width: 130px">
                        <dx:ASPxTextBox ID="tbxCnpjMatriz" ClientInstanceName="tbxCnpjMatriz" ClientVisible="false" ReadOnly="true" runat="server" Width="130px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <th style="text-align: left;">
                        <dx:ASPxLabel ID="ASPxLabel700" ClientInstanceName="lblTipoDeEmpresa" runat="server" Theme="MetropolisBlue" Text="Tipo de empresa" />
                    </th>
                    <th style="text-align: left">
                        <dx:ASPxLabel ID="ASPxLabel800" runat="server" Theme="MetropolisBlue" Text="Observação" />
                    </th>
                </tr>
                <tr valign="top">
                    <td style="width: 100px">
                        <dx:ASPxRadioButtonList ID="rbTipoEmpresa" ClientInstanceName="rbTipoEmpresa" ValueType="System.Int32" runat="server" RepeatDirection="Vertical" Theme="MetropolisBlue" Width="140px" ItemSpacing="10px">
                            <Items>
                                <dx:ListEditItem Text="Matriz" Value="1" />
                                <dx:ListEditItem Text="Filial" Value="2" />
                                <dx:ListEditItem Text="Unidade auxiliar" Value="3" />
                            </Items>
                            <ValidationSettings Display="Dynamic" ValidationGroup="grupoboletim" SetFocusOnError="True">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxRadioButtonList>
                    </td>
                    <td>
                        <dx:ASPxMemo ID="memoObservacao" runat="server" Height="97px" Width="100%" Theme="MetropolisBlue" MaxLength="4000"></dx:ASPxMemo>
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <td>
                        <dx:ASPxTextBox ID="tbxNumeroSocios" ReadOnly="true" Caption="Nº de sócios" ClientEnabled="false"
                            runat="server" Width="40px" Theme="MetropolisBlue">
                        </dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxSpinEdit ID="spinNrEmpregado" Caption="Nº de empregados" ClientEnabled="false"
                            ClientInstanceName="spinNrEmpregado" runat="server" AllowNull="true" Width="40px" MinValue="0" MaxValue="999999999"
                            NumberType="Integer" Theme="MetropolisBlue" ReadOnly="true">
                            <SpinButtons ShowIncrementButtons="False">
                            </SpinButtons>
                        </dx:ASPxSpinEdit>
                    </td>
                    <td style="width: 100px;">
                        <dx:ASPxTextBox ID="tbxTotalPessoasEnvolvidas" ReadOnly="true" ClientEnabled="false" Caption="Nº total de pessoas envolvidas"
                            runat="server" Width="40px" Theme="MetropolisBlue">
                        </dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxTelComercial" Caption="Telefone comercial" ClientInstanceName="tbxTelComercial" runat="server"
                            Theme="MetropolisBlue" MaxLength="15">
                            <MaskSettings Mask="(00) CCCCCCCCCC" IncludeLiterals="None" PromptChar=" " />
                            <ValidationSettings Display="None"></ValidationSettings>
                        </dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <th style="text-align: left;">
                        <dx:ASPxLabel ID="ASPxLabel1100" ClientInstanceName="lblEmail" runat="server" Theme="MetropolisBlue" Text="E-mail" />
                    </th>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxTextBox ID="tbxEmail" ClientInstanceName="tbxEmail" runat="server" Width="100%" Theme="MetropolisBlue" MaxLength="200">
                            <ValidationSettings Display="Dynamic" SetFocusOnError="True" ValidationGroup="grupoboletim">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
<dx:ASPxCallback ID="cbVerificaEmpresaParaReativacao" ClientInstanceName="cbVerificaEmpresaParaReativacao" runat="server" OnCallback="cbVerificaEmpresaParaReativacao_Callback">
    <ClientSideEvents CallbackComplete="function(s, e) {
                                            if (e.result == 'nok') {
                                                loadPanelVerifEmpresaReativacao.Hide();
                                                MostrarAvisoPopup('Esta empresa não se encontra desativada.');
                                                btGravar.SetEnabled(false);
                                            } else if (e.result == 'null') {
                                                loadPanelVerifEmpresaReativacao.Hide();
                                                MostrarAvisoPopup('Não existe nenhuma empresa com o CMC ' + spinCmc.GetText() + '.');
                                                btGravar.SetEnabled(false);
                                            } else {
                                                tbxCnpjCpf.SetText(e.result);
                                                btGravar.SetEnabled(true);
                                            }
                                        }"
        EndCallback="function(s, e) {loadPanelVerifEmpresaReativacao.Hide();}" />
</dx:ASPxCallback>
<dx:ASPxLoadingPanel ID="loadPanelVerifEmpresaReativacao" Theme="MetropolisBlue" ClientInstanceName="loadPanelVerifEmpresaReativacao" Modal="true" Text="Verificando CMC, por favor aguarde..." runat="server"></dx:ASPxLoadingPanel>
