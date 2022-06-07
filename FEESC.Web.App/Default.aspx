<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs"
    Inherits="FEESC.Web.App.Default" EnableEventValidation="true" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Assembly="DevExpress.Web.ASPxScheduler.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxScheduler.Controls" TagPrefix="dxwschsc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <dx:ASPxCallback ID="ASPxCallback2" runat="server" ClientInstanceName="Callback">
        <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
    </dx:ASPxCallback>

    <center>
        <asp:Label ID="Label1" runat="server" Text="Seja bem vindo ao Portal do Cidadão. </br > &nbsp; Selecione a opção desejada no menu esquerdo."
            Font-Size="14px" Font-Bold="True" ForeColor="#666666"></asp:Label>
    </center>
    
    <center>
        <asp:Button style="cursor: pointer; margin-top: 20px;" Theme="MetropolisBlue" ID="btnManualBICIM" ToolTip="Clique para baixar o manual BICIM" runat="server" OnClick="btnManualBICIM_Click" Text="Baixar manual BICIM" />
    </center>
    <br />
    <br />
    <br />
    <br />
    <center>
        <div class="alinhamentoCentralizado" style="padding-top=200px">
            <asp:Label ID="Label8" runat="server" Text="ATENÇÃO CONTADORES!"
                Font-Size="12px" Font-Bold="True" ForeColor="Red" Visible="False"></asp:Label>
            <br />
            <asp:Label ID="Label9" runat="server" Text="A forma de efetuar o login mudou."
                Font-Size="12px" Font-Bold="True" ForeColor="Red" Visible="False"></asp:Label>
            <br />
            <dx:ASPxHyperLink ID="SolicitarAcesso" NavigateUrl="SolicitacaoAcesso.aspx" runat="server"
                Text="Maiores informações clique aqui!" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Visible="False" />
        </div>
    </center>
    <br />
    <br />
    <br />
    <br />
    <center>
        <div class="alinhamentoCentralizado" style="padding-top=200px">
            <asp:Label ID="lblText1" runat="server" Text="ALVARÁ 2022"
                Font-Size="12px" Font-Bold="True" Visible="True"></asp:Label>
            <br />
            <asp:Label ID="lblText2" runat="server" Text="As Taxas do Alvará de Funcionamento 2022 das pessoas físicas e jurídicas"
                Font-Size="12px" Font-Bold="False" Visible="True"></asp:Label>
            <br />
            <asp:Label ID="lblText3" runat="server" Text="que exercem atividade no Município estarão disponíveis"
                Font-Size="12px" Font-Bold="False" Visible="True"></asp:Label>
            <br />
            <asp:Label ID="lblText4" runat="server" Text="para emissão na opção “Alvará”, a partir de 15/03/2022."
                Font-Size="12px" Font-Bold="False" Visible="True"></asp:Label>
            <br />
            
        </div>
    </center>
    &nbsp;
    <br />
    <asp:MultiView ID="MultiViewLoginContador" runat="server">
        <asp:View ID="ViewSelecaoEmpresasContador" runat="server">
            <asp:Label ID="Label4" runat="server" Font-Bold="True" Text="Filtro de Empresas por CPF/CNPJ(informar CPF/CNPJ sem formatação):"></asp:Label>
            <br />
            <table>
                <tr>
                    <td>
                        <asp:TextBox ID="txtFiltro" runat="server" Height="18px"></asp:TextBox>
                    </td>
                    <td>
                        <dx:ASPxButton runat="server" ID="btnFiltrar2" ClientInstanceName="btnFiltrar2Client"
                            Text="Filtrar" UseSubmitBehavior="False" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                            CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                            Width="80px" EnableCallBacks="False" OnClick="btnFiltrar2_Click">
                            <ClientSideEvents CheckedChanged="function(s, e) {
}"
                                Click="function(s, e) {
     Callback.PerformCallback();
     LoadingPanel.Show();
}" />
                        </dx:ASPxButton>
                    </td>
                    <td>
                        <dx:ASPxButton runat="server" ID="btnLimparFiltro2" ClientInstanceName="btnLimparFiltro2Client"
                            Text="Limpar Filtro" UseSubmitBehavior="False" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                            CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                            Width="103px" EnableCallBacks="False" OnClick="btnLimparFiltro2_Click" Enabled="False">
                            <ClientSideEvents CheckedChanged="function(s, e) {
}"
                                Click="function(s, e) {
     Callback.PerformCallback();
     LoadingPanel.Show();
}" />
                        </dx:ASPxButton>
                        <td>
                            <dx:ASPxButton runat="server" ID="btnTodasEmpresas2" ClientInstanceName="btnTodasEmpresas2Client"
                                Text="Todas as Empresas" UseSubmitBehavior="False" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                                CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                                Width="124px" EnableCallBacks="False" OnClick="btnTodasEmpresas2_Click">
                                <ClientSideEvents CheckedChanged="function(s, e) {
}"
                                    Click="function(s, e) {
     Callback.PerformCallback();
     LoadingPanel.Show();
}" />
                            </dx:ASPxButton>
                        </td>
                    </td>
                    <td>
                        <dx:ASPxButton runat="server" ID="ASPxBtContLogOff" Text="Sair do Contador" UseSubmitBehavior="False"
                            CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue"
                            SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" Width="124px"
                            EnableCallBacks="False" OnClick="btDeslogarContador_Click">
                        </dx:ASPxButton>
                    </td>
                </tr>
            </table>
            <ajax:MaskedEditExtender ID="MaskedEditExtender3" runat="server" Mask="99999999999999"
                MaskType="None" PromptCharacter="" TargetControlID="txtFiltro">
            </ajax:MaskedEditExtender>
            <div class="alinhamentoCentralizado">
                <br />
                <asp:LinkButton ID="lkLogar" runat="server" Font-Size="Medium" OnClick="lkLogar_Click"
                    Visible="False">Logar Empresa</asp:LinkButton>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lkDesvincular" runat="server"
                    Font-Size="Medium" OnClick="lkDesvincular_Click" Visible="False">Desvincular 
                Empresa</asp:LinkButton>
                <br />
                <br />

                <dx:ASPxGridView ID="grid" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" Width="635px"
                    ClientInstanceName="gvSelecao" OnSelectionChanged="grid_SelectionChanged" OnHtmlRowCreated="grid_HtmlRowCreated"
                    OnPageIndexChanged="grid_PageIndexChanged" Visible="False">
                    <SettingsText GroupContinuedOnNextPage="(Continua na próxima página)" GroupPanel="Arraste uma coluna aqui para agrupar"
                        EmptyDataRow="Nenhum registro encontrado" CustomizationWindowCaption="Escolha as Colunas"
                        CommandClearFilter="Limpar" />
                    <SettingsBehavior ProcessSelectionChangedOnServer="True" />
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
                    <ClientSideEvents BeginCallback="function(s, e) {
	                LoadingPanel.Show();}"
                        SelectionChanged="function(s, e) {
	LoadingPanel.Show();
}" />
                    <Columns>
                        <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Caption="Selecionar" ShowClearFilterButton="True" />
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome" ToolTip="Nome" VisibleIndex="6"
                            UnboundType="String">
                            <Settings AllowAutoFilter="True" AutoFilterCondition="Contains"></Settings>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Cmc" VisibleIndex="7" Caption="CMC" ToolTip="CMC"
                            UnboundType="String">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpjFormatado" ToolTip="CPF/CNPJ"
                            UnboundType="String" VisibleIndex="8">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="12" ShowInCustomizationForm="False"
                            Caption="Id" ToolTip="Id" UnboundType="Integer">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Situação Pessoa" FieldName="Situacao" ToolTip="Situação Pessoa"
                            UnboundType="String" VisibleIndex="10">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Endereço Físico" FieldName="EnderecoFisico" ToolTip="Endereço Físico"
                            UnboundType="String" VisibleIndex="9" />
                        <dx:GridViewDataTextColumn Caption="Revalidado Alv." FieldName="RevaliadoAlvExercicio"
                            ToolTip="Alvará do execício revalidado" UnboundType="String" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsCustomizationWindow Enabled="True" PopupVerticalAlign="Middle" PopupHorizontalAlign="Center" />
                    <SettingsBehavior AllowSelectSingleRowOnly="true" />
                    <SettingsLoadingPanel Text="Carregando&amp;hellip;" />
                    <SettingsPager PageSize="20" Position="TopAndBottom">
                        <NextPageButton>
                        </NextPageButton>
                        <PrevPageButton>
                        </PrevPageButton>
                        <Summary AllPagesText="Páginas: {0} - {1} ({2} itens)" Text="Página {0} de {1} ({2} itens)" />
                    </SettingsPager>
                    <StylesPager>
                        <PageNumber ForeColor="#3E4846">
                        </PageNumber>
                        <Summary ForeColor="#1E395B">
                        </Summary>
                    </StylesPager>
                    <Settings ShowFilterRow="True" />
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                </dx:ASPxGridView>
                <br />
                <asp:Label ID="Label5" runat="server" BackColor="#FFFF93" Font-Bold="True" Text="- Problemas com o cadastro do contribuinte(sem inscrição ERP ou duplicidade de inscrição)"
                    Visible="False"></asp:Label>
                <br />
                <asp:Label ID="Label14" runat="server" BackColor="Red" Font-Bold="True" ForeColor="White"
                    Text="- Pendências com o Município : Lançamentos" Visible="False"></asp:Label>
                <br />
                <asp:Label ID="Label20" runat="server" BackColor="#FF8000" Font-Bold="True" ForeColor="Black"
                    Text="- Pendências com o Município : Documentos" Visible="False"></asp:Label>
                <br />
                <asp:Label ID="Label6" runat="server" BackColor="#6699FF" Font-Bold="True" ForeColor="Black"
                    Text="- Pendências com o Município : Parcelas não vencidas" Visible="False"></asp:Label>
                <br />
                <asp:Label ID="Label15" runat="server" BackColor="#99FF99" Font-Bold="True" ForeColor="Black"
                    Text="- Pendências com o Município : Alvará Sanitário Vencido" Visible="False"></asp:Label>
                <br />
                <asp:Label ID="Label19" runat="server" BackColor="#CC99FF" Font-Bold="True" ForeColor="Black"
                    Text="- Problemas com o cadastro do contribuinte" Visible="False"></asp:Label>
                <br />
                <br />
                <asp:Button ID="btDeslogarContador" runat="server" OnClick="btDeslogarContador_Click"
                    Text="Sair do Contador" />
            </div>
        </asp:View>
        &nbsp;
        <asp:View ID="ViewAvisoContador" runat="server">
            <br />
            <center>
                <asp:Label ID="lbAvisoContador" runat="server" Text=""></asp:Label></center>
            <br />
            <br />
            <div id="Pendencias">
                <asp:Label ID="lbProblemaERP" runat="server" BackColor="#FFFF93" Font-Bold="True"
                    Text="- Problemas com o cadastro do contribuinte(sem inscrição ERP ou duplicidade de inscrição)"
                    Visible="False"></asp:Label>
                <br />
                <asp:Label ID="lbProblemaLancamento" runat="server" BackColor="Red" Font-Bold="True"
                    ForeColor="White" Text="- Pendências com o Município : Lançamentos" Visible="False"></asp:Label>
                <br />
                <asp:Label ID="lbProblemaDocumento" runat="server" BackColor="#FF8000" Font-Bold="True"
                    ForeColor="Black" Text="- Pendências com o Município : Documentos" Visible="False"></asp:Label>
                <br />
                <asp:Label ID="lbProblemaParcelaNaoVencida" runat="server" BackColor="#6699FF" Font-Bold="True"
                    ForeColor="Black" Text="- Pendências com o Município : Parcelas não vencidas"
                    Visible="False"></asp:Label>
                <br />
                <asp:Label ID="lbProblemaAlvaraVencido" runat="server" BackColor="#99FF99" Font-Bold="True"
                    ForeColor="Black" Text="- Pendências com o Município : Alvará Sanitário Vencido"
                    Visible="False"></asp:Label>
                <br />
                <br />
            </div>
            <asp:Label ID="Label3" runat="server" Text="PENDÊNCIAS COM O MUNICÍPIO" ForeColor="Red"
                Font-Bold="True" Font-Size="10pt"></asp:Label>
            <br />
            <br />
            <div class="alinhamentoCentralizado">
                <ajax:TabContainer ID="TabContainerAlvara" runat="server" ActiveTabIndex="0" Width="99%"
                    AutoPostBack="true" OnActiveTabChanged="TabContainerAlvara_ActiveTabChanged">
                    <ajax:TabPanel ID="TabPanel4" runat="server" HeaderText="TabPanel1">
                        <HeaderTemplate>
                            Alvará Sanitário/Licença Transporte
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div id="div5" runat="server" />
                            <aquarium:DataViewExtender ID="DataViewExtender1" runat="server" AllowCreateLookupItems="False"
                                Controller="VI_ALVARA_LICENCA" Enabled="True" TabIndex="0" TargetControlID="div5" />
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="TabPanel6" runat="server" HeaderText="TabPanel6">
                        <HeaderTemplate>
                            Lançamentos Tributários
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div id="div1" runat="server" />
                            <aquarium:DataViewExtender ID="divLanc" runat="server" Controller="VI_LANCAMENTO_TODOS"
                                TargetControlID="div1" />
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="TabPanel1" runat="server" HeaderText="TabPanel1">
                        <HeaderTemplate>
                            Documentos
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div id="div2" runat="server" />
                            <aquarium:DataViewExtender ID="divDoc" runat="server" Controller="VI_DOCUMENTOS"
                                TargetControlID="div2" />
                        </ContentTemplate>
                    </ajax:TabPanel>
                </ajax:TabContainer>
                <ajax:TabContainer ID="TabContainerParcelamentos" runat="server" ActiveTabIndex="0"
                    Width="99%" AutoPostBack="true" Visible="false">
                    <ajax:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
                        <HeaderTemplate>
                            Guias/Parcelamentos
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div id="div3" runat="server" />
                            <aquarium:DataViewExtender ID="DataViewParcelamento" runat="server" AllowCreateLookupItems="False"
                                Controller="VI_PARCELAMENTO_LANCAMENTO" Enabled="True" FilterFields="ID_LANCAMENTO"
                                FilterSource="divLanc" TabIndex="0" TargetControlID="div3" View="grid" />
                        </ContentTemplate>
                    </ajax:TabPanel>
                </ajax:TabContainer>
                <ajax:TabContainer ID="TabContainerParcela" runat="server" ActiveTabIndex="0" Width="99%"
                    AutoPostBack="false" Visible="false">
                    <ajax:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel3">
                        <HeaderTemplate>
                            Parcelas
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div id="div4" runat="server" />
                            <aquarium:DataViewExtender ID="DataViewParcelas" runat="server" AllowCreateLookupItems="False"
                                Controller="VI_PARCELA_PARCELAMENTO" Enabled="True" FilterFields="ID_PARCELAMENTO"
                                FilterSource="DataViewParcelamento" TabIndex="0" TargetControlID="div4" View="grid" />
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="TabPanelParcelaDataPosterior" runat="server" HeaderText="TabPanel1">
                        <HeaderTemplate>
                            Parcelas data posterior
                        </HeaderTemplate>
                        <ContentTemplate>
                            <dx:ASPxDateEdit ID="ASPxDataPosterior" runat="server" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                                CssPostfix="Aqua" ShowShadow="False" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
                                AutoPostBack="True" Height="17px" OnDateChanged="ASPxDataPosterior_DateChanged"
                                OnValueChanged="ASPxDataPosterior_ValueChanged" Width="170px">
                                <CalendarProperties>
                                    <HeaderStyle Spacing="1px" />
                                    <FooterStyle Spacing="17px" />
                                </CalendarProperties>
                                <DropDownButton>
                                    <Image>
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtDropDownHover_Aqua" PressedCssClass="dxEditors_edtDropDownPressed_Aqua" />
                                    </Image>
                                </DropDownButton>
                                <ValidationSettings>
                                    <ErrorFrameStyle ImageSpacing="4px">
                                        <ErrorTextPaddings PaddingLeft="4px" />
                                    </ErrorFrameStyle>
                                </ValidationSettings>
                            </dx:ASPxDateEdit>
                            <div id="div8" runat="server" />
                            <aquarium:DataViewExtender ID="DataViewExtender4" runat="server" AllowCreateLookupItems="False"
                                Controller="VI_PARCELA_PARCELAMENTO" Enabled="True" FilterFields="ID_PARCELAMENTO"
                                FilterSource="DataViewParcelamento" TabIndex="0" TargetControlID="div8" View="grid" />
                        </ContentTemplate>
                    </ajax:TabPanel>
                </ajax:TabContainer>
            </div>
            <br />
            <br />
            <asp:Label ID="Label7" runat="server" Text="VENCIMENTOS NOS PRÓXIMOS 60 DIAS" ForeColor="Red"
                Font-Bold="True" Font-Size="10pt"></asp:Label>
            <br />
            <br />
            <div class="alinhamentoCentralizado">
                <ajax:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="1" Width="99%"
                    AutoPostBack="true" OnActiveTabChanged="TabContainerAlvara_ActiveTabChanged">
                    <ajax:TabPanel ID="TabPanel5" runat="server" HeaderText="TabPanel1">
                        <HeaderTemplate>
                            Parcelas/Guias/Taxas
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div id="div6" runat="server" />
                            <aquarium:DataViewExtender ID="DataViewExtender2" runat="server" Controller="LANCAMENTOS_VENCIMENTO_PROXIMO"
                                TargetControlID="div6" />
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="TabPanel7" runat="server" HeaderText="TabPanel1">
                        <HeaderTemplate>
                            Alvarás/Licenças de Transporte
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div id="div7" runat="server" />
                            <aquarium:DataViewExtender ID="DataViewExtender3" runat="server" Controller="ALVARA_LICENCA_VENCIMENTO_PROXIMO"
                                TargetControlID="div7" />
                        </ContentTemplate>
                    </ajax:TabPanel>
                </ajax:TabContainer>
            </div>
        </asp:View>

        <asp:View ID="ViewUsuarioPraca" runat="server">
            <center>

                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Utilize os campos abaixo para localizar um contribuinte:" Theme="Office2010Blue">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxPanel ID="painelPesquisaCpfCmc" runat="server" DefaultButton="btnPesquisa">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="CPF ou CNPJ:" Theme="Office2010Blue"></dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="tbCpf" runat="server" Width="170px" ClientInstanceName="tbCpf" Theme="Office2010Blue">
                                            <MaskSettings Mask="99999999999999" PromptChar=" " />
                                            <ValidationSettings Display="Dynamic">
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="CMC:" Theme="Office2010Blue"></dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="tbCmc" runat="server" Width="170px" Theme="Office2010Blue" ClientInstanceName="tbCmc">
                                            <MaskSettings Mask="999999" PromptChar=" " />
                                            <ValidationSettings Display="Dynamic">
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <caption>
                                    &nbsp;
                                </caption>
                                </tr>
                <tr>
                    <td align="right" colspan="2">
                        <dx:ASPxButton runat="server" ID="btnPesquisa" ClientInstanceName="btnPesquisaClient"
                            Text="Pesquisa" UseSubmitBehavior="False" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                            CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" EnableCallBacks="False" OnClick="btnPesquisa_Click" Theme="Office2010Blue">
                            <ClientSideEvents Click="function(s, e) {
     
     Callback.PerformCallback();
     LoadingPanel.Show();
                              
}" />
                        </dx:ASPxButton>
                    </td>
                </tr>
                            </table>


                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
                <br />
                <br />
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="IdPessoa"
                    DataSourceID="objEmpresa" OnRowDataBound="GridView1_RowDataBound" EmptyDataText="A consulta nao retornou dados."
                    OnSelectedIndexChanged="GridView1_SelectedIndexChanged" Width="555px">
                    <Columns>
                        <asp:CommandField SelectText="Selecionar" ShowSelectButton="True" />
                        <asp:BoundField DataField="CpfCnpj" HeaderText="CPF/CNPJ" SortExpression="CpfCnpj" />
                        <asp:BoundField DataField="Cmc" HeaderText="Cmc" SortExpression="Cmc" />
                        <asp:BoundField DataField="Nome" HeaderText="Nome" SortExpression="Nome" />
                        <asp:BoundField DataField="EnderecoFisico" HeaderText="Endereço Físico" SortExpression="EnderecoFisico" />
                        <asp:BoundField DataField="Atividade" HeaderText="Atividade" SortExpression="Atividade" />
                        <asp:BoundField DataField="SituacaoAlvara" HeaderText="Situação Alvará" SortExpression="SituacaoAlvara" />
                        <asp:BoundField DataField="IdPessoa" HeaderText="IdPessoa" SortExpression="IdPessoa"
                            Visible="False" />
                    </Columns>
                    <SelectedRowStyle BorderColor="Black" BorderStyle="Solid" />
                </asp:GridView>
                <br />

            </center>
            <div style="margin-left:325px">
                <asp:Label ID="Label10" runat="server" BackColor="#FFFF93" Font-Bold="True" Text="- Problemas com o cadastro do contribuinte(sem inscrição ERP ou duplicidade de inscrição)"></asp:Label><br />
                <asp:Label ID="Label16" runat="server" BackColor="Red" Font-Bold="True" ForeColor="White"
                    Text="- Pendências com o Município : Lançamentos"></asp:Label><br />
                <asp:Label ID="Label21" runat="server" BackColor="#FF8000" Font-Bold="True" ForeColor="Black"
                    Text="- Pendências com o Município : Documentos"></asp:Label><br />
                <asp:Label ID="Label17" runat="server" BackColor="#6699FF" Font-Bold="True" ForeColor="Black"
                    Text="- Pendências com o Município : Parcelas não vencidas"></asp:Label><br />
                <asp:Label ID="Label18" runat="server" BackColor="#99FF99" Font-Bold="True" ForeColor="Black"
                    Text="- Pendências com o Município : Alvará Sanitário Vencido"></asp:Label><br />
                <br />
                <br />

            </div>

            <asp:ObjectDataSource ID="objEmpresa" runat="server" SelectMethod="RetornaPessoasAtivasPorCpfCnpj"
                TypeName="FEESC.Model.BLL.Visa.ViPessoaPfPjSiatuBLL" OnSelecting="objEmpresa_Selecting">
                <SelectParameters>
                    <asp:Parameter Name="CpfCnpj" Type="String"
                        DefaultValue="" />
                    <asp:Parameter Name="Cmc" Type="String"
                        DefaultValue="" />
                </SelectParameters>
            </asp:ObjectDataSource>




        </asp:View>
    </asp:MultiView>
    <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" Text="Aguarde..." ClientInstanceName="LoadingPanel"
        Modal="True" Theme="Office2003Blue" CssPostfix="Office2003Blue" Width="110px">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
