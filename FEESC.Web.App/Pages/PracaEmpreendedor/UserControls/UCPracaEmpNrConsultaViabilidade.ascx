<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCPracaEmpNrConsultaViabilidade.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControls.UCPracaEmpNrConsultaViabilidade" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<script type="text/javascript">

    function HabilitarCamposNecessariosEMostrarPanels() {
        lblRazSocialAntInfBasico.SetEnabled(true);
        lblDtEncerramentoInfBasc.SetEnabled(true);
        lblDtAberturaInfBasc.SetEnabled(true);
        lblSpinCmcInfBasc.SetEnabled(true);
        lblCpfCnpjInfBasc.SetEnabled(true);
        lblNomeFantasiaInfBasc.SetEnabled(true);
        dtEncerramento.SetEnabled(true);
        spinCmc.SetEnabled(true);
        tbxCnpjCpf.SetEnabled(true);
        dtAbertura.SetEnabled(true);
        tbxNomeFantasia.SetEnabled(true);
        lblRuaLocalizacao.SetEnabled(true);
        lblNumeroEndereco.SetEnabled(true);
        lblBairroLocalizacao.SetEnabled(true);
        lblCep.SetEnabled(true);
        lblAreaTotal.SetEnabled(true);
        lblM2.SetEnabled(true);
        lblRazSocialInfBasico.SetEnabled(true);
        tbxRazaoSocial.SetEnabled(true);
        gridLkpNaturezaJuridica.SetEnabled(true);
        lblNaturezaJuridica.SetEnabled(true);
        rbTipoEmpresa.SetEnabled(true);
        tbxTelComercial.SetEnabled(true);
        lblTipoDeEmpresa.SetEnabled(true);
        tbxEmail.SetEnabled(true);
        lblEmail.SetEnabled(true);
        lblComplementoLocalizacaoEndereco.SetEnabled(true);
        tbxComplementoLocalizacao.SetEnabled(true);
        cbxUsarEnderecoFisico.SetEnabled(true);
        cbxResideEmBnu.SetEnabled(true);
        lblLogradouroResideBnu.SetEnabled(true);
        lblNumEndResideBnu.SetEnabled(true);
        cbxLogradouroResideBnu.SetEnabled(true);
        tbxNumeroEnderecoResideBnu.SetEnabled(true);
        lblBairroLocalEnderCorrBnu.SetEnabled(true);
        lblComplemLocalEnderCorrBnu.SetEnabled(true);
        lblCepEnderCorrBnu.SetEnabled(true);
        cbxBairroResideBnu.SetEnabled(true);
        tbxCompLocalizResideBnu.SetEnabled(true);
        tbxCepResideBnu.SetEnabled(true);
        lblRuaLocalEnderCorrespNResBnu.SetEnabled(true);
        lblNumEnderCorrespNResBnu.SetEnabled(true);
        tbxLogradouroNaoResideBnu.SetEnabled(true);
        tbxNumEnderecoNaoResideBnu.SetEnabled(true);
        lblBairroLocalEnderCorrNaoBnu.SetEnabled(true);
        lblComplemLocalEnderCorrNaoBnu.SetEnabled(true);
        lblCepEnderCorrNaoBnu.SetEnabled(true);
        tbxBairroNaoResideBnu.SetEnabled(true);
        tbxComplementoNaoResideBnu.SetEnabled(true);
        tbxCepNaoResideBnu.SetEnabled(true);
        lblEstadoCorresp.SetEnabled(true);
        lblMunicipioCorresp.SetEnabled(true);
        cbxEstadoNaoResideBnu.SetEnabled(true);
        cbxMunicipioNaoResideBnu.SetEnabled(true);
        SetEnabledCamposContador(true);
        SetEnabledCamposSocios(true);
        switch (rblTipoServico.GetValue()) {
            case 1:
                console.log('Entrou no metodo para desabilitar campos tipo de serviço - ' + rblTipoServico.GetValue());

                //lblComplementoLocalizacaoEndereco.SetEnabled(false);
                tbxRazaoSocialAnterior.SetEnabled(false);
                dtEncerramento.SetEnabled(false);
                spinCmc.SetEnabled(false);
                lblSpinCmcInfBasc.SetEnabled(false);
                lblDtEncerramentoInfBasc.SetEnabled(false);
                lblRazSocialAntInfBasico.SetEnabled(false);
                cbxLogradouro.SetEnabled(false);
                tbxNumeroEndereco.SetEnabled(false);
                cbxBairro.SetEnabled(false);
                tbxCep.SetEnabled(false);
                spinAreaTotal.SetEnabled(false);
                lblRuaLocalizacao.SetEnabled(false);
                lblNumeroEndereco.SetEnabled(false);
                lblBairroLocalizacao.SetEnabled(false);
                lblCep.SetEnabled(false);
                lblAreaTotal.SetEnabled(false);
                lblM2.SetEnabled(false);
                break;
            case 2:
            case 4:
                console.log('Entrou no metodo para desabilitar campos tipo de serviço - ' + rblTipoServico.GetValue());

                //lblComplementoLocalizacaoEndereco.SetEnabled(false);
                tbxCnpjCpf.SetEnabled(false);
                dtAbertura.SetEnabled(false);
                dtEncerramento.SetEnabled(false);
                tbxRazaoSocialAnterior.SetEnabled(false);
                lblCpfCnpjInfBasc.SetEnabled(false);
                lblDtEncerramentoInfBasc.SetEnabled(false);
                lblDtAberturaInfBasc.SetEnabled(false);
                lblRazSocialAntInfBasico.SetEnabled(false);
                tbxNomeFantasia.SetEnabled(true);
                lblNomeFantasiaInfBasc.SetEnabled(true);
                cbxLogradouro.SetEnabled(false);
                tbxNumeroEndereco.SetEnabled(false);
                cbxBairro.SetEnabled(false);
                tbxCep.SetEnabled(false);
                spinAreaTotal.SetEnabled(false);
                lblRuaLocalizacao.SetEnabled(false);
                lblNumeroEndereco.SetEnabled(false);
                lblBairroLocalizacao.SetEnabled(false);
                lblCep.SetEnabled(false);
                lblAreaTotal.SetEnabled(false);
                lblM2.SetEnabled(false);
                break;
            case 5:
             
                console.log('Entrou no metodo para desabilitar campos tipo de serviço - ' + rblTipoServico.GetValue());
                //lblComplementoLocalizacaoEndereco.SetEnabled(false);
                tbxCnpjCpf.SetEnabled(false);
                dtAbertura.SetEnabled(false);
                dtEncerramento.SetEnabled(false);
                tbxRazaoSocialAnterior.SetEnabled(false);
                tbxNomeFantasia.SetEnabled(true);
                lblNomeFantasiaInfBasc.SetEnabled(true);
                lblCpfCnpjInfBasc.SetEnabled(false);
                lblDtEncerramentoInfBasc.SetEnabled(false);
                lblDtAberturaInfBasc.SetEnabled(false);
                lblRazSocialAntInfBasico.SetEnabled(false);
                cbxLogradouro.SetEnabled(false);
                tbxNumeroEndereco.SetEnabled(false);
                cbxBairro.SetEnabled(false);
                tbxCep.SetEnabled(false);
                spinAreaTotal.SetEnabled(false);
                lblRuaLocalizacao.SetEnabled(false);
                lblNumeroEndereco.SetEnabled(false);
                lblBairroLocalizacao.SetEnabled(false);
                lblCep.SetEnabled(false);
                lblAreaTotal.SetEnabled(false);
                lblM2.SetEnabled(false);
                break;
            case 3:
                console.log('Entrou no metodo para desabilitar campos tipo de serviço - ' + rblTipoServico.GetValue());
                tbxCnpjCpf.SetEnabled(false);
                tbxRazaoSocialAnterior.SetEnabled(false);
                dtAbertura.SetEnabled(false);
                lblDtAberturaInfBasc.SetEnabled(false);
                lblRazSocialAntInfBasico.SetEnabled(false);
                lblCpfCnpjInfBasc.SetEnabled(false);
                cbxLogradouro.SetEnabled(true);
                tbxNumeroEndereco.SetEnabled(true);
                cbxBairro.SetEnabled(true);
                tbxCep.SetEnabled(true);
                spinAreaTotal.SetEnabled(true);
                lblRuaLocalizacao.SetEnabled(true);
                lblNumeroEndereco.SetEnabled(true);
                lblBairroLocalizacao.SetEnabled(true);
                lblCep.SetEnabled(true);
                lblAreaTotal.SetEnabled(true);
                lblM2.SetEnabled(true);
                break;
            case 6:
                console.log('Entrou no metodo para desabilitar campos tipo de serviço - ' + rblTipoServico.GetValue());
                //lblComplementoLocalizacaoEndereco.SetEnabled(false);
                tbxRazaoSocialAnterior.SetEnabled(false);
                dtEncerramento.SetEnabled(false);
                lblDtEncerramentoInfBasc.SetEnabled(false);
                lblRazSocialAntInfBasico.SetEnabled(false);
                cbxLogradouro.SetEnabled(false);
                tbxNumeroEndereco.SetEnabled(false);
                cbxBairro.SetEnabled(false);
                tbxCep.SetEnabled(false);
                tbxCnpjCpf.SetEnabled(false);
                lblCpfCnpjInfBasc.SetEnabled(false);
                spinAreaTotal.SetEnabled(false);
                lblRuaLocalizacao.SetEnabled(false);
                lblNumeroEndereco.SetEnabled(false);
                lblBairroLocalizacao.SetEnabled(false);
                lblCep.SetEnabled(false);
                lblAreaTotal.SetEnabled(false);
                lblM2.SetEnabled(false);
                lblSpinCmcInfBasc.SetEnabled(true);
                spinCmc.SetEnabled(true);
                tbxNomeFantasia.SetEnabled(true);
                lblNomeFantasiaInfBasc.SetEnabled(true);
                break;
            case 9:
                console.log('Entrou no metodo para desabilitar campos tipo de serviço - ' + rblTipoServico.GetValue());
                tbxCnpjCpf.SetEnabled(false);
                dtAbertura.SetEnabled(false);
                dtEncerramento.SetEnabled(false);
                tbxRazaoSocialAnterior.SetEnabled(false);
                lblCpfCnpjInfBasc.SetEnabled(false);
                lblDtEncerramentoInfBasc.SetEnabled(false);
                lblDtAberturaInfBasc.SetEnabled(false);
                lblRazSocialAntInfBasico.SetEnabled(false);
                tbxNomeFantasia.SetEnabled(false);
                lblNomeFantasiaInfBasc.SetEnabled(false);
                cbxLogradouro.SetEnabled(false);
                tbxNumeroEndereco.SetEnabled(false);
                cbxBairro.SetEnabled(false);
                tbxCep.SetEnabled(false);
                spinAreaTotal.SetEnabled(false);
                lblRuaLocalizacao.SetEnabled(false);
                lblNumeroEndereco.SetEnabled(false);
                lblBairroLocalizacao.SetEnabled(false);
                lblCep.SetEnabled(false);
                lblAreaTotal.SetEnabled(false);
                lblM2.SetEnabled(false);
                lblRazSocialInfBasico.SetEnabled(false);
                tbxRazaoSocial.SetEnabled(false);
                gridLkpNaturezaJuridica.SetEnabled(false);
                lblNaturezaJuridica.SetEnabled(false);
                rbTipoEmpresa.SetEnabled(false);
                lblTipoDeEmpresa.SetEnabled(false);
                tbxTelComercial.SetEnabled(false);
                tbxEmail.SetEnabled(false);
                lblEmail.SetEnabled(false);
                //lblComplementoLocalizacaoEndereco.SetEnabled(false);
                cbxUsarEnderecoFisico.SetEnabled(false);
                cbxResideEmBnu.SetEnabled(false);
                lblLogradouroResideBnu.SetEnabled(false);
                lblNumEndResideBnu.SetEnabled(false);
                cbxLogradouroResideBnu.SetEnabled(false);
                tbxNumeroEnderecoResideBnu.SetEnabled(false);
                lblBairroLocalEnderCorrBnu.SetEnabled(false);
                lblComplemLocalEnderCorrBnu.SetEnabled(false);
                lblCepEnderCorrBnu.SetEnabled(false);
                cbxBairroResideBnu.SetEnabled(false);
                tbxCompLocalizResideBnu.SetEnabled(false);
                tbxCepResideBnu.SetEnabled(false);
                lblRuaLocalEnderCorrespNResBnu.SetEnabled(false);
                lblNumEnderCorrespNResBnu.SetEnabled(false);
                tbxLogradouroNaoResideBnu.SetEnabled(false);
                tbxNumEnderecoNaoResideBnu.SetEnabled(false);
                lblBairroLocalEnderCorrNaoBnu.SetEnabled(false);
                lblComplemLocalEnderCorrNaoBnu.SetEnabled(false);
                lblCepEnderCorrNaoBnu.SetEnabled(false);
                tbxBairroNaoResideBnu.SetEnabled(false);
                tbxComplementoNaoResideBnu.SetEnabled(false);
                tbxCepNaoResideBnu.SetEnabled(false);
                lblEstadoCorresp.SetEnabled(false);
                lblMunicipioCorresp.SetEnabled(false);
                cbxEstadoNaoResideBnu.SetEnabled(false);
                cbxMunicipioNaoResideBnu.SetEnabled(false);
                SetEnabledCamposContador(false);
                SetEnabledCamposSocios(false);
                break;
        }
        AplicarMascaraCnpj(tbxCnpjCpf);
        AplicarMascaraCpfCnpj(tbxCnpjCpfContador);
        DesabHabilitCamposConsulta(rblTipoServico.GetValue() == 1 || rblTipoServico.GetValue() == 4 || rblTipoServico.GetValue() == 6 || rblTipoServico.GetValue() == 9);
        ApresentarRoundsEButtons();
        loadPanelPrincipal.Hide();
    }

    function DesabHabilitCamposConsulta(estado) {
        tbxNrConsulta.SetEnabled(estado);
        lblNrConsulta.SetEnabled(estado);
        btCarregarConsultaViab.SetEnabled(estado);
    }

    function HabilitDesabilitCamposIniciais(value) {
        lblEscolhaTipoServico.SetEnabled(value);
        rblTipoServico.SetEnabled(value);
        lblNrConsulta.SetEnabled(value);
        tbxNrConsulta.SetEnabled(value);
        btCarregarConsultaViab.SetEnabled(value);
    }

</script>
<table>
    <tr>
        <td style="text-align: left">
            <dx:ASPxLabel ID="ASPxLabel450" ClientInstanceName="lblEscolhaTipoServico" runat="server" Text="Escolha o tipo de serviço" Theme="MetropolisBlue" Font-Bold="True" Font-Size="Small" />
        </td>
        <td colspan="2">
            <dx:ASPxRadioButtonList ID="rblTipoServico" ClientInstanceName="rblTipoServico" runat="server" ValueType="System.Int32" ItemSpacing="5px" RepeatDirection="Horizontal" Theme="MetropolisBlue">
                <ClientSideEvents SelectedIndexChanged="function(s, e) {
                                                            DesabHabilitCamposConsulta(s.GetValue() == 1 || s.GetValue() == 4 || s.GetValue() == 6 || s.GetValue() == 9);
                                                            if ((s.GetValue() == 1 || s.GetValue() == 4 || s.GetValue() == 6 || s.GetValue() == 9) && tbxNrConsulta.GetText() == '')
                                                                EsconderRoundsEButtons();
                                                            else if ((s.GetValue() == 1 || s.GetValue() == 4 || s.GetValue() == 6 || s.GetValue() == 9) && tbxNrConsulta.GetText() != '') {
                                                                loadPanelPrincipal.Show();
                                                                callbackVerificarNrConsulta.PerformCallback();
                                                            } else if (s.GetValue() == 2 || s.GetValue() == 3 || s.GetValue() == 5) {
                                                                loadPanelPrincipal.Show();
                                                                spinCmc.SetText('');
                                                                tbxNrConsulta.SetText('');
                                                                cpTudo.PerformCallback('limpar_campos');
                                                            }
                                                        }"
                    Init="function(s, e) {
                              //o radio button para tipo de serviço vem com valor null, então se for diferente de null, é por que foi aberto um rascunho, então ele executa o método HabilitarCamposNecessariosEMostrarPanels para mostrar os panels e etc
                              if (s.GetValue() != null) {
                                  loadPanelPrincipal.Show();
                                  s.SetEnabled(false);
                                  lblEscolhaTipoServico.SetEnabled(false);
                                  HabilitarCamposNecessariosEMostrarPanels();
                                  btGravar.SetEnabled(true);
                              }
                          }" />
                <Items>
                    <dx:ListEditItem Text="Inclusão" Value="1" />                           <%-- Obrigatório informar consulta     --%>
                    <%--<dx:ListEditItem Text="Alteração" Value="2" />--%>                  <%-- Não obrigatório informar consulta --%>
                    <%--<dx:ListEditItem Text="Exclusão" Value="3" />--%>                   <%-- Não obrigatório informar consulta --%>
                    <dx:ListEditItem Text="Alter. de Endereço/Atividade" Value="4" />       <%-- Obrigatório informar consulta     --%>
                    <dx:ListEditItem Text="Alter. de Razão Social/Sócios" Value="5" />      <%-- Não obrigatório informar consulta --%>
                    <dx:ListEditItem Text="Reativação" Value="6" />                         <%-- Não obrigatório informar consulta --%>
                    <dx:ListEditItem Text="Metragem" Value="9" />                  <%-- Obrigatório informar consulta --%>
                </Items>
                <ValidationSettings Display="Dynamic" ValidationGroup="grupoboletim" SetFocusOnError="True">
                    <RequiredField IsRequired="True" />
                </ValidationSettings>
            </dx:ASPxRadioButtonList>
        </td>
    </tr>
    <tr>
        <td>
            <dx:ASPxLabel ID="ASPxLabel350" ClientInstanceName="lblNrConsulta" ClientEnabled="false" runat="server" Text="Nrº da Consulta de Viabilidade" Theme="MetropolisBlue" Font-Bold="True" Font-Size="Small" />
        </td>
        <td style="width: 170px">
            <dx:ASPxTextBox ID="tbxNrConsulta" ClientInstanceName="tbxNrConsulta" ClientEnabled="false" runat="server" Width="170px" Theme="MetropolisBlue" NullText="E12345678">
                <ValidationSettings Display="Dynamic" ValidationGroup="grupoboletim" SetFocusOnError="True">
                    <RequiredField IsRequired="True" />
                </ValidationSettings>
            </dx:ASPxTextBox>
        </td>
        <td>
            <dx:ASPxButton ID="btCarregarConsultaViab" ClientInstanceName="btCarregarConsultaViab" ClientEnabled="false" AutoPostBack="false" runat="server" Text="Carregar consulta" Theme="MetropolisBlue">
                <Image IconID="find_find_16x16gray">
                </Image>
                <ClientSideEvents Click="function(s, e) {
                                             var tipoServico = rblTipoServico.GetValue();
                                             if ((tipoServico == 1 || tipoServico == 4 || tipoServico == 6 || tipoServico == 9) && tbxNrConsulta.GetText() == '') {
                                                 MostrarAvisoPopup('Para este tipo de serviço é necessário informar um número de consulta');
                                             } else {
                                                 callbackVerificarNrConsulta.PerformCallback();
                                             }
                                         }" />
            </dx:ASPxButton>
        </td>
    </tr>
</table>
<dx:ASPxCallback ID="callbackVerificarNrConsulta" ClientInstanceName="callbackVerificarNrConsulta" OnCallback="callbackVerificarNrConsulta_Callback" runat="server">
    <ClientSideEvents CallbackComplete="function(s, e){
        if (e.result == 'ok')
            cpTudo.PerformCallback('false');
        else
            MostrarAvisoPopup(e.result);
        }" />
</dx:ASPxCallback>
