<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Renovar2021.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Renovar.Renovar2021" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <style type="text/css">
        .renovar-titulo {
            text-align: center;
            width: 80%;
            margin-left: 20%;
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">

    <div class="renovar-titulo">
        <div class="renovar-titulo-borders"></div>
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="RENOVAR BLUMENAU" Theme="MetropolisBlue" AllowEllipsisInText="True" Font-Bold="True" Font-Size="XX-Large" ForeColor="#0072C6"></dx:ASPxLabel>
        <div class="renovar-titulo-borders"></div>
        <br />
       <%-- <div style="float: left; padding-left: 3px">
            <dx:ASPxHyperLink ID="ASPxHyperLink1" Font-Size="Small" Font-Underline="true" Theme="MetropolisBlue" Font-Bold="true" NavigateUrl="~/Pages/Siatu/EmissaoGuiasAtualizadas/GuiasAtualizadas.aspx" runat="server" Text="Emissão segunda via"></dx:ASPxHyperLink>
        </div>--%>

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
                                            <dx:ASPxTextBox ID="txtCMC" ClientInstanceName="_txtCMC" runat="server" Width="100px" Font-Size="Medium" Theme="MetropolisBlue" ToolTip="Informe o Cadastro Municipal do Contribuinte a ser consultado. Somente números" Caption="CMC" MaxLength="8" Enabled="true">
                                                <ValidationSettings Display="Dynamic" ValidateOnLeave="False" ErrorDisplayMode="ImageWithTooltip">
                                                    <RequiredField IsRequired="True" />
                                                </ValidationSettings>
                                                <CaptionSettings Position="Top" />
                                                <ClientSideEvents GotFocus="function(s, e){ _txtCPFCNPJ.SetText(''); _txtNumCadastro.SetText(''); } " KeyPress="function(s, e){ SomenteNumeros(e); }" KeyUp="function(s, e) { s.SetText(s.GetText().replace(/\.|\-|\/|\ /g,'').trim()); }" />
                                            </dx:ASPxTextBox>
                                        </div>
                                        <div class="alinhar">
                                            <dx:ASPxTextBox ID="txtCPFCNPJ" ClientInstanceName="_txtCPFCNPJ" runat="server" Width="150px" Font-Size="Medium" Theme="MetropolisBlue" ToolTip="Informe o CPF/CNPJ do contribuinte a ser consultado. Somente números" Caption="CPF/CNPJ" MaxLength="18" Enabled="true">
                                                <ValidationSettings Display="Dynamic" ValidateOnLeave="False" ErrorDisplayMode="ImageWithTooltip">
                                                    <RequiredField IsRequired="True" />
                                                </ValidationSettings>
                                                <CaptionSettings Position="Top" />
                                                <ClientSideEvents GotFocus="function(s, e){ _txtCMC.SetText(''); _txtNumCadastro.SetText(''); } " KeyPress="function(s, e){ SomenteNumeros(e); }" KeyUp="function(s, e) { s.SetText(s.GetText().replace(/\.|\-|\/|\ /g,'').trim()); }" />
                                            </dx:ASPxTextBox>
                                        </div>
                                        <div class="alinhar">
                                            <dx:ASPxTextBox ID="txtNumCadastro" ClientInstanceName="_txtNumCadastro" runat="server" Width="120px" Font-Size="Medium" Theme="MetropolisBlue" ToolTip="Informe o número de cadastro do imóvel do contribuinte a ser consultado. Somente números" Caption="Número de cadastro de IPTU" MaxLength="10" Enabled="true">
                                                <ValidationSettings Display="Dynamic" ValidateOnLeave="False" ErrorDisplayMode="ImageWithTooltip">
                                                    <RequiredField IsRequired="True" />
                                                </ValidationSettings>
                                                <CaptionSettings Position="Top" />
                                                <ClientSideEvents GotFocus="function(s, e){ _txtCPFCNPJ.SetText(''); _txtCMC.SetText(''); } " KeyPress="function(s, e){ SomenteNumeros(e); }" KeyUp="function(s, e) { s.SetText(s.GetText().replace(/\.|\-|\/|\ /g,'').trim()); }" />
                                            </dx:ASPxTextBox>
                                        </div>
                                    </div>
                                    <div style="text-align: center; padding-top: 20px;">
                                        <dx:ASPxButton ID="btnBuscarLancamentos" runat="server" Text="Buscar lançamentos" Theme="MetropolisBlue" Font-Bold="true" AutoPostBack="False" CausesValidation="false" Font-Size="11pt" Height="33px" Width="200px" Enabled="true">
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
                                            <dx:ASPxLabel runat="server" Font-Bold="true" ForeColor="#dd0000" Font-Size="Medium" Theme="MetropolisBlue" Text="***** ATENÇÃO ******" ID="ASPxLabel5"></dx:ASPxLabel>
                                            <br />
                                            <br />
                                        </div>

                         <div style="text-align: center">
                                            <dx:ASPxLabel runat="server" Font-Bold="true" ForeColor="#dd0000" Font-Size="Medium" Theme="MetropolisBlue" Text="* Selecionar as parcelas/exercícios desejados clicando no quadradinho" ID="ASPxLabel4"></dx:ASPxLabel>
                                            <br />
                                            <br />
                                        </div>
                                    <div style="text-align: center">
                                        <dx:ASPxLabel runat="server" Font-Bold="true" ForeColor="#dd0000" Theme="MetropolisBlue" Text="* Cadastro sem CPF/CNPJ. Favor regularizar a situação junto ao setor de Cadastro Fiscal,  pelo e-mail iptu@blumenau.sc.gov.br ou pelo telefone 3381-6848/ 6847." ID="lbPessoaSemCPFCNPJ" Font-Size="Medium" ClientInstanceName="_lbPessoaSemCPFCNPJ">
                                        </dx:ASPxLabel>
                                    </div>

                                    <div style="float: right; padding-right: 5px; margin-left: 3%">
                                        <div style="padding-right: 5px; margin-left: 3%">
                                            <dx:ASPxLabel runat="server" Font-Bold="true" Theme="MetropolisBlue" Text="Data Vencimento"></dx:ASPxLabel>
                                        </div>

                                        <dx:ASPxHiddenField ID="hfDiasVencimento" runat="server" ClientInstanceName="hfDiasVencimento"></dx:ASPxHiddenField>


                                        <dx:ASPxDateEdit ID="dtVencimento" runat="server" ClientInstanceName="_dtVencimento" ClientVisible="true" EnableTheming="True" Theme="MetropolisBlue" UseMaskBehavior="True" AllowNull="False" Height="27px">
                                            <CalendarProperties ClearButtonText="Limpar" TodayButtonText="Hoje"></CalendarProperties>
                                            <DateRangeSettings MinErrorText="A data deve ser maior ou igual a {0}" RangeErrorText="A data deve estar entre {0} e {1}" />
                                            <ClientSideEvents CalendarCustomDisabledDate="function(s, e) { if (e.date.getDay() == 0 || e.date.getDay() == 6) { e.isDisabled = true; } }" />
                                            <ClearButton DisplayMode="Never">
                                            </ClearButton>
                                            <CaptionSettings Position="Top" />
                                            <CaptionStyle Font-Bold="True">
                                            </CaptionStyle>
                                        </dx:ASPxDateEdit>

                                    </div>

                                    <div>
                                        <dx:ASPxGridView ID="gdvLancamentos" runat="server" AutoGenerateColumns="False" ClientInstanceName="_gdvLancamentos" EnableTheming="True" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%" OnBeforePerformDataSelect="gdvLancamentos_BeforePerformDataSelect" OnCustomUnboundColumnData="gdvLancamentos_CustomUnboundColumnData" OnDataBound="gdvLancamentos_DataBound" OnCommandButtonInitialize="gdvLancamentos_CommandButtonInitialize" OnLoad="gdvLancamentos_Load">
                                            <ClientSideEvents 
                                                
                                                 SelectionChanged="function(s, e)
                                                { 
                                                if (s.GetSelectedRowCount() > 12) {  MostrarAvisoPopup('Não é possível selecionar mais que 12 lançamentos'); s.UnselectRowOnPage(e.visibleIndex); return; }
                                               
                                                        if (s.allowSelectSingleRowOnly) { _lblTotalSelecionadoParcela.SetText(''); return; }
                                                                    s.GetSelectedFieldValues('ValorHonorario', 
                                                                        function(valores) { 
                                                                            var total = 0; 
                                                                            valores.forEach(function(v) { total += v; }); 
                                                                            _lblTotalSelecionadoParcela.SetText('Honorarios: R$'  + ASPx.NumberFormatter.Format('C', total));
                                                                        }
                                                                    );


                                                s.GetSelectedFieldValues('Id', 
                                                                        function(valores) { 
                                                                            var total = ''; 
                                                                            valores.forEach(function(v) { total += v + ';'; }); 
                                                                            __hfLancamentos.Set('dados', total);
                                                                        }
                                                                    );

                                                }"

                                                BeginCallback="function(s, e) { MostrarFLoadingPanel('Buscando os lançamentos, aguarde...'); }" 
                                                
                                                EndCallback="function(s, e) { EsconderFLoadingPanel(); }" 
                                                />

                                            <SettingsPager PageSize="50">
                                            </SettingsPager>
                                            <Settings ShowTitlePanel="True" ShowGroupFooter="VisibleIfExpanded" />
                                            <SettingsBehavior AllowEllipsisInText="True" ColumnResizeMode="NextColumn" />
                                            <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
                                            <SettingsText EmptyDataRow="Nenhum lançamento encontrado" Title="Lançamentos" />
                                            <EditFormLayoutProperties>
                                                <Items>
                                                    <dx:GridViewLayoutGroup>
                                                    </dx:GridViewLayoutGroup>
                                                </Items>
                                            </EditFormLayoutProperties>
                                            <Columns>
                                                <dx:GridViewCommandColumn Caption=" " ShowInCustomizationForm="True" Name="chkSelect" ShowSelectCheckbox="True" VisibleIndex="0" Width="5%" SelectAllCheckboxMode="None">
                                                    <GroupFooterTemplate>
                                                        <dx:ASPxLabel runat="server" Font-Bold="true" Theme="MetropolisBlue" Text="Total"></dx:ASPxLabel>
                                                    </GroupFooterTemplate>
                                                </dx:GridViewCommandColumn>
                                                <dx:GridViewDataTextColumn Caption="coluna dinâmica" FieldName="CMC_NUM_CAD" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="1">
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
                                                <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" ShowInCustomizationForm="True" VisibleIndex="4" Width="35%">
                                                    <GroupFooterCellStyle HorizontalAlign="Right">
                                                    </GroupFooterCellStyle>
                                                    <GroupFooterTemplate>
                                                        <dx:ASPxLabel runat="server" ClientInstanceName="_lblTotalSelecionadoParcela" ForeColor="Red" Font-Bold="true" Theme="MetropolisBlue"></dx:ASPxLabel>

                                                        <dx:ASPxButton ID="btnEmitirGuia" ClientInstanceName="_btnEmitirGuiaAntigo" ClientVisible="false" runat="server" AutoPostBack="False" CausesValidation="False" Font-Bold="True" Text="Emitir guia" Theme="MetropolisBlue" ToolTip="Clique para emitir a guia dos lançamentos selecionados" UseSubmitBehavior="False" OnInit="btnEmitirGuia_Init" OnClick="btnEmitirGuia_Click">
                                                            <Image IconID="content_barcode_16x16office2013">
                                                            </Image>
                                                        </dx:ASPxButton>

                                                        <dx:ASPxButton ID="btnAderirPrograma" ClientInstanceName="_btnAderirPrograma" runat="server" Text="Emitir" Theme="MetropolisBlue" Font-Bold="True">
                                                            <ClientSideEvents Click="
                                                                function(s, e) 
                                                                { 
                                                                    if(__hfLancamentos.Get('dados'))
                                                                    { 
                                                                       // __ppcConfirmarAdesao.Show(); Chama o popup para parcelamento, confirmar e escolher
                                                                        _btnEmitirGuiaAntigo.DoClick(); 
                                                                        _pnlGridLanc.SetVisible(false);
                                                                        __rndpnlTributo.SetVisible(false);
                                                                        _txtCMC.SetIsValid(true);
		                                                                _txtCPFCNPJ.SetIsValid(true);
		                                                                _txtNumCadastro.SetIsValid(true);
                                                                        _gdvLancamentos.UnselectRows();
                                                                    }
                                                                   
                                                                
                                                                }" />
                                                            <Image IconID="content_barcode_16x16office2013"></Image>
                                                        </dx:ASPxButton>


                                                    </GroupFooterTemplate>
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn FieldName="ValorHonorario" ShowInCustomizationForm="True" Visible="False" VisibleIndex="5">
                                                </dx:GridViewDataTextColumn>
                                            </Columns>
                                            <TotalSummary>
                                                <dx:ASPxSummaryItem DisplayFormat="Total" ShowInColumn="coluna dinâmica" FieldName="COLUNA_DINAMICA" />
                                                <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="SaldoTotal" ShowInColumn="Saldo devedor (LC 632/2007)" SummaryType="Sum" />
                                                <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="SaldoPrincipal" ShowInColumn="Saldo devedor (RENOVAR 2021)" SummaryType="Sum" />
                                                <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="ValorHonorario" ShowInColumn="Valor Honorario" SummaryType="Sum" />
                                            </TotalSummary>
                                            <GroupSummary>
                                                <dx:ASPxSummaryItem DisplayFormat="Total" FieldName="COLUNA_DINAMICA" ShowInColumn="coluna dinâmica" />
                                                <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="Id" ShowInColumn="Exercício" SummaryType="Count" />
                                                <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="SaldoTotal" ShowInGroupFooterColumn="Saldo devedor (LC 632/2007)" SummaryType="Sum" />
                                                <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="SaldoPrincipal" ShowInGroupFooterColumn="Saldo devedor (RENOVAR 2021)" SummaryType="Sum" />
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
                                        <dx:ASPxLabel ClientVisible="true" runat="server" Font-Bold="true" Theme="MetropolisBlue" Font-Size="Medium" EncodeHtml="false" Text="&lt;span style='color:DarkGoldenrod'&gt;ATENÇÃO:&lt;/span&gt; Se houver lançamentos com a situação de &lt;q&gt;ENVIADO PROTESTO&lt;/q&gt;, &lt;q&gt;PROTESTADO&lt;/q&gt;, &lt;q&gt;*PARCELAMENTO&lt;/q&gt;,  &lt;q&gt;AJUIZADO/PROTESTADO&lt;/q&gt;, &lt;q&gt;EMITIDO CDA&lt;/q&gt; e/ou &lt;q&gt;RECURSO ADMINISTRATIVO&lt;/q&gt;, o contribuinte deverá dirigir-se à Central de Atendimento no prédio da prefeitura.&lt;br/&gt;" Wrap="True" Font-Italic="true" Width="67%" />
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
        <ClientSideEvents BeginCallback="function(s, e) { MostrarFLoadingPanel('Buscando os lançamentos, aguarde...'); }"
            EndCallback="function(s, e){ EsconderFLoadingPanel(); if (s.cpPesquisa != null) { __hfLancamentos.Set('tipoPesquisa', s.cpPesquisa); } else { __hfLancamentos.Remove('tipoPesquisa'); } delete s.cpPesquisa; }"
            CallbackComplete="function(s, e) { _pnlGridLanc.SetVisible(false);  _lbPessoaSemCPFCNPJ.SetVisible(s.cpPessoaSemCPFCNPJ);  if (e.result != '') { __hfLancamentos.Set('lancamentos', e.result); __rndpnlTributo.SetVisible(true); __pnlNaoExisteLanc.SetVisible(false); _cbxTributos.PerformCallback(); } else { __rndpnlTributo.SetVisible(false); __hfLancamentos.Remove('lancamentos'); __pnlNaoExisteLanc.SetVisible(true); } }" />
    </dx:ASPxCallback>
    <dx:ASPxCallback ID="cbEmitirExtrato" runat="server" ClientInstanceName="_cbEmitirExtrato" OnCallback="cbEmitirExtrato_Callback">
        <ClientSideEvents BeginCallback="function(s, e) { MostrarFLoadingPanel('Emitindo o extrato dos lançamentos, aguarde...'); }"
            EndCallback="function(s, e){ EsconderFLoadingPanel(); if (s.cpEmitirExtrato != null && s.cpEmitirExtrato == true) { window.open('../../ViewPDF.aspx?name=extrato_divida_ativa', '_blank'); } delete s.cpEmitirExtrato; }" />
    </dx:ASPxCallback>
    <dx:ASPxHiddenField ID="hfLancamentos" runat="server" ClientInstanceName="__hfLancamentos"></dx:ASPxHiddenField>


    <%--POPUP ADESAO - ESCOLHA PARCELAR OU A VISTA--%>
    <dx:ASPxPopupControl ID="ppcConfirmarAdesao" ClientInstanceName="__ppcConfirmarAdesao" Theme="MetropolisBlue" Width="600px" runat="server" HeaderText="Confirmar adesão" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" CloseAction="CloseButton" Modal="true" AllowDragging="true" AllowResize="false">
        <HeaderImage IconID="actions_task_32x32devav">
        </HeaderImage>
        <HeaderStyle Font-Bold="True" />
        <ClientSideEvents Closing="function(s, e){
                delete __ppcConfirmarAdesao.idLancamentoAdesao;
            }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <div style="text-align: justify">
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server"
                        Text="Ao confirmar a adesão do lançamento ao programa <strong>Renovar</strong>, o lançamento será <strong><u>CANCELADO</u></strong>, e todos os outros vinculados à <strong><u>ESTE</u></strong>, também serão atualizados!<br /><br />Ao continuar você confirmar a adesão do lançamento. <br/><br/>Selecione a opção desejada:"
                        Font-Size="Medium" Theme="MetropolisBlue" EncodeHtml="false" Wrap="True">
                    </dx:ASPxLabel>
                </div>
                <br />
                <div style="padding-top: 20px" class="centralizar">
                    <div class="alinhar" style="padding-right: 15%">

                        <dx:ASPxButton ID="btnConfirmar" runat="server" Text="Parcelar" Font-Bold="true" Font-Size="Medium" Theme="MetropolisBlue" Height="33px" Width="150px" AutoPostBack="false" UseSubmitBehavior="false" CausesValidation="false">
                            <Image IconID="sales_salesinvoice_16x16devav">
                            </Image>
                            <ClientSideEvents Click="function(s, e) {
                                btnParcelar.SetEnabled(false);
                                txtSaldoDevedor.SetText('');
                                txtRedJurosMulta.SetText('');
                                txtHonorarios.SetText('');
                                txtVenc1Parcela.SetText('');
                                txtTotalParcelamento.SetText('');
                                txtJurosMulta.SetText('');
                                txtTotalNegociado.SetText('');
                                _gvSelecao.SetVisible(false);
                                __ppcConfirmarAdesao.Hide();
                                   _PopupParcelas.Show();
                                }" />
                        </dx:ASPxButton>
                    </div>
                    <div class="alinhar" style="padding-right: 0">
                        <dx:ASPxButton ID="btnCancelar" runat="server" Text="À vista" Font-Bold="true" Font-Size="Medium" Theme="MetropolisBlue" Height="33px" Width="130px" AutoPostBack="false" UseSubmitBehavior="false" CausesValidation="false">
                            <Image IconID="actions_costanalysis_16x16devav">
                            </Image>
                            <ClientSideEvents Click="function(s, e){
                                 __ppcConfirmarAdesao.Hide(); 
                                 _btnEmitirGuiaAntigo.DoClick(); 
                                _gdvLancamentos.UnselectAllRowsOnPage();
                                _pnlGridLanc.SetVisible(false);
                                __rndpnlTributo.SetVisible(false);
                                                                  }" />
                        </dx:ASPxButton>
                    </div>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>




    <dx:ASPxCallbackPanel ID="cbParcelamento" ClientInstanceName="_cbParcelamento" runat="server" Width="200px" OnCallback="cbParcelamento_Callback">
        <ClientSideEvents EndCallback="function(s, e) { if (_PopupParcelas.IsVisible()) _PopupParcelas.UpdatePosition(); 	}" />
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxPopupControl ID="PopupControl" runat="server" ClientInstanceName="_PopupParcelas"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    Height="90px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Width="400px" HeaderText="Parcelamento programa RENOVAR" Modal="True" ModalBackgroundStyle-BackColor="Silver"
                    PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" AllowDragging="True"
                    PopupAnimationType="None" CloseAction="CloseButton" EnableViewState="False" LoadingPanelText="Aguarde&amp;hellip;"
                    ShowCloseButton="true">

                    <SettingsLoadingPanel Text="Aguarde&amp;hellip;"></SettingsLoadingPanel>
                    <ContentCollection>
                        <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                            <br />
                            <div style="text-align: center">
                                <dx:ASPxLabel ClientVisible="true" runat="server" Font-Bold="true" Theme="MetropolisBlue" Font-Size="Medium" EncodeHtml="false" Wrap="False" Font-Italic="true" Text="&lt;span style='color:DarkGoldenrod'&gt;INSTRUÇÕES:&lt;/span&gt;" />
                            </div>
                            <div style="text-align: center">
                                <dx:ASPxLabel ClientVisible="true" runat="server" Font-Bold="true" Theme="MetropolisBlue" Font-Size="Medium" EncodeHtml="false" Wrap="False" Font-Italic="true" Text="Informe a quantidade de parcelas desejadas." />
                            </div>
                            <div style="text-align: center">
                                <dx:ASPxLabel ClientVisible="true" runat="server" Font-Bold="true" Theme="MetropolisBlue" Font-Size="Medium" EncodeHtml="false" Wrap="False" Font-Italic="true" Text="Clique em 'Simular parcelamento'." />
                            </div>
                            <div style="text-align: center">
                                <dx:ASPxLabel ClientVisible="true" runat="server" Font-Bold="true" Theme="MetropolisBlue" Font-Size="Medium" EncodeHtml="false" Wrap="False" Font-Italic="true" Text="Verifique os valores e datas." />
                            </div>
                            <div style="text-align: center">
                                <dx:ASPxLabel ClientVisible="true" runat="server" Font-Bold="true" Theme="MetropolisBlue" Font-Size="Medium" EncodeHtml="false" Wrap="False" Font-Italic="true" Text="Clique em 'Parcelar' e aguarde o download das parcelas." />
                            </div>

                            <br />
                            <br />
                            <br />
                            <div style="clear: both">
                                <div style="float: left; padding-right: 1px">
                                    <asp:Label ID="lbSaldoDevedor" runat="server" Font-Bold="True" Text="Saldo Devedor"></asp:Label>
                                    <dx:ASPxTextBox ID="txtSaldoDevedor" ClientInstanceName="txtSaldoDevedor" runat="server" Font-Size="10pt" ReadOnly="True"
                                        RightToLeft="True" Width="101px" BackColor="#EAEAEA" Enabled="true">
                                    </dx:ASPxTextBox>
                                </div>

                                <div style="float: left; padding-right: 1px">
                                    <asp:Label ID="lbRedJurosMulta" runat="server" Font-Bold="True" Text="Desc. Juros/Multa"></asp:Label>
                                    <dx:ASPxTextBox ID="txtRedJurosMulta" ClientInstanceName="txtRedJurosMulta" runat="server" Font-Size="10pt" ReadOnly="True"
                                        RightToLeft="True" Width="101px" BackColor="#EAEAEA" Enabled="true">
                                    </dx:ASPxTextBox>
                                </div>
                                <div style="float: right; padding-right: 1px">
                                    <asp:Label ID="lbJurosMulta" runat="server" Font-Bold="True" Text="Juros/Multa"></asp:Label>
                                    <dx:ASPxTextBox ID="txtJurosMulta" ClientInstanceName="txtJurosMulta" runat="server" Font-Size="10pt" ReadOnly="True"
                                        RightToLeft="True" Width="101px" BackColor="#EAEAEA" Enabled="true">
                                    </dx:ASPxTextBox>
                                </div>
                                <div style="float: right; padding-right: 1px">
                                    <asp:Label ID="lbHonorarios" runat="server" Font-Bold="True" Text="Honorários"></asp:Label>
                                    <dx:ASPxTextBox ID="txtHonorarios" ClientInstanceName="txtHonorarios" runat="server" Font-Size="10pt" ReadOnly="True"
                                        RightToLeft="True" Width="101px" BackColor="#EAEAEA" Enabled="true">
                                    </dx:ASPxTextBox>
                                </div>

                                <div style="float: left; padding-right: 1px">
                                    <asp:Label ID="lbVenc1Parcela" runat="server" Font-Bold="True" Text="Venc. 1a Parcela"></asp:Label>
                                    <dx:ASPxTextBox ID="txtVenc1Parcela" ClientInstanceName="txtVenc1Parcela" runat="server" Font-Size="10pt" Width="95px"
                                        RightToLeft="False" MaxLength="10" ToolTip="Data de Venc. 1ª Parcela.  ex: dd/mm/aaaa"
                                        Enabled="true" BackColor="#EAEAEA"
                                        ReadOnly="True">
                                        <ValidationSettings Display="None" ErrorDisplayMode="None">
                                        </ValidationSettings>
                                        <MaskSettings Mask="dd/MM/yyyy" />
                                    </dx:ASPxTextBox>

                                </div>
                                <div style="float: left; padding-right: 1px">
                                    <asp:Label ID="lbQtdParcelas" runat="server" Font-Bold="True" Text="Qtd.Parcelas"
                                        ForeColor="Blue"></asp:Label>
                                    <dx:ASPxSpinEdit ID="txtQtdParcelas" runat="server" Number="2" MinValue="2" ForeColor="Blue" BackColor="#FFFFCC" Font-Size="11pt" Width="71px" Font-Bold="True" OnInit="txtQtdParcelas_Init">
                                        <ClientSideEvents ValueChanged="function(s, e) { btnParcelar.SetEnabled(false);	}" />
                                    </dx:ASPxSpinEdit>
                                </div>
                                <div style="float: right; padding-right: 1px">
                                    <asp:Label ID="Label2" runat="server" Font-Bold="True" Text="Total parcelado"
                                        ForeColor="Blue"></asp:Label>
                                    <dx:ASPxTextBox ID="txtTotalParcelamento" ClientInstanceName="txtTotalParcelamento" runat="server" Font-Size="10pt" Width="101px"
                                        ToolTip="Saldo - Red.JurosMulta + JurosMulta + Juros Composto (1% do saldo devedor)" RightToLeft="True"
                                        Font-Bold="True"
                                        ReadOnly="true" BackColor="#EAEAEA">
                                    </dx:ASPxTextBox>
                                </div>
                                <%--A ordem to total negociado e parcelado pode aparecer invertido--%>
                                <div style="float: right; padding-right: 1px">
                                    <asp:Label ID="Label3" runat="server" Font-Bold="True" Text="Total negociado"
                                        ForeColor="Blue"></asp:Label>
                                    <dx:ASPxTextBox ID="txtTotalNegociado" ClientInstanceName="txtTotalNegociado" runat="server" Font-Size="10pt" Width="101px"
                                        RightToLeft="True"
                                        Font-Bold="True"
                                        ReadOnly="true" BackColor="#EAEAEA">
                                    </dx:ASPxTextBox>
                                </div>

                                <br />
                                <br />
                                <br />

                                <div style="clear: both">
                                    <div style="float: left; padding-right: 1px">
                                        <dx:ASPxLabel runat="server" ForeColor="Black" Font-Bold="true" Theme="MetropolisBlue" Text="Negociado = Saldo devedor +Juros/Multa +Honorarios"></dx:ASPxLabel>
                                    </div>
                                </div>
                                <div style="clear: both">
                                    <div style="float: left; padding-right: 1px">
                                        <dx:ASPxLabel runat="server" ForeColor="Black" Font-Bold="true" Theme="MetropolisBlue" Text="Parcelado = Negociado + 1% Juros saldo a.m "></dx:ASPxLabel>
                                    </div>
                                </div>
                                <div style="clear: both">
                                    <br />

                                    <div style="float: left; padding-right: 3px">
                                        <dx:ASPxButton ID="btnAtualizaParcela" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Text="Simular parcelamento">
                                            <ClientSideEvents Click="function(s, e) {     _cbParcelamento.PerformCallback('atualizar;' + __hfLancamentos.Get('dados'));    }" />
                                        </dx:ASPxButton>
                                    </div>

                                    <br />
                                    <br />
                                    <br />


                                    <div style="float: left; padding-right: 1px">
                                        <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Small" Text="Parcelas:"></asp:Label>
                                    </div>
                                    <br />
                                    <div style="float: left; padding-right: 1px">

                                        <dx:ASPxGridView ID="gvSelecao" ClientInstanceName="_gvSelecao" ClientVisible="false" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id"
                                            Width="100%">
                                            <SettingsBehavior ProcessSelectionChangedOnServer="True" AllowDragDrop="False"
                                                AllowSelectSingleRowOnly="True" AllowSort="False" />
                                            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                                                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                                                </Header>
                                                <LoadingPanel ImageSpacing="5px">
                                                </LoadingPanel>
                                            </Styles>
                                            <SettingsPager PageSize="12">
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
                                            <Columns>
                                                <%--  <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0"
                                                    Width="3px">
                                                </dx:GridViewCommandColumn>--%>
                                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn Caption="Nro.Parcela" FieldName="NroParcela" VisibleIndex="2">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn Caption="Dt.Vencimento" FieldName="DataVencimento" VisibleIndex="3">
                                                    <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy">
                                                    </PropertiesTextEdit>
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn Caption="Valor Parcela" FieldName="ValorParcela" VisibleIndex="4">
                                                    <PropertiesTextEdit DisplayFormatString="c">
                                                    </PropertiesTextEdit>
                                                </dx:GridViewDataTextColumn>
                                            </Columns>
                                            <StylesPager>
                                                <PageNumber ForeColor="#3E4846">
                                                </PageNumber>
                                                <Summary ForeColor="#1E395B">
                                                </Summary>
                                            </StylesPager>
                                            <Settings VerticalScrollableHeight="500" />
                                            <StylesEditors ButtonEditCellSpacing="0">
                                                <ProgressBar Height="21px">
                                                </ProgressBar>
                                            </StylesEditors>
                                        </dx:ASPxGridView>
                                    </div>

                                    <br />
                                    <br />
                                </div>
                            </div>

                            <div style="clear: both">
                                <div style="float: left; padding-right: 3px;">
                                    <asp:Label ID="lblMensagensErro" runat="server" Font-Bold="True" ForeColor="Red" Text=""></asp:Label>
                                    <br />

                                </div>
                            </div>
                            <div style="clear: both">
                                <div style="float: left; padding-right: 3px">
                                    <dx:ASPxButton ID="btnParcelar" ClientInstanceName="btnParcelar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        Text="Parcelar" Enabled="false">
                                        <ClientSideEvents Click="function(s, e) {     _cbParcelamento.PerformCallback('parcelar;' + __hfLancamentos.Get('dados'));    }" />
                                    </dx:ASPxButton>
                                </div>
                            </div>


                        </dx:PopupControlContentControl>
                    </ContentCollection>
                    <ModalBackgroundStyle BackColor="Silver">
                    </ModalBackgroundStyle>
                    <LoadingPanelStyle ImageSpacing="5px">
                    </LoadingPanelStyle>
                </dx:ASPxPopupControl>
        </PanelCollection>
        </dx:ASPxRoundPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>



</asp:Content>

