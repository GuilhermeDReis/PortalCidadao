<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PreImpressaoCND.aspx.cs"
    Inherits="FEESC.Web.App.Pages.Siatu.CND.PreImpressaoCND" Title="Impressão da Certidão" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <asp:Label ID="lbCertidao" runat="server" Text="Certidão gerada com sucesso."></asp:Label><br />
        <br />
        <asp:Label ID="Label4" runat="server" Text="Número da Certidão: "></asp:Label>
        <asp:Label ID="lbNumeroCND" runat="server" Text="NUMERO_CND" Font-Bold="True"></asp:Label><br />
        <asp:Label ID="Label7" runat="server" Text="Assinatura Digital: "></asp:Label><asp:Label
            ID="lbAssinaturaDigital" runat="server" Font-Bold="True" Text="ASSINATURA_DIGITAL"></asp:Label><br />
        <asp:Label ID="Label5" runat="server" Text="Tipo de Certidão: "></asp:Label>
        <asp:Label ID="lbTipoWebCND" runat="server" Text="TIPO_WEB_CND" Font-Bold="True"></asp:Label><br />
        <br />
        <br />
        <table>
            <tr>
                <td style="width: 125px">
                    <asp:Button ID="btnImprimir" runat="server" OnClick="btnImprimir_Click" Text="Imprimir Certidão"
                        ToolTip="Imprimir Certidão" Width="100%" />
                </td>
            </tr>
        </table>
        <br />
        <br />
        <asp:Label ID="Label6" runat="server" Text="Observação:"></asp:Label><br />
        <asp:Label ID="Label3" runat="server" Text="Arquivo em formato PDF."></asp:Label><br />
        <asp:Label ID="Label1" runat="server" Text="Para visualizar é necessário ter o programa Acrobat Reader instalado em seu computador."></asp:Label><br />
        <asp:Label ID="Label2" runat="server" Text="Caso você não tenha, clique na figura abaixo para baixar o aplicativo."></asp:Label><br />
        <br />
        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/get_adobe_reader.png"
            OnClientClick="window.open('http://www.adobe.com/br/products/acrobat/readstep2.html','_blank')"
            ToolTip="Download Acrobat Reader" /><br />
    </div>
</asp:Content>
