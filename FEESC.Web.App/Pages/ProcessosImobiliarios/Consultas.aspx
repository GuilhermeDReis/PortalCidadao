<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="Consultas.aspx.cs" Inherits="FEESC.Web.App.Pages.ProcessosImobiliarios.Consultas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
                <asp:GridView ID="gridConsultas" runat="server" AutoGenerateColumns="False" 
                    OnRowCommand="gridConsultas_RowCommand" 
                    onselectedindexchanged="gridConsultas_SelectedIndexChanged">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="linkSelecionar" runat="server" 
                                    CommandArgument='<%# Bind("Id") %>' CommandName="Consulta">
                        Selecionar
                        </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Consulta">
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblConsulta" runat="server" 
                                    Text='<%# Bind("TipoConsultaImob") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Localizacao" HeaderText="Localização" />
                        <asp:BoundField DataField="DataConsulta" DataFormatString="{0:d}" 
                            HeaderText="Data da Consulta" />
                    </Columns>
                </asp:GridView>
        <br />
        <asp:Panel ID="pnlLicenciamentos" runat="server" Visible="False">
            <asp:HyperLink ID="linkObterLicenciamento" NavigateUrl="../FAEMA/LicencaAmbiental.aspx"
                runat="server">Obter licenciamento</asp:HyperLink>
            <asp:LinkButton ID="linkAbrirProcesso" runat="server" OnClick="linkAbrirProcesso_Click">Abrir processo</asp:LinkButton>
            <asp:GridView ID="gridProcessos" runat="server" AutoGenerateColumns="False" 
                OnRowDataBound="gridProcessos_RowDataBound" 
                onrowcommand="gridProcessos_RowCommand" 
                onselectedindexchanged="gridProcessos_SelectedIndexChanged">
                <Columns>
                    <asp:TemplateField>
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="linkSelecionar" CommandName="Selecionar" CommandArgument='<%# Bind("Id") %>' runat="server">Selecionar</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Licença">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("TipoProcesso") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblLicenca" runat="server" 
                                Text='<%# Bind("TipoProcesso") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Situação">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblSituacao" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <asp:HyperLink ID="linkLicenciamento" runat="server">Upload de arquivos do licenciamento</asp:HyperLink>
            &nbsp;
            <asp:Panel ID="pnlOcorrencias" runat="server">
                <br />
                <asp:GridView ID="gridOcorrencias" runat="server" AutoGenerateColumns="False" 
                    EmptyDataText="Não existem ocorrências para este processo">
                    <Columns>
                        <asp:BoundField DataField="Observacao" HeaderText="Ocorrência" />
                        <asp:BoundField DataField="DataHoraInicio" HeaderText="Data" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </asp:Panel>
    </div>
</asp:Content>
