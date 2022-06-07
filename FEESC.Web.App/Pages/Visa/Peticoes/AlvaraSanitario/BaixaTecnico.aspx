<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.master"
    AutoEventWireup="true" CodeBehind="BaixaTecnico.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.BaixaTecnico" %>

<%@ MasterType VirtualPath="~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Baixa de Responsável Técnico"
        Font-Size="Large" ForeColor="#0066FF">
    </dx:ASPxLabel>
    <br />
    <br />
    <div id="info-text" class="grid-texto">
        Selecione os técnicos que deseja realizar a baixa.
    </div>
    <br />
    <dx:ASPxGridView ID="gvTecnicos" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" DataSourceID="odsAlvaraSanitarioTecnico" Width="100%"
        KeyFieldName="Id">
        <SettingsBehavior AllowSelectSingleRowOnly="True" />
        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
            <Header ImageSpacing="5px" SortingImageSpacing="5px">
            </Header>
            <LoadingPanel ImageSpacing="5px">
            </LoadingPanel>
        </Styles>
        <SettingsPager Mode="ShowAllRecords">
        </SettingsPager>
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
            <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="50px">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn Caption="Responsável técnico" FieldName="ResponsavelTecnico.Pessoa.Nome"
                VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="2">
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
    <asp:ObjectDataSource ID="odsAlvaraSanitarioTecnico" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AlvaraSanitarioTecnicoCDL"
        DeleteMethod="Delete" OnSelecting="odsAlvaraSanitarioTecnico_Selecting" SelectMethod="RetornaTecnicosPorAlvaraNaoEmAnalise"
        TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioTecnicoBLL">
        <SelectParameters>
            <asp:Parameter Name="idAlvaraSanitario" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <br />
    <table>
        <tr>
            <td>
                <dx:ASPxButton ID="btAnterior" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Anterior" onclick="btAnterior_Click">
                </dx:ASPxButton>
            </td>
            <td>
                &nbsp;&nbsp;&nbsp;
            </td>
            <td>
                <dx:ASPxButton ID="btGerar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Avançar" OnClick="btAvancar_click">
                    <ClientSideEvents Click="function(s, e) {
	loading.Show();
}" />
                </dx:ASPxButton>
            </td>
        </tr>
    </table>
    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" 
        ClientInstanceName="loading" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" ImageSpacing="5px" Modal="True">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
