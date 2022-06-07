<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="SolicitacaoAcesso.aspx.cs" Inherits="FEESC.Web.App.Pages.SolicitacaoAcesso" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div>
        <table style="font-family: Arial; font-size: 14px; text-align: center">
            <tr>
                <td style="text-align: left; padding: 20px 0px 0px 18px; height: 300px;">
                    <ol style="padding-left: 25px; padding-bottom: 15px; list-style-type: decimal; font-size: 13px;">
                        <li>Como solicitar acesso?;</li>
                        <ol type="a" style="list-style-type: circle; padding-left: 25px; padding-bottom: 10px;">
                            <li type="a">Acessar <a style="font-family: Arial; font-size: 12px" href="http://www.blumenau.sc.gov.br/" target="_blank">www.blumenau.sc.gov.br;</a> </li>
                            <li type="a">Acessar menu “Serviços”;</li>
                            <li type="a">Escolher opção “Outros Serviços”;</li>
                            <li type="a">Clicar em “Praça do Cidadão Web”;</li>
                            <li type="a">Entrar com o usuário e senha para acessar a Praça Web.(Mesmos dados usados para antes acessar o Portal do Cidadão);</li>
                            <li type="a">Na opção Tipo de processo selecionar:“Praça Cidadão Web“;</li>
                            <li type="a">Na opção grupo selecionar “sefazweb“;</li>
                            <li type="a">Selecionar o assunto “Liberação acesso Portal do Cidadão”;</li>
                        </ol>
                        <li>Deverá anexar à solicitação os documentos digitalizados:
                <ol style="list-style-type: circle; padding-left: 25px; padding-bottom: 10px;">
                    <li type="a">Requerimento padrão;</li>
                    <li type="a">Contrato social ou equivalente;</li>
                    <li type="a">Obrigatório informar o e-mail;</li>
                </ol>
                        </li>
                        <li>Este processo chegará até a SECRETARIA DE GESTÃO FINANCEIRA;</li>
                        <li>A documentação anexa ao processo de solicitação do acesso será analisada;</li>
                        <li>Após aprovação, SECRETARIA DE GESTÃO FINANCEIRA libera o acesso para o contador visualizar os débitos do seus clientes;</li>
                        <li>O contador irá receber o usuário e a senha de acesso no e-mail cadastrado na abertura do pedido de senha;
                <ol type="a" style="list-style-type: circle; padding-left: 25px; padding-bottom: 10px;">
                    <li type="a">O usuário para acesso é o <span style="font-weight: bold">CNPJ do contador</span>;</li>
                    <li type="a">A senha é gerada automaticamente pelo sistema;</li>
                    <li type="a">Após a primeira autenticação no Portal do Cidadão o contador deverá trocar a sua senha de acesso.</li>
                </ol>
                    </ol>
                </td>
            </tr>

            <tr>
                <td style="text-align: center">
                   <img alt="" src="Images/AcessoContadores.jpg" style="height: 450px; width: 750px" />
                </td>
            </tr>

        </table>
    </div>
</asp:Content>
