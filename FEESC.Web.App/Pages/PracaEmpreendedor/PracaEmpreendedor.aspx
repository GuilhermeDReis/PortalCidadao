<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedor.aspx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedor" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ MasterType VirtualPath="~/Page.Master" %>

<%@ Register Src="~/Pages/PracaEmpreendedor/UserControls/UCPracaEmpCadastroInfoBasico.ascx" TagPrefix="uc1" TagName="UCPracaEmpCadastroInfoBasico" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControls/UCPracaEmpEndereco.ascx" TagPrefix="uc2" TagName="UCPracaEmpEndereco" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControls/UCPracaEmpContador.ascx" TagPrefix="uc3" TagName="UCPracaEmpContador" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControls/UCPracaEmpCNAEs.ascx" TagPrefix="uc4" TagName="UCPracaEmpCNAEs" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControls/UCPracaEmpSocios.ascx" TagPrefix="uc5" TagName="UCPracaEmpSocios" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControls/UCPracaEmpNrConsultaViabilidade.ascx" TagPrefix="uc6" TagName="UCPracaEmpNrConsultaViabilidade" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControls/UCPracaEmpEnderecoCorrespondencia.ascx" TagPrefix="uc7" TagName="UCPracaEmpEnderecoCorrespondencia" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <style type="text/css">
        .dxrpControl_MetropolisBlue {
            border-style: none;
        }
    </style>
    <script type="text/javascript">

        function cnpjEhValido(cnpj) {

            cnpj = cnpj.replace(/[^\d]+/g, '');

            if (cnpj == '') return false;

            if (cnpj.length != 14)
                return false;

            // Elimina CNPJs invalidos conhecidos
            if (cnpj == "00000000000000" ||
                cnpj == "11111111111111" ||
                cnpj == "22222222222222" ||
                cnpj == "33333333333333" ||
                cnpj == "44444444444444" ||
                cnpj == "55555555555555" ||
                cnpj == "66666666666666" ||
                cnpj == "77777777777777" ||
                cnpj == "88888888888888" ||
                cnpj == "99999999999999")
                return false;

            // Valida DVs
            tamanho = cnpj.length - 2
            numeros = cnpj.substring(0, tamanho);
            digitos = cnpj.substring(tamanho);
            soma = 0;
            pos = tamanho - 7;
            for (i = tamanho; i >= 1; i--) {
                soma += numeros.charAt(tamanho - i) * pos--;
                if (pos < 2)
                    pos = 9;
            }
            resultado = soma % 11 < 2 ? 0 : 11 - soma % 11;
            if (resultado != digitos.charAt(0))
                return false;

            tamanho = tamanho + 1;
            numeros = cnpj.substring(0, tamanho);
            soma = 0;
            pos = tamanho - 7;
            for (i = tamanho; i >= 1; i--) {
                soma += numeros.charAt(tamanho - i) * pos--;
                if (pos < 2)
                    pos = 9;
            }
            resultado = soma % 11 < 2 ? 0 : 11 - soma % 11;
            if (resultado != digitos.charAt(1))
                return false;

            return true;
        }

        function ApresentarRoundsEButtons() {
            rpInfoBasico.SetVisible(true);
            rpEndereco.SetVisible(true);
            rpContador.SetVisible(true);
            rpCnaes.SetVisible(true);
            rpSocios.SetVisible(true);
            rpEnderecoCorrespondencia.SetVisible(true);
            btGravar.SetVisible(true);
        }

        function EsconderRoundsEButtons() {
            rpInfoBasico.SetVisible(false);
            rpEndereco.SetVisible(false);
            rpContador.SetVisible(false);
            rpCnaes.SetVisible(false);
            rpSocios.SetVisible(false);
            rpEnderecoCorrespondencia.SetVisible(false);
            btGravar.SetVisible(false);
        }

        function AplicarMascaraCpfCnpj(o, f) {
            v_obj = o
            v_fun = f
            setTimeout('execmascara()', 1)
        }

        function execmascara() {
            v_obj.SetText(cpfCnpj(v_obj.GetText()));
        }

        function AplicarMascaraCnpj(o, f) {
            v_obj = o
            v_fun = f
            setTimeout('execmascaraCnpj()', 1)
        }

        function execmascaraCnpj() {
            v_obj.SetText(cnpj(v_obj.GetText()));
        }

        function cpfCnpj(v) {

            //Remove tudo o que não é dígito
            v = v.replace(/\D/g, "")

            if (v.length <= 13) { //CPF
                //Coloca um ponto entre o terceiro e o quarto dígitos
                v = v.replace(/(\d{3})(\d)/, "$1.$2")

                //Coloca um ponto entre o terceiro e o quarto dígitos
                //de novo (para o segundo bloco de números)
                v = v.replace(/(\d{3})(\d)/, "$1.$2")

                //Coloca um hífen entre o terceiro e o quarto dígitos
                v = v.replace(/(\d{3})(\d{1,2})$/, "$1-$2")

            } else { //CNPJ

                //Coloca ponto entre o segundo e o terceiro dígitos
                v = v.replace(/^(\d{2})(\d)/, "$1.$2")

                //Coloca ponto entre o quinto e o sexto dígitos
                v = v.replace(/^(\d{2})\.(\d{3})(\d)/, "$1.$2.$3")

                //Coloca uma barra entre o oitavo e o nono dígitos
                v = v.replace(/\.(\d{3})(\d)/, ".$1/$2")

                //Coloca um hífen depois do bloco de quatro dígitos
                v = v.replace(/(\d{4})(\d)/, "$1-$2")
            }
            return v

        }

        function cnpj(v) {

            //Remove tudo o que não é dígito
            v = v.replace(/\D/g, "")

            //Coloca ponto entre o segundo e o terceiro dígitos
            v = v.replace(/^(\d{2})(\d)/, "$1.$2")

            //Coloca ponto entre o quinto e o sexto dígitos
            v = v.replace(/^(\d{2})\.(\d{3})(\d)/, "$1.$2.$3")

            //Coloca uma barra entre o oitavo e o nono dígitos
            v = v.replace(/\.(\d{3})(\d)/, ".$1/$2")

            //Coloca um hífen depois do bloco de quatro dígitos
            v = v.replace(/(\d{4})(\d)/, "$1-$2")

            return v

        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="padding-left: 200px; padding-right: 15px;">
        <a name="topo"></a>
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="800px" HeaderText="Praça do Empreendedor" Theme="MetropolisBlue">
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <dx:ASPxCallbackPanel ID="cpTudo" ClientInstanceName="cpTudo" runat="server" Width="100%" OnCallback="cpTudo_Callback" ShowLoadingPanel="False">
<SettingsLoadingPanel Enabled="False"></SettingsLoadingPanel>

                        <ClientSideEvents BeginCallback="function(s, e) {loadPanelPrincipal.Show();}"
                            EndCallback="function(s, e) {
                                             HabilitarCamposNecessariosEMostrarPanels();
                                         }" />
                        <PanelCollection>
                            <dx:PanelContent>
                                <uc6:UCPracaEmpNrConsultaViabilidade runat="server" ID="UCPracaEmpNrConsultaViabilidade" />
                                <uc1:UCPracaEmpCadastroInfoBasico runat="server" ID="UCPracaEmpCadastroInfoBasico" />
                                <uc2:UCPracaEmpEndereco runat="server" ID="UCPracaEmpEndereco" />
                                <uc7:UCPracaEmpEnderecoCorrespondencia runat="server" ID="UCPracaEmpEnderecoCorrespondencia" />
                                <uc3:UCPracaEmpContador runat="server" ID="UCPracaEmpContador" />
                                <uc4:UCPracaEmpCNAEs runat="server" ID="UCPracaEmpCNAEs" />
                                <uc5:UCPracaEmpSocios runat="server" ID="UCPracaEmpSocios" />
                                <br />
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxButton ValidationGroup="grupoboletim" ClientInstanceName="btGravar" ClientEnabled="false" ClientVisible="false" AutoPostBack="false" ID="btGravar" Width="200px" runat="server" Text="Gravar boletim" Theme="MetropolisBlue" Height="30px">
                                                <Image IconID="actions_apply_16x16">
                                                </Image>
                                                <ClientSideEvents Click="function(s, e) {
                                                                             if (!cnpjEhValido(tbxCnpjCpf.GetText())) {
                                                                                 tbxCnpjCpf.SetIsValid(false);
                                                                                 this.location = '#topo';
                                                                                 tbxCnpjCpf.Focus();
                                                                             } else if (ASPxClientEdit.ValidateGroup('grupoboletim')) {
                                                                                 loadPanelGravar.Show();
                                                                                 btGravar.SetEnabled(false);
                                                                                 callbackGravar.PerformCallback();
                                                                             }
                                                                         }"/>
                                            </dx:ASPxButton>
                                        </td>
                                      <%--  <td>
                                            <dx:ASPxButton ID="btSalvarComoRascunho" ClientInstanceName="btSalvarComoRascunho" ClientVisible="false" ToolTip="Salvar um boletim como rascunho permitirá que você termine de preencher o mesmo em outro momento." AutoPostBack="false" Width="200px" Height="30px" Theme="MetropolisBlue" runat="server" Text="Salvar como rascunho">
                                                <ClientSideEvents Click="function(s, e) {
                                                                             //Verifica se todos os campos necessários para salvar como rascunho estão preenchidos
                                                                             var podeSalvarRascunho = true;
                                                                             podeSalvarRascunho = podeSalvarRascunho && tbxRazaoSocial.GetText() != '';
                                                                             podeSalvarRascunho = podeSalvarRascunho && tbxCnpjCpf.GetText() != '';
                                                                             podeSalvarRascunho = podeSalvarRascunho && dtAbertura.GetText() != '';
                                                                             podeSalvarRascunho = podeSalvarRascunho && rbTipoEmpresa.GetValue() != -1;
                                                                             if (podeSalvarRascunho) {
                                                                                 btSalvarComoRascunho.SetEnabled(false);
                                                                                 btGravar.SetEnabled(false);
                                                                                 loadPanelSalvarRascunho.Show();
                                                                                 callbackSalvarComoRascunho.PerformCallback();
                                                                             } else {
                                                                                 MostrarAvisoPopup('Ops! Desculpe, mas para salvar um boletim como rascunho você deverá preencher pelo menos a razão social, o CNPJ, a data de abertura e o tipo da empresa.');
                                                                             }
                                                                         }" />
                                                <Image IconID="edit_edit_16x16">
                                                </Image>
                                            </dx:ASPxButton>
                                        </td>--%>
                                    </tr>
                                </table>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>

      <%--  <dx:ASPxPopupControl ID="popupEhNotaBlu" ClientInstanceName="popupEhNotaBlu" Theme="MetropolisBlue" CloseAction="None" ShowCloseButton="false" Width="350px" runat="server" Modal="true" HeaderText="NOTA BLU" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <ContentCollection>
                <dx:PopupControlContentControl>
                    
                    <table style="width: 100%">
                        <tr>
                            <td colspan="2">
                                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Theme="MetropolisBlue" Font-Bold="true" Text="A empresa já possui cadastro no NOTABLU?"></dx:ASPxLabel>
                                <br />
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div align="center">
                                    <dx:ASPxButton ID="btSimNotaBlu" Theme="MetropolisBlue" runat="server" Text="Não, quero me cadastrar" AutoPostBack="false" Width="80px">
                                        <ClientSideEvents Click="function(s, e) {
                                                                     MostrarFLoadingPanel();
                                                                  
                                                                    window.open('https://nfse.blumenau.sc.gov.br/contrib/Account/Login');

                                             
                                                                     
                                                                     var dominio = '';

                                                                     if (window.location.href.includes('cidadaoteste'))
                                                                         dominio = 'http://www.blumenau.sc.gov.br/cidadaoteste/';
                                                                     else if (window.location.href.includes('cidadao'))
                                                                         dominio = 'http://www.blumenau.sc.gov.br/cidadao/';
                                                                     else 
                                                                         dominio = 'http://localhost:52992/';

                                                                     window.location.href = dominio + 'Pages/PracaEmpreendedor/PracaEmpreendedorDocumentos.aspx?b=' + hfIdGeradoBoletim.Get('id') + '&nb=1';
                                                                 }" />
                                    </dx:ASPxButton>
                                </div>
                            </td>
                            <td>
                                <div align="center">
                                    <dx:ASPxButton ID="btNaoNotaBlu" Theme="MetropolisBlue" runat="server" Text="Sim, já possuo" AutoPostBack="false" Width="80px">
                                        <ClientSideEvents Click="function(s, e) {
                                                                     MostrarFLoadingPanel();

                                                                     var dominio = '';

                                                                     if (window.location.href.includes('cidadaoteste'))
                                                                         dominio = 'http://www.blumenau.sc.gov.br/cidadaoteste/';
                                                                     else if (window.location.href.includes('cidadao'))
                                                                         dominio = 'http://www.blumenau.sc.gov.br/cidadao/';
                                                                     else 
                                                                         dominio = 'http://localhost:52992/';

                                                                     window.location.href = dominio + 'Pages/PracaEmpreendedor/PracaEmpreendedorDocumentos.aspx?b=' + hfIdGeradoBoletim.Get('id');
                                                                 }" />
                                    </dx:ASPxButton>
                                </div>
                            </td>
                        </tr>
                    </table>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>--%>

    </div>
    <dx:ASPxCallback ID="callbackGravar" ClientInstanceName="callbackGravar" OnCallback="callbackGravar_Callback" runat="server">
        <%--EndCallback="function(s, e) {
                             loadPanelGravar.Hide();
                             btSalvarComoRascunho.SetEnabled(true);
                             btGravar.SetEnabled(true);
                         }"--%>
        
         <ClientSideEvents BeginCallback="function(s, e) {
                                             loadPanelGravar.Show();
                                         }"
            EndCallback="function(s, e) {
                             loadPanelGravar.Hide();
                             btGravar.SetEnabled(true);
                         }"
            CallbackError="function(s, e) {
                               loadPanelGravar.Hide();
                           }"
            CallbackComplete="function(s, e) {
                                  loadPanelGravar.Hide();
                                  if (e.result) {
                                      var results = e.result.split('|');
                                      if (results[0] == 'id') {
                                          hfIdGeradoBoletim.Set('id', results[1]);

                                          //Substituindo popupNotablu
                                           var dominio = '';

                                            if (window.location.href.includes('cidadaoteste'))
                                                dominio = 'http://www.blumenau.sc.gov.br/cidadaoteste/';
                                            else if (window.location.href.includes('cidadao'))
                                                dominio = 'http://www.blumenau.sc.gov.br/cidadao/';
                                            else 
                                                dominio = 'http://localhost:52992/';

                                            window.location.href = dominio + 'Pages/PracaEmpreendedor/PracaEmpreendedorDocumentos.aspx?b=' + hfIdGeradoBoletim.Get('id') + '&nb=1'; 
                                            //Substituindo popupNotablu            
                                      } else {
                                          MostrarAvisoPopup(e.result);
                                      }
                                  }
                              }" />
    </dx:ASPxCallback>
    <dx:ASPxCallback ID="callbackSalvarComoRascunho" ClientInstanceName="callbackSalvarComoRascunho" OnCallback="callbackSalvarComoRascunho_Callback" runat="server">
        <ClientSideEvents EndCallback="function(s, e) {
                                           loadPanelSalvarRascunho.Hide();
                                       }"
            CallbackError="function(s, e) {
                               loadPanelSalvarRascunho.Hide();
                           }"
            CallbackComplete="function(s, e) {
                                  loadPanelSalvarRascunho.Hide();
                                  if (e.result == null) {
                                      location.href = 'PracaEmpreendedorConsulta.aspx';
                                      btGravar.SetEnabled(false);
                                  } else {
                                      btGravar.SetEnabled(true);
                                      MostrarAvisoPopup(e.result);
                                  }
                              }" />

      <%--   CallbackComplete="function(s, e) {
                                  loadPanelSalvarRascunho.Hide();
                                  if (e.result == null) {
                                      location.href = 'PracaEmpreendedorConsulta.aspx';
                                      btSalvarComoRascunho.SetEnabled(false);
                                      btGravar.SetEnabled(false);
                                  } else {
                                      btSalvarComoRascunho.SetEnabled(true);
                                      btGravar.SetEnabled(true);
                                      MostrarAvisoPopup(e.result);
                                  }
                              }" />--%>

    </dx:ASPxCallback>
     <dx:ASPxHiddenField ID="hfIdGeradoBoletim" ClientInstanceName="hfIdGeradoBoletim" runat="server"></dx:ASPxHiddenField>
    <dx:ASPxLoadingPanel ID="loadPanelSalvarRascunho" ClientInstanceName="loadPanelSalvarRascunho" Modal="true" Text="Salvando boletim como rascunho..." Theme="MetropolisBlue" runat="server"></dx:ASPxLoadingPanel>
    <dx:ASPxLoadingPanel ID="loadPanelGravar" ClientInstanceName="loadPanelGravar" Modal="true" Text="Gravando boletim..." Theme="MetropolisBlue" runat="server"></dx:ASPxLoadingPanel>
    <dx:ASPxLoadingPanel ID="loadPanelPrincipal" ClientInstanceName="loadPanelPrincipal" Modal="true" Theme="MetropolisBlue" Text="Carregando dados, por favor aguarde..." runat="server"></dx:ASPxLoadingPanel>
</asp:Content>
