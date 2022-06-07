<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master"
    AutoEventWireup="true" CodeBehind="Consulta.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.Consulta" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Src="../../../UserControl/Faema/Selecao/LicenciamentoAmbiental/UcNumeroConsulta.ascx"
    TagName="UcNumeroConsulta" TagPrefix="uc1" %>
<%@ Register Src="../../../UserControl/Siatu/Pesquisa/UcPesquisaPessoaFAEMA.ascx"
    TagName="UcPesquisaPessoa" TagPrefix="uc1" %>





<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <div style="float: left; width: 100%;">
        <dx:ASPxCallback ID="CallbackPage" runat="server" ClientInstanceName="Callback" OnCallback="CallbackPage_Callback">
            <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" BeginCallback="function(s, e) { LoadingPanel.Show(); }" />
        </dx:ASPxCallback>
        <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" ClientInstanceName="LoadingPanel"
            Modal="True" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
            ImageSpacing="5px">
            <Image Url="~/App_Themes/Office2010Silver/Web/Loading.gif">
            </Image>
        </dx:ASPxLoadingPanel>
        <dx:ASPxRoundPanel ID="rpConsulta" ClientInstanceName="rpConsulta" runat="server" Width="100%" HeaderText="Seleção da Consulta ON-LINE" Theme="Office2010Silver">
            <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px"></ContentPaddings>
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <uc1:UcNumeroConsulta ID="UcConsulta" runat="server" Visible="False" />
                    <br />
                    <br />
                    <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" HeaderText="E-mails para notificações do processo" Theme="Office2010Silver" View="GroupBox" Width="100%">
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <div style="float: left">
                                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="* E-mail do requerente:" />
                                </div>
                                <div style="display: inline-block; margin-left: 8px; padding-bottom: 8px;">
                                    <dx:ASPxTextBox ID="txtEmailRequerente" runat="server" Width="250px" ClientInstanceName="txtEmailRequerente">
                                        <ValidationSettings ValidateOnLeave="False">
                                            <RegularExpression ErrorText="Informe um e-mail válido" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" />
                                            <RequiredField ErrorText="O e-mail do requerente é obrigatório!" IsRequired="true" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </div>
                                <br />
                                <div style="float: left">
                                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="E-mail do solicitante:" Width="130px" />
                                </div>
                                <div style="display: inline-block; margin-left: 8px;">
                                    <dx:ASPxTextBox ID="txtEmailSolicitante" runat="server" Width="250px" ClientInstanceName="txtEmailSolicitante" OnTextChanged="txtEmailSolicitante_TextChanged">
                                        <ValidationSettings>
                                            <RegularExpression ErrorText="Informe um e-mail válido" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </div>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxRoundPanel>
                    <br />
                    <br />
                    <div style="float: left;">
                        <dx:ASPxButton ID="btnProximoConsulta" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                            CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                            OnClick="btnProximoConsulta_Click">
                <%--            <ClientSideEvents Click="function(s, e){
                                txtEmailRequerente.Validate();
                                txtEmailSolicitante.Validate();
                                if (cbpNumeroConsulta.cpConsultaInadequada){
                                    e.processOnServer = false;    
                                    MostrarAvisoPopup('ATENÇÃO: Não será possível continuar com a abertura do processo. \nPara continuar com a abertura do processo é necessário a \nconsulta estar com situação Adequada e status Finalizada');
                                }
                                else if (cbpNumeroConsulta.cpConsultaVencida){
                                    e.processOnServer = false;
                                    MostrarAvisoPopup('ATENÇÃO: Esta consulta está vencida e não \nserá possível continuar com a abertura do processo!');
                                } else if (cbpNumeroConsulta.cpConsultaAntiga){
                                    e.processOnServer = false;
                                    MostrarAvisoPopup('ATENÇÃO: Esta consulta foi aberta antes da data mínima e não será possível continuar com a abertura do processo!');
                                } else if (!txtEmailRequerente.GetIsValid() || !txtEmailSolicitante.GetIsValid()){
                                    MostrarAvisoPopup('Informe os emails corretamente, ou informe pelo menos o email do requerente');
                                    e.processOnServer = false;
                                }
                                else if (txtEmailRequerente.GetText().trim() == txtEmailSolicitante.GetText().trim()){
                                   MostrarAvisoPopup('O email do requerente e do solicitante devem ser diferentes!');
                                   e.processOnServer = false;
                                }
                                else if (cbpNumeroConsulta.cpAchouConsulta) {
                                    ppcRequerenteConsulta.Show();
                                    e.processOnServer = false;
                              } else if (chkEmAnexo.GetChecked()) {
                                    e.processOnServer = true;
									LoadingPanel.Show();
                                } else {
                                    MostrarAvisoPopup('Você deve marcar o campo \'Tenho uma consulta Impressa e vou encaminha-lá em anexo.\'');
                                    e.processOnServer = false;
                                }
                                }" />--%>
                        </dx:ASPxButton>
                    </div>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" ClientInstanceName="rpPossuiLicenca" runat="server" Width="100%" HeaderText="Já Possui Licença Ambiental?" Theme="Office2010Silver">
            <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px"></ContentPaddings>
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <dx:ASPxCheckBox ID="chkPossuiLicencaAmbiental" runat="server" CheckState="Unchecked" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                        CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                        Text="Já possuo licença e desejo renová-la." ClientInstanceName="chkPossuiLicenca">
                    </dx:ASPxCheckBox>
                    <br />
                    <div style="float: left;">
                        <dx:ASPxButton ID="btnProximoLicencaAmbiental" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                            CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" AutoPostBack="False" UseSubmitBehavior="False">
                            <ClientSideEvents Click="function(s, e) {
                                txtEmailRequerente.Validate();
                                txtEmailSolicitante.Validate();
                                if (!txtEmailRequerente.GetIsValid() || !txtEmailSolicitante.GetIsValid()){
                                    MostrarAvisoPopup('Informe os emails corretamente, ou informe pelo menos o email do requerente');
                                    e.processOnServer = false;
                                } else if (txtEmailRequerente.GetText().trim() == txtEmailSolicitante.GetText().trim()){
                                   MostrarAvisoPopup('O email do requerente e do solicitante devem ser diferentes!');
                                   e.processOnServer = false;
                                } else if (!chkPossuiLicenca.GetChecked()){
		                            MostrarAvisoPopup('Marque a caixa de seleção \&quot;Já possuo licença e desejo renová-la\&quot;');
	                            } else {
									ppcAvisoRenovacao.Show();
                                }
}" />
                        </dx:ASPxButton>
                    </div>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <dx:ASPxRoundPanel ID="rpRequerente" runat="server" Width="100%" ClientVisible="False"
            HeaderText="Seleção do Requerente do processo." ClientInstanceName="rpRequerente" Theme="Office2010Silver">
            <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px"></ContentPaddings>
            <PanelCollection>
                <dx:PanelContent ID="PanelContent1" runat="server">
                    <asp:UpdatePanel ID="upRequerente" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <br />
                            <uc1:UcPesquisaPessoa ID="UcPesquisaPessoaFAEMA" runat="server" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <br />
                    <div style="float: left; padding-left: 8px;">
                        <dx:ASPxButton ID="btProximo" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                            CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                            Text="Continuar" AutoPostBack="false">
                            <ClientSideEvents Click="function(s, e){
                                 Callback.PerformCallback('nao');
                                LoadingPanel.Show();
                                }" />
                        </dx:ASPxButton>
                    </div>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <br />
        <dx:ASPxPopupControl ID="ppcAvisoRenovacao" ClientInstanceName="ppcAvisoRenovacao" Theme="Office2010Silver" runat="server" Width="500px" CloseAction="CloseButton" Modal="true" HeaderText="Aviso para renovação de licença ambiental" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" AllowDragging="True">
            <ContentCollection>
                <dx:PopupControlContentControl>
                    <div style="text-align: justify">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="False" Theme="Office2010Silver" Text="Conforme a lei abaixo:&lt;br /&gt;&lt;br /&gt;&lt;b&gt;DECRETO Nº 10.330, DE 25 DE ABRIL DE 2014&lt;br /&gt;Art 8: A renovação de licença ambiental ou autorização ambiental deverá ser requerida com antecedência mínima de 120 (cento e vinte) dias da expiração de seu prazo de validade fixado na respectiva licença ou autorização, ficando este, automaticamente prorrogado até a manifestação definitiva da FAEMA.&lt;/b&gt;&lt;br /&gt;&lt;br /&gt;Se a sua licença estiver expirada, você poderá abrir uma regularização." EncodeHtml="False" />
                    </div>
                    <br />
                    <br />
                    <div style="text-align: center">
                        <dx:ASPxButton ID="btnContinuarRenovacao" OnClick="btnContinuarRenovacao_Click" runat="server" Text="Estou ciente e quero continuar" Theme="Office2010Silver">
                            <ClientSideEvents Click="function(s, e){
                                ppcAvisoRenovacao.Hide();
LoadingPanel.Show();
                                }" />
                        </dx:ASPxButton>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="ppcRequerenteConsulta" Modal="true" runat="server" AllowDragging="True" ClientInstanceName="ppcRequerenteConsulta" CloseAction="CloseButton" HeaderText="" Theme="Office2010Silver" Width="400px" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <div style="text-align: justify;">
                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Font-Bold="True" Text="Antes de continuar, precisamos saber se o requerente do projeto é o mesmo da consulta? ">
                        </dx:ASPxLabel>
                        <br />
                        <br />
                        <br />
                    </div>
                    <div style="text-align: center">
                        <div style="float: left; padding-left: 110px;">
                            <dx:ASPxButton ID="btnSim" runat="server" AutoPostBack="false" Height="20px" Text="Sim" Theme="Office2010Silver" Width="60px">
                                <ClientSideEvents Click="function(s, e){
                                        ppcRequerenteConsulta.Hide();
                                    Callback.PerformCallback('sim');
                                    LoadingPanel.Show();
                                    }" />
                            </dx:ASPxButton>
                        </div>
                        <div style="padding-right: 80px">
                            <dx:ASPxButton ID="btnNao" AutoPostBack="false" runat="server" Height="20px" Text="Não" Theme="Office2010Silver" Width="60px">
                                <ClientSideEvents Click="function(s, e){
                                ppcRequerenteConsulta.Hide();
                                rpRequerente.SetVisible(true);
                                rpConsulta.SetVisible(false);
                                rpPossuiLicenca.SetVisible(false);
                                }" />
                            </dx:ASPxButton>
                        </div>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
    </div>
</asp:Content>
