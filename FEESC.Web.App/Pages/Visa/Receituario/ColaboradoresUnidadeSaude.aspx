<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="ColaboradoresUnidadeSaude.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Receituario.ColaboradoresUnidadeSaude" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../../UserControl/Visa/Selecao/UcLookupPostoSaude.ascx" TagName="UcLookupPostoSaude"
    TagPrefix="uc1" %>
<%@ Register Src="../../../UserControl/Visa/Selecao/UcSelecaoPostoSaudeColaborador.ascx"
    TagName="UcSelecaoPostoSaudeColaborador" TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        li
        {
            padding-bottom: 10px;
        }
    </style>
    <div style="margin-left: 220px; margin-right: 20px;">
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Autorização para retirada de Blocos de Receituário por Terceiros"
            Font-Size="Large">
        </dx:ASPxLabel>
        <ul>
            <li>
                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Abaixo são listados os colaboradores da unidade de saúde que estão atualmente autorizados a retirar blocos de receituário junto a Vigilância Sanitária.">
                </dx:ASPxLabel>
            </li>
            <li>
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Unidade de Saúde">
                </dx:ASPxLabel>
                <br />
                <uc1:UcLookupPostoSaude ID="UcLookupPostoSaude" runat="server" />
            </li>
            <li>
                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Colaboradores da Unidade de Saúde">
                </dx:ASPxLabel>
                <br />
                <uc2:UcSelecaoPostoSaudeColaborador ID="UcSelecaoPostoSaudeColaborador" runat="server" />
            </li>
            <li>
                <ul id="comandos">
                    <li>
                        <dx:ASPxButton ID="btRemoverPermissao" runat="server" Text="Remover Permissão" 
                            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                            CssPostfix="Office2010Blue" onclick="btRemoverPermissao_Click" 
                            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="151px">
                        </dx:ASPxButton>
                    </li>
                </ul>
            </li>
        </ul>
    </div>
</asp:Content>
