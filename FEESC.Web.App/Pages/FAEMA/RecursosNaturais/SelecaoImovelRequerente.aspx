<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" AutoEventWireup="true" CodeBehind="SelecaoImovelRequerente.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.RecursosNaturais.SelecaoImovelRequerente" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ MasterType VirtualPath="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" %>
<%@ Register Src="~/UserControl/Siatu/Pesquisa/UcPesquisaPessoaFAEMA.ascx" TagPrefix="uc1" TagName="UcPesquisaPessoaFAEMA" %>
<%@ Register Src="~/UserControl/Siatu/Pesquisa/UcPesquisaImovelSIATU.ascx" TagPrefix="uc2" TagName="UcPesquisaImovelSIATU" %>





<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Informar o requerente e o imóvel do processo" Theme="Office2010Silver" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <div>
                    <div style="padding-left: 5px;">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="O requerente do processo é o mesmo do usuário logado?" Font-Bold="true" Theme="Office2010Silver"></dx:ASPxLabel>
                    </div>
                    <div style="float: left; width: 50px;">
                        <dx:ASPxRadioButton ID="rbSim" runat="server" Theme="Office2010Silver" Text="Sim" GroupName="rbRequerente">
                            <ClientSideEvents Init="function(s, e){
                                    if (!s.GetChecked() && !rbNao.GetChecked()){
                                        s.SetChecked(true);
                                    }
                                    if (s.GetChecked()){
                                        document.getElementById('divUcPesquisaPessoa').style.display = 'none';
                                    } else {
                                        document.getElementById('divUcPesquisaPessoa').style.display = 'block';
                                    }
                                }"
                                CheckedChanged="function(s, e){
                                    if (s.GetChecked()){
                                        document.getElementById('divUcPesquisaPessoa').style.display = 'none';
                                    } else {
                                        document.getElementById('divUcPesquisaPessoa').style.display = 'block';
                                    }
                                }" />
                        </dx:ASPxRadioButton>
                    </div>
                    <div style="display: inline-block;">
                        <dx:ASPxRadioButton ID="rbNao" runat="server" Theme="Office2010Silver" ClientInstanceName="rbNao" Text="Não" GroupName="rbRequerente"></dx:ASPxRadioButton>
                    </div>
                    <div id="divUcPesquisaPessoa" style="padding-left: 10px;">
                        <uc1:UcPesquisaPessoaFAEMA runat="server" ID="UcPesquisaPessoaFAEMA" />
                    </div>
                </div>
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
                    <div style="display: inline-block;">
                        <dx:ASPxRadioButton ID="rbPublica" runat="server" Theme="Office2010Silver" Text="Pública" GroupName="rbAreaImovel">
                            <ClientSideEvents Init="function(s, e){
                                if (s.GetChecked()){
                                MostrarAvisoPopup('Em área pública, o processo deve ser aberto através do telefone 156');
                                    }
                                }"
                                CheckedChanged="function(s, e){
                                    escondeDiv(s.GetChecked(), 'divUrbana');
                                escondeDiv(s.GetChecked(), 'divRural');
                                    escondeDiv(s.GetChecked(), 'divMatricula');
                                    escondeDiv(s.GetChecked(), 'divProximo');
                                    if (s.GetChecked()){
                                MostrarAvisoPopup('Em área pública, o processo deve ser aberto através do telefone 156');
                                    }
                                    }" />
                        </dx:ASPxRadioButton>
                    </div>
                </div>
                <br />
                <div id="divUrbana">
                    <uc2:UcPesquisaImovelSIATU runat="server" ID="UcPesquisaImovelSIATU" />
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
                        <dx:ASPxLabel ID="ASPxLabel30" runat="server" Theme="Office2010Silver" Text="* Número do INCRA:">
                        </dx:ASPxLabel>
                    </div>
                    <div>
                        <dx:ASPxTextBox ID="txtImovelRural_NumeroINCRA" Theme="Office2010Silver" runat="server" Width="170px" ClientInstanceName="txtNroINCRA">
                            <ValidationSettings ValidateOnLeave="False">
                                <RequiredField ErrorText="Campo obrigatório!" IsRequired="True" />
                            </ValidationSettings>
                             <ClientSideEvents KeyPress="function(s, e){
                                SomenteNumeros(e);
                                }" />
                        </dx:ASPxTextBox>
                    </div>
                </div>
                <br />
                <div id="divMatricula">
                    <div>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Theme="Office2010Silver" Text="* Número da matrícula:">
                        </dx:ASPxLabel>
                    </div>
                    <div>
                        <dx:ASPxTextBox ID="txtNroMatricula" Theme="Office2010Silver" runat="server" Width="170px" ClientInstanceName="txtNroMatricula">
                            <ValidationSettings ValidateOnLeave="False">
                                <RequiredField ErrorText="Campo obrigatório!" IsRequired="True" />
                            </ValidationSettings>
                            <ClientSideEvents KeyPress="function(s, e){
                                SomenteNumeros(e);
                                }" />
                        </dx:ASPxTextBox>
                    </div>
                </div>
                <br />
                <dx:ASPxLabel ID="ASPxLabel31" runat="server" Font-Bold="True" Font-Italic="True" Font-Size="X-Small" Text="Obs: os campos com '*' (asterisco) são de preenchimento obrigatório!" Theme="Office2010Silver">
                </dx:ASPxLabel>
                <br />
                <br />
                <hr />
                <div id="divProximo">
                    <dx:ASPxButton ID="btnVoltar" runat="server" ClientInstanceName="btnVoltar" OnClick="btnVoltar_Click" Text="Voltar" Theme="Office2010Silver" UseSubmitBehavior="false" ValidationGroup="a">
                        <ClientSideEvents Click="function(s, e) {
	e.processOnServer = true;
	lpPadrao.Show();
}" />
                    </dx:ASPxButton>
                    &emsp;&emsp;
                    <dx:ASPxButton ID="btnAvancar" runat="server" ClientInstanceName="btnAvancar" Text="Próximo" Theme="Office2010Silver" OnClick="btnAvancar_Click">
                        <ClientSideEvents Click="function(s, e) {
	if (!rbRural.GetChecked() &amp;&amp; !rbUrbana.GetChecked()){
		e.processOnServer = false;
		MostrarAvisoPopup('Selecione a localização do imóvel/lote!');
	} else if (rbRural.GetChecked()){
		if (txtNroINCRA.GetText().trim() == '' ||
			txtLogradouroRural.GetText().trim() == '' || txtLocalidade.GetText().trim() == ''){
			e.processOnServer = false;
			txtNroINCRA.Validate();
                            txtLocalidade.Validate();
			txtLogradouroRural.Validate();
			MostrarAvisoPopup('Preencha todos os dados corretamente!');
		} else if (txtNroMatricula.GetText().trim() == ''){
			e.processOnServer = false;
			txtNroMatricula.Validate();
			MostrarAvisoPopup('Informe a matrícula do imóvel/lote!');
		} else {
			lpPadrao.Show();
		}
	} else if (rbUrbana.GetChecked()) {
		if (gvProcessos.GetSelectedRowCount() == 0){
			e.processOnServer = false;
			MostrarAvisoPopup('Selecione um imóvel/lote!');
		} else if (txtNroMatricula.GetText().trim() == ''){
			e.processOnServer = false;
			txtNroMatricula.Validate();
			MostrarAvisoPopup('Informe a matrícula do imóvel/lote!');
		} else {
            e.processOnServer = true;
			lpPadrao.Show();
		}
	} 
}" />
                    </dx:ASPxButton>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
</asp:Content>
