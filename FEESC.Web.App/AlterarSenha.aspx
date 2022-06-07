<%@ Page Language="C#" Title="Cadastro e alteração de Senhas" MasterPageFile="~/Page.Master"
    AutoEventWireup="true" CodeBehind="AlterarSenha.aspx.cs" Inherits="FEESC.Web.App.AlterarSenha" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <center>
        <asp:ChangePassword ID="ChangePassword1" runat="server" CancelButtonText="Cancelar"
            ChangePasswordButtonText="Alterar Senha" ChangePasswordFailureText="A senha não confere"
            ChangePasswordTitleText="Alteração de Senha " ConfirmNewPasswordLabelText="Confirme a nova Senha:"
            ConfirmPasswordCompareErrorMessage="A nova senha não confere." ConfirmPasswordRequiredErrorMessage="Confirme a nova senha."
            EnableTheming="True" NewPasswordLabelText="Nova Senha:" NewPasswordRegularExpressionErrorMessage="A nova senha não pode ser a mesma."
            NewPasswordRequiredErrorMessage="Digite a nova senha" PasswordLabelText="Senha Antiga:"
            PasswordRequiredErrorMessage="Senha atual não confere" SuccessText="A sua senha foi alterada com sucesso."
            SuccessTitleText="Alteração de senha concluida" UserNameLabelText="Usuário:"
            UserNameRequiredErrorMessage="O Usuário não pode ser em branco" CancelDestinationPageUrl="~/PageLogin.aspx"
            DisplayUserName="True" BackColor="#EFF3FB" BorderColor="#B5C7DE" BorderStyle="Solid"
            BorderWidth="1px" CssClass="texto_padrao" Font-Names="Verdana" Font-Size="0.8em"
            BorderPadding="4" ContinueDestinationPageUrl="~/Default.aspx">
            <FailureTextStyle Wrap="True" />
            <TitleTextStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" Font-Size="0.9em" />
            <CancelButtonStyle BackColor="White" BorderColor="#507CD1" BorderStyle="Solid" BorderWidth="1px"
                Font-Names="Verdana" Font-Size="0.8em" ForeColor="#284E98" />
            <PasswordHintStyle Font-Italic="True" ForeColor="#507CD1" />
            <ContinueButtonStyle BackColor="White" BorderColor="#507CD1" BorderStyle="Solid"
                BorderWidth="1px" Font-Names="Verdana" Font-Size="0.8em" ForeColor="#284E98" />
            <ChangePasswordButtonStyle BackColor="White" BorderColor="#507CD1" BorderStyle="Solid"
                BorderWidth="1px" Font-Names="Verdana" Font-Size="0.8em" ForeColor="#284E98" />
            <TextBoxStyle Font-Size="0.8em" Width="120px" />
            <InstructionTextStyle Font-Italic="True" ForeColor="Black" />
        </asp:ChangePassword>
    </center>
</asp:Content>
