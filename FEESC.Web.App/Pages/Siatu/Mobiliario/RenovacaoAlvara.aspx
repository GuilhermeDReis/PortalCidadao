<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="RenovacaoAlvara.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Mobiliario.RenovacaoAlvara" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <asp:Label ID="lbNomeEmpresa" runat="server" Font-Size="Large" Font-Bold="true" Text="">
        </asp:Label>
        <br />
        <br />
        <asp:Label ID="lbCNPJ" runat="server" Text="Label" Font-Size="Small"></asp:Label>
        <br />
        <br />
        <asp:Label ID="lbAlvara" runat="server" Text=".::Alvará::." Font-Size="Medium" Font-Bold="true">
        </asp:Label>
        <br />
        <br />
        <asp:Label ID="lbNumeroFunc" runat="server" Text="Número de funcionários" Font-Size="Small"
            Font-Bold="true"></asp:Label>
        <label style="color: Red;">
            *</label>
        &nbsp;&nbsp;&nbsp;<br />
        <asp:TextBox ID="txtNumeroFunc" runat="server">
        </asp:TextBox>
        <br />
        <br />
        <asp:Label ID="lbArea" runat="server" Text="Área utilizada pelo estabelecimento.(m²)"
            Font-Size="Small" Font-Bold="true"></asp:Label>
        <br />
        <asp:TextBox ID="txtArea" runat="server">
        </asp:TextBox>
        <br />
        <br />
        <asp:Label ID="lbinfo" runat="server" Text="* Dados para informações estatísticas"
            ForeColor="Red" Font-Size="Small"></asp:Label>
        <br />
        <br />
        <asp:Label ID="lbEndereco" runat="server" Text="Endereço de entrega" Font-Size="Small">
        </asp:Label>
        <asp:RadioButtonList ID="rbListEndereco" runat="server" RepeatColumns="2">
            <asp:ListItem Text="Endereço de correspondência do contribuinte" Value="1">
            </asp:ListItem>
            <asp:ListItem Text="Endereço de correspondência do contador" Value="2">
            </asp:ListItem>
        </asp:RadioButtonList>
        <br />
        <hr />
        <br />
        <div style="float: left;">
            <asp:Button ID="btGravar" runat="server" Text="Gravar" OnClick="btGravar_Click" />
        </div>
        <div style="float: right;">
            <asp:Button ID="btLimpar" runat="server" Text="Limpar" />
        </div>
    </div>
</asp:Content>
