<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcPesquisaPessoaFAEMA.ascx.cs"
    Inherits="FEESC.View.Siatu.Pesquisa.UcPesquisaPessoaFAEMA" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx1" %>







<div style="width: 100%;">    
    <dx:ASPxCallbackPanel ID="cbpPesquisa" runat="server" ClientInstanceName="cbpPesquisa" HideContentOnCallback="True" OnCallback="cbpPesquisa_Callback" Theme="Office2010Silver" Width="100%" OnCustomJSProperties="ASPxCallback1_CustomJSProperties">
        <ClientSideEvents EndCallback="function(s, e){
                if (s.cpMostrarPopupPessoa){
                    gdvPessoaSelecionada.PerformCallback('carregarPessoa');
                    ppcPessoas.Show();
                }
            }" />
        <PanelCollection>
<dx:PanelContent runat="server">
    <asp:MultiView ID="mvPessoa" runat="server" ActiveViewIndex="0">
        <asp:View ID="vLogin" runat="server">
            <div>
                <br />
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Informe o CPF/CNPJ:" Width="200px">
                </dx:ASPxLabel>
                <br />
                <div style="float:left; padding-right:8px;">
                    <dx:ASPxTextBox ID="txtCPFCNPJPessoa" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ToolTip="Digite um CPF ou CNPJ" Width="170px">
                        <ClientSideEvents KeyDown="function(s, e) {
                                                      if(e.htmlEvent.keyCode == 13)
                                                        btnPesquisarPessoa.DoClick();}" />
                        <MaskSettings IncludeLiterals="None" />
                    </dx:ASPxTextBox>
                </div>
                <dx:ASPxButton ID="btnPesquisarPessoa" runat="server" AutoPostBack="False" ClientInstanceName="btnPesquisarPessoa" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver" Height="22px" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Text="Pesquisar">
                    <ClientSideEvents Click="function(s, e) {
	cbpPesquisa.SetLoadingPanelText('Pesquisando a pessoa, por favor aguarde...');
	cbpPesquisa.PerformCallback('pesquisar');
}" />
                </dx:ASPxButton>
                <br />
            </div>
        </asp:View>
        <asp:View ID="vLogado" runat="server">
            <div>
                <dx:ASPxLabel ID="lblPessoaSelecionada" runat="server" Text="Projeto para: ">
                </dx:ASPxLabel>
                <dx:ASPxLabel ID="lbPessoaLogada" runat="server" Font-Bold="True">
                </dx:ASPxLabel>
            </div>
            <br />
            <div>
                <dx:ASPxHyperLink ID="lnkLimpar" runat="server" Text="Limpar/Voltar" Cursor="pointer">
                    <ClientSideEvents Click="function(s, e) {
	cbpPesquisa.PerformCallback('limpar');
	cbpPesquisa.SetLoadingPanelText('Limpando pesquisa, por favor aguarde...');
}" />
                </dx:ASPxHyperLink>
            </div>
        </asp:View>
    </asp:MultiView>
            </dx:PanelContent>
</PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxPopupControl ID="popPessoa" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
        CssPostfix="Office2010Silver" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
        HeaderText="Foram identificados mais de um registro com este CPF/CNPJ. Favor selecionar um deles"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" 
        Modal="True" AllowDragging="True" AllowResize="True" ClientInstanceName="ppcPessoas" CloseAction="CloseButton">
        <LoadingPanelImage Url="~/App_Themes/Office2010Silver/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <b>Selecione e aguarde a tela fechar automaticamente:</b>
                <dx:ASPxGridView ID="gvPessoaSelecionada" runat="server" KeyFieldName="Id" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                    CssPostfix="Office2010Silver" EnableCallBacks="true"
                    OnPageIndexChanged="gvPessoaSelecionada_PageIndexChanged" ClientInstanceName="gdvPessoaSelecionada" OnCustomCallback="gvPessoaSelecionada_CustomCallback" Width="100%">
                    <ClientSideEvents EndCallback="function(s, e) {
	if (s.GetSelectedRowCount() != 0){
		ppcPessoas.Hide();
		cbpPesquisa.PerformCallback();
		cbpPesquisa.SetLoadingPanelText('Atualizando pessoa, por favor aguarde..');
	}
}" SelectionChanged="function(s, e) {
	s.PerformCallback();
}" />
                    <Columns>
                        <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" Width="3px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Nome" Caption="Nome" Visible="true" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Cmc" Caption="CMC" Visible="true" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Situacao" Caption="Situação" Visible="true"
                            VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Images SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
                        </LoadingPanelOnStatusBar>
                        <LoadingPanel Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
                        </LoadingPanel>
                    </Images>
                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
                        </LoadingPanel>
                    </ImagesFilterControl>
                    <Styles CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" 
                        CssPostfix="Office2010Silver">
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                    <SettingsBehavior AllowSelectSingleRowOnly="true" />
                    <SettingsPager PageSize="5">
                    </SettingsPager>
                </dx:ASPxGridView>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
</div>
