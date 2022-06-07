<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="ProcessosITBI.aspx.cs" Inherits="FEESC.Web.App.Pages.ITBI.ProcessosITBI" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>





<%@ Register Assembly="DevExpress.XtraCharts.v15.2.Web, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.XtraCharts.Web" TagPrefix="dxchartsui" %>
<%@ Register Assembly="DevExpress.XtraCharts.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.XtraCharts" TagPrefix="cc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">

    <script src="../../Scripts/JQuery/jquery-1.7.js" type="text/javascript"></script>
    
    <script type="text/javascript" language="javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            lp.Show();
        }
        function EndRequestHandler(sender, args) {
            lp.Hide();
        }
       
        function gridResultado_RowClick(s, e) {           
            s.GetSelectedFieldValues("HABILITA_POR_INCLUSAO", GetSelectedFieldValuesCallback);
        }

        function GetSelectedFieldValuesCallback(values) {
            if (values == 'S') {
                cbMatricula.SetEnabled(true);
                btnAtualizar.SetEnabled(true);
            }
            else {
                cbMatricula.SetEnabled(false);
                btnAtualizar.SetEnabled(false);
            } 
        }
    </script>

    <style type="text/css">
        .divConteudo
        {
           height: 100%;
            text-align: left;
            padding: 10px;
            padding-top: 30px;
        }
        .campoFiltro
        {
            padding-top: 8px;
        }
        .campoFiltroPessoa
        {
            padding-top: 15px;
        }
        .semQuebraLinha
        {
            float: left;
        }
        .campoEspacadoHorizontal
        {
            margin-right: 7px;
        }
        .pesquisa
        {
            border: solid 1px #c0c0c0;
            background-color: #f9f9f9;
            padding: 10px 10px 10px 10px;
        }
        #resultado
        {
            padding-top: 15px;
            width: 100%;
        }
    </style>

    <dx:ASPxCallbackPanel ID="ASPxCallbackPanel2" runat="server" Width="200px">
    </dx:ASPxCallbackPanel>
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <div class="pesquisa">
            <div id="pesquisa">
                <div class="campoFiltro">
                    <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Processos ITBI">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxTextBox ID="txtItbi" runat="server" Width="100px">
                    </dx:ASPxTextBox>
                </div>
                <div class="campoFiltro" visible="false">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Data Inicio">
                    </dx:ASPxLabel>
                    <dx:ASPxDateEdit ID="dataInicio" runat="server" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                        CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                        EditFormat="Custom" EditFormatString="dd/MM/yyyy">
                        <ButtonStyle Width="13px">
                        </ButtonStyle>
                    </dx:ASPxDateEdit>
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Data Final">
                    </dx:ASPxLabel>
                    <dx:ASPxDateEdit ID="dataFim" runat="server" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                        CssPostfix="Office2003Blue" Date="" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css">
                        <ButtonStyle Width="13px">
                        </ButtonStyle>
                    </dx:ASPxDateEdit>
                </div>
                <div class="campoFiltro">
                    <dx:ASPxButton ID="btPesquisar" runat="server" Text="Pesquisar" ClientInstanceName="btPesquisar"
                        AutoPostBack="False" OnClick="btPesquisar_Click">
                        <ClientSideEvents Click="function(s, e) {	
                                                 pnlResultado.PerformCallback();
                                                }" />
                    </dx:ASPxButton>
                </div>
            </div>
        </div>
        <div id="resultado">
            <asp:UpdatePanel ID="upresultado" runat="server">
                <ContentTemplate>
                    1-Selecione o Processo desejado e caso necessite atualizar a Matrícula do Imóvel
                    selecione a opção <b>&quot;Atualizar a Matrícula do Imóvel&quot;</b> para habilitar
                    o campo abaixo e digitá-la, após clique no botão &quot;Atualizar&quot;, caso contrário
                    clique no botão <b>Atualizar</b> somente.<br>
                    2-Somente permitida a atualização de processo com DATA superior a 12/08/2013.<br>
                    3-Processos acessíveis com DATA apartir de 01/01/2013.<br>
                    <dx:ASPxLabel ID="lblErro" runat="server" Text="">
                    </dx:ASPxLabel>
                    <dx:ASPxCallbackPanel ID="ASPxCallbackPanel1" runat="server" ClientInstanceName="pnlResultado"
                        CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue"
                        HideContentOnCallback="True" LoadingPanelText="Carregando..." Width="100%">
                        <LoadingPanelImage Url="~/App_Themes/Office2003Blue/Web/Loading.gif">
                        </LoadingPanelImage>
                        <PanelCollection>
                            <dx:PanelContent ID="PanelContent1" runat="server">
                                <dx:ASPxGridView ID="gridResultado" runat="server" AutoGenerateColumns="False" ClientInstanceName="gridResultado"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    KeyFieldName="ID_ITBI" OnHtmlRowCreated="gridResultado_HtmlRowCreated" Width="100%"
                                    ClientVisible="True" OnPageIndexChanged="gridResultado_PageIndexChanged">     
                                    <ClientSideEvents RowClick ="gridResultado_RowClick" />                               
                                    <Columns>
                                        <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Visible="false">
                                        </dx:GridViewCommandColumn>
                                        <dx:GridViewDataTextColumn Caption="ITBI" FieldName="ID_ITBI" ReadOnly="true" Visible="true"
                                            VisibleIndex="1" Width="45">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="IPTU" FieldName="NUMERO_CADASTRO" VisibleIndex="2"
                                            Width="50">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Adquirente" FieldName="ADQUIRENTE" VisibleIndex="3"
                                            Width="145">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Data" FieldName="DATA_INCLUSAO" VisibleIndex="4">
                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy">
                                                <MaskSettings Mask="dd/MM/yyyy" />
                                            </PropertiesTextEdit>
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="situação" FieldName="SITAUCAO_ITBI" VisibleIndex="5">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Lançamento" FieldName="SITUACAO_LANCAMENTO" VisibleIndex="6">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="R$ ITBI" FieldName="VALOR_ITBI" VisibleIndex="7">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="" Visible="false" VisibleIndex="9">
                                            <DataItemTemplate>
                                                <dx:ASPxButton ID="ASPxButton1" runat="server" CommandName="UpadteImvProp" Height="10px"
                                                    Text="Atualizar" ToolTip="Atualiza o proprietário do Imóvel no cadastro de imóvel da PMB."
                                                    Width="61px">
                                                </dx:ASPxButton>
                                            </DataItemTemplate>
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="ID_ITBI_LOG_PROP_IMV" FieldName="ID_ITBI_LOG_PROP_IMV"
                                            Visible="false" VisibleIndex="10">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="END_ADQUIRENTE_PRINC" FieldName="END_ADQUIRENTE_PRINC"
                                            Visible="false" VisibleIndex="11">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="ADQUIRENTE_PRINC" FieldName="ADQUIRENTE_PRINC"
                                            Visible="false" VisibleIndex="12">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="HABILITA_POR_INCLUSAO" FieldName="HABILITA_POR_INCLUSAO"
                                            Visible="false" VisibleIndex="13">
                                        </dx:GridViewDataTextColumn>
                                         <dx:GridViewDataTextColumn Caption="ATUALIZACAO" FieldName="ATUALIZACAO"
                                            Visible="false" VisibleIndex="14">
                                        </dx:GridViewDataTextColumn>
                                    </Columns>
                                    <Templates>
                                        <DetailRow>
                                            Adquirete principal:<br />
                                            <%# Eval("ADQUIRENTE_PRINC")%><br />
                                            Endereço:<br />
                                            <%# Eval("END_ADQUIRENTE_PRINC")%><br />
                                            Pagamento:<br />
                                            <%# Eval("ATUALIZACAO")%></DetailRow>
                                    </Templates>
                                    <Settings ShowVerticalScrollBar="True" VerticalScrollBarStyle="Virtual" />
                                    <SettingsLoadingPanel Text="Carregando&amp;hellip;" />
                                    <SettingsPager NumericButtonCount="20" PageSize="20">
                                        <Summary AllPagesText="Páginas: {0} - {1} ({2} processos)" Text="Página {0} de {1} ({2} processos)" />
                                    </SettingsPager>
                                    <SettingsBehavior AllowFocusedRow="True" AllowSelectByRowClick="true" AllowSelectSingleRowOnly="True"
                                        ColumnResizeMode="Control" ProcessSelectionChangedOnServer="True" />
                                    <SettingsText EmptyDataRow="Nenhum processo encontrado" GroupPanel="Arraste as colunas até aqui para agrupá-las" />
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
                                    <SettingsDetail AllowOnlyOneMasterRowExpanded="true" ShowDetailRow="true" />
                                </dx:ASPxGridView>
                                <dx:ASPxCheckBox ID="cbMatricula" runat="server" CheckState="Unchecked" 
                                    ClientEnabled="False" ClientInstanceName="cbMatricula" 
                                    Text="Atualizar a Matrícula">
                                    <ClientSideEvents CheckedChanged='function(s, e) {                                  
                                      txtMtr.SetEnabled(cbMatricula.GetChecked());	    
}' />
                                </dx:ASPxCheckBox>                                
                                <dx:ASPxTextBox ID="txtMtr" runat="server" ClientEnabled="False" 
                                    ClientInstanceName="txtMtr" Width="129px">
                                </dx:ASPxTextBox>
                                <dx:ASPxButton ID="btnAtualizar" runat="server" ClientInstanceName="btnAtualizar" Enabled="true" ClientEnabled="false"
                                    OnClick="btnAtualizar_Click" Text="Atualizar">
                                </dx:ASPxButton>
                                <asp:SqlDataSource ID="ds" runat="server" ProviderName="System.Data.OracleClient">
                                </asp:SqlDataSource>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>

</asp:Content>