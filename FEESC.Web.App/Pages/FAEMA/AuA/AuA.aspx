<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AuA.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.AuA.AuA" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Src="../../../WebUserControls/SelecionarFinalidades.ascx" TagName="SelecionarFinalidades"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblErro" runat="server" ForeColor="#CC0000" Visible="False"></asp:Label>
    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" ClientInstanceName="lp"
        Modal="True" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" ImageSpacing="5px">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
    <div style="float: left; padding-left:15px;">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:MultiView ID="mvAberturaDetalhes" runat="server">
                    <asp:View ID="viewAbertura" runat="server">
                        <asp:MultiView ID="mvClassificacoes" runat="server" ActiveViewIndex="0">
                            <asp:View ID="viewClassificacoes" runat="server">
                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Selecione o tipo de autorização ambiental:"
                                    Font-Size="Medium">
                                </dx:ASPxLabel>
                                <br />
                                <ul>
                                    <li>
                                        <ul>
                                            <li class="listaClassificacoes">
                                                <asp:LinkButton ID="linkTravessiaTubulacao" runat="server" Enabled="False" Font-Size="Small">Travessia/tubulação</asp:LinkButton>
                                            </li>
                                            <li>
                                                <dx:ASPxLabel ID="lblTravessiaTubulacao" runat="server" Text="">
                                                </dx:ASPxLabel>
                                            </li>
                                        </ul>
                                    </li>
                                    <li>
                                        <ul>
                                            <li class="listaClassificacoes">
                                                <asp:LinkButton ID="linkRecuperacoAreaDegradada" runat="server" Enabled="False" Font-Size="Small">Recuperação de área degradada</asp:LinkButton>
                                            </li>
                                            <li>
                                                <dx:ASPxLabel ID="lblREcuperacaoAreaDegradada" runat="server" Text="">
                                                </dx:ASPxLabel>
                                            </li>
                                        </ul>
                                    </li>
                                    <li>
                                        <ul>
                                            <li class="listaClassificacoes">
                                                <asp:LinkButton ID="linkAtividadeEmpreendimento" runat="server" OnClick="linkAtividadeEmpreendimento_Click"
                                                    Font-Size="Small">Atividade ou empreendimento</asp:LinkButton>
                                            </li>
                                            <li>
                                                <dx:ASPxLabel ID="lblAtividadeEmpreendimento" runat="server" Text="">
                                                </dx:ASPxLabel>
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </asp:View>
                            <asp:View ID="viewClassificacaoEscolhida" runat="server">
                                <asp:Label ID="lblClassificacao" runat="server" Font-Size="Medium" Height="27px"></asp:Label>
                                <br />
                            </asp:View>
                        </asp:MultiView>
                        <asp:MultiView ID="mvImovel" runat="server">
                            <asp:View ID="viewConsulta" runat="server">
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
                            <asp:View ID="viewLocalizarImovel" runat="server">
                                Não implementado!
                            </asp:View>
                        </asp:MultiView>
                    </asp:View>
                    <asp:View ID="viewDetalhes" runat="server" onactivate="viewDetalhes_Activate">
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
                        <dx:ASPxLabel ID="lblFinalidade" runat="server" Text="Finalidades:" 
                            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                            CssPostfix="Office2010Blue">
                        </dx:ASPxLabel>
                        <asp:Panel ID="pnlFinalidades" CssClass="pnlFinalidades" runat="server">
                            <feesc:SelecionarFinalidades ID="SelecionarFinalidades" runat="server" />
                        </asp:Panel>
                        <dx:ASPxButton ID="btAbrirProcesso" runat="server" Text="Abrir processo" Width="105px"
                            OnClick="abrirProcesso" 
                            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                            CssPostfix="Office2010Blue" 
                            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                        </dx:ASPxButton>
                    </asp:View>
                </asp:MultiView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript" language="javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            lp.Show();
        }
        function EndRequestHandler(sender, args) {
            lp.Hide();
        }
    </script>

</asp:Content>
