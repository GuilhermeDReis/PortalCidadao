<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="obterLicenciamento.aspx.cs"
    Inherits="FEESC.Web.App.Pages.FAEMA.Licenca" Title="Obter Licenciamento" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxScheduler.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxScheduler.Controls" TagPrefix="dxwschsc" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style>
        .pnlTermo
        {
            margin-top: 15px;
        }
    </style>
    <div class="divConteudo">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div>
                    <asp:Label ID="lblErro" runat="server" ForeColor="#FF3300" Visible="False"></asp:Label>
                    <asp:MultiView ID="mvConsulta" runat="server" ActiveViewIndex="0">
                        <asp:View ID="viewTipoProcesso" runat="server">
                            <asp:DropDownList ID="DropDownListGrupoProtocolo" runat="server" DataTextField="DescricaoGrupo"
                                AutoPostBack="True" DataValueField="CodigoGrupo" Height="22px" Width="241px"
                                OnSelectedIndexChanged="GetAssuntosERP" Visible="false">
                                <asp:ListItem Value="0">SELECIONE</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:Label ID="Label8" runat="server" Text="Selecione o tipo de Licenciamento:"></asp:Label>
                            <br />
                            <asp:DropDownList ID="DropDownListAssuntos" runat="server" DataTextField="NomeAssunto"
                                AutoPostBack="True" DataValueField="CodigoAssunto" Height="22px" Width="241px"
                                DataKeyNames="CodigoAssunto" OnSelectedIndexChanged="DropDownListAssuntos_SelectedIndexChanged">
                                <asp:ListItem Value="0" Selected="True">SELECIONE</asp:ListItem>
                            </asp:DropDownList>
                            <dx:ASPxButton ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click">
                            </dx:ASPxButton>
                        </asp:View>
                        <asp:View ID="viewConsultas" runat="server">
                            <asp:Label ID="lblCosnsultas" runat="server" Text="Selecione uma consulta" />
                            <asp:GridView ID="gridConsultas" runat="server" AutoGenerateColumns="False" CellSpacing="-1"
                                EmptyDataText="Não existem consultas" OnRowCommand="gridConsultas_RowCommand">
                                <Columns>
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="false" CommandName="Consulta"
                                                CommandArgument='<%# Bind("Id") %>' Text="Selecionar"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Consulta">
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("NumeroConsulta") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("NumeroConsulta") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <HeaderStyle Font-Bold="True" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="LocalizacaoInscricaoCadastral" HeaderText="Localização">
                                        <HeaderStyle Font-Bold="True" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="DataConsulta" HeaderText="Data da consulta" DataFormatString="{0:d}">
                                        <HeaderStyle Font-Bold="True" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="DataValidade" Visible="false" HeaderText="Data de Validade" DataFormatString="{0:d}">
                                        <HeaderStyle Font-Bold="True" />
                                    </asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </asp:View>
                        <asp:View ID="viewProcesso" runat="server">
                            <feesc:DetalhesProcesso ID="DetalhesProcesso1" runat="server" />
                            <br />
                            <feesc:ListaDocumentosRequeridos ID="ListaDocumentosRequeridos1" runat="server" />
                            <br />
                            <asp:Panel ID="pnlOpcoes" runat="server" Visible="False">
                                <br />
                                <asp:LinkButton ID="linkCriarProcessoLicenciamento" runat="server" OnClick="linkCriarProcessoLicenciamento_Click">Criar 
                                processo de licenciamento</asp:LinkButton>
                            </asp:Panel>
                        </asp:View>
                    </asp:MultiView>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
