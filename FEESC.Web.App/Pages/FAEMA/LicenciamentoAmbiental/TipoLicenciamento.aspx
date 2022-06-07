<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master"
    AutoEventWireup="true" CodeBehind="TipoLicenciamento.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.TipoLicenciamento" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" %>







<%@ Register Src="../../../UserControl/Faema/Selecao/LicenciamentoAmbiental/UcTipoSolicitacaoProcesso.ascx"
    TagName="UcTipoSolicitacaoProcesso" TagPrefix="uc1" %>
<%@ Register Src="~/UserControl/Siatu/Pesquisa/UcPesquisaPessoaFAEMA.ascx" TagName="UcPesquisaPessoa"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <script type="text/javascript" language="javascript">
        var licenca;
        var msgConfirmacao = " para configurar o processo de licenciamento para esta licença, clique em Confirmar, se não, " +
            "se deseja escolher outro licenciamento, clique em Cancelar.";
        function ConfigurarTipoLicenciamento() {
            if (licenca != 'undefined' || licenca != null) {
                cbpConfigLicenca.PerformCallback(licenca);
                cbpConfigLicenca.SetVisible(true);
                window.scrollTo(0, 0);
                btnCancelar.SetVisible(false);
            }
        }

        function rblModalidade_SelectedIndexChanged(s, e) {
            if (s.GetSelectedItem() != null && rblstSolicitacoes.GetSelectedItem() != null) {
                var semConsema = hfSemAtividade.Get('semConsema');
                rbCertidaoTratamentoAcustico.SetVisible(false);
                rbDispensaCTA.SetVisible(false);
                rbDispensaLicenciamento.SetVisible(false);
                rbAutorizacaoAmbiental.SetVisible(false);
                rbLicencaInstalacao.SetVisible(false);
                rbLicencaPrevia.SetVisible(false);
                rbLicencaOperacao.SetVisible(false);
                rbConformidadeAmbiental.SetVisible(false);
                //rbDeclaraçãoAtividadeConstante.SetVisible(false);
                var consema710000 = hfSemAtividade.Get('consema710000');
                if (consema710000) {
                    rbAutorizacaoAmbiental.SetVisible(true);
                }
                else {

                    if (s.GetSelectedItem().value == 4) { //Condominio
                        if (semConsema == false) {
                            rbLicencaPrevia.SetVisible(true);
                            rbLicencaInstalacao.SetVisible(true);
                        }
                        if (rblstSolicitacoes.GetSelectedItem().value == 2) { //Regularizacao 
                            rbLicencaOperacao.SetVisible(false);
                        } else {
                            //rbDeclaraçãoAtividadeConstante.SetVisible(true);
                        }
                    } else if (rblstSolicitacoes.GetSelectedItem().value == 2) {
                        if (s.GetSelectedItem().value != 7 && !semConsema) {
                            rbLicencaOperacao.SetVisible(true);
                        } else { rbLicencaOperacao.SetVisible(false); }
                    } else if (rblstSolicitacoes.GetSelectedItem().value == 1 && s.GetSelectedItem().value == 7) {//novo e certidão acustica
                        rbCertidaoTratamentoAcustico.SetVisible(true);
                        rbDispensaCTA.SetVisible(true);
                    }else if (rblstSolicitacoes.GetSelectedItem().value == 1 && s.GetSelectedItem().value == 8) {
                        rbConformidadeAmbiental.SetVisible(true);
                        //rbDeclaraçãoAtividadeConstante.SetVisible(true);
                    }
                    else {
                        //rbDeclaraçãoAtividadeConstante.SetVisible(true);
                        if (semConsema) {
                            rbCertidaoTratamentoAcustico.SetVisible(true);
                            rbDispensaCTA.SetVisible(true);
                            //rbDeclaraçãoAtividadeConstante.SetVisible(true);

                        }
                        else {
                            rbConformidadeAmbiental.SetVisible(true);
                            rbDispensaLicenciamento.SetVisible(false);
                            rbAutorizacaoAmbiental.SetVisible(true);
                            rbLicencaInstalacao.SetVisible(true);
                            rbLicencaPrevia.SetVisible(true);
                            rbLicencaOperacao.SetVisible(true);
                            //rbDeclaraçãoAtividadeConstante.SetVisible(true);
                        } 
                    }
                }
            }
        }

        function rblstSolicitacoes_SelectedIndexChanged(s, e) {
            btnCancelarLO.DoClick();
            btnCancelarLI.DoClick();
            rbCertidaoTratamentoAcustico.SetVisible(false);
            rbDispensaCTA.SetVisible(false);
            rbCertidaoTratamentoAcustico.SetChecked(false);
            rbDispensaCTA.SetChecked(false);
            rblModalidade.SetSelectedIndex(0);
            if (s.GetSelectedItem() != null) {
                var tipoSolicit = s.GetSelectedItem().value;
                var semAtiv = hfSemAtividade.Get('semAtiv');
                var semConsema = hfSemAtividade.Get('semConsema');
                var consema710000 = hfSemAtividade.Get('consema710000');
                if (semAtiv == false) {
                    if (consema710000) {
                        rbAutorizacaoAmbiental.SetVisible(true);
                    }
                    else {
                        if (tipoSolicit == 2) {
                            rbLicencaInstalacao.SetVisible(false);
                            rbLicencaPrevia.SetVisible(false);
                            rbDispensaLicenciamento.SetVisible(false);
                            rbAutorizacaoAmbiental.SetVisible(false);
                        } else if (tipoSolicit == 1) {
                            if (rblModalidade.GetValue() != 4 && 8) {
                                rbDispensaLicenciamento.SetVisible(true);
                                rbAutorizacaoAmbiental.SetVisible(true);
                                rbLicencaInstalacao.SetVisible(true);
                                rbLicencaPrevia.SetVisible(true);
                                rbLicencaOperacao.SetVisible(true);
                            } else {
                                rbAutorizacaoAmbiental.SetVisible(false);
                                rbLicencaInstalacao.SetVisible(false);
                                rbLicencaPrevia.SetVisible(false);
                                rbLicencaOperacao.SetVisible(false);
                                rbDispensaLicenciamento.SetVisible(true);
                            } 
                        }
                    }
                }
                if (semConsema == true) {
                    //rbDeclaraçãoAtividadeConstante.SetVisible(true);
                    rbCertidaoTratamentoAcustico.SetVisible(true);
                    rbDispensaCTA.SetVisible(true);
                    if (tipoSolicit == 2) {
                        rbDeclaraçãoAtividadeConstante.SetVisible(false);
                    }
                    rbAutorizacaoAmbiental.SetVisible(false);
                    rbLicencaInstalacao.SetVisible(false);
                    rbLicencaPrevia.SetVisible(false);
                    rbLicencaOperacao.SetVisible(false);
                }
                rpModalidade.SetVisible(true);
                rpLicenciamento.SetVisible(true);

            } else {
                rpModalidade.SetVisible(false);
                rpLicenciamento.SetVisible(false);
            }
            rblModalidade.SelectedIndexChanged.FireEvent(rblModalidade, null);
        }
    </script>
    <dx:ASPxRoundPanel ID="rpTipoSolicitacao" runat="server" Width="100%" HeaderText="Selecione o tipo da solicitação" Height="100%" Theme="Office2010Silver" ClientInstanceName="rpTipoSolicitacao">
        <PanelCollection>
            <dx:PanelContent ID="PanelContent3" runat="server">
                <dx:ASPxRadioButtonList ID="rblstSolicitacoes" runat="server" ClientInstanceName="rblstSolicitacoes" DataSourceID="odsTipoSolicitacao" TextField="Descricao" Theme="Office2010Silver" ValueField="Id" ValueType="System.Int32" OnDataBound="rblstSolicitacoes_DataBound">
                    <ClientSideEvents SelectedIndexChanged="rblstSolicitacoes_SelectedIndexChanged" />
                </dx:ASPxRadioButtonList>
                <asp:ObjectDataSource ID="odsTipoSolicitacao" runat="server" DataObjectTypeName="FEESC.Model.CDL.Faema.ProcessoLicenciamento.FmTipoSolicitacaoProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaTipoAtivo" TypeName="FEESC.Model.BLL.Faema.ProcessoLicenciamento.FmTipoSolicitacaoProcessoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                <br />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <dx:ASPxRoundPanel ID="rpModalidade" runat="server" Width="100%" HeaderText="Selecione a modalidade da licença" Theme="Office2010Silver" ClientInstanceName="rpModalidade">
        <ContentPaddings PaddingLeft="1px" PaddingTop="1px" PaddingRight="1px" PaddingBottom="1px"></ContentPaddings>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent2" runat="server">
                <dx:ASPxRadioButtonList ID="rblModalidade" runat="server" TextField="Descricao" ValueField="Id"
                    ValueType="System.Int32" DataSourceID="odsModalidadesLicenca" Theme="Office2010Silver" SelectedIndex="0" ClientInstanceName="rblModalidade">
                    <ClientSideEvents SelectedIndexChanged="rblModalidade_SelectedIndexChanged" />
                </dx:ASPxRadioButtonList>
                <asp:ObjectDataSource ID="odsModalidadesLicenca" runat="server" DataObjectTypeName="FEESC.Model.CDL.Faema.FmModalidadeProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaModalidadesAtivas" TypeName="FEESC.Model.BLL.Faema.FmModalidadeProcessoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="DOCUMENTAÇÃO DA CTA " Visible="False" />
    <dx:ASPxRoundPanel ID="rpLicenciamento" runat="server" ClientInstanceName="rpLicenciamento" HeaderText="Selecione o tipo da licença" EnableClientSideAPI="True" ClientVisible="false" Width="100%" Theme="Office2010Silver">
        <ContentPaddings PaddingLeft="1px" PaddingTop="1px" PaddingRight="1px" PaddingBottom="1px"></ContentPaddings>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxPanel ID="PnlTipoProcesso" runat="server" ClientVisible="true" ClientInstanceName="PnlTipoProc">
                    <Paddings Padding="5px" />
                    <PanelCollection>
                        <dx:PanelContent>
                            <dx:ASPxRadioButton ID="rbLicencaOperacao" Text="Licença de Operação" GroupName="GruposProcessos"
                                runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver"
                                SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ClientInstanceName="rbLicencaOperacao"
                                EnableClientSideAPI="True" Theme="Office2010Silver">
                                <ClientSideEvents CheckedChanged="function(s, e) {
                                    var renovar = hfSemAtividade.Get('renovacao');
                                    if (renovar == true){
                                        licenca = 'LO';
                                        lblMsgLicenciamento.SetText('Se você tem certeza de que os dados informados estão '+
                                            'corretos e deseja configurar o processo de licenciamento, clique em \'Confirmar\''+
                                            ', se não, clique em \'Cancelar\'.');
                                        ppcConfirm.Show();
                                    } else {
                                        PnlTipoProc.SetEnabled(false);
                                        cbpQuestoesLO.PerformCallback();
                                        cbpQuestoesLO.SetVisible(true);
                                    }
}" />
                            </dx:ASPxRadioButton>
                            <dx:ASPxRadioButton ID="rbLicencaInstalacao" Text="Licença de Instalação" GroupName="GruposProcessos"
                                runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="False" ClientInstanceName="rbLicencaInstalacao" EnableClientSideAPI="True" Theme="Office2010Silver">
                                <ClientSideEvents CheckedChanged="function(s, e) {
                                     PnlTipoProc.SetEnabled(false);
                                     cbpQuestoesLI.PerformCallback();
                                     cbpQuestoesLI.SetVisible(true);
}" />
                            </dx:ASPxRadioButton>
                            <dx:ASPxRadioButton ID="rbLicencaPrevia" Text="Licença Prévia" GroupName="GruposProcessos"
                                runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="False" ClientInstanceName="rbLicencaPrevia" EnableClientSideAPI="True" Theme="Office2010Silver">
                                <ClientSideEvents CheckedChanged="function(s, e) {
                                    if (s.GetChecked()){
                                        if (rblstSolicitacoes.GetValue() != null && rblstSolicitacoes.GetValue() == 2 ){
                                            MostrarAvisoPopup('Não é possível regularizar uma licença Prévia!&#60;br /&#62;Para abrir uma LP, você deve solicitar Nova licença.');
                                            s.SetChecked(false);
                                        } else {
                                            licenca = 'LP';
                                            lblMsgLicenciamento.SetText('Você selecionou a \'Licença Prévia\', '+msgConfirmacao);
                                            ppcConfirm.Show();
                                        }
                                    }
}" />
                            </dx:ASPxRadioButton>
                            <dx:ASPxRadioButton ID="rbAutorizacaoAmbiental" Text="Autorização Ambiental" GroupName="GruposProcessos"
                                runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="False" ClientInstanceName="rbAutorizacaoAmbiental" EnableClientSideAPI="True" Height="16px"
                                Width="153px" Theme="Office2010Silver">
                                <ClientSideEvents CheckedChanged="function(s, e) {
                                licenca = 'AUA';
                                    lblMsgLicenciamento.SetText('Você selecionou a licença de \'Autorização Ambiental\', '+msgConfirmacao);
                                    ppcConfirm.Show();
}" />
                            </dx:ASPxRadioButton>
                            <dx:ASPxRadioButton ID="rbDispensaLicenciamento" Text="Dispensa de Licenciamento"
                                GroupName="GruposProcessos" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="False" ClientInstanceName="rbDispensaLicenciamento" EnableClientSideAPI="True"
                                EnableTheming="True" Theme="Office2010Silver" AccessibilityCompliant="True">
                                <ClientSideEvents CheckedChanged="function(s, e) {
                                    licenca = 'DILA';
                                    lblMsgLicenciamento.SetText('Você selecionou a licença de \'Dispensa de Licenciamento\', '+msgConfirmacao);
                                    ppcConfirm.Show();
}" />
                            </dx:ASPxRadioButton>
                            <dx:ASPxRadioButton ID="rbCertidaoTratamentoAcustico" Text="Certidão de Tratamento Acústico"
                                GroupName="GruposProcessos" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="False" ClientInstanceName="rbCertidaoTratamentoAcustico" EnableClientSideAPI="True"
                                EnableTheming="True" Theme="Office2010Silver">
                                <ClientSideEvents CheckedChanged="function(s, e) {
                                    licenca = 'CTA';
                                    lblMsgLicenciamento.SetText('Você selecionou a licença de \'Certidão de Tratamento Acústico\', '+msgConfirmacao);
                                    ppcConfirm.Show();
}" />
                            </dx:ASPxRadioButton>
                            <dx:ASPxRadioButton ID="rbDispensaCTA" Text="Dispensa de Certidão de Tratamento Acústico"
                                GroupName="GruposProcessos" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="False" ClientInstanceName="rbDispensaCTA" EnableClientSideAPI="True"
                                EnableTheming="True" Theme="Office2010Silver">
                                <ClientSideEvents CheckedChanged="function(s, e) {
                                    licenca = 'DCTA';
                                    lblMsgLicenciamento.SetText('Você selecionou a licença de \'Dispensa de Certidão de Tratamento Acústico\', '+msgConfirmacao);
                                    ppcConfirm.Show();
}" />
                            </dx:ASPxRadioButton>
                             <dx:ASPxRadioButton ID="rbConformidadeAmbiental" Text="Certidão de conformidade Ambiental "
                                GroupName="GruposProcessos" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="False" ClientInstanceName="rbConformidadeAmbiental" EnableClientSideAPI="True"
                                EnableTheming="True" Theme="Office2010Silver">
                                <ClientSideEvents CheckedChanged="function(s, e) {
                                    licenca = 'CCA';
                                    lblMsgLicenciamento.SetText('Você selecionou a licença de \'Certidão de conformidade Ambiental\', '+msgConfirmacao);
                                    ppcConfirm.Show();
}" />
                            </dx:ASPxRadioButton>
                             <dx:ASPxRadioButton ID="rbDeclaraçãoAtividadeConstante" Text="Declaração de Atividade Não Constante"
                                GroupName="GruposProcessos" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="False" ClientInstanceName="rbDeclaraçãoAtividadeConstante" EnableClientSideAPI="True"
                                EnableTheming="True" Theme="Office2010Silver" ClientVisible="False" Visible="False">
                                <ClientSideEvents CheckedChanged="function(s, e) {
                                    licenca = 'DANC';
                                    lblMsgLicenciamento.SetText('Você selecionou a licença de \'Declaração de Atividade Não Constante\', '+msgConfirmacao);
                                    ppcConfirm.Show();
}" />
                            </dx:ASPxRadioButton>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
                <dx:ASPxPopupControl ID="ppcConfirm" Theme="Office2010Silver" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ClientInstanceName="ppcConfirm" runat="server" HeaderText="Confirmação de licenciamento" AllowDragging="True" CloseAction="CloseButton" Width="400px">
                    <ContentCollection>
                        <dx:PopupControlContentControl runat="server">
                            <div style="text-align: justify;">
                                <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="ASPxLabel" ClientInstanceName="lblMsgLicenciamento" Theme="Office2010Silver" Font-Bold="true">
                                </dx:ASPxLabel>
                            </div>
                            <br />
                            <br />
                            <div style="text-align: center">
                                <dx:ASPxButton ID="btnConfirm" runat="server" AutoPostBack="False" Text="Confirmar" Theme="Office2010Silver">
                                    <ClientSideEvents Click="function(s, e){
                                    ppcConfirm.Hide();
                                        ConfigurarTipoLicenciamento();
rpTipoSolicitacao.SetVisible(false);
rpModalidade.SetVisible(false);
rpLicenciamento.SetVisible(false);
                                    }" />
                                </dx:ASPxButton>
                                &emsp;&emsp;
                            <dx:ASPxButton ID="btnCancelarConfiguracao" runat="server" AutoPostBack="False" Text="Cancelar" Theme="Office2010Silver">
                                <ClientSideEvents Click="function(s, e){
rbLicencaOperacao.SetChecked(false);
rbLicencaInstalacao.SetChecked(false);
rbLicencaPrevia.SetChecked(false);
rbAutorizacaoAmbiental.SetChecked(false);
rbDispensaLicenciamento.SetChecked(false);
rbConformidadeAmbiental.setChecked(falese);
                                    rbCertidaoTratamentoAcustico.SetChecked(false);
                                    rbDispensaCTA.SetChecked(false);
                                        ppcConfirm.Hide();
                                    }" />
                            </dx:ASPxButton>
                            </div>
                        </dx:PopupControlContentControl>
                    </ContentCollection>
                </dx:ASPxPopupControl>
                <dx:ASPxCallbackPanel ID="cbpQuestoesLO" runat="server" HideContentOnCallback="true" ClientInstanceName="cbpQuestoesLO" Width="100%" Theme="Office2010Silver">
                    <ClientSideEvents EndCallback="function(s, e){
                        var divLIEncontrada = document.getElementById('LIEncontrada');
                        var divLINaoEncontrada = document.getElementById('LINaoEncontrada');
                        if (!true){
                            divLIEncontrada.style.display = 'block';
                            divLINaoEncontrada.style.display = 'none';
                        } else {
                            divLIEncontrada.style.display = 'none';
                            divLINaoEncontrada.style.display = 'block';
                        }
                         document.getElementById('LPEncontrada').style.display = 'none';
                         document.getElementById('LPNaoEncontrada').style.display = 'none';
                        if (rblstSolicitacoes.GetValue() != null && rblstSolicitacoes.GetValue() == 2){
                            rbLOPossuiLI.SetChecked(false);
                            rbLOPossuiLI.SetEnabled(false);
                            rbLONaoPossuiLI.SetChecked(true);
                            var divLPNaoEncontrada = document.getElementById('LPNaoEncontrada');
                            var divLPEncontrada = document.getElementById('LPEncontrada');
                            divLPEncontrada.style.display = 'none';
                            divLPNaoEncontrada.style.display = 'block';
                        } else if (rblstSolicitacoes.GetValue() == 1){
                            rbLOPossuiLI.SetChecked(true);
                            rbLONaoPossuiLI.SetEnabled(false);
                            rbLONaoPossuiLI.SetChecked(false);
                        }
                        }" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <div id="LIEncontrada">
                                <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Licença de instalação: ">
                                </dx:ASPxLabel>
                                &emsp;
                                <dx:ASPxHyperLink ID="lnkLIEncontrada" runat="server" Text="">
                                </dx:ASPxHyperLink>
                            </div>
                            <div id="LINaoEncontrada">
                                <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="A Licença de Operação requer a Licença de Instalação, você possui esta licença?"
                                    Font-Bold="True">
                                </dx:ASPxLabel>
                                <dx:ASPxRadioButton ID="rbLOPossuiLI" runat="server" GroupName="LI" Checked="True" ClientInstanceName="rbLOPossuiLI"
                                    Text="Sim (deverá ser encaminhada como documento do processo)" AutoPostBack="False"
                                    CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                    SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                                </dx:ASPxRadioButton>
                                <dx:ASPxRadioButton ID="rbLONaoPossuiLI" runat="server" GroupName="LI"
                                    Text="Não, desejo abrir em conjunto com esta licença (Licença de instalação/Licença de operação)"
                                    AutoPostBack="false" ClientInstanceName="rbLONaoPossuiLI"
                                    CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                    SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                                    <ClientSideEvents CheckedChanged="function(s, e) {
                                            var divLPEncontrada = document.getElementById('LPEncontrada');
                                            var divLPNaoEncontrada = document.getElementById('LPNaoEncontrada');
                                    if (s.GetChecked()){
                                        if (LPEncontrada.GetText() != ''){
                                            divLPEncontrada.style.display = 'block';
                                            divLPNaoEncontrada.style.display = 'none';
                                        } else {
                                            divLPEncontrada.style.display = 'none';
                                            divLPNaoEncontrada.style.display = 'block';
                                        }
                                    } else {
                                        divLPEncontrada.style.display = 'none';
                                        divLPNaoEncontrada.style.display = 'none';
                                        rbLOPossuiLP.SetChecked(true);
                                    }
                                    }" />
                                </dx:ASPxRadioButton>
                                <div id="LPEncontrada">
                                    <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Licença prévia: ">
                                    </dx:ASPxLabel>
                                    &emsp;
                                    <dx:ASPxHyperLink ID="lnkLPEncontrada" runat="server" Text="" ClientInstanceName="LPEncontrada">
                                    </dx:ASPxHyperLink>
                                </div>
                                <div id="LPNaoEncontrada">
                                    <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Você possui licença prévia?" Font-Bold="True">
                                    </dx:ASPxLabel>
                                    <dx:ASPxRadioButton ID="rbLOPossuiLP" runat="server" GroupName="LILP" ClientInstanceName="rbLOPossuiLP"
                                        Text="Sim (deverá ser encaminhada como documento do processo)" Checked="True"
                                        AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                        CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                                    </dx:ASPxRadioButton>
                                    <dx:ASPxRadioButton ID="rbLONaoPossuiLP" runat="server"
                                        AutoPostBack="False" GroupName="LILP"
                                        Text="Não, desejo abrir em conjunto com esta licença (Licença prévia/Licença de instalação/Licença de operação)"
                                        CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                        SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                                        <ClientSideEvents CheckedChanged="function(s, e) {
                                            var divLPEncontrada = document.getElementById('LPEncontrada');
                                            var divLPNaoEncontrada = document.getElementById('LPNaoEncontrada');
                                    if (s.GetChecked()){
                                        if (LPEncontrada.GetText() != ''){
                                            divLPEncontrada.style.display = 'block';
                                            divLPNaoEncontrada.style.display = 'none';
                                        } else {
                                            divLPEncontrada.style.display = 'none';
                                            divLPNaoEncontrada.style.display = 'block';
                                        }
                                    } else {
                                        divLPEncontrada.style.display = 'none';
                                        divLPNaoEncontrada.style.display = 'block';
                                        
                                    }
                                    }" />
                                    </dx:ASPxRadioButton>
                                </div>
                            </div>
                            <br />
                            <dx:ASPxButton ID="btnCancelarLO" runat="server" AutoPostBack="false" Theme="Office2010Silver" Text="Cancelar" ClientInstanceName="btnCancelarLO">
                                <ClientSideEvents Click="function(s, e){
                                        cbpQuestoesLO.SetVisible(false);
                                        rbLicencaOperacao.SetChecked(false);
                                        PnlTipoProc.SetEnabled(true);
                                    }" />
                            </dx:ASPxButton>
                            &emsp;&emsp;
                            <dx:ASPxButton ID="btnContinuarLO" runat="server" AutoPostBack="false" Theme="Office2010Silver" Text="Continuar">
                                <ClientSideEvents Click="function(s, e){
                                    if (rblstSolicitacoes.GetValue() != null && rblstSolicitacoes.GetValue() == 1 && rbLONaoPossuiLI.GetChecked()){
                                            MostrarAvisoPopup('Para solicitar uma nova licença de Operação é necessário&#60;br /&#62; possuir a licença de instalação, caso não possua a licença de instalação e/ou prévia solicitar a regularização.');
                                    } else {
                                        rpTipoSolicitacao.SetVisible(false);
                                        rpModalidade.SetVisible(false);
                                        rpLicenciamento.SetVisible(false);
                                        cbpConfigLicenca.PerformCallback('LO');
                                        cbpConfigLicenca.SetVisible(true);
                                        window.scrollTo(0,0);
                                        btnCancelar.SetVisible(false);
                                    }
                                    }" />
                            </dx:ASPxButton>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
                <dx:ASPxCallbackPanel ID="cbpQuestoesLI" runat="server" HideContentOnCallback="true" ClientInstanceName="cbpQuestoesLI" Width="100%" Theme="Office2010Silver">
                    <ClientSideEvents EndCallback="function(s, e){
                        var divLPEncontradaLI = document.getElementById('LPEncontradaLI');
                        var divLPNaoEncontradaLI = document.getElementById('LPNaoEncontradaLI');
                        if (!true){
                            divLPEncontradaLI.style.display = 'block';
                            divLPNaoEncontradaLI.style.display = 'none';
                        } else {
                            divLPEncontradaLI.style.display = 'none';
                            divLPNaoEncontradaLI.style.display = 'block';
                        }

                        }" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <div id="LPEncontradaLI">
                                <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Licença de instalação: ">
                                </dx:ASPxLabel>
                                &emsp;
                                <dx:ASPxHyperLink ID="lnkLPEncontradaLI" runat="server" Text="">
                                </dx:ASPxHyperLink>
                            </div>
                            <div id="LPNaoEncontradaLI">
                                <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="A Licença de Instalação requer a Licença Prévia, você possui esta licença?"
                                    Font-Bold="True">
                                </dx:ASPxLabel>
                                <dx:ASPxRadioButton ID="rbLIPossuiLP" runat="server" GroupName="LPLI" Checked="True"
                                    Text="Sim (deverá ser encaminhada como documento do processo)" AutoPostBack="False"
                                    CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                    SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ClientInstanceName="rbLIPossuiLP">
                                </dx:ASPxRadioButton>
                                <dx:ASPxRadioButton ID="rbLINaoPossuiLP" runat="server" GroupName="LPLI"
                                    Text="Não, desejo abrir em conjunto com esta licença (Licença de instalação/Licença prévia)"
                                    AutoPostBack="false"
                                    CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                    SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ClientInstanceName="rbLINaoPossuiLP">
                                </dx:ASPxRadioButton>
                            </div>
                            <br />
                            <dx:ASPxButton ID="btnCancelarLI" runat="server" AutoPostBack="false" Theme="Office2010Silver" Text="Cancelar" ClientInstanceName="btnCancelarLI">
                                <ClientSideEvents Click="function(s, e){
                                        cbpQuestoesLI.SetVisible(false);
                                        rbLicencaInstalacao.SetChecked(false);
                                        PnlTipoProc.SetEnabled(true);
                                    }" />
                            </dx:ASPxButton>
                            &emsp;&emsp;
                            <dx:ASPxButton ID="btnContinuarLI" runat="server" AutoPostBack="false" Theme="Office2010Silver" Text="Continuar">
                                <ClientSideEvents Click="function(s, e){
                                    if (rblstSolicitacoes.GetValue() != null && rblstSolicitacoes.GetValue() == 2 ){
                                            MostrarAvisoPopup('Não é possível regularizar uma LI!&#60;br /&#62; Para abrir uma LI ou LI/LP, você deve solicitar Nova licença.');
                                    } else {
                                        rpTipoSolicitacao.SetVisible(false);
                                        rpModalidade.SetVisible(false);
                                        rpLicenciamento.SetVisible(false);
                                        cbpConfigLicenca.PerformCallback('LI');
                                        cbpConfigLicenca.SetVisible(true);
                                        window.scrollTo(0,0);
                                        btnCancelar.SetVisible(false);
                                    }
                                    }" />
                            </dx:ASPxButton>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
                <br />
                <br />
                <div>
                    <dx:ASPxButton ID="btnVoltar" runat="server" ClientInstanceName="btnVoltar" ClientVisible="true" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                        CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                        Text="Voltar" EnableClientSideAPI="True" AutoPostBack="True" OnClick="btnVoltar_Click">
                        <ClientSideEvents Click="function(s, e) {
	lp.Show();
}" />
                    </dx:ASPxButton>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <dx:ASPxCallbackPanel ID="cbpConfigLicenca" runat="server" ClientInstanceName="cbpConfigLicenca" HideContentOnCallback="True" LoadingPanelText="Configurando abertura do processo, por favor aguarde..." Theme="Office2010Silver" Width="100%" OnCallback="cbpConfigLicenca_Callback">
        <SettingsLoadingPanel Text="Configurando abertura do processo, por favor aguarde..."></SettingsLoadingPanel>

        <ClientSideEvents EndCallback="function(s, e){
            btnCancelar.SetVisible(true);
            document.getElementById('ctl00_ctl00_ContentBody_contentLicenciamentoAmbiental_divEtapas').style.display = 'none';
            }" />
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxRoundPanel ID="rpConfigLicenca" runat="server" ClientInstanceName="rpConfigLicenca" HeaderText="Finalizando a abertura do processo" Theme="Office2010Silver" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <asp:Panel ID="pnlInfoProcesso" runat="server" BorderStyle="Solid" BorderWidth="1px" Visible="False">
                                <div style="padding: 7px;">
                                    <dx:ASPxLabel ID="lblTipoProcesso" runat="server" Font-Size="Small" Text="lblTipoProcesso">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblTipoSolicit" runat="server" Font-Size="Small" Text="lblTipoSolicit">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblModalidadeProc" runat="server" Font-Size="Small" Text="lblModalidadeProc">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblRequerente" runat="server" Font-Size="Small" Text="lblRequerente">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblRequerLI" runat="server" Font-Size="Small" Text="lblRequerLI">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblRequerLP" runat="server" Font-Size="Small" Text="lblRequerLP">
                                    </dx:ASPxLabel>
                                    <br />
                                    <br />
                                    <dx:ASPxLabel ID="ASPxLabel8" runat="server" Font-Bold="True" Font-Size="Medium" Text="Imóvel">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblImovelIc" runat="server" Font-Size="Small" Text="lblImovelIc">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblImovelNumeroCad" runat="server" Font-Size="Small" Text="lblImovelNumeroCad">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblImovelLogra" runat="server" Font-Size="Small" Text="lblImovelLogra">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblImovelNumero" runat="server" Font-Size="Small" Text="lblImovelNumero">
                                    </dx:ASPxLabel>
                                </div>
                            </asp:Panel>
                            <br />
                            <asp:Panel ID="pnlOpcoes" runat="server" Visible="False">
                                <div id="divDocumentos" class="listaDocumentos">
                                    <feesc:ListaDocumentosRequeridos ID="ListaDocumentosRequeridos1" runat="server" />
                                </div>
                                <div>
                                    <dx:ASPxRoundPanel ID="rpCiencia" runat="server" Width="100%" HeaderText="Considerações Legais" Theme="Office2010Silver">
                                        <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px"></ContentPaddings>
                                        <PanelCollection>
                                            <dx:PanelContent ID="PanelContent1" runat="server">
                                                <dx:ASPxMemo ID="MemoCiencia" runat="server" Height="80px" Width="100%" Text="É crime previsto na Lei n. 9.605/98 art. 69-A - Elaborar ou apresentar,no licenciamento, concessão florestal ou qualquer outro procedimento administrativo, estudo, laudo ou relatório total ou parcial falso ou enganoso, inclusive por omissão."
                                                    ReadOnly="True" RightToLeft="False" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                                    CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                                                </dx:ASPxMemo>
                                                <dx:ASPxCheckBox ID="cbCiencia" runat="server" ClientInstanceName="cbCiencia" Text="Tenho certeza que LI e concordo com os termos"
                                                    CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                                    SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                                                    <ClientSideEvents CheckedChanged="function(s, e) { btCriarProcessoLicenciamento.SetEnabled(s.GetChecked()); } " />
                                                </dx:ASPxCheckBox>
                                            </dx:PanelContent>
                                        </PanelCollection>
                                    </dx:ASPxRoundPanel>
                                </div>
                                <br />
                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Bold="true" Text="O valor da taxa para análise do processo de licenciamento ambiental é de: " RightToLeft="True">
                                </dx:ASPxLabel>
                                <dx:ASPxLabel ID="lblValor" runat="server" Text="R$">
                                </dx:ASPxLabel>
                                <br />
                                <br />
                                <div style="margin-left: 40%;">
                                    <dx:ASPxButton ID="btCriarProcessoLicenciamento" runat="server" AutoPostBack="false" UseSubmitBehavior="false" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                        CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" OnClick="btCriarProcessoLicenciamento_Click"
                                        Text="Criar processo" ClientInstanceName="btCriarProcessoLicenciamento">
                                        <Image IconID="actions_open_16x16gray">
                                        </Image>
                                        <ClientSideEvents Init="function(s, e){
                                            s.SetEnabled(cbCiencia.GetChecked());
                                            }" />
                                    </dx:ASPxButton>
                                </div>
                            </asp:Panel>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <br />
    <dx:ASPxHiddenField ID="hfSemAtividade" ClientInstanceName="hfSemAtividade" SyncWithServer="true" runat="server"></dx:ASPxHiddenField>
    <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" ClientInstanceName="LoadingPanel1"
        Modal="True" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
        ImageSpacing="5px" Text="Criando o processo de licenciamento, por favor aguarde...&lt;br /&gt;Esta operação pode levar alguns segundos, quando o processo for concluído&lt;br /&gt; você será redirecionado automaticamente." Theme="Office2010Silver">
        <Image Url="~/App_Themes/Office2010Silver/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
    <dx:ASPxLoadingPanel ID="lp" runat="server" ClientInstanceName="lp"
        Modal="True" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
        ImageSpacing="5px" Text="Carregando..." Theme="Office2010Silver">
        <Image Url="~/App_Themes/Office2010Silver/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
