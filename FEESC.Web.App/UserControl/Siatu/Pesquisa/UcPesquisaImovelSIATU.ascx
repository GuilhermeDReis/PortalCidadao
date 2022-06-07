<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcPesquisaImovelSIATU.ascx.cs"
    Inherits="FEESC.View.Siatu.Pesquisa.UcPesquisaImovelSIATU" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>




<style type="text/css">
    .maior {
        width: 100%;
    }

    .campos {
        height: 30px;
        width: 301px;
    }

    .linha {
        float: left;
        padding-right: 8px;
        padding-top: 2px;
    }

    .txt {
        float: right;
    }
</style>
<script type="text/javascript">
    function consultarImovelClick(e) {
        if (ASPxClientUtils.GetKeyCode(e.htmlEvent) == 13) {
            btnConsultarImovelSIATU.DoClick();
            btnConsultarImovelSIATU.Focus();
        }
    }

    function permitirSomenteNumeros(s, e) {
        consultarImovelClick(e);
        SomenteNumeros(e);
    }
</script>
<div>
    <dx:ASPxLabel ID="labelCabecalho" runat="server" Text="Consulta de Imóvel" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" Font-Size="Large">
    </dx:ASPxLabel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="maior">
                <div class="campos">
                    <div class="linha">
                        <dx:ASPxLabel ID="labelNumeroCadastro" runat="server" Text="Número de Cadastro:">
                        </dx:ASPxLabel>
                    </div>
                    <div class="txt">
                        <dx:ASPxTextBox ID="txtNumeroCadastro" runat="server" Width="170px" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                            CssPostfix="Office2010Silver" MaxLength="10"
                            SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ToolTip="Insira somente números">
                            <ClientSideEvents KeyPress="permitirSomenteNumeros" />
                        </dx:ASPxTextBox>
                    </div>
                </div>
                <div class="campos">
                    <div class="linha">
                        <dx:ASPxLabel ID="labelInscricaoCadastral" runat="server" Text="Inscrição Cadastral:">
                        </dx:ASPxLabel>
                    </div>
                    <div class="txt">
                        <dx:ASPxTextBox ID="txtInscricaoCadastral" runat="server" Width="170px" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                            CssPostfix="Office2010Silver" MaxLength="20"
                            SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ToolTip="Insira somente números">
                            <ClientSideEvents KeyPress="permitirSomenteNumeros" />

                        </dx:ASPxTextBox>
                    </div>
                </div>
                <div class="campos">
                    <div class="linha">
                        <dx:ASPxLabel ID="labelBairro" runat="server" Text="Bairro:">
                        </dx:ASPxLabel>
                    </div>
                    <div class="txt">
                        <dx:ASPxComboBox ID="cbBairro" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                            CssPostfix="Office2010Silver" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ValueField="Id" CallbackPageSize="30" EnableCallbackMode="True">
                            <ClearButton DisplayMode="OnHover">
                            </ClearButton>
                            <ButtonStyle Width="13px">
                            </ButtonStyle>
                            <LoadingPanelStyle ImageSpacing="5px">
                            </LoadingPanelStyle>
                            <ClientSideEvents SelectedIndexChanged="function(s, e) {
	cbxLogradouro.PerformCallback();
}" />
                            <LoadingPanelImage Url="~/App_Themes/Office2010Silver/Editors/Loading.gif">
                            </LoadingPanelImage>
                        </dx:ASPxComboBox>
                    </div>
                </div>
                <div class="campos">
                    <div class="linha">
                        <dx:ASPxLabel ID="labelLogradouro" runat="server" Text="Logradouro:">
                        </dx:ASPxLabel>
                    </div>
                    <div class="txt">
                        <dx:ASPxComboBox ID="cbLogradouro" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                            CssPostfix="Office2010Silver" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                            TextField="DescricaoLogradouro" ValueField="Id" CallbackPageSize="30" ClientInstanceName="cbxLogradouro" EnableCallbackMode="True">
                            <LoadingPanelStyle ImageSpacing="5px">
                            </LoadingPanelStyle>
                            <LoadingPanelImage Url="~/App_Themes/Office2010Silver/Editors/Loading.gif">
                            </LoadingPanelImage>
                            <ClearButton DisplayMode="OnHover">
                            </ClearButton>
                        </dx:ASPxComboBox>
                    </div>
                </div>
                <div class="campos">
                    <div class="linha">
                        <dx:ASPxLabel ID="labelCEP" runat="server" Text="CEP:">
                        </dx:ASPxLabel>
                    </div>
                    <div class="txt">
                        <dx:ASPxTextBox ID="txtCEP" runat="server" Width="170px" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                            CssPostfix="Office2010Silver" MaxLength="8"
                            SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ToolTip="Insira somente números">
                            <ClientSideEvents KeyPress="permitirSomenteNumeros" />

                        </dx:ASPxTextBox>
                    </div>
                </div>
                <div class="campos">
                    <div class="linha">
                        <dx:ASPxLabel ID="labelNumero" runat="server" Text="Número:">
                        </dx:ASPxLabel>
                    </div>
                    <div style="float: right;">
                        <div style="float: left;">
                            <dx:ASPxTextBox ID="txtNumeroInicial" runat="server" Width="70px" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" MaxLength="5"
                                SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ToolTip="Insira somente números">
                                <ClientSideEvents KeyPress="permitirSomenteNumeros" />
                            </dx:ASPxTextBox>
                        </div>
                        <div style="float: left; padding-left: 12px;">
                            <dx:ASPxLabel ID="LabelA" runat="server" Text="a">
                            </dx:ASPxLabel>
                        </div>
                        <div style="float: left; padding-left: 12px;">
                            <dx:ASPxTextBox ID="txtNumeroFinal" runat="server" Width="70px" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" MaxLength="5"
                                SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" ToolTip="Insira somente números">
                                <ClientSideEvents KeyPress="permitirSomenteNumeros" />
                            </dx:ASPxTextBox>
                        </div>
                    </div>
                </div>
                <div class="campos">
                    <div>
                        <dx:ASPxCheckBox ID="chkSomenteTerreno" Theme="Office2003Silver" Text="Exibir somente terrenos" runat="server"></dx:ASPxCheckBox>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <div>
        <dx:ASPxButton ID="btConsultar" runat="server" Text="Consultar" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
            CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" AutoPostBack="False" ClientInstanceName="btnConsultarImovelSIATU">
            <ClientSideEvents Click="function(s, e) {
	gvProcessos.PerformCallback();
}" />
        </dx:ASPxButton>
    </div>
    <br />
    <dx:ASPxGridView ID="gvProcessos" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
        CssPostfix="Office2010Silver" OnPageIndexChanged="gvProcessos_PageIndexChanged"
        KeyFieldName="Id" OnSelectionChanged="gvProcessos_SelectionChanged"
        AutoGenerateColumns="False" ClientInstanceName="gvProcessos" Width="100%">
        <Columns>
            <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" Width="3px">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Nro Cadastro" FieldName="NumeroCadastro" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Inscrição Cadastral" FieldName="InscricaoCadastral"
                VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Logradouro" FieldName="LogradouroImovel" VisibleIndex="4">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Número" FieldName="NumeroImovel" VisibleIndex="5">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Complemento" FieldName="ComplementoImovel" VisibleIndex="6">
            </dx:GridViewDataTextColumn>
        </Columns>
        <SettingsBehavior AllowSelectSingleRowOnly="true" ProcessFocusedRowChangedOnServer="True" />
        <Styles CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
            CssPostfix="Office2010Silver">
            <Header ImageSpacing="5px" SortingImageSpacing="5px">
            </Header>
            <LoadingPanel ImageSpacing="5px">
            </LoadingPanel>
        </Styles>
        <ImagesFilterControl>
            <LoadingPanel Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
            </LoadingPanel>
        </ImagesFilterControl>
        <Images SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
            <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
            </LoadingPanelOnStatusBar>
            <LoadingPanel Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
            </LoadingPanel>
        </Images>
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
    </dx:ASPxGridView>
</div>
