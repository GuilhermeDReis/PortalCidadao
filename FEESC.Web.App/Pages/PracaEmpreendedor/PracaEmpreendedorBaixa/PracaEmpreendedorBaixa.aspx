<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedorBaixa.aspx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.PracaEmpreendedorBaixa" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControls/UCLocalizarContribuinte.ascx" TagPrefix="uc1" TagName="UCLocalizarContribuinte" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControls/UCContribuinte.ascx" TagPrefix="uc1" TagName="UCContribuinte" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControls/UCEndereco.ascx" TagPrefix="uc1" TagName="UCEndereco" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControls/UCContador.ascx" TagPrefix="uc1" TagName="UCContador" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControls/UCAtividadesEconomicas.ascx" TagPrefix="uc1" TagName="UCAtividadesEconomicas" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControls/UCEscolhaTipoBaixa.ascx" TagPrefix="uc1" TagName="UCEscolhaTipoBaixa" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        var myObj = {
            idPessoa: 0,
            idBoletim: 0
        }

        //volta para o topo da pagina
        function toTop() {
            window.scrollTo(0, 0);
        }

        function focus() {
            if (tbxEmailRequerente.GetText() == "")
                tbxEmailRequerente.Focus();
        }


    </script>

    <div style="padding-left: 200px; padding-right: 15px;">
        <dx:ASPxCallbackPanel ID="callbackBuscarContribuinte" Theme="MetropolisBlue" ClientInstanceName="callbackBuscarContribuinte" runat="server" Width="800px" OnCallback="callbackBuscarContribuinte_Callback" LoadingPanelText="Buscado contribuinte, por favor aguarde...">
            <SettingsLoadingPanel Text="Buscado contribuinte, por favor aguarde..."></SettingsLoadingPanel>
            <PanelCollection>
                <dx:PanelContent>
                    <uc1:UCLocalizarContribuinte runat="server" ID="UCLocalizarContribuinte" />
                    <br />

                    <dx:ASPxPanel ID="panelTodosDados" runat="server" ClientVisible="false" Width="100%">
                        <PanelCollection>
                            <dx:PanelContent>
                                <uc1:UCEscolhaTipoBaixa runat="server" ID="UCEscolhaTipoBaixa" />
                                <br />
                                <uc1:UCContribuinte runat="server" ID="UCContribuinte" />
                                <br />
                                <uc1:UCEndereco runat="server" ID="UCEndereco" />
                                <br />
                                <uc1:UCAtividadesEconomicas runat="server" ID="UCAtividadesEconomicas" />
                                <br />
                                <uc1:UCContador runat="server" ID="UCContador" />
                                <br />
                               
                                <div align="right" style="margin-right: 10px;float:right">

                                    <dx:ASPxButton ID="btGravarBoletim" ClientInstanceName="btGravarBoletim" runat="server" AutoPostBack="false" Text="Gravar boletim" Height="30px" Theme="MetropolisBlue" Width="135px" ToolTip="Clique aqui para gravar o boletim">
                                        <ClientSideEvents Click="function(s, e) {
                                            console.log('Clicou btGravarBoletim'); 
                                            btGravarBoletim.SetEnabled(false); 
                                                                     if (ASPxClientEdit.ValidateGroup('vgBoletim')) {
                                                                         loadGravarBoletim.Show();
                                            console.log('btGravarBoletim - formulario ok chamar callbackGravarBoletim');  
                                                                         callbackGravarBoletim.PerformCallback();  
                                            console.log('btGravarBoletim - passou do callback');  
                                                                                                                                   
                                                                     } else {
                                                                         //ApresentarMensagemPopup('Favor preencher todos os dados para poder gravar o boletim', 'Aviso', 350, 'aviso');
                                                                        toTop();
                                                                         MostrarAvisoPopupBarra('Favor preencher os campos indicados como obrigatórios.', '#FF0000', '#000000', 5000); 
                                                                        focus();
                                                                     }
                                                                 }" />
                                        <Image IconID="reports_addgroupheader_16x16">
                                        </Image>
                                    </dx:ASPxButton>
                                </div>
                                 <div align="right" style="float:right; margin-right:15px">

                                     <dx:ASPxCheckBox ID="cbEnviarEmail" CheckState="Checked" Text="Enviar informações por email?" ClientInstanceName="cbEnviarEmail" runat="server">                                         
                                     </dx:ASPxCheckBox>

                                 </div>

                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxPanel>
                    <dx:ASPxHiddenField ID="hiddenFieldInformacoes" runat="server">
                    </dx:ASPxHiddenField>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxCallbackPanel>
    </div>
    <dx:ASPxCallback ID="callbackGravarBoletim" ClientInstanceName="callbackGravarBoletim" runat="server" OnCallback="callbackGravarBoletim_Callback">
        <ClientSideEvents
            CallbackError="function(s,e){console.log('erro no callbackGravarBoletim - callbackError')}"
            CallbackComplete="function(s, e) {
                     
                    loadGravarBoletim.Hide();
                    myObj.idp =  s.cp_idp;                                       
                    myObj.idBoletim =  s.cp_idBoletim;
                    myObj.idl = s.cp_idl;
                    myObj.n = s.cp_n;   
                      
            console.log('callback callbackGravarBoletim entrou');

                    if(e.result){
                      console.log('callback callbackGravarBoletim com erro - ');  
                      ApresentarMensagemPopup(e.result, 'Erro', 350, 'erro');
                    }else{
                        console.log('callback callbackGravarBoletim sem erro passou, antes de abrir pagina'); 
                        if(s.cp_idl != '3E' && s.cp_idl != null){                        
                         window.open('DownloadBoletoBaixa.aspx?n=' + myObj.n + '&idl=' + myObj.idl + '&idp=' + myObj.idp + '&b=' + myObj.idBoletim)
                        }
                        console.log('callback callbackGravarBoletim sem erro passou, depois de abrir pagina'); 
                        callBackRedirecionamento.PerformCallback();
                    }
            }" />
    </dx:ASPxCallback>

    <dx:ASPxCallback ID="callBackRedirecionamento" ClientInstanceName="callBackRedirecionamento" runat="server" OnCallback="callBackRedirecionamento_Callback">
        <ClientSideEvents
            EndCallback="function(s, e) {   
                        console.log('callback callBackRedirecionamento antes de abrir pagina'); 
                                                 
                    //window.open('DownloadBoletoBaixa.aspx?n=' + myObj.n + '&idl=' + myObj.idl + '&idp=' + myObj.idp + '&b=' + myObj.idBoletim)
                    window.location.href = '../PracaEmpreendedorBaixa/PracaEmpreendedorDocumentosBaixa.aspx?idPjContrib=' + myObj.idp + '&b=' + myObj.idBoletim;   
                                             
            }" />
    </dx:ASPxCallback>

    <dx:ASPxLoadingPanel ID="loadGravarBoletim" ClientInstanceName="loadGravarBoletim" Text="Gravando boletim, por favor aguarde..." Modal="true" runat="server" Theme="MetropolisBlue"></dx:ASPxLoadingPanel>
</asp:Content>
