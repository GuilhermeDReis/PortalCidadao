<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="EnvioArquivosSolicitacao.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Cadastro.EnvioArquivosSolicitacao" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        li
        {
            padding-bottom: 10px;
        }
        #grid
        {
            padding: 10px;
        }
    </style>
    <div style="margin-left: 220px; margin-right: 20px;">
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Solicitação de Cadastro Médico da Rede Pública"
            Font-Size="Large">
        </dx:ASPxLabel>
        <br />
        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Para concluir a solicitação, é necessário que sejam anexados os seguintes documentos:">
        </dx:ASPxLabel>
        <div id="grid">
            <asp:GridView ID="gridDocumentos" runat="server" AutoGenerateColumns="False" ShowHeader="False"
                BorderStyle="None" CellSpacing="5" 
                OnRowDataBound="gridDocumentos_RowDataBound" CellPadding="5" 
                GridLines="None">
                <RowStyle BorderStyle="None" />
                <Columns>
                    <asp:BoundField DataField="DescricaoDocumento">
                        <ItemStyle Font-Size="Small" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Arquivo">
                        <ItemTemplate>
                            <dx:ASPxLabel ID="lblDataEnvio" runat="server" Text="ASPxLabel" Visible="false" Font-Size="Small">
                            </dx:ASPxLabel>
                            <asp:HiddenField ID="hf" runat="server" Value='<%# Bind("Id") %>' />
                            <dx:ASPxUploadControl ID="uploadControl" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue">
                                <ValidationSettings AllowedFileExtensions=".pdf"></ValidationSettings>
                            </dx:ASPxUploadControl>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
        <dx:ASPxButton ID="btEnviar" runat="server" Text="Enviar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" OnClick="btEnviar_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
        </dx:ASPxButton>
        <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" 
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
            CssPostfix="Office2010Blue" EnableHotTrack="False" 
            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
<dx:PopupControlContentControl runat="server"></dx:PopupControlContentControl>
</ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
    </div>
</asp:Content>
