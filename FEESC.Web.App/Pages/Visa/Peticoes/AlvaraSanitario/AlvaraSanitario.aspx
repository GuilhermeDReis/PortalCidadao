<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AlvaraSanitario.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.AlvaraSanitario" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../../../UserControl/Generico/Display/UcAlerta.ascx" TagName="UcAlerta" TagPrefix="uc1" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%--<%@ Register Src="~/Pages/Visa/UserControls/UcLogProcesso.ascx" TagPrefix="uc2" TagName="UcLogProcesso" %>--%>
<%@ Register Src="~/Pages/Visa/UserControls/UserControlHistoricoEnvioEmail.ascx" TagPrefix="uc3" TagName="UserControlHistoricoEnvioEmail" %>
<%@ Register Src="~/Pages/Visa/Peticoes/AlvaraSanitario/UserControls/AndamentoProcessoVisa.ascx" TagPrefix="uc1" TagName="AndamentoProcessoVisa" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <link rel="Stylesheet" type="text/css" href="../../../App_Themes/Padrao/css_reset.css" />
    <script type="text/javascript">
        function OnPCInit() {
            AdjustPCSize();
        }
        function AdjustPCSize() {
            popupHistProc.UpdatePosition();
        }



        function HistProc(idProc) {
            gvHistProc.PerformCallback(idProc);
            popupHistProc.Show();
        }

        function VisualizarAndamentosDoProcessoNaVisa(idProcesso) {
            cbpProcVisa.PerformCallback(idProcesso);
        }
    </script>
    <style type="text/css">
        p {
            font-family: Arial;
            font-size: 12px;
        }

        #info-text {
            padding-top: 15px;
            padding-bottom: 15px;
        }

        .comandos li {
            /*float: left;
            padding-right: 10px;
            padding-top: 2px;*/
        }

        .comandos2 a {
            /*font-family: Arial;
            font-size: 12px;
            color: Navy;*/
        }

        .comandos2 {
            /*padding-left: 10px;*/
        }

        .grid-texto {
            font-family: Arial;
            font-size: 12px;
        }

        .grid-titulo {
            /*font-family: Arial;
            font-size: 12px;
            font-weight: bold;*/
        }

        #lista-licencas a {
            /*font-weight: normal;*/
        }

        #info-text0 {
            padding-top: 15px;
            padding-bottom: 15px;
        }

        #info-text1 {
            padding-top: 15px;
            padding-bottom: 15px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    
    <%--BANNER COLOCADO REFERENTE AO CHAMADO 1478
    PARA MOSTRAR QUANDO CLICAR NO LOGIN ALVARA SANITARIO, PRECISA COLOCAR UM PARAMETRO NA URL DA PAGINA
    QUE FICA NO XML(manu_portal.xml). exemplo: "AlvaraSanitario.aspx?loginAlvara=1".
    Para nao exibir o banner é só retirar o parametro da URL.--%>

     <dx:ASPxPopupControl ID="popupAviso" ClientInstanceName="popupAviso" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton"
        AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Aviso" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="650px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {	
                                                    //popupAviso.Hide();
                                                }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <%--<dx:ASPxImage ID="ASPxImage1" runat="server" ImageUrl="~/Images/AVISO_VISA_DEZ17.png" ShowLoadingImage="True">
                </dx:ASPxImage>--%>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <div style="padding-left: 220px; padding-right: 15px;">
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Size="Large" ForeColor="#0066FF"
            Text="Alvarás Sanitários Atuais">
        </dx:ASPxLabel>
        <div id="info-text" class="grid-texto">
            Abaixo são listados seus alvarás sanitários atuais. Fique atento a data de vencimento
            do alvará. É permitida a solicitação de revalidação do alvará<span style="color: rgb(34, 34, 34); font-family: arial, sans-serif; font-size: 12.8000001907349px; font-style: normal; font-variant: normal; font-weight: normal; letter-spacing: normal; line-height: normal; orphans: auto; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 1; word-spacing: 0px; -webkit-text-stroke-width: 0px; display: inline !important; float: none; background-color: rgb(255, 255, 255);">&nbsp;com até 60(sessenta) dias de antecedência</span>, dependendo das atividades desenvolvidas. O alvará não tem
            validade após o vencimento.
            <br />
            <br />
            Em caso de problemas com o alvará, entre em contato com a Vigilância Sanitária através
            do telefone (47) 3381-6230.
            <br />
            <br />
            Para peticionar um novo alvará inicial,
            <dx:ASPxHyperLink ID="linkAlvaraInicial" runat="server" NavigateUrl="ProcAlvaraInicial.aspx"
                
                Text="clique aqui" Font-Size="Small" />
            <br />
            <br />
            <%--Para adicionar um alvará já existente válido,--%>
            Para adicionar um processo que não aparece na relação,
            <dx:ASPxHyperLink ID="linkSelecaoAlvara" runat="server" NavigateUrl="AlvaraSanitarioSelecao.aspx?mostrarTodos=true"
                Text="clique aqui" Font-Size="Small" />
        </div>
        <div>
            <dx:ASPxGridView Width="100%" ID="gvAlvara" runat="server" AutoGenerateColumns="False"
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                KeyFieldName="Id" OnCustomUnboundColumnData="gvAlvara_CustomUnboundColumnData" OnCustomCallback="gvAlvara_CustomCallback" OnHtmlDataCellPrepared="gvAlvara_HtmlDataCellPrepared" ClientInstanceName="gvAlvara">
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <ClientSideEvents DetailRowExpanding="function(s, e) {
	hfId.Set('visibleIndex', e.visibleIndex);
	hfId.Set('idAlvara', s.GetRowKey(e.visibleIndex));
}" />
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Número do alvará" FieldName="NroAlvaraAno" VisibleIndex="1" Visible="False">
                        <CellStyle HorizontalAlign="Right">
                        </CellStyle>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Tipo" FieldName="Tipo" UnboundType="String" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataDateColumn Caption="Data de Emissão" FieldName="DataEmissao" VisibleIndex="3">
                        <PropertiesDateEdit DisplayFormatString="{0:dd/MM/yyyy}">
                        </PropertiesDateEdit>
                        <CellStyle HorizontalAlign="Center">
                        </CellStyle>
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataDateColumn Caption="Data de Validade" FieldName="DataValidade" VisibleIndex="4">
                        <PropertiesDateEdit DisplayFormatString="{0:dd/MM/yyyy}">
                        </PropertiesDateEdit>
                        <CellStyle HorizontalAlign="Center">
                        </CellStyle>
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="NumeroProcesso" UnboundType="String"
                        VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" Name="Situacao"
                        UnboundType="String" VisibleIndex="6">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="DataPeticao" SortIndex="0" SortOrder="Descending" Visible="False" VisibleIndex="7">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Processo.Id" Visible="False" VisibleIndex="8">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
                <SettingsPager Mode="ShowAllRecords" />
                <SettingsDetail ShowDetailRow="True" />
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanelOnStatusBar>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </Images>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </ImagesFilterControl>
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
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
                <Templates>
                    <DetailRow>
                        <uc1:UcAlerta ID="UcAlerta" runat="server" />
                        <br />
                        <span class="grid-texto">Endereço do alvará:
                            <dx:ASPxLabel ID="labelEndereco" runat="server" Text="" Font-Bold="False">
                            </dx:ASPxLabel>
                        </span>
                        <br />
                        <br />
                        <span class="grid-texto">Este alvará autoriza a execução das seguintes atividades:<br />
                        </span>
                        <dx:ASPxGridView ID="ASPxGridView2" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" KeyFieldName="Id" OnBeforePerformDataSelect="ASPxGridView2_BeforePerformDataSelect"
                            Width="100%">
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
                                <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" VisibleIndex="0">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                            <SettingsPager Mode="ShowAllRecords" />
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
                        <span class="grid-titulo">Ações disponíveis para este alvará:</span>
                        <ul class="comandos2">
                            <li>
                                <dx:ASPxHyperLink ID="lkRevalidar" runat="server" Text="Revalidar" DisabledStyle-Font-Underline="false"
                                    DisabledStyle-ForeColor="#BBBBBB" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" OnDataBound="lkRevalidar_DataBound">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkBaixar" runat="server" Text="Baixar" DisabledStyle-Font-Underline="false"
                                    DisabledStyle-ForeColor="#BBBBBB" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkEnviar" runat="server" Text="Enviar Arquivos"
                                    DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" OnInit="lkEnviar_Init">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkSegundaVia" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" Text="Solicitar Segunda Via">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkAddAtiv" runat="server" ClientInstanceName="lkAddAtiv" OnInit="lkAddAtiv_Init" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" Text="Adicionar atividade">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxButton ID="ASPxButton1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" OnClick="ASPxButton1_Click" RenderMode="Link" Text="Imprimir Resumo" Theme="Office2010Blue">
                                </dx:ASPxButton>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkImpFormPet" runat="server" Text="Imprimir Formulário de Petição" DisabledStyle-Font-Underline="false"
                                    DisabledStyle-ForeColor="#BBBBBB" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkIncTecnico" runat="server" DisabledStyle-Font-Underline="false"
                                    DisabledStyle-ForeColor="#BBBBBB" Text="Inclusão de Responsável Técnico" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkBaixarTecnico" runat="server" Text="Baixar Responsável Técnico"
                                    DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkRespTec" runat="server" Text="Visualizar Responsáveis Técnicos"
                                    DisabledStyle-Font-Underline="false" Cursor="hand" DisabledStyle-ForeColor="#BBBBBB" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                    <ClientSideEvents Click="function(s, e) {
    gvRespTecsAlvara.PerformCallback();
	popupRespTecsAlv.Show();
}"></ClientSideEvents>

                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkVisualizarIncTec" runat="server" Text="Visualizar Inclusões de Responsáveis Técnicos"
                                    DisabledStyle-Font-Underline="false" Cursor="hand" DisabledStyle-ForeColor="#BBBBBB" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <li>
                                <dx:ASPxHyperLink ID="lkVisualizarBaixaTec" runat="server" Text="Visualizar Baixas de Responsáveis Técnicos"
                                    DisabledStyle-Font-Underline="false" Cursor="hand" DisabledStyle-ForeColor="#BBBBBB" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                            </li>
                            <%--LINK RETIRADO DE ACORDO COM O CHAMADO 885--%>
                            <%--<li>
                                <dx:ASPxHyperLink ID="lkVisualizarBaixaTec0" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" Text="Visualizar Histórico do Processo" OnLoad="lkVisualizarBaixaTec0_Load" NavigateUrl="#">
                                    <ClientSideEvents Click="function(s, e) {

}" />
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                                <dx:ASPxCallback ID="cbImpResumo" runat="server" ClientInstanceName="cbImpResumo" OnCallback="cbImpResumo_Callback">
                                </dx:ASPxCallback>
                            </li>--%>
                            <li>
                                <dx:ASPxButton ID="btVisualizarAndamento" runat="server" Text="Visualizar andamento do processo na VISA" RenderMode="Link" AutoPostBack="false">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 MostrarFLoadingPanel();
                                                                 gvAlvara.GetRowValues(hfId.Get('visibleIndex'), 'Processo.Id', VisualizarAndamentosDoProcessoNaVisa);
                                                             }" />
                                </dx:ASPxButton>
                            </li>
                            <li>
                                <dx:ASPxButton ID="btEmailsDoProcesso" runat="server" Text="Histórico de envio de e-mail" AutoPostBack="false" RenderMode="Link">
                                    <ClientSideEvents Click="function(s, e) { MostrarFLoadingPanel(); gvAlvara.GetRowValues(hfId.Get('visibleIndex'), 'Processo.Id', AbrirHistoricoDeEnvioDeEmailPorIdProcesso); }" />
                                </dx:ASPxButton>
                            </li>
                        </ul>
                    </DetailRow>
                    <EmptyDataRow>
                        <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" Font-Bold="True" NavigateUrl="ProcAlvaraInicial.aspx"
                            Text="Nenhum alvará encontrado. Clique aqui para peticionar um novo alvará."
                            Font-Size="Small" />
                    </EmptyDataRow>
                </Templates>
            </dx:ASPxGridView>
            <dx:ASPxHiddenField ID="hfId" runat="server" ClientInstanceName="hfId">
            </dx:ASPxHiddenField>
            <br />
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Size="Large" ForeColor="#0066FF"
                Text="Processos de baixa/inclusão de responsabilidade técnica">
            </dx:ASPxLabel>
            <br />
            <div id="info-text0" class="grid-texto">
                Abaixo estão listados todos os processos pendentes de inclusão e baixa de responsabilidade técnica:
            </div>
            <br />
            <dx:ASPxGridView ID="gvResp" runat="server" Theme="Office2010Blue" Width="100%" AutoGenerateColumns="False" OnCustomUnboundColumnData="gvResp_CustomUnboundColumnData" DataSourceID="sqlRespTec" KeyFieldName="ID_PROCESSO" OnCustomButtonCallback="gvResp_CustomButtonCallback" OnHtmlDataCellPrepared="gvResp_HtmlDataCellPrepared" ClientInstanceName="gvResp">
                <Columns>
                    <dx:GridViewDataTextColumn Caption="ID" FieldName="ID" Visible="False" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Alvará" FieldName="NrAlv" UnboundType="String" VisibleIndex="1" Width="100px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo" UnboundType="String" VisibleIndex="2" Width="100px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" UnboundType="String" VisibleIndex="4">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ID_BAIXA" Visible="False" VisibleIndex="7">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ID_INC" Visible="False" VisibleIndex="8">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ID_ALVARA" Visible="False" VisibleIndex="9">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ID_PROCESSO" Visible="False" VisibleIndex="10">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewCommandColumn Caption="Ações" VisibleIndex="5" Width="120px" Visible="False">
                        <CustomButtons>
                            <dx:GridViewCommandColumnCustomButton ID="enviaArquivo" Text="Enviar Arquivos">
                            </dx:GridViewCommandColumnCustomButton>
                        </CustomButtons>
                    </dx:GridViewCommandColumn>
                    <dx:GridViewDataTextColumn Caption="Tipo do processo" FieldName="TP_PROC" VisibleIndex="3">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsBehavior ColumnResizeMode="NextColumn" />
                <SettingsText Title="Processos de responsáveis técnicos em aberto" />
                <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                <Templates>
                    <DetailRow>
                        <dx:ASPxGridView ID="gvResponsaveis" runat="server" AutoGenerateColumns="False" EnableTheming="True" Theme="Office2010Blue" Width="100%" OnLoad="gvResponsaveis_Load" OnCustomUnboundColumnData="gvResponsaveis_CustomUnboundColumnData">
                            <Columns>
                                <dx:GridViewDataTextColumn Caption="Id" FieldName="ResponsavelTecnico.Id" Visible="False" VisibleIndex="0" Width="120px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Nome" FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Conselho" FieldName="Conselho" UnboundType="String" VisibleIndex="2" Width="120px">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                            <SettingsBehavior ColumnResizeMode="NextColumn" />
                        </dx:ASPxGridView>
                        <span class="grid-titulo">
                            <br />
                            Ações disponíveis para este processo:<br />
                        </span>
                        <dx:ASPxHyperLink ID="lkEnviarArq" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" OnInit="lkEnviarArq_Init" Text="Enviar Arquivos">
                            <DisabledStyle Font-Underline="False">
                            </DisabledStyle>
                        </dx:ASPxHyperLink>
                        <br />
                        <dx:ASPxHyperLink ID="lkImpFormPet" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" OnLoad="lkImpFormPet_Load" Text="Imprimir Formulário de Petição">
                            <DisabledStyle Font-Underline="False">
                            </DisabledStyle>
                        </dx:ASPxHyperLink>
                        <br />
                        <dx:ASPxHyperLink ID="lkVisualizaHist" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" Text="Visualizar Histórico do Processo" NavigateUrl="#" OnLoad="lkVisualizaHist_Load">
                            <DisabledStyle Font-Underline="False">
                            </DisabledStyle>
                        </dx:ASPxHyperLink>
                        <br />
                    </DetailRow>
                </Templates>
            </dx:ASPxGridView>
            <cc1:FSqlDataSource ID="sqlRespTec" runat="server">
            </cc1:FSqlDataSource>
            <br />
            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Font-Size="Large" ForeColor="#0066FF"
                Text="Processos de inclusão de atividade">
            </dx:ASPxLabel>
            <div id="info-text1" class="grid-texto">
                Abaixo estão listados todos os processos pendentes de inclusão de atividade:
            </div>
            <dx:ASPxGridView ID="gvInclusoes" runat="server" Theme="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvInclusoes" DataSourceID="odsInclusao" KeyFieldName="Id" OnCustomUnboundColumnData="gvInclusoes_CustomUnboundColumnData">
                <ClientSideEvents DetailRowExpanding="function(s, e) {
	hfId.Set('indexInc', e.visibleIndex);
}" />
                <Columns>
                    <dx:GridViewDataDateColumn Caption="Data de petição" FieldName="DataPeticao" VisibleIndex="2">
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataDateColumn FieldName="DataEmissao" Visible="False" VisibleIndex="4">
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataCheckColumn FieldName="Ativo" Visible="False" VisibleIndex="5">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="6">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="SituacaoTxt" UnboundType="String" VisibleIndex="3">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="NumeroProcesso" UnboundType="String" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Processo de origem" FieldName="OrigemProcesso" UnboundType="String" VisibleIndex="1">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Processo.Id" Visible="False" VisibleIndex="7">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                <Templates>
                    <DetailRow>
                        <dx:ASPxGridView ID="gvIncAtos" runat="server" AutoGenerateColumns="False" DataSourceID="odsIncAtos" EnableTheming="True" OnLoad="gvIncAtos_Load" Theme="Office2010Blue" Width="100%">
                            <Columns>
                                <dx:GridViewDataTextColumn FieldName="Quantidade" VisibleIndex="2" Width="50px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="3">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" VisibleIndex="0" Width="65px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                        </dx:ASPxGridView>
                        <span class="grid-titulo">
                            <br />
                            Ações disponíveis para este processo:<br />
                        </span>
                        <dx:ASPxHyperLink ID="lkEnviarArqInc" runat="server" ClientInstanceName="lkEnviarArqInc" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" OnInit="lkEnviarArqInc_Init" Text="Enviar Arquivos">
                            <DisabledStyle Font-Underline="False">
                            </DisabledStyle>
                        </dx:ASPxHyperLink>
                        <br />
                        <dx:ASPxHyperLink ID="lkImpFormPetIncAtiv" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" OnLoad="lkImpFormPetIncAtiv_Load" Text="Imprimir Formulário de Petição" ClientInstanceName="lkImpFormPetIncAtiv">
                            <DisabledStyle Font-Underline="False">
                            </DisabledStyle>
                        </dx:ASPxHyperLink>
                        <br />
                        <dx:ASPxHyperLink ID="lkVisualizaHistInc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" NavigateUrl="#" Text="Visualizar Histórico do Processo">
                            <DisabledStyle Font-Underline="False">
                            </DisabledStyle>
                        </dx:ASPxHyperLink>
                    </DetailRow>
                </Templates>
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsInclusao" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAlvaraInclusaoAtividadeCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsInclusao_Selecting" SelectMethod="RetornaInclusoesPendentesPorPessoa" TypeName="FEESC.Model.BLL.Visa.VsAlvaraInclusaoAtividadeBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idPessoa" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <asp:ObjectDataSource ID="odsIncAtos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAlvaraInclusaoAtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsIncAtos_Selecting" SelectMethod="RetornaItensPorInclusaoAtividade" TypeName="FEESC.Model.BLL.Visa.VsAlvaraInclusaoAtoBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idInclusao" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <br />
            <br />
            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Font-Size="Large" ForeColor="#0066FF"
                Text="Processos de segundas vias">
            </dx:ASPxLabel>
            <br />
            <br />
            <div id="info-text2" class="grid-texto">
                Abaixo estão listados todos os processos solicitados de segunda via:
            </div>
            <br />
            <dx:ASPxGridView ID="ASPxGridView3" runat="server" AutoGenerateColumns="False" DataSourceID="odsSegundaVias" EnableTheming="True" Theme="Office2010Blue" Width="100%">
                <Columns>
                    <dx:GridViewDataDateColumn Caption="Data de petição" FieldName="DataPeticao" VisibleIndex="4" Width="60px">
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataDateColumn Caption="Data de emissão" FieldName="DataEmissao" VisibleIndex="2" Width="60px">
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Processo" VisibleIndex="1">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ProcessoOriginal" VisibleIndex="3">
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsSegundaVias" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsSolicitacaoSegundaViaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsSegundaVias_Selecting" SelectMethod="RetornaListaPorIdPessoa" TypeName="FEESC.Model.BLL.Visa.VsSolicitacaoSegundaViaBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idPessoa" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <br />
        </div>
        <dx:ASPxPopupControl ID="popupHistProc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="1100px" ClientInstanceName="popupHistProc" HeaderText="Histórico do Processo"
            Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="Office2010Blue" ShowPageScrollbarWhenModal="True">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ClientSideEvents Shown="function(s, e) {
                	OnPCInit();

}"></ClientSideEvents>

            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server">
                    <dx:ASPxGridView runat="server" ClientInstanceName="gvHistProc" KeyFieldName="SEQUENCIA" AutoGenerateColumns="False" DataSourceID="FSqlDataSource1" Theme="Office2010Blue" Width="100%" EnableTheming="True" ID="gvHistProc" OnCustomCallback="gvHistProc_CustomCallback" SettingsBehavior-ColumnResizeMode="NextColumn">
                        <ClientSideEvents EndCallback="function(s, e) {
	  popupHistProc.UpdatePosition();}"></ClientSideEvents>

                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="ID_PROCESSO" Visible="False" VisibleIndex="0"></dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="DESPACHO" Caption="Observa&#231;&#227;o" VisibleIndex="2" Visible="False"></dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="SEQUENCIA" ShowInCustomizationForm="False" VisibleIndex="3" Caption="Sequência"></dx:GridViewDataTextColumn>
                            <dx:GridViewDataDateColumn FieldName="DATA" Caption="Data" VisibleIndex="4">
                                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy"></PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataTextColumn Caption="Departamento de origem" FieldName="NOME_DEPARTAMENTO_ORIGEM" VisibleIndex="5">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Departamento de destino" FieldName="NOME_DEPARTAMENTO_DESTINO" VisibleIndex="6">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Situação" FieldName="SITUACAO" VisibleIndex="7">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Prazo" FieldName="PRAZO" VisibleIndex="10">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Despacho" FieldName="DESPACHO" VisibleIndex="13">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Horário" FieldName="HORARIO" VisibleIndex="16">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataDateColumn Caption="Data de recebimento" FieldName="DATA_RECEBIMENTO" VisibleIndex="9">
                                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataDateColumn Caption="Final do prazo" FieldName="FINAL_PRAZO" VisibleIndex="12">
                                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataDateColumn Caption="Data de Encerramento" FieldName="ENCERRAMENTO" VisibleIndex="15">
                                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <%--                            <dx:GridViewDataTextColumn Caption="Data de suspenção" FieldName="DATA_SUSPENCAO" VisibleIndex="17">
                            </dx:GridViewDataTextColumn>--%>
                        </Columns>
                        <SettingsBehavior ColumnResizeMode="NextColumn"></SettingsBehavior>
                    </dx:ASPxGridView>
                    <cc1:FSqlDataSource ID="FSqlDataSource1" runat="server" NomeConexao="Aquarium" ProviderName="System.Data.OracleClient">
                    </cc1:FSqlDataSource>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupIncTec" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="600px" ClientInstanceName="popupIncTec" HeaderText="Inclusões de Responsáveis Técnicos"
            Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                    <dx:ASPxGridView ID="gvAlvaraSanitarioIncRt" runat="server" AutoGenerateColumns="False"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Width="100%" ClientInstanceName="gvAlvaraSanitarioIncRt" KeyFieldName="Id"
                        OnCustomCallback="gvAlvaraSanitarioIncRt_CustomCallback"
                        OnDetailRowExpandedChanged="gvAlvaraSanitarioIncRt_DetailRowExpandedChanged"
                        OnCustomButtonCallback="gvAlvaraSanitarioIncRt_CustomButtonCallback">
                        <Columns>
                            <dx:GridViewDataDateColumn Caption="Data Petição" FieldName="DataPeticao"
                                VisibleIndex="0">
                                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="4">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao"
                                VisibleIndex="1" Width="80px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn Caption="Arquivos" VisibleIndex="2" Width="40px" ShowClearFilterButton="True">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton ID="enviarInc" Text="Enviar arquivos">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo"
                                Visible="False" VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                        </Columns>
                        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                        <Styles CssPostfix="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"></Styles>
                        <Templates>
                            <DetailRow>
                                <dx:ASPxGridView ID="gridResponsavelTecnico" runat="server"
                                    AutoGenerateColumns="False"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue"
                                    Width="100%">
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
                                        <dx:GridViewDataTextColumn Caption="Responsável Técnico"
                                            FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="0">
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
                                <dx:ASPxHyperLink ID="lkImpFormPetInc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" Text="Imprimir Formulário de Petição">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                                <br />
                            </DetailRow>
                        </Templates>
                    </dx:ASPxGridView>
                    <br />
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupBaixaTec" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Baixas de Responsáveis Técnicos"
            Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="600px"
            ClientInstanceName="popupBaixaTec">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl2" runat="server">
                    <dx:ASPxGridView ID="gvAlvaraSanitarioBaixaRt" runat="server" AutoGenerateColumns="False"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Width="100%" ClientInstanceName="gvAlvaraSanitarioBaixaRt" KeyFieldName="Id"
                        OnCustomCallback="gvAlvaraSanitarioBaixaRt_CustomCallback"
                        OnDetailRowExpandedChanged="gvAlvaraSanitarioBaixaRt_DetailRowExpandedChanged"
                        OnCustomButtonCallback="gvAlvaraSanitarioBaixaRt_CustomButtonCallback">
                        <Columns>
                            <dx:GridViewDataDateColumn Caption="Data Petição" FieldName="DataPeticao"
                                VisibleIndex="0">
                                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao"
                                VisibleIndex="1" Width="80px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn Caption="Arquivos" VisibleIndex="2" Width="40px" ShowClearFilterButton="True">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton ID="enviarBaixa" Text="Enviar arquivos">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo"
                                Visible="False" VisibleIndex="4">
                            </dx:GridViewDataTextColumn>
                        </Columns>
                        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                        <Styles CssPostfix="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"></Styles>
                        <Templates>
                            <DetailRow>
                                <dx:ASPxGridView ID="gridResponsavelTecnicoBaixa" runat="server"
                                    AutoGenerateColumns="False"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue"
                                    Width="100%">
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
                                        <dx:GridViewDataTextColumn Caption="Responsável Técnico"
                                            FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="0">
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
                                <dx:ASPxHyperLink ID="lkImpFormPetBaixa" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DisabledStyle-Font-Underline="false" DisabledStyle-ForeColor="#BBBBBB" Text="Imprimir Formulário de Petição">
                                    <DisabledStyle Font-Underline="False">
                                    </DisabledStyle>
                                </dx:ASPxHyperLink>
                                <br />
                            </DetailRow>
                        </Templates>
                    </dx:ASPxGridView>

                    <br />

                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupRespTecsAlv" ClientInstanceName="popupRespTecsAlv" runat="server" HeaderText="Responsáveis técnicos" Theme="Office2010Blue" Width="600px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxGridView ID="gvRespTecsAlvara" ClientInstanceName="gvRespTecsAlvara" runat="server" AutoGenerateColumns="False" DataSourceID="odsRespTecAlv" EnableTheming="True" Theme="Office2010Blue" Width="100%" OnRowDeleting="gvRespTecsAlvara_RowDeleting" OnRowInserting="gvRespTecsAlvara_RowInserting" OnRowUpdating="gvRespTecsAlvara_RowUpdating">
                        <Columns>
                            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowInCustomizationForm="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="50px">
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1"></dx:GridViewDataTextColumn>
                            <dx:GridViewDataComboBoxColumn Caption="Nome" FieldName="ResponsavelTecnico.Id" VisibleIndex="2">
                                <PropertiesComboBox DataSourceID="odsRespTecs" TextField="Pessoa.Nome" ValueField="Id" CallbackPageSize="20" EnableCallbackMode="True">
                                    <ValidationSettings Display="Dynamic">
                                        <RequiredField IsRequired="true" />
                                    </ValidationSettings>
                                </PropertiesComboBox>
                            </dx:GridViewDataComboBoxColumn>
                            <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="3" Width="100px">
                                <EditFormSettings Visible="False" />
                            </dx:GridViewDataTextColumn>
                        </Columns>
                    </dx:ASPxGridView>
                    <asp:ObjectDataSource ID="odsRespTecs" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.ResponsavelTecnicoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.ResponsavelTecnicoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                    <asp:ObjectDataSource ID="odsRespTecAlv" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AlvaraSanitarioTecnicoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaTecnicosPorAlvara" TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioTecnicoBLL" UpdateMethod="Update" OnSelecting="odsRespTecAlv_Selecting">
                        <SelectParameters>
                            <asp:Parameter Name="idAlvara" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <%--<dx:ASPxPopupControl ID="popupAndamentoProcessoVisa" ShowHeader="true" HeaderText="Andamentos do processo" Theme="Office2010Blue" Width="1000px" ClientInstanceName="popupAndamentoProcessoVisa" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server" Height="400px" MaxHeight="400px" MinHeight="400px" ScrollBars="Auto">
            <ContentCollection>
                <dx:PopupControlContentControl>
                    <uc2:UcLogProcesso runat="server" ID="UcLogProcesso" />
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>--%>
        <uc3:UserControlHistoricoEnvioEmail runat="server" ID="UserControlHistoricoEnvioEmail" />
        <uc1:AndamentoProcessoVisa runat="server" ID="AndamentoProcessoVisa" />
    </div>
</asp:Content>
