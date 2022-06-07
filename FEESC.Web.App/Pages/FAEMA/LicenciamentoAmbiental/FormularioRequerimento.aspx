<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master"
    AutoEventWireup="true" CodeBehind="FormularioRequerimento.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.FormularioRequerimento" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../../UserControl/Siatu/Pesquisa/UcPesquisaImovelSIATU.ascx"
    TagName="UcPesquisaImovelSIATU" TagPrefix="uc2" %>
<%@ Register Src="../../../UserControl/Siatu/Pesquisa/UcPesquisaPessoaFAEMA.ascx"
    TagName="UcPesquisaPessoaFAEMA" TagPrefix="uc1" %>







<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <script type="text/javascript" src="../../../Javascript/JSUtils.js"></script>
    <script type="text/javascript">
        function escondeDiv(esconder, divId) {
            if (esconder == true) {
                document.getElementById(divId).style.display = 'none';
            } else {
                document.getElementById(divId).style.display = 'block';
            }
        }
    </script>
    <div style="float: left; width: 100%;">
        <dx:ASPxRoundPanel ID="rpRequerente" runat="server" Width="100%" Height="195px" HeaderText="Identificação do Requerente e do Imóvel" Theme="Office2010Silver">
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Identificação do Empreendedor/Requerente:">
                    </dx:ASPxLabel>
                    <uc1:UcPesquisaPessoaFAEMA ID="UcPesquisaPessoaFAEMA1" runat="server" />
                    <br />
                    <hr />
                    <div>
                        <div style="padding-left: 5px; line-height: 20px;">
                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Em que área está localizado o imóvel/lote?" Font-Bold="true" Theme="Office2010Silver"></dx:ASPxLabel>
                        </div>
                        <div style="float: left; width: 80px;">
                            <dx:ASPxRadioButton ID="rbUrbana" runat="server" Theme="Office2010Silver" Text="Urbana" GroupName="rbAreaImovel" ClientInstanceName="rbUrbana">
                                <ClientSideEvents Init="function(s, e){
                                   escondeDiv(!s.GetChecked(), 'divUrbana');
                                }"
                                    CheckedChanged="function(s, e){
                                    escondeDiv(!s.GetChecked(), 'divUrbana');
                                    escondeDiv(s.GetChecked(), 'divRural');
                                }" />
                            </dx:ASPxRadioButton>
                        </div>
                        <div style="display: inline-block; width: 80px;">
                            <dx:ASPxRadioButton ID="rbRural" runat="server" Theme="Office2010Silver" Text="Rural" GroupName="rbAreaImovel" ClientInstanceName="rbRural">
                                <ClientSideEvents Init="function(s, e){
                                    escondeDiv(!s.GetChecked(), 'divRural');
                                }"
                                    CheckedChanged="function(s, e){
                                     escondeDiv(s.GetChecked(), 'divUrbana');
                                    escondeDiv(!s.GetChecked(), 'divRural');
                                }" />
                            </dx:ASPxRadioButton>
                        </div>
                    </div>
                    <br />
                    <div id="divUrbana">
                        <uc2:UcPesquisaImovelSIATU ID="UcPesquisaImovelSIATU2" runat="server" />
                        <br />
                    </div>
                    <div id="divRural" style="line-height: 15px">
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Theme="Office2010Silver" Text="* Localidade (bairro):">
                            </dx:ASPxLabel>
                        </div>
                        <div style="padding-bottom: 5px">
                            <dx:ASPxTextBox ID="txtLocalidade" Theme="Office2010Silver" runat="server" Width="400px" ClientInstanceName="txtLocalidade">
                                <ValidationSettings ValidateOnLeave="False">
                                    <RequiredField ErrorText="Campo obrigatório!" IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxTextBox>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel15" runat="server" Theme="Office2010Silver" Text="* Logradouro (rua, estrada, fazenda, etc.):">
                            </dx:ASPxLabel>
                        </div>
                        <div style="padding-bottom: 5px">
                            <dx:ASPxTextBox ID="txtImovelRural_Logradouro" Theme="Office2010Silver" runat="server" Width="400px" ClientInstanceName="txtLogradouroRural">
                                <ValidationSettings ValidateOnLeave="False">
                                    <RequiredField ErrorText="Campo obrigatório!" IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxTextBox>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel16" runat="server" Theme="Office2010Silver" Text="Complemento/Ponto de referência:">
                            </dx:ASPxLabel>
                        </div>
                        <div style="padding-bottom: 5px">
                            <dx:ASPxMemo ID="memoImovelRural_Complemento" Theme="Office2010Silver" runat="server" Height="80px" Width="400px">
                            </dx:ASPxMemo>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel30" runat="server" Theme="Office2010Silver" Text="Número do INCRA:">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxTextBox ID="txtImovelRural_NumeroINCRA" Theme="Office2010Silver" runat="server" Width="170px" ClientInstanceName="txtNroINCRA">
                                <ClientSideEvents KeyPress="function(s, e){
                                SomenteNumeros(e);
                                }" />
                            </dx:ASPxTextBox>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Theme="Office2010Silver" Text="Número da matrícula:">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxTextBox ID="txtNroMatricula" Theme="Office2010Silver" runat="server" Width="170px" ClientInstanceName="txtNroMatricula">
                                <ClientSideEvents KeyPress="function(s, e){
                                SomenteNumeros(e);
                                }" />
                            </dx:ASPxTextBox>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div>
                        <div style="float: left; padding-right: 8px;">
                            <dx:ASPxButton ID="btnVoltar" runat="server" Text="Voltar" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                AutoPostBack="True" EnableClientSideAPI="True" OnClick="btnVoltar_Click">
                                <ClientSideEvents Click="function(s, e) {
	lp.Show();
}" />
                            </dx:ASPxButton>
                        </div>
                        <div style="float: left">
                            <dx:ASPxButton ID="btProximo" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                                OnClick="btProximo_Click">
                                <ClientSideEvents Click="function(s, e){
                                    if (!rbRural.GetChecked() &amp;&amp; !rbUrbana.GetChecked()){
		e.processOnServer = false;
		MostrarAvisoPopup('Selecione a localização do imóvel/lote!');
	} else if (rbRural.GetChecked()){
		if (txtLogradouroRural.GetText().trim() == '' || txtLocalidade.GetText().trim() == ''){
			e.processOnServer = false;
                            txtLocalidade.Validate();
			txtLogradouroRural.Validate();
			MostrarAvisoPopup('Preencha todos os dados corretamente!');
		} else if (txtNroMatricula.GetText().trim() == ''){
			e.processOnServer = false;
			MostrarAvisoPopup('Informe a matrícula do imóvel/lote!');
		} else {
			lp.Show();
		}
	} else if (rbUrbana.GetChecked()) {
        e.processOnServer = false;
		if (gvProcessos.GetSelectedRowCount() == 0){
			MostrarAvisoPopup('Selecione um imóvel/lote!');
		} else {
            ppcComplementoEndereco.Show();
		}
	} 
                                    }" />
                            </dx:ASPxButton>
                        </div>
                        <dx:ASPxLoadingPanel ID="lp" ClientInstanceName="lp" Theme="Office2010Silver" Modal="true" runat="server" Text="Carregando..."></dx:ASPxLoadingPanel>
                    </div>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <dx:ASPxPopupControl ID="ppcComplementoEndereco" runat="server" AllowDragging="True" ClientInstanceName="ppcComplementoEndereco" CloseAction="CloseButton" HeaderText="Complemento adicional no endereço" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="Office2010Silver" Width="500px">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxRadioButton ID="rbAdicionarComplemento" runat="server" ClientInstanceName="rbAddCompl" GroupName="rbComplementoAdicional" Text="Adicionar complemento adicional no endereço" Theme="Office2010Silver" Checked="true">
                        <ClientSideEvents CheckedChanged="function(s, e){
                            if (s.GetChecked()){
                                document.getElementById('divMemoComplementoAdicional').style.display = 'block';
                            } 
                            }" Init="function(s, e){
                            if (s.GetChecked()){
                                document.getElementById('divMemoComplementoAdicional').style.display = 'block';
                            } 
                            }" />
                    </dx:ASPxRadioButton>
                    <br />
                    <div style="margin-left: 50px; padding-bottom: 5px;" id="divMemoComplementoAdicional">
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel5" runat="server" Theme="Office2010Silver" Text="Complemento adicional (ex: Galpão 01 - Pavimento 02). Este complemento será adicionado juntamente com o endereço do imóvel:">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxMemo ID="memoComplAdicional" Theme="Office2010Silver" runat="server" ClientInstanceName="memoComplAdicional" Height="60px" Width="400px" MaxLength="500">
                            </dx:ASPxMemo>
                        </div>
                    </div>
                    <br />
                    <dx:ASPxRadioButton ID="rbNaoAdicionarComplemento" runat="server" ClientInstanceName="rbNaoAddCompl" GroupName="rbComplementoAdicional" Text="Não necessita de complemento adicional" Theme="Office2010Silver">
                        <ClientSideEvents CheckedChanged="function(s, e){
                                if (s.GetChecked()){
                                    document.getElementById('divMemoComplementoAdicional').style.display = 'none';
                                } 
                            }" Init="function(s, e){
                                if (s.GetChecked()){
                                    document.getElementById('divMemoComplementoAdicional').style.display = 'none';
                                }
                            }" />
                    </dx:ASPxRadioButton>
                    <br />
                    <br />
                    <div style="margin-left:30%; float:left">
                        <dx:ASPxButton ID="btnContinuar" runat="server" Text="Continuar" OnClick="btProximo_Click" UseSubmitBehavior="false" Theme="Office2010Silver">
                            <ClientSideEvents Click="function(s, e){
                                    if (!rbNaoAddCompl.GetChecked() && !rbAddCompl.GetChecked()){
                                        e.processOnServer = false;
                                        MostrarAvisoPopup('Selecione uma das opções!');
                                    } else if (rbAddCompl.GetChecked()){
                                        if (memoComplAdicional.GetText().trim().length == 0){
                                            e.processOnServer = false;
                                            MostrarAvisoPopup('Informe um complemento, ou selecione \'Não necessita de complemento adicional\' !');
                                        } else {
                                            ppcComplementoEndereco.Hide();
                                            e.processOnServer = true;
			                                lp.Show();
                                        }
                                    } else {
                                        ppcComplementoEndereco.Hide();
                                        e.processOnServer = true;
			                            lp.Show();
                                    }
                                }" />
                        </dx:ASPxButton>
                    </div>
                    <div style="display:inline-block;margin-left:15px;">
                        <dx:ASPxButton ID="btnCancelar" runat="server" Text="Cancelar" AutoPostBack="false" UseSubmitBehavior="false" Theme="Office2010Silver">
                            <ClientSideEvents Click="function(s, e){
                                ppcComplementoEndereco.Hide();
                                }" />
                        </dx:ASPxButton>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <br />
    </div>
</asp:Content>
