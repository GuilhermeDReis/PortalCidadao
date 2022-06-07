<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="CDAProtestoDistribuidor.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Mobiliario.CDAProtestoDistribuidor" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxRadioButtonList ID="ASPxRadioButtonList1" runat="server" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
        CssPostfix="Office2003Blue" RepeatDirection="Horizontal" SelectedIndex="0" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
        Width="478px" OnSelectedIndexChanged="ASPxRadioButtonList1_SelectedIndexChanged"
        AutoPostBack="True">
        <Items>
            <dx:ListEditItem Selected="True" Text="Enviar Arquivos de Confirmação" 
                Value="0" />
            <dx:ListEditItem Text="Enviar Arquivos de Retorno" Value="1" />
            <dx:ListEditItem Text="Baixar Arquivos de Remessa" Value="2" />
        </Items>
    </dx:ASPxRadioButtonList>
    <br />
    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
        <asp:View ID="View1" runat="server">
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" 
                Text="Enviar Arquivos de Confirmação" Font-Size="Large">
            </dx:ASPxLabel>
            <br />
            <br />
            <dx:ASPxUploadControl ID="ASPxUploadControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Height="16px" Width="518px">
                <BrowseButton Text="Buscar...">
                </BrowseButton>
            </dx:ASPxUploadControl>
            <br />
            <br />
            <dx:ASPxButton ID="btnEnviarConfirmacao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" OnClick="btnEnviarConfirmacao_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Text="Enviar">
            </dx:ASPxButton>
        </asp:View>
        <asp:View ID="View2" runat="server">
            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Font-Size="Large" 
                Text="Enviar Arquivos de Retorno">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxUploadControl ID="ASPxUploadControl2" runat="server" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" Height="16px" Width="518px">
                <BrowseButton Text="Buscar...">
                </BrowseButton>
            </dx:ASPxUploadControl>
            <br />
            <dx:ASPxButton ID="btnEnviarRetorno" runat="server" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" OnClick="btnEnviarRetorno_Click" 
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Enviar">
            </dx:ASPxButton>
        </asp:View>
        <asp:View ID="View3" runat="server">
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Size="Large" 
                Text="Baixar Arquivos de Remessa">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxGridView ID="gridArquivosRemessa" runat="server" 
                AutoGenerateColumns="False" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" KeyFieldName="Codigo" Width="366px">
                <SettingsBehavior AllowSelectSingleRowOnly="True" />
                <SettingsText EmptyDataRow="Nenhum arquivo encontrado" />
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue">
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
                    <dx:GridViewDataTextColumn Caption="Arquivo" FieldName="Arquivo" 
                        VisibleIndex="1">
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
            <dx:ASPxButton ID="btnBaixarRemessa" runat="server" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" OnClick="btnBaixarRemessa_Click" 
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Baixar">
            </dx:ASPxButton>
        </asp:View>
    </asp:MultiView>
</asp:Content>
