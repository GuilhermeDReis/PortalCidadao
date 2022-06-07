<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" AutoEventWireup="true" CodeBehind="Licenca.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.Licenca" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ MasterType VirtualPath="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" %>



<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <script type="text/javascript" src="../../../Javascript/JSUtils.js"></script>
    <script type="text/javascript">
        function exibePopupVencimento() {
            MostrarAvisoPopup('O prazo de validade para a renovação da licença <br />expirou e não será possível continuar com a renovação,<br /> sendo assim, deverá ser aberto um processo de regularização.<br /><br />Conforme a lei abaixo:<br /><br /><b>DECRETO Nº 10.330, DE 25 DE ABRIL DE 2014<br />Art 8: A renovação de licença ambiental ou autorização ambiental deverá ser requerida com antecedência mínima de 120 (cento e vinte) dias da expiração de seu prazo de validade fixado na respectiva licença ou autorização, ficando este, automaticamente prorrogado até a manifestação definitiva da FAEMA.</b>');
        }
        function validarVencimentoLicenca() {
            if (pnlAlteracaoAtividade.GetVisible()) {
                if (rblAlteracao.GetValue() == null) {
                    MostrarAvisoPopup('Responda a questão corretamente.');
                } else {
                    cbpLicencaRenovacao.PerformCallback();
                }
            } else if (dtValidade.GetDate() == null) {
                MostrarAvisoPopup('Informe a data de validade da licença!');
            } else if (txtNumeroLicenca.GetText() == '' && txtExercicioLicenca.GetText() == '') {
                MostrarAvisoPopup('Informe o número e exercício da licença!');
            } else {
                var dataAtual = new Date();
                var dataValidade = dtValidade.GetDate();
                var dias = Math.round(((dataValidade - dataAtual) / 1000 / 60 / 60 / 24), 0);
                if (dias >= 120) {
                    cbpLicencaRenovacao.PerformCallback();
                } else {
                    exibePopupVencimento();
                }
            }
        }
    </script>
    <div style="float: left; width: 100%;">
        <dx:ASPxLoadingPanel ID="lp" runat="server" ClientInstanceName="lp"
            Modal="True" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
            ImageSpacing="5px" Text="Carregando..." Theme="Office2010Silver">
            <Image Url="~/App_Themes/Office2010Silver/Web/Loading.gif">
            </Image>
        </dx:ASPxLoadingPanel>
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Licenciamento Ambiental"
            Width="100%" Theme="Office2010Silver">
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <dx:ASPxCallbackPanel ID="cbpLicencaRenovacao" ClientInstanceName="cbpLicencaRenovacao" Theme="Office2010Silver" runat="server" Width="100%" OnCallback="cbpLicencaRenovacao_Callback" HideContentOnCallback="true">
                        <ClientSideEvents EndCallback="function(s, e){
                            lp.Hide();
                            }" />
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <dx:ASPxPanel ID="pnlAlteracaoAtividade" ClientInstanceName="pnlAlteracaoAtividade" Theme="Office2010Silver" runat="server" Width="100%">
                                    <ClientSideEvents Init="function(s, e){
                                        s.SetVisible(hfVisiblePanels.Get('pnlAlteracao'));
                                        }" />
                                    <PanelCollection>
                                        <dx:PanelContent runat="server">
                                            <dx:ASPxLabel ID="labelAlteracao" runat="server" Text="Houve alteração da atividade ou no imóvel?"
                                                Theme="Office2003Silver"
                                                Font-Size="Medium">
                                            </dx:ASPxLabel>
                                            <br />
                                            <br />
                                            <dx:ASPxRadioButtonList ID="rblAlteracao" runat="server" ClientInstanceName="rblAlteracao" RepeatDirection="Horizontal"
                                                CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                                SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ValueType="System.Boolean">
                                                <Items>
                                                    <dx:ListEditItem Text="Sim" Value="true" />
                                                    <dx:ListEditItem Text="Não" Value="false" />
                                                </Items>
                                            </dx:ASPxRadioButtonList>
                                        </dx:PanelContent>
                                    </PanelCollection>
                                </dx:ASPxPanel>
                                <dx:ASPxPanel ID="pnlNumeroLicenca" ClientInstanceName="pnlNumeroLicenca" runat="server" Width="100%" Theme="Office2010Silver">
                                    <ClientSideEvents Init="function(s, e){
                                        s.SetVisible(hfVisiblePanels.Get('pnlNumeroLicenca'));
                                        }" />
                                    <PanelCollection>
                                        <dx:PanelContent runat="server">
                                            <div>
                                                <div style="padding-left: 7px;">
                                                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Informe a data de validade da licença atual:" Theme="Office2010Silver">
                                                    </dx:ASPxLabel>
                                                    <dx:ASPxDateEdit ID="dtValidade" runat="server" AllowNull="False" ClientInstanceName="dtValidade" Theme="Office2010Silver" UseMaskBehavior="True" Width="150px" ToolTip="Informe a data de validade que está na licença">
                                                        <CalendarProperties ClearButtonText="Limpar" TodayButtonText="Hoje">
                                                        </CalendarProperties>
                                                    </dx:ASPxDateEdit>
                                                </div>
                                                <br />
                                                <br />
                                                <dx:ASPxRadioButton ID="rbtComLicenca" runat="server" ClientInstanceName="rbtComLicenca" Text="Informe o número de licença."
                                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" GroupName="rbtLicenca"
                                                    Checked="True" Visible="False">
                                                </dx:ASPxRadioButton>
                                                <br />
                                                <dx:ASPxCallbackPanel ID="cbpPesquisarLicenca" ClientInstanceName="cbpPesquisarLicenca" Theme="Office2010Silver" runat="server" Width="100%" OnCallback="cbpPesquisarLicenca_Callback">
                                                    <PanelCollection>
                                                        <dx:PanelContent runat="server">
                                                            <div>
                                                                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Informe o número e o exercício da licença a ser renovada:" Theme="Office2010Silver" />
                                                            </div>
                                                            <br />
                                                            <div style="padding-left: 20px">
                                                                <div style="float: left; width: 120px;">
                                                                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Theme="Office2010Silver" Text="Número:" />
                                                                </div>
                                                                <div style="display: inline-block;">
                                                                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Theme="Office2010Silver" Text="Exercício:" />

                                                                </div>
                                                                <div>
                                                                    <div style="float: left;">
                                                                        <div style="float: left; width: 87px;">
                                                                            <dx:ASPxTextBox ID="txtNumeroLicenca" runat="server" Width="80px" ClientInstanceName="txtNumeroLicenca"
                                                                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                                                                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                                                                <ClientSideEvents KeyPress="function(s, e) {
	SomenteNumeros(e);
}" />
                                                                            </dx:ASPxTextBox>
                                                                        </div>
                                                                        <div style="float: left; padding-left: 8px;">
                                                                            <dx:ASPxLabel ID="labelBarra" runat="server" Text=" / " CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                                                CssPostfix="Office2010Blue" ClientInstanceName="labelBarra" Font-Size="Medium">
                                                                            </dx:ASPxLabel>
                                                                        </div>
                                                                        <div style="float: left; width: 83px; padding-left: 8px">
                                                                            <dx:ASPxTextBox ID="txtExercicioLicenca" runat="server" Width="60px" ClientInstanceName="txtExercicioLicenca"
                                                                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                                                                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" MaxLength="4">
                                                                                <ClientSideEvents KeyPress="function(s, e) {
	SomenteNumeros(e);
}" />
                                                                            </dx:ASPxTextBox>
                                                                        </div>
                                                                        <div style="float: left;">
                                                                            <dx:ASPxButton ID="btPesquisarLicenca" Width="16px" runat="server" Text="Pesquisar"
                                                                                Height="21px" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                                                                SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                                                                ClientInstanceName="btPesquisarLicenca" AutoPostBack="False" Visible="false" UseSubmitBehavior="False">
                                                                                <ClientSideEvents Click="function(s, e){
                                                                                cbpPesquisarLicenca.PerformCallback();
                                                                                }" />
                                                                            </dx:ASPxButton>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <br />
                                                                <br />
                                                                <div>
                                                                    <dx:ASPxLabel ID="labelLicenca" runat="server" ClientInstanceName="labelLicenca"
                                                                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                                                                    </dx:ASPxLabel>
                                                                </div>
                                                                <br />
                                                            </div>
                                                        </dx:PanelContent>
                                                    </PanelCollection>
                                                </dx:ASPxCallbackPanel>
                                                <dx:ASPxRadioButton ID="rbtSemLicenca" runat="server" Text="Não possuo numero de licença."
                                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" GroupName="rbtLicenca" Visible="False">
                                                    <ClientSideEvents CheckedChanged="function(s, e) {
            cbpPesquisarLicenca.SetVisible(false);

}" />
                                                </dx:ASPxRadioButton>
                                            </div>
                                        </dx:PanelContent>
                                    </PanelCollection>
                                </dx:ASPxPanel>
                                <dx:ASPxHiddenField ID="hfVisiblePanels" SyncWithServer="true" ClientInstanceName="hfVisiblePanels" runat="server" />
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                    <br />
                    <div style="padding-top: 15px;">
                        <div style="float: left">
                            <dx:ASPxButton ID="btVoltar" runat="server" Text="Voltar" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" Height="21px" AutoPostBack="false" UseSubmitBehavior="false" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                                <ClientSideEvents Click="function(s, e) {
                                    cbpLicencaRenovacao.PerformCallback('voltar');
                                    if (pnlAlteracao.GetVisible()){
                                        lp.Show();
                                    } 
}" />
                            </dx:ASPxButton>
                        </div>
                        <div style="float: left; padding-left: 8px;">
                            <dx:ASPxButton ID="btProximo" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" AutoPostBack="false" UseSubmitBehavior="false" Height="21px" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                                <ClientSideEvents Click="function(s, e){ validarVencimentoLicenca(); }" />
                            </dx:ASPxButton>
                        </div>
                    </div>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <br />
    </div>
</asp:Content>
