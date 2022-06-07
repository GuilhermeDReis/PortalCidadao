<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="CDAProtestoADM.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Mobiliario.CDAProtestoADM" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxRadioButtonList ID="ASPxRadioButtonList1" runat="server" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
        CssPostfix="Office2003Blue" RepeatDirection="Horizontal" SelectedIndex="0" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
        Width="478px" OnSelectedIndexChanged="ASPxRadioButtonList1_SelectedIndexChanged"
        AutoPostBack="True">
        <Items>
            <dx:ListEditItem Selected="True" Text="Enviar Arquivo de Remessa" Value="0" />
            <dx:ListEditItem Text="Baixar Arquivo de Remessa Confirmação" Value="1" />
            <dx:ListEditItem Text="Baixar Arquivo de Retorno" Value="2" />
        </Items>
    </dx:ASPxRadioButtonList>
    <br />
    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
        <asp:View ID="View1" runat="server">
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Enviar Arquivos de Remessa" Font-Size="Large">
            </dx:ASPxLabel>
            <br />
            <br />
            <dx:ASPxUploadControl ID="ASPxUploadControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Height="16px" Width="564px" 
                onload="ASPxUploadControl1_Load">
                <ValidationSettings NotAllowedFileExtensionErrorText="Tipo de arquivo inválido. O arquivo deve conter a extensão &quot;*.131&quot;.">
                </ValidationSettings>
                <BrowseButton Text="Buscar...">
                </BrowseButton>
            </dx:ASPxUploadControl>
            <dx:ASPxLabel ID="lbMensagemErro" runat="server" ToolTip="String">
            </dx:ASPxLabel>
            <br />
            <br />
            <dx:ASPxButton ID="btnEnviar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" OnClick="btnEnviar_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Text="Enviar">
            </dx:ASPxButton>
        </asp:View>
        <asp:View ID="View2" runat="server">
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Baixar Arquivos de Confirmação"
                Font-Size="Large">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxGridView ID="gridArquivosConfirmacao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Width="366px" AutoGenerateColumns="False" KeyFieldName="Codigo"
                OnSelectionChanged="gridArquivosConfirmacao_SelectionChanged">
                <SettingsBehavior AllowSelectSingleRowOnly="True" />
                <SettingsText EmptyDataRow="Nenhum arquivo encontrado" />
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </ImagesFilterControl>
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanelOnStatusBar>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </Images>
                <Columns>
                    <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0">
                    </dx:GridViewCommandColumn>
                    <dx:GridViewDataTextColumn Caption="Arquivo" VisibleIndex="1" FieldName="Arquivo">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846">
                    </PageNumber>
                    <Summary ForeColor="#1E395B">
                    </Summary>
                </StylesPager>
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px">
                    </ProgressBar>
                </StylesEditors>
            </dx:ASPxGridView>
            <br />
            <dx:ASPxButton ID="btnConfirmacao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" OnClick="btnConfirmacao_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Text="Baixar">
            </dx:ASPxButton>
        </asp:View>
        <asp:View ID="View3" runat="server">
            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Baixar Arquivos de Retorno" Font-Size="Large">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxGridView ID="gridArquivosRetorno" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Width="366px" AutoGenerateColumns="False" KeyFieldName="Codigo"
                OnSelectionChanged="gridArquivosRetorno_SelectionChanged">
                <SettingsBehavior AllowSelectSingleRowOnly="True" />
                <SettingsText EmptyDataRow="Nenhum arquivo encontrado" />
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </ImagesFilterControl>
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanelOnStatusBar>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </Images>
                <Columns>
                    <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0">
                    </dx:GridViewCommandColumn>
                    <dx:GridViewDataTextColumn Caption="Arquivo" VisibleIndex="1" FieldName="Arquivo">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846">
                    </PageNumber>
                    <Summary ForeColor="#1E395B">
                    </Summary>
                </StylesPager>
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px">
                    </ProgressBar>
                </StylesEditors>
            </dx:ASPxGridView>
            <br />
            <dx:ASPxButton ID="btnRetorno" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Text="Baixar" OnClick="btnRetorno_Click">
            </dx:ASPxButton>
        </asp:View>
    </asp:MultiView>
</asp:Content>
