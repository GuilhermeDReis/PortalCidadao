<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LancamentosDividaAtiva.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.EmissaoGuiasAtualizadas.LancamentosDividaAtiva" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta name="google-site-verification" content="TwYRw_sCNkNu2o3MGV2aVWMrSq8AXXzugijTQRL8I2E" />
    <meta http-equiv="content-type" content="text/html; charset=utf-8" />
    <meta http-equiv="cache-control" content="no-cache" />
    <meta name="keywords" content="Portal, Cidadão, Blumenau" />
    <link rel="stylesheet" type="text/css" media="screen,projection,print" href="App_Themes/Padrao/estilo_setup.css" />
    <link rel="stylesheet" type="text/css" media="screen,projection,print" href="App_Themes/Padrao/estilo_text.css" />

    <style type="text/css">
        .renovar-titulo {
            text-align: center;
            width: 100%;
        }

        .renovar-titulo-borders {
            border-radius: 100% 100%;
            background-color: silver;
            height: 2px;
            transform: scaleX(0.7);
        }

        .conteudo {
            height: 100%;
            text-align: left;
            padding: 10px;
            padding-top: 30px;
        }

        .alinhar {
            display: inline-flex;
            padding-right: 15px;
        }

        .centralizar {
            text-align: center;
        }

        .alturaColunaGridLancamentos {
            height: 45px;
        }
    </style>
    <script src="../../../Javascript/JSUtils.js" type="text/javascript"></script>

</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <dx:ASPxCallback ID="ASPxCallback2" runat="server" ClientInstanceName="Callback">
        </dx:ASPxCallback>
        <div>
            <div></div>
            <div></div>
            <div class="conteudo">
                <dx:ASPxPanel runat="server" ClientInstanceName="_pnlIdentificaContribuinte" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxRoundPanel ID="rndpnlIdentificacao" runat="server" Width="100%" Theme="MetropolisBlue" HeaderText="Identificação do contribuinte" ClientInstanceName="__rndpnlIdentificacao" ContentPaddings-Padding="10" AllowCollapsingByHeaderClick="True" ShowCollapseButton="True">
                                <ContentPaddings Padding="10px"></ContentPaddings>
                                <HeaderImage IconID="actions_mapit_32x32devav">
                                </HeaderImage>
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <div class="centralizar">
                                            <div style="padding-bottom: 10px">
                                                <dx:ASPxLabel runat="server" Text="Informe apenas UMA das informações abaixo" Theme="MetropolisBlue" ForeColor="#0072C6" Font-Bold="true" Font-Size="Medium" />
                                            </div>
                                            <div class="alinhar">
                                                <dx:ASPxTextBox ID="txtCMC" ClientInstanceName="_txtCMC" runat="server" Width="100px" Font-Size="Medium" Theme="MetropolisBlue" ToolTip="Informe o Cadastro Municipal do Contribuinte a ser consultado. Somente números" Caption="CMC" MaxLength="8">
                                                    <ValidationSettings Display="Dynamic" ValidateOnLeave="False" ErrorDisplayMode="ImageWithTooltip">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                    <CaptionSettings Position="Top" />
                                                    <ClientSideEvents GotFocus="function(s, e){ _txtCPFCNPJ.SetText(''); _txtNumCadastro.SetText(''); } " KeyPress="function(s, e){ SomenteNumeros(e); }" KeyUp="function(s, e) { s.SetText(s.GetText().replace(/\.|\-|\/|\ /g,'').trim()); }" />
                                                </dx:ASPxTextBox>
                                            </div>
                                            <div class="alinhar">
                                                <dx:ASPxTextBox ID="txtCPFCNPJ" ClientInstanceName="_txtCPFCNPJ" runat="server" Width="150px" Font-Size="Medium" Theme="MetropolisBlue" ToolTip="Informe o CPF/CNPJ do contribuinte a ser consultado. Somente números" Caption="CPF/CNPJ" MaxLength="18">
                                                    <ValidationSettings Display="Dynamic" ValidateOnLeave="False" ErrorDisplayMode="ImageWithTooltip">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                    <CaptionSettings Position="Top" />
                                                    <ClientSideEvents GotFocus="function(s, e){ _txtCMC.SetText(''); _txtNumCadastro.SetText(''); } " KeyPress="function(s, e){ SomenteNumeros(e); }" KeyUp="function(s, e) { s.SetText(s.GetText().replace(/\.|\-|\/|\ /g,'').trim()); }" />
                                                </dx:ASPxTextBox>
                                            </div>
                                            <div class="alinhar">
                                                <dx:ASPxTextBox ID="txtNumCadastro" ClientInstanceName="_txtNumCadastro" runat="server" Width="120px" Font-Size="Medium" Theme="MetropolisBlue" ToolTip="Informe o número de cadastro do imóvel do contribuinte a ser consultado. Somente números" Caption="Número de cadastro de IPTU" MaxLength="10">
                                                    <ValidationSettings Display="Dynamic" ValidateOnLeave="False" ErrorDisplayMode="ImageWithTooltip">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                    <CaptionSettings Position="Top" />
                                                    <ClientSideEvents GotFocus="function(s, e){ _txtCPFCNPJ.SetText(''); _txtCMC.SetText(''); } " KeyPress="function(s, e){ SomenteNumeros(e); }" KeyUp="function(s, e) { s.SetText(s.GetText().replace(/\.|\-|\/|\ /g,'').trim()); }" />
                                                </dx:ASPxTextBox>
                                            </div>
                                        </div>
                                        <div style="text-align: center; padding-top: 20px;">
                                            <dx:ASPxButton ID="btnBuscarLancamentos" runat="server" Text="Buscar lançamentos" Theme="MetropolisBlue" Font-Bold="true" AutoPostBack="False" CausesValidation="false" Font-Size="11pt" Height="33px" Width="200px">
                                                <ClientSideEvents Click="function(s, e) {
                            __rndpnlTributo.SetVisible(false);
                            if (_txtCMC.GetText().trim() != ''){
	                            if (parseInt(_txtCMC.GetText()) &lt; 0 || isNaN(parseInt(_txtCMC.GetText()))){
		                            _txtCMC.SetIsValid(false);
		                            _txtCMC.SetErrorText('Informe o CMC somente com números!');
                                    return;
	                            } 
		                        _txtCMC.SetIsValid(true);
                                __hfLancamentos.Set('tipoPesquisa', 'cmc');
                                __hfLancamentos.Set('valorPesquisa', parseInt(_txtCMC.GetText()));
                                _cbBuscarLancamentos.PerformCallback(parseInt(_txtCMC.GetText())+';cmc');
                            } else if (_txtCPFCNPJ.GetText().trim() != ''){
                                if (parseInt(_txtCPFCNPJ.GetText()) &lt; 0 || isNaN(parseInt(_txtCPFCNPJ.GetText()))){
		                            _txtCPFCNPJ.SetIsValid(false);
		                            _txtCPFCNPJ.SetErrorText('Informe o CPF/CNPJ somente com números!');
                                    return;
	                            } 
		                        _txtCPFCNPJ.SetIsValid(true);
                                __hfLancamentos.Set('tipoPesquisa', 'cpfcnpj');
                                __hfLancamentos.Set('valorPesquisa', _txtCPFCNPJ.GetText());
                                _cbBuscarLancamentos.PerformCallback(_txtCPFCNPJ.GetText()+';cpfcnpj');
                            } else if (_txtNumCadastro.GetText().trim() != ''){
                                if (parseInt(_txtNumCadastro.GetText()) &lt; 0 || isNaN(parseInt(_txtNumCadastro.GetText()))){
		                            _txtNumCadastro.SetIsValid(false);
		                            _txtNumCadastro.SetErrorText('Informe o número de cadastro somente com números!');
                                    return;
	                            } 
		                        _txtNumCadastro.SetIsValid(true);
                                __hfLancamentos.Set('tipoPesquisa', 'numcad');
                                __hfLancamentos.Set('valorPesquisa', parseInt(_txtNumCadastro.GetText()));
                                _cbBuscarLancamentos.PerformCallback(parseInt(_txtNumCadastro.GetText())+';numcad');
                            }


}" />
                                                <Image IconID="actions_search_16x16devav">
                                                </Image>
                                            </dx:ASPxButton>
                                        </div>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxRoundPanel>
                            <dx:ASPxRoundPanel ID="rndpnlTributo" runat="server" Width="100%" Theme="MetropolisBlue" HeaderText="Escolha o tributo" ClientInstanceName="__rndpnlTributo" ContentPaddings-Padding="10" ClientVisible="False">
                                <ContentPaddings Padding="10px"></ContentPaddings>
                                <HeaderImage IconID="actions_costanalysis_32x32devav">
                                </HeaderImage>
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <dx:ASPxComboBox ID="cbxTributos" runat="server" AllowNull="True"
                                            AutoResizeWithContainer="True" CallbackPageSize="27"
                                            ClientInstanceName="_cbxTributos" EnableCallbackMode="True"
                                            EnableTheming="True" Font-Size="Medium" NullText="Selecione..."
                                            Theme="MetropolisBlue" ToolTip="Selecione um tributo para listar os lançamentos"
                                            ValueType="System.Int32" Width="40%" OnCallback="cbxTributos_Callback"
                                            Height="33px">
                                            <ClientSideEvents SelectedIndexChanged="function(s, e){
                                                _pnlGridLanc.SetVisible(s.GetValue() != null);
                                                if (s.GetValue() != null){
                                                    _gdvLancamentos.Refresh(); 
                                                }
                                                
                                            }"
                                                ValueChanged="function(s, e) {
                                                s.SelectedIndexChanged.FireEvent(s, null);
                                            }" />
                                            <ClearButton DisplayMode="OnHover">
                                            </ClearButton>
                                        </dx:ASPxComboBox>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxRoundPanel>
                            <dx:ASPxPanel runat="server" ClientInstanceName="_pnlGridLanc" Width="100%" ClientVisible="false">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <div style="text-align: center">
                                            <dx:ASPxLabel runat="server" Font-Bold="true" ForeColor="#dd0000" Theme="MetropolisBlue" Text="* Cadastro sem CPF/CNPJ. Favor regularizar a situação junto ao setor de Cadastro Fiscal,  pelo e-mail iptu@blumenau.sc.gov.br ou pelo telefone 3381-6848/ 6847." ID="lbPessoaSemCPFCNPJ" Font-Size="Medium" ClientInstanceName="_lbPessoaSemCPFCNPJ">
                                            </dx:ASPxLabel>
                                        </div>
                                        <div style="float: right; padding-right: 5px; margin-left: 3%">
                                            <div style="padding-right: 5px; margin-left: 3%">
                                                <dx:ASPxLabel runat="server" Font-Bold="true" Theme="MetropolisBlue" Text="Data Vencimento"></dx:ASPxLabel>
                                            </div>
                                            <dx:ASPxDateEdit ID="dtVencimento" runat="server" ClientInstanceName="_dtVencimento" ClientVisible="true" EnableTheming="True" Theme="MetropolisBlue" UseMaskBehavior="True" AllowNull="False" Height="27px">
                                                <CalendarProperties ClearButtonText="Limpar" TodayButtonText="Hoje"></CalendarProperties>
                                                <DateRangeSettings MinErrorText="A data deve ser maior ou igual a {0}" RangeErrorText="A data deve estar entre {0} e {1}" />
                                                <ClientSideEvents Init="function(s, e) {
                                                        var d = new Date();
                                                        var dataMinima = new Date(d.getFullYear(), d.getMonth(), d.getDate());
                                                        var dataVencimento = new Date(dataMinima.getFullYear(), dataMinima.getMonth(), dataMinima.getDate() + 30);

                                                        s.SetMinDate(dataMinima);
                                                        s.SetDate(dataMinima);
                                                        s.SetMaxDate(dataVencimento); 
                                                    }"
                                                    CalendarCustomDisabledDate="function(s, e) { if (e.date.getDay() == 0 || e.date.getDay() == 6) { e.isDisabled = true; } }" />
                                                <ClearButton DisplayMode="Never">
                                                </ClearButton>
                                                <CaptionSettings Position="Top" />
                                                <CaptionStyle Font-Bold="True">
                                                </CaptionStyle>
                                            </dx:ASPxDateEdit>

                                        </div>

                                        <div>
                                            <dx:ASPxGridView ID="gdvLancamentos" runat="server" AutoGenerateColumns="False" ClientInstanceName="_gdvLancamentos" EnableTheming="True" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%" OnBeforePerformDataSelect="gdvLancamentos_BeforePerformDataSelect" OnCustomUnboundColumnData="gdvLancamentos_CustomUnboundColumnData" OnDataBound="gdvLancamentos_DataBound" OnCommandButtonInitialize="gdvLancamentos_CommandButtonInitialize" OnLoad="gdvLancamentos_Load">

                                                <SettingsPager PageSize="20">
                                                </SettingsPager>
                                                <Settings ShowTitlePanel="True" ShowGroupFooter="VisibleIfExpanded" />
                                                <SettingsBehavior AllowEllipsisInText="True" ColumnResizeMode="NextColumn" />
                                                <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
                                                <SettingsText EmptyDataRow="Nenhum lançamento encontrado" Title="Lançamentos" />
                                                <Columns>
                                                    <dx:GridViewCommandColumn Caption="" ShowInCustomizationForm="True" Name="chkSelect" ShowSelectCheckbox="True" VisibleIndex="0" Width="5%" SelectAllCheckboxMode="None">
                                                        <GroupFooterTemplate>
                                                            <dx:ASPxLabel runat="server" Font-Bold="true" Theme="MetropolisBlue" Text="Total"></dx:ASPxLabel>
                                                        </GroupFooterTemplate>
                                                    </dx:GridViewCommandColumn>
                                                    <dx:GridViewDataTextColumn Caption="coluna dinâmica" FieldName="CMC_NUM_CAD" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="1" Width="80px">
                                                        <GroupRowTemplate>
                                                            <div style="float: left; vertical-align: middle; padding: 5px; margin-left: 3%">
                                                                <dx:ASPxLabel runat="server" Font-Bold="true" Theme="MetropolisBlue" Text='<%# gdvLancamentos.Columns["CMC_NUM_CAD"].Caption + ": " + Eval("CMC_NUM_CAD") %>'></dx:ASPxLabel>
                                                            </div>
                                                            <div style="float: right">
                                                                <dx:ASPxButton ID="btnEmitirExtrato" runat="server" AutoPostBack="False" CausesValidation="False" Font-Bold="True" Text="Emitir extrato" Theme="MetropolisBlue" ToolTip="Clique para emitir extrato da dívida ativa" UseSubmitBehavior="False" OnInit="btnEmitirExtrato_Init">
                                                                    <Image IconID="actions_expandcollapse_16x16devav">
                                                                    </Image>
                                                                </dx:ASPxButton>
                                                            </div>
                                                        </GroupRowTemplate>
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="Exercício" FieldName="VALOR_DINAMICO" ShowInCustomizationForm="True" VisibleIndex="2" Width="10%" UnboundType="String">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="Saldo devedor (LC 632/2007)" FieldName="SaldoTotal" ShowInCustomizationForm="True" ToolTip="O valor total da dívida atual" VisibleIndex="3" Width="20%">
                                                        <PropertiesTextEdit DisplayFormatString="C">
                                                        </PropertiesTextEdit>
                                                        <GroupFooterCellStyle ForeColor="Red"></GroupFooterCellStyle>
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" ShowInCustomizationForm="True" VisibleIndex="5" Width="16%">
                                                        <GroupFooterCellStyle HorizontalAlign="Right">
                                                        </GroupFooterCellStyle>
                                                        <GroupFooterTemplate>
                                                            <dx:ASPxButton ID="btnEmitirGuia" runat="server" AutoPostBack="true" CausesValidation="False"
                                                                Font-Bold="True" Text="Emitir guia" OnClick="btnEmitirGuia_Click" Theme="MetropolisBlue"
                                                                ToolTip="Clique para emitir a guia dos lançamentos selecionados" UseSubmitBehavior="False" OnInit="btnEmitirGuia_Init">
                                                                <Image IconID="content_barcode_16x16office2013">
                                                                </Image>
                                                            </dx:ASPxButton>
                                                        </GroupFooterTemplate>
                                                    </dx:GridViewDataTextColumn>
                                                </Columns>
                                                <TotalSummary>
                                                    <dx:ASPxSummaryItem DisplayFormat="Total" ShowInColumn="coluna dinâmica" FieldName="COLUNA_DINAMICA" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="SaldoTotal" ShowInColumn="Saldo devedor (LC 632/2007)" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="SaldoPrincipal" ShowInColumn="Saldo devedor (RENOVAR 2017)" SummaryType="Sum" />
                                                </TotalSummary>
                                                <GroupSummary>
                                                    <dx:ASPxSummaryItem DisplayFormat="Total" FieldName="COLUNA_DINAMICA" ShowInColumn="coluna dinâmica" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="Id" ShowInColumn="Exercício" SummaryType="Count" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="SaldoTotal" ShowInGroupFooterColumn="Saldo devedor (LC 632/2007)" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="SaldoPrincipal" ShowInGroupFooterColumn="Saldo devedor (RENOVAR 2017)" SummaryType="Sum" />
                                                </GroupSummary>
                                                <Styles>
                                                    <Header HorizontalAlign="Center" Wrap="True">
                                                    </Header>
                                                    <AlternatingRow BackColor="#CAE4FF">
                                                    </AlternatingRow>
                                                    <GroupFooter Font-Bold="True">
                                                    </GroupFooter>
                                                    <TitlePanel Font-Bold="True" ForeColor="#0072C6">
                                                    </TitlePanel>
                                                </Styles>
                                            </dx:ASPxGridView>
                                        </div>
                                        <div style="padding-top: 30px; text-align: center">
                                            <dx:ASPxLabel runat="server" Font-Bold="true" Theme="MetropolisBlue" Font-Size="Medium" EncodeHtml="false" Text="&lt;span style='color:DarkGoldenrod'&gt;ATENÇÃO:&lt;/span&gt; Se houver lançamentos com a situação de &lt;q&gt;ENVIADO PROTESTO&lt;/q&gt;, &lt;q&gt;PROTESTADO&lt;/q&gt;, &lt;q&gt;PARCELAMENTO&lt;/q&gt;,  &lt;q&gt;AJUIZADO/PROTESTADO&lt;/q&gt;, &lt;q&gt;EMITIDO CDA e/ou RECURSO ADMINISTRATIVO&lt;/q&gt;, o contribuinte deverá dirigir-se à Central de Atendimento no prédio da prefeitura." Wrap="True" Font-Italic="true" Width="65%" />
                                        </div>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
                <dx:ASPxPanel runat="server" ClientInstanceName="__pnlNaoExisteLanc" ID="pnlNaoExisteLanc" Width="100%" ClientVisible="false">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <br />
                            <div style="text-align: center; padding-top: 20px;">
                                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="NÃO EXISTEM LANÇAMENTOS PARA O CONTRIBUINTE INFORMADO" Theme="MetropolisBlue" Font-Bold="True" Wrap="True" Font-Overline="False" Font-Size="Large" Font-Underline="True" ForeColor="#0072C6"></dx:ASPxLabel>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
            </div>
        </div>
        <dx:ASPxCallback ID="cbBuscarLancamentos" runat="server" ClientInstanceName="_cbBuscarLancamentos" OnCallback="cbBuscarLancamentos_Callback">
            <ClientSideEvents BeginCallback="function(s, e) { 
            Callback.PerformCallback();
                LoadingPanel.SetText('Buscando os lançamentos, aguarde...');
             LoadingPanel.Show();            
            
            //MostrarFLoadingPanel('Buscando os lançamentos, aguarde...');
             }"
                EndCallback="function(s, e){ 
          LoadingPanel.Hide();
            
            //EsconderFLoadingPanel(); 
            if (s.cpPesquisa != null) { __hfLancamentos.Set('tipoPesquisa', s.cpPesquisa); } else { __hfLancamentos.Remove('tipoPesquisa'); } delete s.cpPesquisa; }"
                CallbackComplete="function(s, e) { _pnlGridLanc.SetVisible(false);  _lbPessoaSemCPFCNPJ.SetVisible(s.cpPessoaSemCPFCNPJ);  if (e.result != '') { __hfLancamentos.Set('lancamentos', e.result); __rndpnlTributo.SetVisible(true); __pnlNaoExisteLanc.SetVisible(false); _cbxTributos.PerformCallback(); } else { __rndpnlTributo.SetVisible(false); __hfLancamentos.Remove('lancamentos'); __pnlNaoExisteLanc.SetVisible(true); } }" />
        </dx:ASPxCallback>
        <dx:ASPxCallback ID="cbEmitirExtrato" runat="server" ClientInstanceName="_cbEmitirExtrato" OnCallback="cbEmitirExtrato_Callback">
            <ClientSideEvents BeginCallback="function(s, e) { Callback.PerformCallback();
                LoadingPanel.SetText('Emitindo o extrato dos lançamentos, aguarde...');
          LoadingPanel.Show();
            
            //MostrarFLoadingPanel('Emitindo o extrato dos lançamentos, aguarde...');
             }"
                EndCallback="function(s, e){ LoadingPanel.Hide(); //EsconderFLoadingPanel(); 
            if (s.cpEmitirExtrato != null && s.cpEmitirExtrato == true) { window.open('../../ViewPDF.aspx?name=extrato_divida_ativa', '_blank'); } delete s.cpEmitirExtrato; }" />
        </dx:ASPxCallback>
        <dx:ASPxHiddenField ID="hfLancamentos" runat="server" ClientInstanceName="__hfLancamentos"></dx:ASPxHiddenField>
        <dx:ASPxPopupControl ID="ppcConfirmarAdesao" ClientInstanceName="__ppcConfirmarAdesao" Theme="MetropolisBlue" Width="600px" runat="server" HeaderText="Confirmar" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" CloseAction="CloseButton" Modal="true" AllowDragging="true" AllowResize="false">
            <HeaderImage IconID="actions_task_32x32devav">
            </HeaderImage>
            <HeaderStyle Font-Bold="True" />
            <ClientSideEvents Closing="function(s, e){
                delete __ppcConfirmarAdesao.idLancamentoAdesao;
            }" />
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <div style="padding-top: 20px" class="centralizar">
                        <div class="alinhar" style="padding-right: 15%">
                            <dx:ASPxButton ID="btnConfirmar" runat="server" Text="Confirmar" Font-Bold="true" Font-Size="Medium" Theme="MetropolisBlue" Height="33px" Width="150px" AutoPostBack="false" UseSubmitBehavior="false" CausesValidation="false">
                                <Image IconID="content_checkbox_16x16office2013">
                                </Image>
                                <ClientSideEvents Click="function(s, e) {
                                    if (__ppcConfirmarAdesao.idLancamentoAdesao == null){
                                        __ppcConfirmarAdesao.Hide();
                                        return;
                                    }
                                    _cbAderirLancamento.PerformCallback(__ppcConfirmarAdesao.idLancamentoAdesao);
                                    __ppcConfirmarAdesao.Hide();
                                }" />
                            </dx:ASPxButton>
                        </div>
                        <div class="alinhar" style="padding-right: 0">
                            <dx:ASPxButton ID="btnCancelar" runat="server" Text="Cancelar" Font-Bold="true" Font-Size="Medium" Theme="MetropolisBlue" Height="33px" Width="130px" AutoPostBack="false" UseSubmitBehavior="false" CausesValidation="false">
                                <Image IconID="actions_close_16x16office2013">
                                </Image>
                                <ClientSideEvents Click="function(s, e){ __ppcConfirmarAdesao.Hide(); }" />
                            </dx:ASPxButton>
                        </div>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" Text="Aguarde..." ClientInstanceName="LoadingPanel"
            Modal="True" Theme="MetropolisBlue" CssPostfix="Office2003Blue" Width="110px">
            <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </Image>
        </dx:ASPxLoadingPanel>

        <cc1:FPopupAvisoCallback ID="FPopupAvisoCallback1" runat="server"></cc1:FPopupAvisoCallback>


    </form>
</body>
</html>
