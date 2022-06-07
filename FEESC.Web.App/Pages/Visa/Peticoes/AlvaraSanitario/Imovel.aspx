<%@ Page Title="" Language="C#" MasterPageFile="AlvaraSanitario.Master" AutoEventWireup="true"
    CodeBehind="Imovel.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.Imovel" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../../../UserControl/Siatu/Selecao/UcSelecaoImovel.ascx" TagName="UcSelecaoImovel"
    TagPrefix="uc1" %>
<%@ Register Src="../../../../UserControl/Siatu/Selecao/UcSelecaoImovelUnidade.ascx"
    TagName="UcSelecaoImovelUnidade" TagPrefix="uc2" %>
<%@ MasterType VirtualPath="~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.master" %>

<%@ Register Src="../../../../UserControl/Visa/Selecao/UcSelecaoImovelAlvara.ascx"
    TagName="UcSelecaoImovelAlvara" TagPrefix="uc3" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <span class="titulo" style="color: #0066FF;">Imóvel do Alvará Sanitário</span>
    <br />
    <br />
    <ul id="form">
        <li>
            <%--<uc3:UcSelecaoImovelAlvara ID="UcSelecaoImovelAlvara1" runat="server" />--%>
<dx:ASPxGridView ID="gvSelecao" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id"
    Width="100%" ClientInstanceName="gvSelecao" OnSelectionChanged="gvSelecao_SelectionChanged">
    <Templates>
        <DetailRow>
            <dx:aspxlabel ID="ASPxLabel1" runat="server" Font-Size="Medium" Text="Unidades de imóveis">
            </dx:aspxlabel>
            <br />
            <br />
            <dx:aspxgridview ID="gvUnidadeMovel" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Width="100%" 
                OnBeforePerformDataSelect="ASPxGridView1_BeforePerformDataSelect" 
                KeyFieldName="Id" ondatabound="gvUnidadeMovel_DataBound">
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
                    <dx:gridviewcommandcolumn ShowSelectCheckbox="True" VisibleIndex="0">
                    </dx:gridviewcommandcolumn>
                    <dx:gridviewdatatextcolumn FieldName="Id" Visible="False" VisibleIndex="1">
                    </dx:gridviewdatatextcolumn>
                    <dx:gridviewdatatextcolumn Caption="Unidade de Avaliação" FieldName="UnidadeAvaliacao"
                        VisibleIndex="2" Width="100px">
                    </dx:gridviewdatatextcolumn>
                    <dx:gridviewdatatextcolumn Caption="Área Construída" FieldName="AreaConstruida" VisibleIndex="3">
                    </dx:gridviewdatatextcolumn>
                    <dx:gridviewdatatextcolumn Caption="Tipo de Uso" FieldName="TipoUso" VisibleIndex="4">
                    </dx:gridviewdatatextcolumn>
                    <dx:gridviewdatatextcolumn Caption="Tipologia" FieldName="Tipologia" VisibleIndex="5">
                    </dx:gridviewdatatextcolumn>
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
                <SettingsBehavior AllowSelectSingleRowOnly="true" AllowSelectByRowClick="True" />
            </dx:aspxgridview>
        </DetailRow>
    </Templates>
    <SettingsBehavior ProcessSelectionChangedOnServer="True" AllowSelectByRowClick="True"
        AllowSelectSingleRowOnly="True" />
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
        <dx:gridviewcommandcolumn ShowSelectCheckbox="True" VisibleIndex="0">
        </dx:gridviewcommandcolumn>
        <dx:gridviewdatatextcolumn FieldName="Id" Visible="False" VisibleIndex="1">
        </dx:gridviewdatatextcolumn>
        <dx:gridviewdatatextcolumn Caption="Inscrição Cadastral" FieldName="InscricaoCadastral"
            VisibleIndex="2">
        </dx:gridviewdatatextcolumn>
        <dx:gridviewdatatextcolumn Caption="Logradouro" FieldName="LogradouroImovel" VisibleIndex="3">
        </dx:gridviewdatatextcolumn>
        <dx:gridviewdatatextcolumn Caption="Número" FieldName="NumeroImovel" VisibleIndex="4">
        </dx:gridviewdatatextcolumn>
        <dx:gridviewdatatextcolumn Caption="Complemento" FieldName="ComplementoImovel" VisibleIndex="5">
        </dx:gridviewdatatextcolumn>
        <dx:gridviewdatatextcolumn Caption="Bairro" FieldName="BairroImovel" VisibleIndex="6">
        </dx:gridviewdatatextcolumn>
        <dx:gridviewdatatextcolumn Caption="CEP" FieldName="CepImovel" VisibleIndex="7">
        </dx:gridviewdatatextcolumn>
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
    <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
</dx:ASPxGridView>
        </li>
    </ul>
    <table>
        <tr>
            <td>
                <dx:ASPxButton ID="btAnterior" runat="server" Text="Anterior" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" OnClick="btAnterior_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <ClientSideEvents Click="function(s, e) {
	loading.Show();
}" />
                </dx:ASPxButton>
            </td>
            <td>&nbsp;&nbsp;</td>
            <td>
                <dx:ASPxButton ID="btProximo" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" OnClick="btProximo_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <ClientSideEvents Click="function(s, e) {
	loading.Show();
}" />
                </dx:ASPxButton>
            </td>
        </tr>
    </table>
    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" ClientInstanceName="loading"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        HorizontalAlign="Center" ImageSpacing="5px" Modal="True" Text="Carregando..."
        VerticalAlign="Middle">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
