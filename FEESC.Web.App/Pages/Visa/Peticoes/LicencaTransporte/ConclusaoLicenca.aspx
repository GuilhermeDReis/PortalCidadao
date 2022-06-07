<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Visa/Peticoes/LicencaTransporte/LicencaTransporte.master" AutoEventWireup="true" CodeBehind="ConclusaoLicenca.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte.ConclusaoLicenca" %>

<%@ MasterType VirtualPath="~/Pages/Visa/Peticoes/LicencaTransporte/LicencaTransporte.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Finalização" Font-Size="Large"
        ForeColor="#0066FF">
    </dx:ASPxLabel>
    <br />
    <br />
    <dx:ASPxLabel ID="ASPxLabelInfoFinal" runat="server" Text="Ao clicar em Concluir o sistema irá criar um processo de licença de transporte com os seguintes dados:">
    </dx:ASPxLabel>
    <br />
    <br />
    <dx:ASPxLabel ID="lbTipoProcesso" runat="server" Text="Tipo do processo:" Font-Bold="True">
    </dx:ASPxLabel>
    <br />
    <br />
    <dx:ASPxGridView ID="gvAtividades" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" OnCustomUnboundColumnData="gvAtividades_CustomUnboundColumnData"
        Width="100%">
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
        <SettingsText Title="Atividades" />
        <Columns>
            <dx:GridViewDataTextColumn Caption="Ato" FieldName="[Ato]" Name="Ato" UnboundType="String"
                VisibleIndex="0">
            </dx:GridViewDataTextColumn>
        </Columns>
        <StylesPager>
            <PageNumber ForeColor="#3E4846">
            </PageNumber>
            <Summary ForeColor="#1E395B">
            </Summary>
        </StylesPager>
        <Settings ShowColumnHeaders="False" ShowTitlePanel="True" />
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
    </dx:ASPxGridView>
    <br />
    <dx:ASPxGridView ID="gvTecnicos" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" Width="100%" Visible="False">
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
        <SettingsText Title="Técnicos Responsáveis" />
        <Columns>
            <dx:GridViewDataTextColumn Caption="Técnico" FieldName="ResponsavelTecnico.Pessoa.Nome"
                VisibleIndex="0">
            </dx:GridViewDataTextColumn>
        </Columns>
        <StylesPager>
            <PageNumber ForeColor="#3E4846">
            </PageNumber>
            <Summary ForeColor="#1E395B">
            </Summary>
        </StylesPager>
        <Settings ShowColumnHeaders="False" ShowTitlePanel="True" />
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
    </dx:ASPxGridView>
    <br />
    <dx:ASPxGridView ID="gvTecnicosBaixaInc" runat="server" 
        AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" Width="100%" Visible="False">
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
        <SettingsText Title="Técnicos a serem baixados" />
        <Columns>
            <dx:GridViewDataTextColumn Caption="Técnico" FieldName="ResponsavelTecnico.Pessoa.Nome"
                VisibleIndex="0">
            </dx:GridViewDataTextColumn>
        </Columns>
        <StylesPager>
            <PageNumber ForeColor="#3E4846">
            </PageNumber>
            <Summary ForeColor="#1E395B">
            </Summary>
        </StylesPager>
        <Settings ShowColumnHeaders="False" ShowTitlePanel="True" />
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
    </dx:ASPxGridView>
    <br />
    <dx:ASPxGridView ID="gvDocumentos" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" Width="100%">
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
        <SettingsText Title="Documentos que devem ser anexados ao processo" />
        <Columns>
            <dx:GridViewDataTextColumn Caption="Documentos" FieldName="Descricao" VisibleIndex="0">
            </dx:GridViewDataTextColumn>
        </Columns>
        <StylesPager>
            <PageNumber ForeColor="#3E4846">
            </PageNumber>
            <Summary ForeColor="#1E395B">
            </Summary>
        </StylesPager>
        <Settings ShowColumnHeaders="False" ShowTitlePanel="True" />
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
    </dx:ASPxGridView>
    <br />
    <div style="text-align: center;">
        <dx:ASPxGridView ID="gvTaxas" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Width="200px">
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
            <TotalSummary>
                <dx:ASPxSummaryItem DisplayFormat="{0:C}" FieldName="Valor" ShowInColumn="Valor"
                    SummaryType="Sum" />
                <dx:ASPxSummaryItem DisplayFormat="Total" FieldName="Valor" ShowInColumn="Descrição"
                    SummaryType="Count" />
            </TotalSummary>
            <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanelOnStatusBar>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </Images>
            <SettingsText Title="Valor da Licença" />
            <Columns>
                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="0"
                    Width="100px">
                    <CellStyle HorizontalAlign="Right">
                    </CellStyle>
                    <FooterCellStyle ForeColor="Red" HorizontalAlign="Right">
                    </FooterCellStyle>
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Valor" FieldName="Valor" VisibleIndex="1" Width="100px">
                    <PropertiesTextEdit DisplayFormatString="{0:C}">
                    </PropertiesTextEdit>
                    <CellStyle HorizontalAlign="Right">
                    </CellStyle>
                    <FooterCellStyle ForeColor="Red">
                    </FooterCellStyle>
                </dx:GridViewDataTextColumn>
            </Columns>
            <StylesPager>
                <PageNumber ForeColor="#3E4846">
                </PageNumber>
                <Summary ForeColor="#1E395B">
                </Summary>
            </StylesPager>
            <Settings ShowColumnHeaders="False" ShowFooter="True" ShowTitlePanel="True" />
            <StylesEditors ButtonEditCellSpacing="0">
                <ProgressBar Height="21px">
                </ProgressBar>
            </StylesEditors>
        </dx:ASPxGridView>
        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="* Valor nominal, multa e juros serão calculados no momento da impressão, caso existam.">
        </dx:ASPxLabel>
    </div>
    <br />
    <dx:ASPxCheckBox ID="cbRequererIsencao" runat="server" CheckState="Unchecked" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" Font-Bold="True" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Text="Requerer isenção" ClientInstanceName="cbRequerer">
        <ClientSideEvents CheckedChanged="function(s, e) {
	if (s.GetChecked())
		popupRequererIsencao.Show();
}" />
    </dx:ASPxCheckBox>
    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Após requerer isenção o processo será analisado e sendo DEFERIDO os lançamentos serão cancelados."
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
    </dx:ASPxLabel>
    <br />
    <br />
        <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" HeaderText="E-mails para notificações do processo" Theme="Office2010Blue" View="GroupBox" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <div style="float: left">
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="E-mail do requerente:" Theme="Office2010Blue" Width="135px" />
                </div>
                <div style="display: inline-block; margin-left: 8px; padding-bottom: 8px;">
                    <dx:ASPxTextBox ID="tbxEmailRequerente" runat="server" Width="250px" Theme="Office2010Blue">
                    </dx:ASPxTextBox>
                </div>
                <br />
                <div style="float: left">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="* E-mail do solicitante:" Theme="Office2010Blue" Width="135px" />
                </div>
                <div style="display: inline-block; margin-left: 8px;">
                    <dx:ASPxTextBox ID="tbxEmailSolicitante" runat="server" Width="250px" Theme="Office2010Blue">
                        <ValidationSettings ValidationGroup="grupoEmail">
                            <RequiredField IsRequired="true" />
                        </ValidationSettings>
                    </dx:ASPxTextBox>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxHyperLink ID="ASPxHyperLink3" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        NavigateUrl="http://get.adobe.com/br/reader/" runat="server" Text="É necessário ter o Adobe Reader instalado em sua máquina. Caso não possua clique aqui."
        CssPostfix="Office2010Blue" Target="_blank">
    </dx:ASPxHyperLink>
    <br />
    <br />
    <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Ao concluir você será direcionado para imprimir o resumo do processo e as taxas."
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        Font-Bold="True" Font-Size="Small" ForeColor="#3366FF">
    </dx:ASPxLabel>
    <br />
    <br />
    <div style="text-align: center;">
        <table>
            <tr>
                <td>
                    <dx:ASPxButton ID="btAnterior" runat="server" Text="Anterior" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        ClientInstanceName="btnAnterior" OnClick="btAnterior_Click">
                        <ClientSideEvents Click="function(s, e) {
	loading.Show();
}" />
                    </dx:ASPxButton>
                </td>
                <td>
                    &nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                <td>
                    <dx:ASPxButton ID="btConcluir" runat="server" Text="Concluir" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" ValidationGroup="grupoEmail"
                        ClientInstanceName="btConcluir" OnClick="btConcluir_Click">
                        <ClientSideEvents Click="function(s, e) {
	/*btConcluir.SetEnabled(false);
	btnAnterior.SetEnabled(false);
	cbRequerer.SetEnabled(false);*/
    if (ASPxClientEdit.ValidateGroup('grupoEmail')) {
        loading.Show();
    }
}" />
                    </dx:ASPxButton>
                </td>
            </tr>
        </table>
    </div>
    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" 
        ClientInstanceName="loading" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" HorizontalAlign="Center" ImageSpacing="5px" 
        Modal="True" Text="Carregando..." VerticalAlign="Middle">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
    <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        ClientInstanceName="popupRequererIsencao" EncodeHtml="False" HeaderText="Termo de Aceite"
        MaxHeight="400px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        RenderMode="Lightweight" ScrollBars="Auto" ShowPageScrollbarWhenModal="True"
        Width="600px" CloseAction="None">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxLabel ID="lbIsencao" runat="server" EncodeHtml="False">
                </dx:ASPxLabel>
                <br />
                <br />
                <div style="text-align: center;">
                    <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Aceito" Font-Bold="True" Font-Size="Small"
                        Cursor="pointer">
                        <ClientSideEvents Click="function(s,e){ popupRequererIsencao.Hide(); cbRequerer.SetText('Requerer isenção (Termos aceitos)'); }" />
                    </dx:ASPxHyperLink>
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <dx:ASPxHyperLink ID="ASPxHyperLink2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Não aceito" Font-Bold="True" Font-Size="Small"
                        Cursor="pointer">
                        <ClientSideEvents Click="function(s, e) {	cbRequerer.SetChecked(false);	popupRequererIsencao.Hide(); }" />
                    </dx:ASPxHyperLink>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
</asp:Content>
