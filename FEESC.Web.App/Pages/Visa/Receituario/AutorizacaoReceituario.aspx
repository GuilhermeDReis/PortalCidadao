<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AutorizacaoReceituario.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Receituario.AutorizacaoReceituario" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Src="../../../UserControl/Visa/Selecao/UcLookupPostoSaudeColaborador.ascx"
    TagName="UcLookupPostoSaudeColaborador" TagPrefix="uc1" %>

<%@ Register Src="../../../UserControl/Visa/Selecao/UcSelecaoReceitaTipo.ascx" TagName="UcSelecaoReceitaTipo"
    TagPrefix="uc2" %>
<%@ Register Src="../../../UserControl/Visa/Selecao/UcLookupPostoSaude.ascx" TagName="UcLookupPostoSaude"
    TagPrefix="uc3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        li
        {
            padding-bottom: 10px;
        }
        .txtCPF
        {
            float: left;
        }
    </style>
    <div style="margin-left: 220px; margin-right: 20px;">
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Autorização para retirada de Blocos de Receituário por Terceiros"
            Font-Size="Large">
        </dx:ASPxLabel>
        <ul>
            <li>
                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Informe abaixo os dados para emissão da autorização:">
                </dx:ASPxLabel>
            </li>
            <li>
                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Unidade de Saúde">
                </dx:ASPxLabel>
                <br />
                <uc3:UcLookupPostoSaude ID="UcLookupPostoSaude1" runat="server" />
            </li>
            <li>
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Localize o servidor pelo CPF:">
                </dx:ASPxLabel>
                <br />
                <span class="txtCPF">
                    <dx:ASPxTextBox ID="txtCPF" runat="server" Width="170px">
                        <ValidationSettings ErrorDisplayMode="None">
                        </ValidationSettings>
                        <MaskSettings Mask="999,999,999-99" />
                    </dx:ASPxTextBox>
                </span>
                <dx:ASPxButton ID="btLocalizarCPF" runat="server" Text="Localizar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    OnClick="btLocalizarCPF_Click">
                </dx:ASPxButton>
                <br />
                <dx:ASPxPanel ID="pnlColaborador" runat="server" BackColor="#E8EFF7" 
                    Width="500px" Visible="False">
                    <Border BorderColor="#8BA0BC" BorderStyle="Solid" BorderWidth="1px" />
                    <Paddings Padding="10px" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <ul>
                                <li>
                                    <dx:ASPxLabel ID="lblNomePessoa" runat="server" Text="ASPxLabel">
                                    </dx:ASPxLabel>
                                </li>
                                <li>
                                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Número da Matrícula">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxTextBox ID="txtMatricula" runat="server" Width="170px">
                                    </dx:ASPxTextBox>
                                </li>
                                <li>
                                    <dx:ASPxButton ID="btImprimir" runat="server" Text="Imprimir autorização" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        Width="161px" OnClick="btImprimir_Click">
                                    </dx:ASPxButton>
                                </li>
                            </ul>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
            </li>
        </ul>
    </div>
</asp:Content>
