<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="SolicitacaoCadastroMedico.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Cadastro.SolicitacaoCadastroMedico" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register src="../../../UserControl/Visa/Selecao/UcLookupPostoSaude.ascx" tagname="UcLookupPostoSaude" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        li
        {
            padding-bottom: 10px;
        }
    </style>
    <div style="margin-left: 220px; margin-right: 20px;">
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Solicitação de Cadastro Médico da Rede Pública"
            Font-Size="Large">
        </dx:ASPxLabel>
        <ul>
            <li>
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Nome">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxLabel ID="lbNome" runat="server" Text="[lbNome]">
                </dx:ASPxLabel>
            </li>
            <li>
                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="CRM/CRO">
                </dx:ASPxLabel>
                <dx:ASPxTextBox ID="txtCrmCro" runat="server" Width="170px">
                </dx:ASPxTextBox>
            </li>
            <li>
                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="UF">
                </dx:ASPxLabel>
                <dx:ASPxTextBox ID="txtUF" runat="server" Width="170px">
                </dx:ASPxTextBox>
            </li>
            <li>
                <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Telefones Para Contato">
                </dx:ASPxLabel>
                <dx:ASPxTextBox ID="txtTelefone" runat="server" Width="170px">
                </dx:ASPxTextBox>
            </li>
            <li>
                <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Unidade De Saúde">
                </dx:ASPxLabel>
                <br />
                <uc1:UcLookupPostoSaude ID="UcLookupPostoSaude1" runat="server" />
            </li>
            <li>
                <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Observações">
                </dx:ASPxLabel>
                <dx:ASPxMemo ID="memoObservacoes" runat="server" Height="71px" Width="500px" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                </dx:ASPxMemo>
            </li>
            <li>
                <dx:ASPxButton ID="btSalvar" runat="server" Text="Enviar Solicitação" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" onclick="btSalvar_Click" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="142px">
                </dx:ASPxButton>
            </li>
        </ul>
    </div>
</asp:Content>
