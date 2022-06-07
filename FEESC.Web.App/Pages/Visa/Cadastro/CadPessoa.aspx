<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadPessoa.aspx.cs"
    Inherits="FEESC.Web.App.Cadastro.CadPessoa" Title="Informações Pessoais" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" DataSourceID="ObjectDataSource1"
            Width="100%">
            <Fields>
                <asp:BoundField DataField="ChaveErp" HeaderText="Inscri&#231;&#227;o:" />
                <asp:BoundField DataField="Tipo" HeaderText="Tipo:" />
                <asp:BoundField DataField="Nome" HeaderText="Nome:" />
                <asp:BoundField DataField="CpfCnpjFormatado" HeaderText="CPF/CNPJ:" />
                <asp:BoundField DataField="Situacao" HeaderText="Situa&#231;&#227;o:" />
                <asp:BoundField DataField="Logradouro" HeaderText="Logradouro:" />
                <asp:BoundField DataField="Numero" HeaderText="N&#250;mero:" />
                <asp:BoundField DataField="Complemento" HeaderText="Complemento:" />
                <asp:BoundField DataField="Bairro" HeaderText="Bairro:" />
                <asp:BoundField DataField="Cep" HeaderText="CEP:" />
                <asp:BoundField DataField="Email" HeaderText="E-mail:" />
                <asp:BoundField DataField="Telefone" HeaderText="Telefone:" />
                <asp:BoundField DataField="Socio" HeaderText="Sócios" />
            </Fields>
            <FieldHeaderStyle Width="70px" />
        </asp:DetailsView>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetPessoaLogada"
            TypeName="FEESC.Web.App.PessoaLogada, FEESC.Web.App"></asp:ObjectDataSource>
        <br />
        <asp:Label ID="lblAtividades" runat="server" Text="Label" Width="100%"></asp:Label><br />
        <br />
        <asp:Label ID="lblAtos" runat="server" Text="Label" Width="100%"></asp:Label>
        <br />
        <dx:ASPxHyperLink ID="ASPxHyperLink1" Visible="false" NavigateUrl="~/Pages/Faema/AlteracaoEndereco.aspx" runat="server" Text="Alterar endereço de correspondência">
        </dx:ASPxHyperLink>
    </div>
</asp:Content>
