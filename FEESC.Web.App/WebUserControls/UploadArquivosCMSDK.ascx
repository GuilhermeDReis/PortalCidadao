<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UploadArquivosCMSDK.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.UploadArquivosCMSDK" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Label ID="Label1" runat="server" Text="Somente Arquivos formato PDF" Font-Bold="True"></asp:Label>
<asp:GridView ID="gridDocumentos" runat="server" AutoGenerateColumns="False" OnRowCommand="gridDocumentos_RowCommand"
    OnRowDataBound="gridDocumentos_RowDataBound" OnSelectedIndexChanged="gridDocumentos_SelectedIndexChanged"
    EmptyDataText="Não existe documentação exigida." CellPadding="4" ForeColor="#333333"
    GridLines="None" Width="583px">
    <RowStyle BackColor="#EFF3FB" />
    <Columns>
        <asp:TemplateField HeaderText="Código">
            <ItemTemplate>
                <asp:HiddenField ID="hfIdDocumentoProc" runat="server" />
                <asp:Label ID="lbCodigo" runat="server" Text='<%# Bind("IdDocProcesso") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </EditItemTemplate>
            <ItemStyle HorizontalAlign="Center" Width="80px" />
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Situação">
            <ItemTemplate>
                <asp:Label ID="lbSituacao" runat="server" Text='<%# Bind("Situacao") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </EditItemTemplate>
            <ItemStyle HorizontalAlign="Center" Width="80px" />
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Documento Requerido">
            <ItemTemplate>
                <asp:Label ID="lblSemDocumentos0" runat="server" Text='<%# Bind("Documento") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                &nbsp;
            </EditItemTemplate>
            <HeaderStyle HorizontalAlign="Left" />
            <ItemStyle Width="350px" />
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Data de recebimento" Visible="False">
            <EditItemTemplate>
                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            </EditItemTemplate>
            <ItemTemplate>
                <asp:Label ID="lblDataUpload" runat="server"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField>
            <ItemTemplate>
                <asp:HiddenField ID="hfIdDocumento" runat="server" />
                <asp:FileUpload ID="FileUpload" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
    <EditRowStyle BackColor="#2461BF" />
    <AlternatingRowStyle BackColor="White" />
</asp:GridView>
<br />
<p>
</p>
<asp:LinkButton ID="btnMostrarDocumentosAdicionais" runat="server" OnClick="btnMostrarDocumentosAdicionais_Click"
    Font-Bold="True">Clique aqui se deseja enviar documentos adicionais</asp:LinkButton>
<br />
<asp:Panel ID="pnlDocumentosAdicionais" runat="server" Visible="false">
    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Documentos adicionais:" Font-Bold="True">
    </dx:ASPxLabel>
    <asp:GridView ID="gridDocumentosAdicionais" runat="server" AutoGenerateColumns="False"
        CellPadding="4" ForeColor="#333333" GridLines="None" Width="583px">
        <RowStyle BackColor="#EFF3FB" />
        <Columns>
            <asp:TemplateField HeaderText="Documento">
                <ItemTemplate>
                    <asp:TextBox ID="txtDescricao" runat="server" Width="260px"></asp:TextBox>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="TextBox3" runat="server" Text="" Width="260px"></asp:TextBox>
                </EditItemTemplate>
                <ItemStyle Width="350px" />
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:HiddenField ID="hfIdDocumento" runat="server" />
                    <asp:FileUpload ID="FileUpload" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <EditRowStyle BackColor="#2461BF" />
        <AlternatingRowStyle BackColor="White" />
    </asp:GridView>
    <br />
</asp:Panel>
<dx:ASPxButton ID="ASPxButton1" runat="server" OnClick="ASPxButton1_Click" Text="Enviar Arquivos"
    Width="115px" Style="height: 22px">
    <ClientSideEvents Click="function(s, e) {
	LoadingPanel.Show();
}" />
</dx:ASPxButton>
<dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" ClientInstanceName="LoadingPanel"
    Modal="True" Text="Aguarde, enviando...&amp;hellip;">
</dx:ASPxLoadingPanel>
