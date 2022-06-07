<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.master"
    AutoEventWireup="true" CodeBehind="Tecnico.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.Tecnico" %>

<%@ MasterType VirtualPath="~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>







<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Técnicos Responsáveis" Font-Size="Large"
        ForeColor="#0066FF">
    </dx:ASPxLabel>
    <br />
    <br />
    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Para a atividade escolhida é necessário informar um Técnico Responsável">
    </dx:ASPxLabel>
    <br />
    <br />
    <table>
        <tr>
            <td>
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Digite o CPF do técnico responsável:">
                </dx:ASPxLabel>
            </td>
            <td style="width: 100px">
                <dx:ASPxTextBox Style="margin: 5px;" ID="textboxCpf" runat="server" Width="120px"
                    Font-Bold="True" ClientInstanceName="textboxCpf" EnableClientSideAPI="True">
                    <ValidationSettings ErrorDisplayMode="None" ValidateOnLeave="False" ValidationGroup="grupoCpf">
                    </ValidationSettings>
                    <MaskSettings Mask="000\.000\.000-00" />
                </dx:ASPxTextBox>
            </td>
            <td>
                <dx:ASPxButton ID="btAddTecResp" runat="server" Text="Adicionar Técnico Responsável"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" OnClick="btAddTecResp_Click"
                    ValidationGroup="grupoCpf">
                    <ClientSideEvents Click="function(s, e) {
	textboxCpf.Validate();
	var value = textboxCpf.GetIsValid();
	if (value)
		loading.Show();
}" />
                </dx:ASPxButton>
            </td>
        </tr>
    </table>
    <dx:ASPxGridView ID="gvTecnicos" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" DataSourceID="odsTecnicos" Width="100%" KeyFieldName="Id" 
        OnCustomUnboundColumnData="gvTecnicos_CustomUnboundColumnData" OnRowUpdating="gvTecnicos_RowUpdating"
        OnCommandButtonInitialize="gvTecnicos_CommandButtonInitialize" OnRowDeleting="gvTecnicos_RowDeleting" >
        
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
        <SettingsEditing Mode="Inline" />
        <SettingsText CommandCancel="Cancelar" CommandDelete="Excluir" CommandEdit="Editar"
            CommandUpdate="Salvar" ConfirmDelete="Excluir" />
        <Columns>
            <dx:GridViewCommandColumn VisibleIndex="0" Width="90px" ShowDeleteButton="True" />
            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Nome" FieldName="[ResponsavelTecnico.Pessoa.Nome]"
                VisibleIndex="2" ReadOnly="True" ShowInCustomizationForm="False" Name="colNome"
                UnboundType="String">
                <EditFormSettings Visible="False" />
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Nrº Conselho" FieldName="ResponsavelTecnico.NroConselho"
                VisibleIndex="5" Width="100px">
                <PropertiesTextEdit MaxLength="20">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataComboBoxColumn VisibleIndex="4" Caption="Conselho" FieldName="ResponsavelTecnico.ConselhoTecnico.Sigla"
                Width="100px">
                <PropertiesComboBox Spacing="0" TextField="Sigla" ValueField="Id" ValueType="System.Int32"
                    DataSourceID="odsConselho">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>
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
    <div>
        <table>
            <tr>
                <td>
                    <dx:ASPxButton ID="btAnterior" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="Anterior" OnClick="btAnterior_Click">
                        <ClientSideEvents Click="function(s, e) {
		loading.Show();
}" />
                    </dx:ASPxButton>
                </td>
                <td>&nbsp;&nbsp;</td>
                <td>
                    <dx:ASPxButton ID="btProximo" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        OnClick="btProximo_Click">
                        <ClientSideEvents Click="function(s, e) {
	loading.Show();
}" />
                    </dx:ASPxButton>
                </td>
            </tr>
        </table>
    </div>
    <asp:ObjectDataSource ID="odsTecnicos" runat="server" SelectMethod="RetornaTecnicosPorAlvara"
        TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioTecnicoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.AlvaraSanitarioTecnicoCDL"
        DeleteMethod="Delete">
        <SelectParameters>
            <asp:ControlParameter ControlID="hiddenIdAlvara" Name="idAlvara" PropertyName="Value"
                Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="odsConselho" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.ConselhoTecnicoBLL"></asp:ObjectDataSource>
    <asp:HiddenField ID="hiddenIdAlvara" runat="server" />
    <dx:ASPxHiddenField ID="hiddenCacheTecnicos" runat="server">
    </dx:ASPxHiddenField>
    <dx:ASPxPopupControl ID="popupControlAvisoCpf" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Aviso" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        Width="480px">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                CPF não encontrado!
                <br />
                <br />
                Para realizar o cadastro envie os seguintes dados para a Vigilância Sanitária:
                <br />
                <br />
                <ul>
                    <li>* CPF</li>
                    <li>* NOME</li>
                    <li>* E-MAIL</li>
                    <li>* FONE</li>
                    <li>* CIDADE - UF</li>
                    <li>* ENDEREÇO - Nº - COMPLEMENTO </li>
                    <li>* BAIRRO</li>
                    <li>* CEP</li>
                    <li>* NASCIMENTO</li>
                    <li>* RG - ÓRGÃO EMISSOR</li>
                    <li>* NOME DA MÃE</li>
                    <li>* CARTEIRA DO CONSELHO</li>
                    <li>* NÚMERO DO CONSELHO</li>
                </ul>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxLoadingPanel ID="loading" runat="server" ClientInstanceName="loading" Text="Carregando..."
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        ImageSpacing="5px" Modal="True">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
