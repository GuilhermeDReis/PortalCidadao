<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PageLogin.aspx.cs"
    Inherits="FEESC.Web.App.PageLogin" Title="Autenticação" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content runat="server" ContentPlaceHolderID="ContentBody">

    <%--BANNER COLOCADO REFERENTE AO CHAMADO 1478
    PARA MOSTRAR QUANDO CLICAR NO LOGIN ALVARA SANITARIO, PRECISA COLOCAR UM PARAMETRO NA URL DA PAGINA
    QUE FICA NO XML(manu_portal.xml). exemplo: "AlvaraSanitario.aspx?loginAlvara=1".
    Para nao exibir o banner é só retirar o parametro da URL.--%>

    <dx:ASPxPopupControl ID="popupAviso" ClientInstanceName="popupAviso" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton"
        AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Aviso" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="650px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {	
                                                    //popupAviso.Hide();
                                                }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <center>
                <asp:Login ID="Login" runat="server" FailureText="Login ou Senha incorretos" LoginButtonText="Entrar"
                    PasswordLabelText="Senha:" PasswordRequiredErrorMessage="O campo senha é obrigatório"
                    RememberMeText="Permanecer logado" TitleText="Autenticação de Usuários" UserNameLabelText="Usuário:"
                    UserNameRequiredErrorMessage="O campo usuario é obrigatorio" OnLoggedIn="Login_LoggedIn"
                    DestinationPageUrl="~/Default.aspx">
                    <TextBoxStyle Width="120px" />
                </asp:Login>
                &nbsp;</center>
            <center>
            </center>
            <center>
                <asp:Label ID="Label2" runat="server" Font-Bold="True" Text="Para a utilização desse serviços você deve possuir um 'Usuário' e 'Senha'.&lt;/br&gt; Caso você não possua usuário e senha"></asp:Label>
                <%--<asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="http://www.blumenau.sc.gov.br/grp/acessoexterno/programaAcessoExterno.faces?codigo=670014"--%>
                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="http://grp.blumenau.sc.gov.br/grp/acessoexterno/programaAcessoExterno.faces?codigo=670014"
                    Target="_blank">Clique aqui</asp:HyperLink>
            </center>
            <br />
           <%-- <center>
                <img alt="" class="auto-style1" src="Images/AVISO_VISA_DEZ17.png" />
            </center>--%>
            <br />
            <br />
            <br />
            <br />
            <center>
                <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Para o perfeito funcionamento deste site utilize o navegador Internet Explorer 9 ou superior."
                    Width="304px"></asp:Label>
                <br />
                <br />
            </center>

            <center>
                <div class="alinhamentoCentralizado" style="padding-top=200px">
                    <asp:Label ID="Label8" runat="server" Text="ATENÇÃO CONTADORES!"
                        Font-Size="12px" Font-Bold="True" ForeColor="Red" Visible="False"></asp:Label>
                    <br />
                    <asp:Label ID="Label9" runat="server" Text="A forma de efetuar o login mudou."
                        Font-Size="12px" Font-Bold="True" ForeColor="Red" Visible="False"></asp:Label>
                    <br />
                    <dx:ASPxHyperLink ID="SolicitarAcesso" NavigateUrl="SolicitacaoAcesso.aspx" runat="server"
                        Text="Maiores informações clique aqui!" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Visible="False" />

                </div>
            </center>

        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
<asp:Content ID="Content1" runat="server" contentplaceholderid="ContentPlaceHolderHeader">
    <style type="text/css">
        .auto-style1 {
            width: 600px;
            height: 432px;
        }
    </style>
</asp:Content>

