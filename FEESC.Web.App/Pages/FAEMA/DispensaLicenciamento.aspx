<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="DispensaLicenciamento.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.DispensaLicenciamento" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <asp:MultiView ID="MultiView1" runat="server">
            <asp:View ID="viewConsulta" runat="server">
                <h2>
                    DISPENSA DE LICENCIAMENTO</h2>
                <asp:GridView ID="gridConsultas" runat="server" AutoGenerateColumns="False" EmptyDataText="Não existem consultas abertas."
                    OnRowCommand="gridConsultas_RowCommand" OnRowDataBound="gridConsultas_RowDataBound">
                    <Columns>
                        <asp:TemplateField ShowHeader="False">
                            <ItemTemplate>
                                <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="false" CommandArgument='<%# Bind("Id") %>'
                                    CommandName="selecionar" Text="Selecionar"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Consulta">
                            <ItemTemplate>
                                <asp:Label ID="lblNumeroConsulta" runat="server" Text='<%# Bind("NumeroConsulta") %>'></asp:Label>
                                <asp:HiddenField ID="hfIdConsulta" runat="server" Value='<%# Bind("Id") %>' />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Id") %>'></asp:TextBox>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Localização">
                            <ItemTemplate>
                                <asp:Label ID="lblEndereco" runat="server" Text='<%# Bind("Localizacao") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Localizacao") %>'></asp:TextBox>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="DataConsulta" HeaderText="Data" />
                    </Columns>
                </asp:GridView>
            </asp:View>
            <asp:View ID="viewAbertura" runat="server" onactivate="viewAbertura_Activate">
                <feesc:DetalhesProcesso ID="DetalhesProcesso1" runat="server" />
                <br />
                <feesc:ListaDocumentosRequeridos ID="ListaDocumentosRequeridos1" runat="server" />
                <br />
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Detalhes do processo:" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
                <dx:ASPxMemo ID="memoDescricao" runat="server" Height="160px" Width="400px" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                </dx:ASPxMemo>
                <br />
                <dx:ASPxButton ID="btAbrirProcesso" runat="server" Text="Abrir processo" Width="105px"
                    OnClick="btAbrirProcesso_Click" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                </dx:ASPxButton>
            </asp:View>
            <asp:View ID="viewDetalhes" runat="server">
            </asp:View>
        </asp:MultiView>
    </div>
</asp:Content>
