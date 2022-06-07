<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LancamentosDoExercicio.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.EmissaoGuiasAtualizadas.LancamentosDoExercicio" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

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
        <div class="emissao-guias-atualizadas-titulo">
            <div class="emissao-guias-atualizadas-titulo-borders"></div>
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
                                            <dx:ASPxButton ID="btnBuscarLancamentos" ClientInstanceName="_btnBuscarLancamentos" runat="server" Text="Buscar lançamentos" Theme="MetropolisBlue" Font-Bold="true" AutoPostBack="False" CausesValidation="false" Font-Size="11pt" Height="33px" Width="200px">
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
                                            Height="33px" TextField="Descricao" ValueField="Id">
                                            <ClientSideEvents EndCallback="function(s, e){  _gdvLancamentos.Refresh();  }" 
                                                              SelectedIndexChanged="function(s, e){  _pnlGridLanc.SetVisible(true);   _gdvLancamentos.Refresh();   }"
                                                              ValueChanged="function(s, e) {   s.SelectedIndexChanged.FireEvent(s, null);  }" />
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
                                            <dx:ASPxLabel runat="server" Font-Bold="true" ForeColor="#dd0000" Theme="MetropolisBlue" Text="* Os valores apresentados são atualizados com base na DATA ATUAL, ao emitir a guia os valores SERÃO RECALCULADOS com base na DATA DE VENCIMENTO da guia." ID="ASPxLabelID"></dx:ASPxLabel>
                                            <br />
                                            <br />
                                              <div style="text-align: center">
                                            <dx:ASPxLabel runat="server" Font-Bold="true" ForeColor="#dd0000" Font-Size="Medium" Theme="MetropolisBlue" Text="* Selecionar as parcelas/exercícios desejados clicando no quadradinho" ID="ASPxLabel4"></dx:ASPxLabel>
                                            <br />
                                            <br />
                                        </div>
                                        </div>
                                        <div style="text-align: center">
                                            <dx:ASPxLabel runat="server" Font-Bold="true" ForeColor="#dd0000" Theme="MetropolisBlue" Text="* Cadastro sem CPF/CNPJ. Favor regularizar a situação junto ao setor de Cadastro Fiscal,  pelo e-mail iptu@blumenau.sc.gov.br ou pelo telefone 3381-6848/ 6847." ID="lbPessoaSemCPFCNPJ" Font-Size="Medium" ClientInstanceName="_lbPessoaSemCPFCNPJ">
                                            </dx:ASPxLabel>
                                        </div>
                                        <div>
                                            <dx:ASPxGridView ID="gdvLancamentos" runat="server" AutoGenerateColumns="False" ClientInstanceName="_gdvLancamentos" EnableTheming="True" KeyFieldName="LancamentoSiatu.Id" Theme="MetropolisBlue" Width="100%" OnBeforePerformDataSelect="gdvLancamentos_BeforePerformDataSelect" OnCustomUnboundColumnData="gdvLancamentos_CustomUnboundColumnData" OnDetailRowGetButtonVisibility="gdvLancamentos_DetailRowGetButtonVisibility" OnDetailRowExpandedChanged="gdvLancamentos_DetailRowExpandedChanged" OnDataBound="gdvLancamentos_DataBound">
                                                <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                                                <Templates>
                                                    <DetailRow>
                                                        <div style="display: inline-flex; padding-right: 10px">
                                                            <dx:ASPxRadioButtonList ID="rblstTipoDocumento" runat="server" Caption="Tipo de documento" EnableTheming="True" RepeatDirection="Horizontal" SelectedIndex="0" Theme="MetropolisBlue" ClientVisible="false">
                                                                <ClientSideEvents SelectedIndexChanged="function(s, e) {	_dtVencimento.SetVisible(true);   __hfParcelas.Set('tipoDocumento', s.GetValue());    __gdvParcelasAbertas.Refresh();   }"
                                                                    Init="function(s, e) { __hfParcelas.Set('tipoDocumento', s.GetValue()); __gdvParcelasAbertas.Refresh(); }" />
                                                                <Items>
                                                                    <dx:ListEditItem Text="Guia de recolhimento" Value="G" />
                                                                </Items>
                                                                <CaptionSettings Position="Top" />
                                                                <CaptionStyle Font-Bold="True">
                                                                </CaptionStyle>
                                                            </dx:ASPxRadioButtonList>
                                                        </div>
                                                        <div style="display: inline-flex">
                                                            <dx:ASPxDateEdit ID="dtVencimento" runat="server" Caption="Data de vencimento" ClientInstanceName="_dtVencimento" ClientVisible="true" EnableTheming="True" Theme="MetropolisBlue" UseMaskBehavior="True" AllowNull="False" Height="36px">
                                                                <CalendarProperties ClearButtonText="Limpar" TodayButtonText="Hoje"></CalendarProperties>
                                                                <DateRangeSettings MinErrorText="A data deve ser maior ou igual a {0}" RangeErrorText="A data deve estar entre {0} e {1}" />
                                                                <ClientSideEvents ValueChanged="
                                                                    function(s, e) {
                                                                        _btnBuscarLancamentos.DoClick();
                                                                        __hfLancamentos.Set('dataSelecionada', s.GetDate()); 
                                                                        _pnlGridLanc.SetVisible(false);   
                                                                                                                                     }" 
                                                                    
                                                                    
                                                                    
                                                                    Init="function(s, e) {
                                                                        var d = new Date();
                                                                        var dataMinima = new Date(d.getFullYear(), d.getMonth(), d.getDate());
                                                                        var dataVencimento = new Date(dataMinima.getFullYear(), dataMinima.getMonth(), dataMinima.getDate() + 30);

                                                                        s.SetMinDate(dataMinima);
                                                                        s.SetMaxDate(dataVencimento); 
                                                                        s.SetDate(dataMinima);

                                                                        if(__hfLancamentos.Get('dataSelecionada') != null){
                                                                        s.SetDate(__hfLancamentos.Get('dataSelecionada'));
                                                                    }
                                                                        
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
                                                            <dx:ASPxGridView ID="gdvParcelasAbertas" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="__gdvParcelasAbertas" KeyFieldName="Id" OnBeforePerformDataSelect="gdvParcelasAbertas_BeforePerformDataSelect" OnCustomSummaryCalculate="gdvParcelasAbertas_CustomSummaryCalculate">
                                                                <ClientSideEvents SelectionChanged="function(s, e){
                                                                    if (s.allowSelectSingleRowOnly) { _lblTotalSelecionadoParcela.SetText(''); return; }
                                                                    s.GetSelectedFieldValues('Total', 
                                                                        function(valores) { 
                                                                            var total = 0; 
                                                                            valores.forEach(function(v) { total += v; }); 
                                                                            _lblTotalSelecionadoParcela.SetText(ASPx.NumberFormatter.Format('C', total));
                                                                        }
                                                                    );
                                                                }" />
                                                                <SettingsPager NumericButtonCount="20" PageSize="20" Mode="ShowAllRecords">
                                                                </SettingsPager>
                                                                <Settings ShowTitlePanel="True" ShowFooter="True" />
                                                                <SettingsBehavior AllowSelectByRowClick="True" />
                                                                <SettingsBehavior AutoExpandAllGroups="True" />
                                                                <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
                                                                <SettingsText Title="Parcelas em aberto" EmptyDataRow="Tente escolher o tipo de documento 'Guia de recolhimento'" />
                                                                <Styles>
                                                                    <Header Wrap="True"></Header>
                                                                </Styles>
                                                                <Columns>
                                                                    <dx:GridViewCommandColumn Caption=" " SelectAllCheckboxMode="Page" ShowSelectCheckbox="True" VisibleIndex="0" Width="5%">
                                                                    </dx:GridViewCommandColumn>
                                                                    <dx:GridViewDataTextColumn Caption="Nº" VisibleIndex="1" Width="10%" FieldName="NroParcela">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxLabel runat="server" Theme="MetropolisBlue" Text='<%# Convert.ToInt32(Eval("NroParcela")).Equals(0) ? "Cota única" : Convert.ToString(Eval("NroParcela")) %>'></dx:ASPxLabel>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                    </dx:GridViewDataTextColumn>
                                                                    <dx:GridViewDataDateColumn Caption="Data de vencimento" VisibleIndex="3" Width="15%" FieldName="DataVencimento">
                                                                        <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy"></PropertiesDateEdit>
                                                                        <FooterTemplate>
                                                                            <dx:ASPxLabel runat="server" ClientInstanceName="_lblTotalSelecionadoParcela" ForeColor="#009933" Font-Bold="true" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                        </FooterTemplate>
                                                                    </dx:GridViewDataDateColumn>
                                                                    <dx:GridViewDataTextColumn Caption="Saldo atualizado" VisibleIndex="7" FieldName="SaldoAtualizado" Width="16%">
                                                                        <PropertiesTextEdit DisplayFormatString="C" Style-HorizontalAlign="Left">
                                                                            <Style HorizontalAlign="Left"></Style>
                                                                        </PropertiesTextEdit>
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                        <FooterCellStyle HorizontalAlign="Left">
                                                                        </FooterCellStyle>
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxHyperLink runat="server" ID="lnkSaldoAtualizadoParcela" Theme="MetropolisBlue" Text='<%# Convert.ToDouble(Eval("SaldoAtualizado")).ToString("C") %>' ToolTip="Clique aqui para ver detalhes deste saldo" Cursor="pointer" OnInit="lnkSaldoAtualizadoParcela_Init" Font-Size="Small"></dx:ASPxHyperLink>
                                                                            <dx:ASPxLabel runat="server" Theme="MetropolisBlue" Text='<%# Convert.ToDouble(Eval("SaldoAtualizado")).ToString("C") %>' ID="lblSaldoAtualizadoParcela" OnInit="lblSaldoAtualizadoParcela_Init"></dx:ASPxLabel>
                                                                        </DataItemTemplate>
                                                                    </dx:GridViewDataTextColumn>
                                                                    <dx:GridViewDataTextColumn Caption="Juros" VisibleIndex="8" FieldName="Juros" ToolTip="Juros sobre o saldo atualizado" Width="16%">
                                                                        <PropertiesTextEdit DisplayFormatString="C" Style-HorizontalAlign="Left">
                                                                            <Style HorizontalAlign="Left"></Style>
                                                                        </PropertiesTextEdit>
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                        <FooterCellStyle HorizontalAlign="Left">
                                                                        </FooterCellStyle>
                                                                    </dx:GridViewDataTextColumn>
                                                                    <dx:GridViewDataTextColumn Caption="Multa" VisibleIndex="9" FieldName="Multa" ToolTip="Multa sobre o saldo atualizado" Width="16%">
                                                                        <PropertiesTextEdit DisplayFormatString="C" Style-HorizontalAlign="Left">
                                                                            <Style HorizontalAlign="Left"></Style>
                                                                        </PropertiesTextEdit>
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                        <FooterCellStyle HorizontalAlign="Left">
                                                                        </FooterCellStyle>
                                                                    </dx:GridViewDataTextColumn>
                                                                    <dx:GridViewDataTextColumn Caption="Total" VisibleIndex="10" FieldName="Total" ToolTip="Total a pagar">
                                                                        <PropertiesTextEdit DisplayFormatString="C" Style-HorizontalAlign="Left">
                                                                            <Style HorizontalAlign="Left"></Style>
                                                                        </PropertiesTextEdit>
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                        <FooterCellStyle HorizontalAlign="Left">
                                                                        </FooterCellStyle>
                                                                    </dx:GridViewDataTextColumn>
                                                                </Columns>
                                                                <TotalSummary>
                                                                    <dx:ASPxSummaryItem DisplayFormat="Total: {0:C}" FieldName="SaldoAtualizado" ShowInColumn="Saldo atualizado" SummaryType="Custom" />
                                                                    <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="Juros" ShowInColumn="Juros" SummaryType="Custom" />
                                                                    <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="Multa" ShowInColumn="Multa" SummaryType="Custom" />
                                                                    <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="Total" ShowInColumn="Total" SummaryType="Custom" />
                                                                </TotalSummary>
                                                            </dx:ASPxGridView>
                                                            <dx:ASPxButton ID="btnEmitirGuiaParcelas" AutoPostBack="true" runat="server" 
                                                                           Font-Bold="True" Font-Size="Medium" Height="30px" 
                                                                           OnClick="btnEmitirGuiaParcelas_Click"
                                                                           CausesValidation="false"
                                                                           Text="Emitir guia" Theme="MetropolisBlue" Width="130px">
                                                                <Image IconID="content_barcode_16x16office2013">
                                                                </Image>
                                                            </dx:ASPxButton>
                                                        </div>
                                                    </DetailRow>
                                                </Templates>
                                                <SettingsPager PageSize="20">
                                                </SettingsPager>
                                                <Settings ShowTitlePanel="True" ShowGroupFooter="VisibleIfExpanded" />
                                                <SettingsBehavior AllowEllipsisInText="True" ColumnResizeMode="NextColumn" />
                                                <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
                                                <SettingsText EmptyDataRow="Nenhum lançamento encontrado" Title="Lançamentos" />
                                                <Columns>
                                                    <dx:GridViewDataTextColumn Caption="Contribuinte/Cadastro imóvel" FieldName="ContribuinteNumeroCadastro" ShowInCustomizationForm="True" VisibleIndex="1">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataDateColumn Caption="Emissão" FieldName="DATA_ACEITE" VisibleIndex="2" Width="15%" UnboundType="DateTime">
                                                        <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy"></PropertiesDateEdit>
                                                    </dx:GridViewDataDateColumn>
                                                    <dx:GridViewDataTextColumn Caption="Saldo devedor" FieldName="SaldoDevedor" ShowInCustomizationForm="True" ToolTip="O valor total da dívida atual" VisibleIndex="3" Width="20%">
                                                        <PropertiesTextEdit DisplayFormatString="C">
                                                        </PropertiesTextEdit>
                                                        <GroupFooterCellStyle ForeColor="Red"></GroupFooterCellStyle>
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="LancamentoSiatu.LancamentoSituacaoMotivo.Descricao" ShowInCustomizationForm="True" VisibleIndex="4" Width="16%">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="Guia" FieldName="LancamentoSiatu.Id" ShowInCustomizationForm="True" VisibleIndex="5" Width="15%" Name="colGuia" Visible="false">
                                                        <DataItemTemplate>
                                                            <dx:ASPxButton ID="btnEmitirGuia" runat="server" AutoPostBack="true" OnClick="btnEmitirGuia_Click" 
                                                                CausesValidation="False" Font-Bold="True" Text="Emitir guia" Theme="MetropolisBlue" ToolTip="Clique para emitir a guia deste lançamento" UseSubmitBehavior="False" Visible="false">
                                                                <Image IconID="content_barcode_16x16office2013">
                                                                </Image>
                                                            </dx:ASPxButton>
                                                        </DataItemTemplate>
                                                    </dx:GridViewDataTextColumn>
                                                </Columns>
                                                <TotalSummary>
                                                    <dx:ASPxSummaryItem DisplayFormat="Total" ShowInColumn="Contribuinte/Cadastro imóvel" FieldName="CONTRIBUINTE_CADASTRO" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="SaldoDevedor" ShowInColumn="Saldo devedor" SummaryType="Sum" />
                                                </TotalSummary>
                                                <Styles>
                                                    <Header HorizontalAlign="Center" Wrap="True">
                                                    </Header>
                                                    <AlternatingRow BackColor="#CAE4FF">
                                                    </AlternatingRow>
                                                    <TitlePanel Font-Bold="True" ForeColor="#0072C6">
                                                    </TitlePanel>
                                                </Styles>
                                            </dx:ASPxGridView>
                                        </div>
                                        <div style="padding-top: 30px; text-align: center">
                                        </div>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                            <dx:ASPxPopupControl ID="ppcDetalhesSaldoParcela" runat="server" ClientInstanceName="__ppcDetalhesSaldoParcela" PopupVerticalOffset="3" PopupHorizontalOffset="70" AllowDragging="true" CloseOnEscape="True" EnableTheming="True" HeaderText="Detalhes do saldo" Theme="MetropolisBlue" Width="300px" OnWindowCallback="ppcDetalhesSaldoParcela_WindowCallback">
                                <ContentCollection>
                                    <dx:PopupControlContentControl runat="server">
                                        <div style="padding-bottom: 5px">
                                            <dx:ASPxTextBox ID="txtValorParcela" runat="server" Width="100%" ReadOnly="true" Caption="Valor original" ToolTip="Valor original da parcela até o vencimento" Theme="MetropolisBlue" HorizontalAlign="Left">
                                                <CaptionSettings HorizontalAlign="Right" />
                                                <CaptionCellStyle Width="130px">
                                                </CaptionCellStyle>
                                                <CaptionStyle Font-Bold="True">
                                                </CaptionStyle>
                                            </dx:ASPxTextBox>
                                        </div>
                                        <div style="padding-bottom: 5px">
                                            <dx:ASPxTextBox ID="txtValorPago" runat="server" Width="100%" ReadOnly="true" Caption="Valor pago" ToolTip="Valor pago na data de pagamento" Theme="MetropolisBlue" HorizontalAlign="Left">
                                                <CaptionSettings HorizontalAlign="Right" />
                                                <CaptionCellStyle Width="130px">
                                                </CaptionCellStyle>
                                                <CaptionStyle Font-Bold="True">
                                                </CaptionStyle>
                                            </dx:ASPxTextBox>
                                        </div>
                                        <div style="padding-bottom: 5px">
                                            <dx:ASPxTextBox ID="txtDataPagamento" runat="server" Width="100%" ReadOnly="true" Caption="Data de pgmnto" Theme="MetropolisBlue" HorizontalAlign="Left">
                                                <CaptionSettings HorizontalAlign="Right" />
                                                <CaptionCellStyle Width="130px">
                                                </CaptionCellStyle>
                                                <CaptionStyle Font-Bold="True">
                                                </CaptionStyle>
                                            </dx:ASPxTextBox>
                                        </div>
                                        <div>
                                            <dx:ASPxTextBox ID="txtValorDevido" runat="server" Width="100%" ReadOnly="true" Caption="Valor devido no pgto" ToolTip="Valor atualizado da parcela na data de pagamento" Theme="MetropolisBlue" HorizontalAlign="Left">
                                                <CaptionSettings HorizontalAlign="Right" />
                                                <CaptionCellStyle Width="130px">
                                                </CaptionCellStyle>
                                                <CaptionStyle Font-Bold="True">
                                                </CaptionStyle>
                                            </dx:ASPxTextBox>
                                        </div>
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
                <dx:ASPxPanel runat="server" ClientInstanceName="__pnlNaoExisteLanc" ID="pnlNaoExisteLanc" Width="100%" ClientVisible="false">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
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
                                      LoadingPanel.SetText('Buscando os lançamentos, aguarde...');
                                                  LoadingPanel.Show();                
                
                //MostrarFLoadingPanel('Buscando os lançamentos, aguarde...'); 
            }"
                EndCallback="function(s, e){ LoadingPanel.Hide();//EsconderFLoadingPanel(); 
                if (s.cpPesquisa != null) {
                  __hfLancamentos.Set('tipoPesquisa', s.cpPesquisa); 
                   } else { 
                     __hfLancamentos.Remove('tipoPesquisa'); 
                   } 
                  delete s.cpPesquisa;
                 }"
                CallbackComplete="function(s, e) { 

                if(!_pnlGridLanc.IsVisible()){
                         _pnlGridLanc.SetVisible(false); 
                         _lbPessoaSemCPFCNPJ.SetVisible(s.cpPessoaSemCPFCNPJ); 

                }


                       if (e.result != '') 
                       {
                                 __hfLancamentos.Set('lancamentos', e.result);
                                 __rndpnlTributo.SetVisible(true);
                                 __pnlNaoExisteLanc.SetVisible(false); 
                                _cbxTributos.PerformCallback(); 
                            
                        } else { 
                            __rndpnlTributo.SetVisible(false);
                            __hfLancamentos.Remove('lancamentos'); 
                            __pnlNaoExisteLanc.SetVisible(true); 
                         }
                
                    }" />
        </dx:ASPxCallback>
        <dx:ASPxHiddenField ID="hfParcelas" runat="server" ClientInstanceName="__hfParcelas"></dx:ASPxHiddenField>
        <dx:ASPxHiddenField ID="hfLancamentos" runat="server" ClientInstanceName="__hfLancamentos"></dx:ASPxHiddenField>
                <cc1:FPopupAvisoCallback ID="FPopupAvisoCallback1" runat="server"></cc1:FPopupAvisoCallback>
    </form>
    <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" Text="Aguarde..." ClientInstanceName="LoadingPanel"
        Modal="True" Theme="MetropolisBlue" CssPostfix="Office2003Blue" Width="110px">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>


</body>
</html>
