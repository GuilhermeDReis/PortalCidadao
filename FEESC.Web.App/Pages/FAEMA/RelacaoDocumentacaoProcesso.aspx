<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="RelacaoDocumentacaoProcesso.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.RelacaoDocumentacaoProcesso" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>





<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript">
        function VoltarClick() {
            cbpRelacaoDocumentacao.SetVisible(false);
            pnlFiltro.SetVisible(true);
        }

        function mostraDivEquivaleLILP(sim) {
            if (sim) {
                document.getElementById('equivaleLILP').style.display = 'block';
            } else {
                document.getElementById('equivaleLILP').style.display = 'none';
            }
        }
        function openRelatorio() {
            window.open("ViewArquivoPDF.aspx", "_blank");
        }
    </script>
    <div style="margin-left: 20%">
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Theme="Office2010Silver" Width="100%" HeaderText="Relação de documentos requeridos para abertura de processo">
            <ClientSideEvents Init="function(s, e){
                    if (cbxTipoProcesso.GetValue() == null){
                        mostraDivEquivaleLILP(false);
                    }
                    cbxModalidade.ClearItems();
	                cbxTipoProcesso.ClearItems();
                }" />
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <dx:ASPxPanel ID="pnlFiltro" runat="server" ClientInstanceName="pnlFiltro" Width="100%">
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Selecione o tipo da solicitação:" Theme="Office2010Silver">
                                </dx:ASPxLabel>
                                <dx:ASPxComboBox ID="cbxSolicitacao" runat="server" ClientInstanceName="cbxSolicitacao" EnableTheming="True" Theme="Office2010Silver" ValueType="System.Int32" Width="200px" OnSelectedIndexChanged="cbxSolicitacao_SelectedIndexChanged">
                                    <ClientSideEvents SelectedIndexChanged="function(s, e) {
	cbxModalidade.ClearItems();
	cbxTipoProcesso.ClearItems();
    rbLISim.SetEnabled(true);
    rbLISim.SetChecked(true);
    mostraDivEquivaleLILP(false);
	if (s.GetValue() != null){
		if (s.GetValue() != 3){
			cbxModalidade.SetEnabled(true);
			cbxModalidade.PerformCallback(s.GetValue());
		} else {
			cbxModalidade.SetEnabled(false);
			cbxTipoProcesso.PerformCallback(s.GetValue());
		}
	} 
}" />
                                    <Items>
                                        <dx:ListEditItem Text="Novo" Value="1" />
                                        <dx:ListEditItem Text="Regularização" Value="2" />
                                        <dx:ListEditItem Text="Renovação" Value="3" />
                                    </Items>
                                </dx:ASPxComboBox>
                                <br />
                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Selecione a modalidade:" Theme="Office2010Silver">
                                </dx:ASPxLabel>
                                <dx:ASPxComboBox ID="cbxModalidade" runat="server" ClientInstanceName="cbxModalidade" EnableTheming="True" OnCallback="cbxModalidade_Callback" TextFormatString="{0}" Theme="Office2010Silver" ValueField="Id" ValueType="System.Int32" Width="200px">
                                    <ClientSideEvents EndCallback="function(s, e) {
	s.ShowDropDown();
}"
                                        SelectedIndexChanged="function(s, e) {
    btnEmitir.SetEnabled(false);
    mostraDivEquivaleLILP(false);
	if (s.GetValue() != null) {
		cbxTipoProcesso.PerformCallback(s.GetValue());
	} else {
		cbxTipoProcesso.ClearItems();
	}
}" />
                                    <Columns>
                                        <dx:ListBoxColumn Caption=" " FieldName="Descricao" />
                                        <dx:ListBoxColumn FieldName="Id" Visible="False" />
                                    </Columns>
                                </dx:ASPxComboBox>
                                <br />
                                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Selecione o tipo de processo:" Theme="Office2010Silver">
                                </dx:ASPxLabel>
                                <dx:ASPxComboBox ID="cbxTipoProcesso" runat="server" ClientInstanceName="cbxTipoProcesso" EnableTheming="True" OnCallback="cbxTipoProcesso_Callback" Theme="Office2010Silver" ValueType="System.Int32" Width="350px" TextFormatString="{0}" ValueField="Id">
                                    <ClientSideEvents EndCallback="function(s, e) {
	s.ShowDropDown();
}"
                                        SelectedIndexChanged="function(s, e) {
                                        rbLPSim.SetChecked(true);
                                        rbLISim.SetChecked(true);
                                        if (s.GetValue() == 156 && cbxSolicitacao.GetValue() != 1){
                                            mostraDivEquivaleLILP(true);
                                            pnlEquivaleLI.SetVisible(true);
                                            pnlEquivaleLP.SetVisible(true);
                                            if (cbxSolicitacao.GetValue() == 2){
                                                rbLISim.SetEnabled(false);
                                                rbLINao.SetChecked(true);
                                            }
                                        } else if (s.GetValue() == 161){
                                            mostraDivEquivaleLILP(true);
                                            pnlEquivaleLI.SetVisible(false);
                                            pnlEquivaleLP.SetVisible(true);
                                        } else {
                                            mostraDivEquivaleLILP(false);
                                        }
	btnEmitir.SetEnabled(s.GetValue() != null);
}" />
                                    <Columns>
                                        <dx:ListBoxColumn Caption=" " FieldName="AssuntoErp.Assunto" />
                                        <dx:ListBoxColumn FieldName="Id" Visible="False" />
                                    </Columns>
                                </dx:ASPxComboBox>
                                <br />
                                <div id="equivaleLILP">
                                    <dx:ASPxPanel ID="pnlEquivaleLI" runat="server" ClientInstanceName="pnlEquivaleLI" Width="100%" Theme="Office2010Silver">
                                        <PanelCollection>
                                            <dx:PanelContent runat="server">
                                                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Já possui LI (Licença de Instalação)?" Theme="Office2010Silver"></dx:ASPxLabel>
                                                <dx:ASPxRadioButton ID="rbLISim" Theme="Office2010Silver" ClientInstanceName="rbLISim" runat="server" Text="Sim" Checked="true" GroupName="rbLI">
                                                    <ClientSideEvents CheckedChanged="function(s, e){
                                                         if (cbxTipoProcesso.GetValue() == 156){
                                                            if (s.GetChecked()){
                                                                if (rbLPNao.GetChecked){
                                                                    rbLPSim.SetChecked(true);
                                                                }    
                                                            }
                                                         }
                                                        }" />
                                                </dx:ASPxRadioButton>
                                                <dx:ASPxRadioButton ID="rbLINao" Theme="Office2010Silver" ClientInstanceName="rbLINao" runat="server" Text="Não" Checked="false" GroupName="rbLI"></dx:ASPxRadioButton>
                                            </dx:PanelContent>
                                        </PanelCollection>
                                    </dx:ASPxPanel>
                                    <br />
                                    <dx:ASPxPanel ID="pnlEquivaleLP" runat="server" ClientInstanceName="pnlEquivaleLP" Width="100%" Theme="Office2010Silver">
                                        <PanelCollection>
                                            <dx:PanelContent runat="server">
                                                <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Já possui LP (Licença Prévia)?" Theme="Office2010Silver"></dx:ASPxLabel>
                                                <dx:ASPxRadioButton ID="rbLPSim" Theme="Office2010Silver" ClientInstanceName="rbLPSim" runat="server" Text="Sim" Checked="true" GroupName="rbLP"></dx:ASPxRadioButton>
                                                <dx:ASPxRadioButton ID="rbLPNao" Theme="Office2010Silver" ClientInstanceName="rbLPNao" runat="server" Text="Não" Checked="false" GroupName="rbLP">
                                                    <ClientSideEvents CheckedChanged="function(s, e){
                                                        if (cbxTipoProcesso.GetValue() == 156){   
                                                            if (s.GetChecked()){
                                                                if (rbLISim.GetChecked){
                                                                    rbLINao.SetChecked(true);
                                                                }    
                                                            }
                                                        }
                                                        }" />
                                                </dx:ASPxRadioButton>
                                            </dx:PanelContent>
                                        </PanelCollection>
                                    </dx:ASPxPanel>
                                    <br />
                                </div>
                                <dx:ASPxButton ID="btnEmitir" runat="server" AutoPostBack="False" Text="Emitir relação" Theme="Office2010Silver" ClientInstanceName="btnEmitir">
                                    <ClientSideEvents Click="function(s, e) {
	pnlFiltro.SetVisible(false);
	cbpRelacaoDocumentacao.PerformCallback();
	cbpRelacaoDocumentacao.SetVisible(true);
}"
                                        Init="function(s, e) {
	s.SetEnabled(cbxTipoProcesso.GetValue() != null);
}" />
                                </dx:ASPxButton>
                                <dx:ASPxButton ID="btnLimpar" runat="server" AutoPostBack="False" ClientInstanceName="btnLimpar" Text="Limpar filtro" Theme="Office2010Silver">
                                    <ClientSideEvents Click="function(s ,e){
                                        mostraDivEquivaleLILP(false);
                                        cbxModalidade.ClearItems();
	                                    cbxTipoProcesso.ClearItems();
                                        cbxSolicitacao.SetSelectedIndex(-1);
                                        rbLPSim.SetChecked(true);
                                        rbLISim.SetChecked(true);
                                    }" />
                                </dx:ASPxButton>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxPanel>
                    <br />
                    <dx:ASPxCallbackPanel ID="cbpRelacaoDocumentacao" ClientInstanceName="cbpRelacaoDocumentacao" runat="server" Width="100%" Theme="Office2010Silver" HideContentOnCallback="true" OnCallback="cbpRelacaoDocumentacao_Callback" LoadingPanelText="Carregando relação de documentos, por favor aguarde..." OnCustomJSProperties="cbpRelacaoDocumentacao_CustomJSProperties">
<SettingsLoadingPanel Text="Carregando rela&#231;&#227;o de documentos, por favor aguarde..."></SettingsLoadingPanel>

                        <ClientSideEvents EndCallback="function(s, e){
                                    btnImprimirTop.SetVisible(s.cpRowCount != 0);
                                    btnImprimirBottom.SetVisible(s.cpRowCount != 0);
                           }" />
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <div style="float: left; display: inline; width: 120px;">
                                    <dx:ASPxButton ID="btnVoltarTop" runat="server" Text="< Voltar" Theme="Office2010Silver" AutoPostBack="false">
                                        <ClientSideEvents Click="function (s, e){
                                            VoltarClick(); }" />
                                    </dx:ASPxButton>
                                </div>
                                <div>
                                    <dx:ASPxButton ID="btnImprimirTop" runat="server" Text="Imprimir" ClientInstanceName="btnImprimirTop" Theme="Office2010Silver" AutoPostBack="false">
                                        <ClientSideEvents Click="function(s, e){
                                            openRelatorio();
                                            }" />
                                    </dx:ASPxButton>
                                </div>
                                <br />
                                <br />
                                <div>
                                    <dx:ASPxGridView ID="gdvDocumentos" runat="server" AutoGenerateColumns="False" EnableTheming="True" Theme="Office2010Silver" Width="100%" OnCustomUnboundColumnData="gdvDocumentos_CustomUnboundColumnData">
                                        <Columns>
                                            <dx:GridViewDataTextColumn FieldName="Descricao" ShowInCustomizationForm="True" Caption="Documentos requeridos" VisibleIndex="0" Width="80%">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataCheckColumn FieldName="Fisico" Caption="Físico" ShowInCustomizationForm="True" VisibleIndex="1" Width="10%">
                                                <PropertiesCheckEdit AllowGrayedByClick="false" UseDisplayImages="false" DisplayTextChecked="Sim" DisplayTextUnchecked="Não">
                                                </PropertiesCheckEdit>
                                            </dx:GridViewDataCheckColumn>
                                            <dx:GridViewDataTextColumn FieldName="Obrigatorio" Caption="Obrigatório" Width="10%" VisibleIndex="2" UnboundType="String">
                                            </dx:GridViewDataTextColumn>
                                        </Columns>
                                        <SettingsPager PageSize="100" Visible="False">
                                        </SettingsPager>
                                        <Settings ShowColumnHeaders="True" ShowTitlePanel="False" />
                                        <SettingsText EmptyDataRow="Nenhum documento encontrado" Title="Documentos requeridos" />
                                    </dx:ASPxGridView>
                                </div>
                                <br />
                                <div style="float: left; display: inline; width: 120px;">
                                    <dx:ASPxButton ID="btnVoltarBottom" runat="server" Text="< Voltar" Theme="Office2010Silver" AutoPostBack="false">
                                        <ClientSideEvents Click="function (s, e){
                                            VoltarClick(); }" />
                                    </dx:ASPxButton>
                                </div>
                                <div style="float: left;">
                                    <dx:ASPxButton ID="btnImprimirBottom" runat="server" ClientInstanceName="btnImprimirBottom" Text="Imprimir" Theme="Office2010Silver" AutoPostBack="false">
                                        <ClientSideEvents Click="function(s, e){
                                            openRelatorio();
                                            }" />
                                    </dx:ASPxButton>
                                </div>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
    </div>
</asp:Content>
