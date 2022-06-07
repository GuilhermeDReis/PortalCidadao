<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCContador.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls.UCContador" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<script type="text/javascript">
    function AplicarMascaraCpfCnpj(o, f) {
        v_obj = o
        v_fun = f
        setTimeout('execmascara()', 1)
    }

    function execmascara() {
        v_obj.SetText(cpfCnpj(v_obj.GetText()));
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

    function isCpf(cpf) {
        if (cpf == '') return false;
        // Elimina CPFs invalidos conhecidos    
        if (cpf.length != 11 ||
            cpf == "00000000000" ||
            cpf == "11111111111" ||
            cpf == "22222222222" ||
            cpf == "33333333333" ||
            cpf == "44444444444" ||
            cpf == "55555555555" ||
            cpf == "66666666666" ||
            cpf == "77777777777" ||
            cpf == "88888888888" ||
            cpf == "99999999999")
            return false;
        // Valida 1o digito 
        add = 0;
        for (i = 0; i < 9; i++)
            add += parseInt(cpf.charAt(i)) * (10 - i);
        rev = 11 - (add % 11);
        if (rev == 10 || rev == 11)
            rev = 0;
        if (rev != parseInt(cpf.charAt(9)))
            return false;
        // Valida 2o digito 
        add = 0;
        for (i = 0; i < 10; i++)
            add += parseInt(cpf.charAt(i)) * (11 - i);
        rev = 11 - (add % 11);
        if (rev == 10 || rev == 11)
            rev = 0;
        if (rev != parseInt(cpf.charAt(10)))
            return false;
        return true;
    }

    function isCnpj(s) {
        var i;
        var c = s.substr(0, 12);
        var dv = s.substr(12, 2);
        var d1 = 0;

        for (i = 0; i < 12; i++) {
            d1 += c.charAt(11 - i) * (2 + (i % 8));
        }

        if (d1 == 0) return false;

        d1 = 11 - (d1 % 11);

        if (d1 > 9) d1 = 0;
        if (dv.charAt(0) != d1) {
            return false;
        }

        d1 *= 2;

        for (i = 0; i < 12; i++) {
            d1 += c.charAt(11 - i) * (2 + ((i + 1) % 8));
        }

        d1 = 11 - (d1 % 11);

        if (d1 > 9) d1 = 0;
        if (dv.charAt(1) != d1) {
            return false;
        }

        return true;
    }

    function validaCpfCnpj(valor) {
        var retorno = false;
        valor = valor.replace(/[^\d]+/g, '');

        if (valor.length > 11) {
            if (isCnpj(valor)) {
                retorno = true;
            }
        } else {
            if (isCpf(valor)) {
                retorno = true;
            }
        }

        return retorno;
    }

</script>

<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="800px" Theme="MetropolisBlue" HeaderText="Contador">
    <HeaderStyle Font-Size="X-Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxCallbackPanel ID="callbackPanelContador" Theme="MetropolisBlue" ClientInstanceName="callbackPanelContador" runat="server" Width="100%" LoadingPanelText="Buscando contador, por favor aguarde..." OnCallback="callbackPanelContador_Callback">
                <ClientSideEvents EndCallback="function(s, e) {
                                                   if (tbxCpfCnpj.GetText() == '') {
                                                       ApresentarMensagemPopup('Não foi possível encontrar nenhum contador com o CPF/CNPJ informado.', 'Aviso', 550, 'aviso');
                                                   }
                                               }" />
                <SettingsLoadingPanel Text="Buscando contador, por favor aguarde..." />
                <PanelCollection>
                    <dx:PanelContent>
                        <dx:ASPxPanel ID="panelLocalizarContador" DefaultButton="btLocalizarContador" runat="server" Width="100%">
                            <PanelCollection>
                                <dx:PanelContent>
                                    <table>
                                        <tr>
                                            <td style="text-align: left">
                                                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Localize um contador por CPF/CNPJ" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                            <td style="text-align: left">
                                                <dx:ASPxTextBox ID="tbxCpfCnpjLocalizarContador" MaxLength="18" ClientInstanceName="tbxCpfCnpjLocalizarContador" runat="server" Width="170px" Theme="MetropolisBlue">
                                                    <ClientSideEvents KeyPress="function(s, e) { AplicarMascaraCpfCnpj(s); }" />
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td style="text-align: left">
                                                <dx:ASPxButton ID="btLocalizarContador" runat="server" Text="Localizar" Theme="MetropolisBlue" Width="100px" AutoPostBack="False">
                                                    <ClientSideEvents Click="function(s, e) {
                                                                                 if (tbxCpfCnpjLocalizarContador.GetText() != '' && validaCpfCnpj(tbxCpfCnpjLocalizarContador.GetText())) {
                                                                                     callbackPanelContador.PerformCallback();
                                                                                 } else {
                                                                                     ApresentarMensagemPopup('Digite um CPF ou CNPJ valido para buscar um contador', 'Aviso', 500, 'aviso');
                                                                                 }
                                                                             }" />
                                                    <Image IconID="zoom_zoom_16x16">
                                                    </Image>
                                                </dx:ASPxButton>
                                            </td>
                                            <td style="text-align: left">
                                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="ou informe os dados nos campos abaixo" Theme="MetropolisBlue"></dx:ASPxLabel>
                                            </td>
                                        </tr>
                                    </table>
                                    <br />
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxPanel>
                        <table style="width: 100%">
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Nome" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                                <td style="width: 155px">
                                    <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="CPF/CNPJ" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxTextBox ID="tbxNome" runat="server" Width="100%" Theme="MetropolisBlue">
                                        <ValidationSettings Display="Dynamic" ValidationGroup="vgBoletim" ErrorDisplayMode="ImageWithTooltip" ErrorText="Inválido">
                                            <RequiredField IsRequired="False" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </td>
                                <td>
                                    <dx:ASPxTextBox ID="tbxCpfCnpj" ClientInstanceName="tbxCpfCnpj" MaxLength="18" runat="server" Width="100%" Theme="MetropolisBlue">
                                        <ClientSideEvents KeyPress="function(s, e) { AplicarMascaraCpfCnpj(s); }"
                                                LostFocus="function(s, e) {
                                                               s.SetIsValid(validaCpfCnpj(s.GetText()));
                                                           }" />
                                        <ValidationSettings Display="Dynamic" ValidationGroup="vgBoletim" ErrorDisplayMode="ImageWithTooltip" ErrorText="Inválido">
                                            <RequiredField IsRequired="False" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="E-mail" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Telefone" Theme="MetropolisBlue"></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxTextBox ID="tbxEmail" runat="server" Width="100%" Theme="MetropolisBlue">
                                        <ValidationSettings Display="Dynamic" ValidationGroup="vgBoletim" ErrorDisplayMode="ImageWithTooltip" ErrorText="Inválido">
                                            <RequiredField IsRequired="False" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </td>
                                <td>
                                    <dx:ASPxTextBox ID="tbxTelefone" runat="server" Width="100%" Theme="MetropolisBlue">
                                        <ValidationSettings Display="Dynamic" ValidationGroup="vgBoletim" ErrorDisplayMode="ImageWithTooltip" ErrorText="Inválido">
                                            <RequiredField IsRequired="False" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </td>
                            </tr>
                        </table>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
