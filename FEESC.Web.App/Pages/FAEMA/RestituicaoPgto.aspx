<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="RestituicaoPgto.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.RestituicaoPgto" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .semQuebraLinha
        {
            float: left;
            margin-right: 5px;
        }
        .pnlResultadoPesquisaImoveis
        {
            padding-top: 15px;
        }
        .divEnderecoLinha
        {
            padding-top: 5px;
            padding-bottom: 3px;
        }
        .divConteudo2
        {
            padding: 0px 5px 0px 5px;
            width: auto;
            min-width: 300px;
            overflow: auto;
        }
        #titulo
        {
            padding-bottom: 5px;
        }
        .identado15px
        {
            padding-left: 15px;
        }
        .secao
        {
            padding-top: 15px;
        }
        .espacado5px
        {
            padding-top: 5px;
        }
        h2
        {
            font-size: medium;
        }
        p
        {
            font-size: 10pt;
        }
    </style>
    <div class="divConteudo2">
        <asp:MultiView ID="mvAberturaDetalhes" runat="server" ActiveViewIndex="0">
            <asp:View ID="viewDetalhesProcesso2" runat="server">
                <asp:Panel ID="pnlDescricaoProcesso" runat="server" CssClass="secao">
                    <dx:ASPxLabel ID="lblTitulo" runat="server" 
                        CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" 
                        Font-Bold="True" Font-Size="Medium" Text="RESTITUIÇÃO DE PAGAMENTO INDEVIDO">
                    </dx:ASPxLabel>
                    <br />
                    <p>Preencha abaixo as informações relevantes a restituição. São necessárias informações como
                    número do processo, valor do pagamento efetuado, etc.:</p>
                    <dx:ASPxMemo ID="memoDetalhesProcesso" runat="server" Height="97px" Width="400px">
                    </dx:ASPxMemo>
                </asp:Panel>
                <div class="secao">
                    <dx:ASPxButton ID="btProsseguir2" runat="server" Text="Prosseguir" OnClick="btProsseguir2_Click">
                    </dx:ASPxButton>
                </div>
            </asp:View>
            <asp:View ID="viewResumoProcesso" runat="server">
                <div>
                    <dx:ASPxLabel ID="lblTitulo2" runat="server" 
                        Text="Restituição de pagamento indevido" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                        CssPostfix="Aqua" Font-Bold="True" Font-Size="Medium" />
                </div>
                <p>
                    Confira os seus dados, e os dados da licença abaixo antes de solicitar a mesma.
                    Em caso de divergência favor entrar em contato com a praça do cidadão através dos
                    telefones 3326-6981 / 3326-6988.</p>
                <div class="secao" id="requerente">
                    <h2>
                        Requerente</h2>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel27" runat="server" Text="Nome:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_Nome" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel31" runat="server" Text="CPF/CNPJ:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_cpfcnpj" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel32" runat="server" Text="Endereço:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_endereco" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel33" runat="server" Text="Telefone:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_telefone" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel34" runat="server" Text="E-mail:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_email" runat="server">
                        </dx:ASPxLabel>
                    </div>
                </div>
                <div class="secao" id="licenca">
                    <h2>
                        Solicitação</h2>
                    <div class="espacado5px">
                        <div class="identado15px">
                            <dx:ASPxLabel ID="lblResumo_DetalhesProcesso" runat="server">
                            </dx:ASPxLabel>
                        </div>
                    </div>
                </div>
                <div class="secao">
                    <dx:ASPxButton ID="btcriarProcesso" runat="server" Text="Criar processo" OnClick="btcriarProcesso_Click">
                    </dx:ASPxButton>
                </div>
            </asp:View>
        </asp:MultiView>
    </div>
</asp:Content>
