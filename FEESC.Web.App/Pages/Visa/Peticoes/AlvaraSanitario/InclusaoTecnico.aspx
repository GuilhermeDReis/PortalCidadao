<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.master"
    AutoEventWireup="true" CodeBehind="InclusaoTecnico.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.InclusaoTecnico" %>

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
    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Informe o CPF dos Responsáveis Técnicos para realizar a inclusão dos mesmos">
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
        CssPostfix="Office2010Blue" DataSourceID="odsTecnicos" Width="100%" KeyFieldName="Id">
        <SettingsBehavior ColumnResizeMode="NextColumn" />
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
        <SettingsEditing Mode="Inline" />
        <SettingsText CommandCancel="Cancelar" CommandDelete="Excluir" CommandEdit="Editar"
            CommandUpdate="Salvar" 
            Title="Responsáveis Técnicos para incluir no Alvará Sanitário" />
        <Columns>
            <dx:GridViewCommandColumn VisibleIndex="0" Width="100px" ShowDeleteButton="True"/>
            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="4" Visible="False">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Responsável Técnico" FieldName="ResponsavelTecnico.Pessoa.Nome"
                VisibleIndex="1" ReadOnly="True">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Conselho Técnico" FieldName="ResponsavelTecnico.ConselhoTecnico.Sigla"
                VisibleIndex="2" Width="120px">
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Nro. Conselho" FieldName="ResponsavelTecnico.NroConselho"
                VisibleIndex="3" Width="100px">
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
        </Columns>
        <StylesPager>
            <PageNumber ForeColor="#3E4846">
            </PageNumber>
            <Summary ForeColor="#1E395B">
            </Summary>
        </StylesPager>
        <Settings ShowTitlePanel="True" />
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
    </dx:ASPxGridView>
    <br />
    <dx:ASPxGridView ID="ASPxGridView1" runat="server" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" DataSourceID="odsTecnicosAlvara" Width="100%" 
        AutoGenerateColumns="False">
        <SettingsBehavior ColumnResizeMode="NextColumn" />
        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
            CssPostfix="Office2010Blue">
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
        <SettingsText Title="Responsáveis Técnicos atuais do Alvará Sanitário" />
        <Columns>
            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Responsável Técnico" 
                FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="0">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Conselho Técnico" 
                FieldName="ResponsavelTecnico.ConselhoTecnico.Sigla" VisibleIndex="1" 
                Width="130px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Nro. Conselho" 
                FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="2" Width="100px">
            </dx:GridViewDataTextColumn>
        </Columns>
        <StylesPager>
            <PageNumber ForeColor="#3E4846">
            </PageNumber>
            <Summary ForeColor="#1E395B">
            </Summary>
        </StylesPager>
        <Settings ShowTitlePanel="True" />
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
    </dx:ASPxGridView>
    <asp:ObjectDataSource ID="odsTecnicosAlvara" runat="server" 
        onselecting="odsTecnicosAlvara_Selecting" 
        SelectMethod="RetornaTecnicosPorAlvara" 
        TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioTecnicoBLL">
        <SelectParameters>
            <asp:Parameter Name="idAlvara" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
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
                <td>
                    &nbsp;&nbsp;
                </td>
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
    <asp:ObjectDataSource ID="odsTecnicos" runat="server" SelectMethod="RetornaResponsaveisTecnicosInclusaoPeticao"
        TypeName="FEESC.Model.BLL.Visa.VsAlvsanRespTecIncBLL" UpdateMethod="Update" OnSelecting="odsTecnicos_Selecting"
        DataObjectTypeName="FEESC.Model.CDL.Visa.VsAlvsanRespTecIncCDL" DeleteMethod="Delete">
        <SelectParameters>
            <asp:Parameter Name="idAlvaraSanitario" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="odsConselho" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.ConselhoTecnicoBLL">
    </asp:ObjectDataSource>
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
    <dx:ASPxPopupControl ID="popupInfoTecnico" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Informações do Responsável Técnico"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="380px"
        Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        ClientInstanceName="popupInfoTecnico">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%" 
                    DefaultButton="btSalvarTecnico">
                    <PanelCollection>
                        <dx:PanelContent ID="PanelContent1" runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Nome" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="tbxNomeTecnico" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Width="250px" ReadOnly="True">
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Conselho Técnico" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxComboBox ID="cbxConselho" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" DataSourceID="odsConselho" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            TextField="Sigla" ValueField="Id" ValueType="System.Int32">
                                            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                            </LoadingPanelImage>
                                            <LoadingPanelStyle ImageSpacing="5px">
                                            </LoadingPanelStyle>
                                            <ValidationSettings Display="Dynamic" ValidationGroup="infoTecGrupo">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxComboBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Nro. Conselho" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="tbxNroConselho" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Width="170px">
                                            <ValidationSettings Display="Dynamic" ValidationGroup="infoTecGrupo">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        &nbsp;
                                        <dx:ASPxHiddenField ID="hfIdPessoa" runat="server">
                                        </dx:ASPxHiddenField>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <table>
                                            <tr>
                                                <td>
                                                    <dx:ASPxButton ID="btSalvarTecnico" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                        Text="Salvar" OnClick="btSalvarTecnico_Click" Width="100px" ValidationGroup="infoTecGrupo">
                                                        <ClientSideEvents Click="function(s,e){if(ASPxClientEdit.ValidateGroup('infoTecGrupo')) loading.Show();}" />
                                                    </dx:ASPxButton>
                                                </td>
                                                <td>
                                                    <dx:ASPxButton ID="btCancelar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                        Text="Cancelar" Width="100px" AutoPostBack="False" UseSubmitBehavior="False">
                                                        <ClientSideEvents Click="function(s,e){popupInfoTecnico.Hide();}" />
                                                    </dx:ASPxButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
</asp:Content>
