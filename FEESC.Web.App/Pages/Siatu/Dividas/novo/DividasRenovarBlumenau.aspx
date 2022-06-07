<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="DividasRenovarBlumenau.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Dividas.novo.DividasRenovarBlumenau" %>

<%@ Register Assembly="DevExpress.Web.ASPxScheduler.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxScheduler.Controls" TagPrefix="dxwschsc" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Src="../../../../UserControl/Siatu/Selecao/UcSelecaoParcRefisAberto.ascx"
    TagName="UcSelecaoParcRefisAberto" TagPrefix="uc1" %>
<%@ Register Src="../../../../UserControl/Siatu/Selecao/UcSelecaoParcelaRefis.ascx"
    TagName="UcSelecaoParcelaRefis" TagPrefix="uc2" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx1" %>






<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript" language="javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            lp.Show();
        }
        function EndRequestHandler(sender, args) {
            lp.Hide();
        }
    </script>
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="ViewRefisBloqueado" runat="server">
            <center>
                <asp:Label ID="lbAcesso" runat="server" Font-Bold="True" Font-Size="Medium" Text="ACESSO NEGADO!"
                    ForeColor="Red"></asp:Label>
            </center>
        </asp:View>
        <asp:View ID="ViewLancRefis" runat="server">
            <div class="alinhamentoCentralizado">
                <fieldset style="width: 99%">
                    <center>
                        <asp:Label ID="lbRefis" runat="server" Font-Bold="True" Font-Size="Medium" Text="Programa de Recuperação Fiscal - RENOVAR BLUMENAU"></asp:Label>
                    </center>
                </fieldset>
            </div>
            <br>
            <br>
            <div class="alinhamentoCentralizado">
                <div style="clear: both">
                </div>
                <asp:Label ID="lbSelecioneParcelamento" runat="server" Font-Bold="True" Text="Selecione o parcelamento para emitir a(s) parcela(s)"
                    Visible="true" Font-Size="Small"></asp:Label>
                <br>
                <br>
                <asp:Label ID="lbParcelamentos" runat="server" Font-Bold="True" Text="Parcelamento(s) em aberto por tributo"
                    Visible="true" Font-Size="Small"></asp:Label>
                <div style="clear: both">
                    <dx1:ASPxGridView ID="gvSelecao" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvSelecaoParc" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" Width="100%">
                        <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                            <Header ImageSpacing="5px" SortingImageSpacing="5px">
                            </Header>
                            <LoadingPanel ImageSpacing="5px">
                            </LoadingPanel>
                        </Styles>
                        <SettingsPager PageSize="5">
                        </SettingsPager>
                        <ImagesFilterControl>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </ImagesFilterControl>
                        <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanelOnStatusBar>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </Images>
                        <SettingsText GroupContinuedOnNextPage="Continua na próxima página" GroupPanel="Agrupar: arraste uma coluna aqui" />
                        <ClientSideEvents SelectionChanged="function(s, e) {
	btEmitir.SetEnabled(false);
	gridParcelas.PerformCallback();
//	loadingPanelGridLancamentos.ShowInElementByID(s.GetMainElement());
	loadingPanelGridLancamentos.Show();
                            btEmitirTermo.SetEnabled(true);
}" />
                        <Columns>
                            <dx1:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0">
                            </dx1:GridViewCommandColumn>
                            <dx1:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                            </dx1:GridViewDataTextColumn>
                            <dx1:GridViewDataTextColumn Caption="Tributo" FieldName="Tributo" Visible="False" VisibleIndex="2">
                            </dx1:GridViewDataTextColumn>
                            <dx1:GridViewDataTextColumn Caption="Termo Confissão" FieldName="Confissao" VisibleIndex="3">
                            </dx1:GridViewDataTextColumn>
                            <dx1:GridViewDataTextColumn Caption="Exercícios/Notif./Editais/Multas" FieldName="Exercicios" VisibleIndex="4">
                            </dx1:GridViewDataTextColumn>
                            <dx1:GridViewDataTextColumn Caption="Cadastros" FieldName="NumeroCadastro" VisibleIndex="5">
                            </dx1:GridViewDataTextColumn>
                            <dx1:GridViewDataTextColumn Caption="Data Parcelamento" FieldName="DataGeracao" VisibleIndex="6">
                                <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy">
                                </PropertiesTextEdit>
                            </dx1:GridViewDataTextColumn>
                            <dx1:GridViewDataTextColumn Caption="idTributo" FieldName="idTributo" Visible="False" VisibleIndex="7">
                            </dx1:GridViewDataTextColumn>
                        </Columns>
                        <StylesPager>
                            <PageNumber ForeColor="#3E4846">
                            </PageNumber>
                            <Summary ForeColor="#1E395B">
                            </Summary>
                        </StylesPager>
                        <StylesEditors ButtonEditCellSpacing="0">
                            <ProgressBar Height="21px">
                            </ProgressBar>
                        </StylesEditors>
                    </dx1:ASPxGridView>
                </div>
                <br>
                <div id="divParc" runat="server" visible="true">
                    <dx1:ASPxGridView ID="gridParcelas" runat="server" AutoGenerateColumns="False" ClientInstanceName="gridParcelas" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" KeyFieldName="Id" OnCustomCallback="gridParcelas_CustomCallback" OnPageIndexChanged="gridParcelas_PageIndexChanged" Width="100%">
                        <SettingsText Title="Parcelas" />
                        <ClientSideEvents EndCallback="function(s, e) {
	loadingPanelGridLancamentos.Hide();
}"
                            SelectionChanged="function(s, e) {
	if(gridParcelas.GetSelectedRowCount() &gt; 0)
		btEmitir.SetEnabled(true);
	else
		btEmitir.SetEnabled(false);
}" />
                        <Columns>
                            <dx1:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="3px" ShowClearFilterButton="True"/>
                            <dx1:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1"></dx1:GridViewDataTextColumn>
                            <dx1:GridViewDataTextColumn Caption="Número" FieldName="Parcela" UnboundType="String" VisibleIndex="2">
                                <CellStyle HorizontalAlign="Right"></CellStyle>
                            </dx1:GridViewDataTextColumn>
                            <dx1:GridViewDataTextColumn Caption="Data de Vencimento" FieldName="DataVencimento" VisibleIndex="3">
                                <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy"></PropertiesTextEdit>
                            </dx1:GridViewDataTextColumn>
                            <dx1:GridViewDataTextColumn Caption="Valor" FieldName="ValorParcela" VisibleIndex="4">
                                <PropertiesTextEdit DisplayFormatString="c"></PropertiesTextEdit>
                            </dx1:GridViewDataTextColumn>
                        </Columns>
                        <SettingsBehavior AllowDragDrop="False" AllowSort="False" />
                        <SettingsPager PageSize="5">
                        </SettingsPager>
                        <Settings ShowTitlePanel="True" VerticalScrollableHeight="500" />
                        <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanelOnStatusBar>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </Images>
                        <ImagesFilterControl>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </ImagesFilterControl>
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                            <Header ImageSpacing="5px" SortingImageSpacing="5px">
                            </Header>
                            <LoadingPanel ImageSpacing="5px">
                            </LoadingPanel>
                        </Styles>
                        <StylesPager>
                            <PageNumber ForeColor="#3E4846">
                            </PageNumber>
                            <Summary ForeColor="#1E395B">
                            </Summary>
                        </StylesPager>
                        <StylesEditors ButtonEditCellSpacing="0">
                            <ProgressBar Height="21px">
                            </ProgressBar>
                        </StylesEditors>
                    </dx1:ASPxGridView>
                </div>
                <br>


                <div style="clear: both">
                    <div style="float: left; padding-right: 1px">
                        <dx:ASPxButton ID="btEmitir" runat="server" Text="Emitir" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                            ClientEnabled="False" ClientInstanceName="btEmitir" AutoPostBack="False">
                            <ClientSideEvents Click="function(s, e) {
	callbackEmitir.PerformCallback();
}" />
                        </dx:ASPxButton>
                    </div>
                    <div style="float: left; padding-right: 5px">
                        <dx:ASPxButton ID="ASPxButton1" runat="server" Text="Emitir Termo" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                            ClientEnabled="False" ClientInstanceName="btEmitirTermo" AutoPostBack="False">
                            <ClientSideEvents Click="function(s, e) {
	callbackEmitirTermo.PerformCallback();
}" />
                        </dx:ASPxButton>
                    </div>
                </div>
        </asp:View>
    </asp:MultiView>


    <dx:ASPxCallback ID="callbackEmitir" runat="server" ClientInstanceName="callbackEmitir"
        OnCallback="callbackEmitir_Callback">
        <ClientSideEvents BeginCallback="function(s, e) {
	loadingPanel.Show();
}"
            CallbackComplete="function(s, e) {

}"
            EndCallback="function(s, e) {
	loadingPanel.Hide();
}" />
    </dx:ASPxCallback>
    <dx:ASPxLoadingPanel ID="loadingPanel" runat="server" ClientInstanceName="loadingPanel"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        ImageSpacing="5px" Modal="True"
        Text="Gerando o boleto, por favor aguarde&amp;hellip;">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>


    <dx:ASPxCallback ID="callbackEmitirTermo" runat="server" ClientInstanceName="callbackEmitirTermo"
        OnCallback="callbackEmitirTermo_Callback">
        <ClientSideEvents BeginCallback="function(s, e) {
	ASPxLoadingPanel2.Show();
}"
            CallbackComplete="function(s, e) {

}"
            EndCallback="function(s, e) {
	ASPxLoadingPanel2.Hide();
}" />
    </dx:ASPxCallback>
    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel2" runat="server" ClientInstanceName="ASPxLoadingPanel2"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        ImageSpacing="5px" Modal="True"
        Text="Emitindo termo, por favor aguarde&amp;hellip;">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>

    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server"
        ClientInstanceName="loadingPanelGridLancamentos"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" ImageSpacing="5px"
        Text="Carregando parcelas&amp;hellip;" Modal="True">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
