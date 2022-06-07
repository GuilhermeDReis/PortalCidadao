<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="VinculoEmpresaContador.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Publico.VinculoEmpresaContador" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Desvincular Empresa da Contabilidade"
        Font-Size="X-Large"></asp:Label>
    <br />
    <br />
    <div class="alinhamentoCentralizado">
        <asp:GridView ID="GridViewEmpresas" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
            OnSelectedIndexChanged="GridViewEmpresas_SelectedIndexChanged" Width="555px"
            AllowPaging="True" OnPageIndexChanging="GridViewEmpresas_PageIndexChanging" PageSize="20">
            <Columns>
                <asp:CommandField SelectText="Selecionar" ShowSelectButton="True" />
                <asp:BoundField DataField="Nome" HeaderText="Nome" SortExpression="Nome" />
                <asp:BoundField DataField="InscricaoEstadual" HeaderText="Inscricao Estadual" SortExpression="InscricaoEstadual"
                    Visible="False" />
                <asp:BoundField DataField="Cmc" HeaderText="Cmc" SortExpression="Cmc" />
                <asp:BoundField DataField="CpfCnpjFormatado" HeaderText="CPF/CNPJ" SortExpression="CpfCnpjFormatado" />
                <asp:BoundField DataField="EnderecoFisico" HeaderText="Endereço Físico" SortExpression="EnderecoFisico" />
                <asp:BoundField DataField="Bairro" HeaderText="Bairro" SortExpression="Bairro" Visible="False" />
                <asp:BoundField DataField="Bairro" HeaderText="Logradouro" SortExpression="Logradouro"
                    Visible="False" />
                <asp:BoundField DataField="Numero" HeaderText="Nr&#176;" SortExpression="Numero"
                    Visible="False" />
            </Columns>
            <SelectedRowStyle BackColor="#D9D9E6" />
        </asp:GridView>
        <br />
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Desvincular Empresa" />
        <br />
        <asp:Button ID="btnRetornar" runat="server" OnClick="btnRetornar_Click" Text="Retornar"
            Visible="False" />
        <br />
    </div>
</asp:Content>
