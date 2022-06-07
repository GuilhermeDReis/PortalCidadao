<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AbrirProcessoComplementar.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.AbrirProcessoComplementar" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        #abertura
        {
            margin-top: 15px;
        }
        #abertura p
        {
            font-family: Arial;
            font-size: 12px;
        }
        #pnlOpcoes
        {
            padding-top: 5px;
        }
    </style>
    <div class="divConteudo">
        <asp:MultiView ID="multiView" runat="server" ActiveViewIndex="0">
            <asp:View ID="viewTipoProcesso" runat="server">
                <div id="title">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Abertura de processo complementar ao processo"
                        Font-Size="Large">
                    </dx:ASPxLabel>
                    <dx:ASPxLabel ID="lblNumeroProcesso" runat="server" Text="452/2011" Font-Bold="False"
                        Font-Size="Large">
                    </dx:ASPxLabel>
                </div>
                <div id="abertura">
                    <p>
                        Selecione abaixo o tipo de processo complementar:</p>
                    <dx:ASPxComboBox ID="comboTipoProcesso" runat="server" Native="True" ValueField="Id"
                        ValueType="System.Int32">
                    </dx:ASPxComboBox>
                </div>
                <div id="pnlOpcoes">
                    <dx:ASPxButton ID="btAbrirProcesso" runat="server" OnClick="btAbrirProcesso_Click"
                        Text="Abrir processo">
                    </dx:ASPxButton>
                </div>
            </asp:View>
            <asp:View ID="viewErro" runat="server">
                <asp:Panel ID="pnlErroProcessoDerivadoJaExistente" runat="server" Visible="False">
                    <h3>
                        <dx:ASPxLabel ID="ASPxLabel22" runat="server" Text="Não é possível abrir um processo vinculado ao processo"
                            Font-Size="Large">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblErroProcDerivado_numero" runat="server" Text="xxx/xxxx" Font-Size="Large">
                        </dx:ASPxLabel>
                    </h3>
                    <p>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="O processo de origem já possui um processo do tipo">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblErroProcDerivado_tipo" runat="server" Text="Averbação de Área Verde ">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="derivado.">
                        </dx:ASPxLabel>
                    </p>
                    <p>
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Os processos derivados do processo escolhido podem ser visualizados">
                        </dx:ASPxLabel>
                        <dx:ASPxHyperLink ID="linkErroProcDerivado_procOrigem" runat="server" 
                            Text="neste link." Font-Names="Arial" Font-Size="Small" />
                    </p>
                    <p>
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Em caso de dúvidas, favor entrar em contato com a Prefeitura Municipal de Blumenau.">
                        </dx:ASPxLabel>
                    </p>
                </asp:Panel>
            </asp:View>
        </asp:MultiView>
    </div>
</asp:Content>
