<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="ProjetoConstruir.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.Projetos.ProjetoConstruir" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Src="../../../WebUserControls/Construir_SelecionarProprietarioImovel.ascx"
    TagName="Construir_SelecionarProprietarioImovel" TagPrefix="uc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .semQuebraLinha
        {
            float: left;
            margin-right: 5px;
        }
        .pnlResultadoPesquisaImoveis
        {
            padding-top: 15px;
        }
        .divEnderecoLinha
        {
            padding-bottom: 3px;
        }
        .divConteudo2
        {
            padding: 0px 5px 0px 5px;
            width: auto;
            min-width: 300px;
            overflow: auto;
        }
        #titulo
        {
            padding-bottom: 5px;
        }
        .identado15px
        {
            padding-left: 5px;
        }
        .secao
        {
            padding-top: 18px;
        }
        .espacado5px
        {
            padding-top: 5px;
        }
        h2
        {
            font-size: medium;
        }
        p
        {
            font-size: 10pt;
        }
        .pnlBuscaPessoa
        {
            padding: 3px 15px 10px 15px;
        }
    </style>
    <div class="divConteudo2">
        <asp:MultiView ID="mvAberturaDetalhes" runat="server" ActiveViewIndex="0">
            <asp:View ID="viewConsultasAprovadas" runat="server" OnActivate="viewConsultasAprovadas_Activate">
                <div id="titulo">
                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="PROJETO PARA CONSTRUIR" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                        CssPostfix="Aqua" Font-Bold="True" Font-Size="Medium">
                    </dx:ASPxLabel>
                    <br />
                    Selecione uma consulta para dar prosseguimento ao processo.
                    <dx:ASPxGridView ID="gridConsultas1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" AutoGenerateColumns="False" KeyFieldName="Id" 
                        onselectionchanged="gridConsultas1_SelectionChanged">
                        <SettingsBehavior AllowFocusedRow="false" AllowSelectSingleRowOnly="True" ProcessSelectionChangedOnServer="True" />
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
                            <dx:GridViewCommandColumn VisibleIndex="0" Caption=" " ToolTip="Selecione" ShowClearFilterButton="True" ShowSelectButton="True"/>
                            <dx:GridViewDataTextColumn FieldName="NumeroConsulta" VisibleIndex="1" Caption="Consultas">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="DataConsulta" VisibleIndex="1" Caption="Data">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="DataValidade" Visible="false" VisibleIndex="1" Caption="Data validade">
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
                        <SettingsCommandButton>
                            <SelectButton Text="Selecione"/>
                        </SettingsCommandButton>
                    </dx:ASPxGridView>
                </div>
                <br />
                <asp:MultiView ID="mvLocalizacaoImovel" runat="server" ActiveViewIndex="0">
                    <asp:View ID="viewTipoConstruir" runat="server">
                        <p>
                            Selecione o tipo de análise de projeto desejado:</p>
                        <div class="identado15px">
                            <dx:ASPxGridView ID="gridAssuntos1" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" KeyFieldName="Id" 
                                OnSelectionChanged="gridAssuntos1_SelectionChanged" PreviewFieldName="OrientacaoPortal">
                                <SettingsBehavior AllowFocusedRow="false" AllowSelectSingleRowOnly="True" ProcessSelectionChangedOnServer="True" />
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
                                    <dx:GridViewCommandColumn VisibleIndex="0" Caption=" " ToolTip="Selecione" ShowClearFilterButton="True" ShowSelectButton="True"/>
                                    <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="1" Visible="false">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="AssuntoErp.Assunto" Caption="Tipo de processo"
                                        VisibleIndex="2">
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
                                <Settings ShowPreview="True" />
                                <SettingsDetail AllowOnlyOneMasterRowExpanded="True" />
                                <SettingsCommandButton>
                                    <SelectButton Text="Selecione"/>
                                </SettingsCommandButton>
                            </dx:ASPxGridView>
                            <br />
                            <dx:ASPxButton ID="btnProsseguir" runat="server" Text="Prosseguir" OnClick="btnProsseguir_Click">
                            </dx:ASPxButton>
                        </div>
                    </asp:View>
                    <asp:View ID="viewLocalizacaoImovel" runat="server" OnActivate="viewLocalizacaoImovel_Activate">
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Localize o imóvel abaixo para dar entrada na solicitação de licença para corte de vegetação.">
                        </dx:ASPxLabel>
                        <dx:ASPxPageControl ID="pcLocalizacao" runat="server" ActiveTabIndex="1" Width="100%">
                            <TabPages>
                                <dx:TabPage Name="tabImoveis" Text="Imóveis">
                                    <ContentCollection>
                                        <dx:ContentControl ID="ContentControl1" runat="server">
                                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="True" Text="Imóveis em seu nome:">
                                            </dx:ASPxLabel>
                                            <asp:GridView ID="gridImoveisPessoaLogada" runat="server" AutoGenerateColumns="False"
                                                EmptyDataText="Não foi encontrado nenhum imóvel em seu nome. Tente localizar um imóvel na aba &quot;Localizar imóvel&quot;"
                                                OnRowCommand="gridImoveisPessoaLogada_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField ShowHeader="False">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="false" CommandArgument='<%# Bind("Id") %>'
                                                                CommandName="Selecionar" Text="Selecionar"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="LogradouroImovel" HeaderText="Logradouro" />
                                                    <asp:BoundField DataField="NumeroImovel" HeaderText="Número" />
                                                    <asp:BoundField DataField="BairroImovel" HeaderText="Bairro" />
                                                    <asp:BoundField DataField="CepImovel" HeaderText="CEP" />
                                                </Columns>
                                                <EmptyDataTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text="Não foi encontrado um imóvel em seu nome."></asp:Label>
                                                    <br />
                                                    <asp:LinkButton ID="linkLocalizarImovel" runat="server" OnClick="linkLocalizarImovel_Click">Clique aqui para localizar um imóvel</asp:LinkButton>
                                                </EmptyDataTemplate>
                                            </asp:GridView>
                                        </dx:ContentControl>
                                    </ContentCollection>
                                </dx:TabPage>
                                <dx:TabPage Name="tabLocalizar" Text="Localizar imóvel">
                                    <ContentCollection>
                                        <dx:ContentControl ID="ContentControl2" runat="server">
                                            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Font-Bold="True" Text="Zona:">
                                            </dx:ASPxLabel>
                                            <div class="identado15px">
                                                <dx:ASPxRadioButton ID="rbUrbana" runat="server" AutoPostBack="True" CssClass="semQuebraLinha"
                                                    GroupName="zona" OnCheckedChanged="rbUrbana_CheckedChanged" Text="Urbana">
                                                </dx:ASPxRadioButton>
                                                <dx:ASPxRadioButton ID="rbRural" runat="server" AutoPostBack="True" CssClass="semQuebraLinha"
                                                    GroupName="zona" OnCheckedChanged="rbRural_CheckedChanged" Text="Rural">
                                                </dx:ASPxRadioButton>
                                            </div>
                                            <asp:MultiView ID="mvZonaImovel" runat="server">
                                                <asp:View ID="viewUrbano" runat="server">
                                                    <asp:Panel ID="pnlImovelUrbano" runat="server" CssClass="secao">
                                                        <br />
                                                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Bairro:">
                                                        </dx:ASPxLabel>
                                                        <br />
                                                        <asp:DropDownList ID="comboBairro" runat="server" AutoPostBack="True" DataTextField="Descricao"
                                                            DataValueField="Id" Font-Size="X-Small" OnSelectedIndexChanged="comboBairro_SelectedIndexChanged"
                                                            Width="152px">
                                                        </asp:DropDownList>
                                                        <br />
                                                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Logradouro:">
                                                        </dx:ASPxLabel>
                                                        <br />
                                                        <asp:DropDownList ID="comboLogradouro" runat="server" DataTextField="Descricao" DataValueField="Id"
                                                            Enabled="False" Font-Size="X-Small" Width="210px">
                                                        </asp:DropDownList>
                                                        <br />
                                                        <dx:ASPxLabel ID="ASPxLabel38" runat="server" Text="Número:">
                                                        </dx:ASPxLabel>
                                                        <br />
                                                        <dx:ASPxTextBox ID="txtNumero" runat="server" MaxLength="8" Width="50px">
                                                        </dx:ASPxTextBox>
                                                        <div class="divEnderecoLinha">
                                                            <span>
                                                                <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="CEP:">
                                                                </dx:ASPxLabel>
                                                                <dx:ASPxTextBox ID="txtCEP" runat="server" MaxLength="8" Width="152px">
                                                                    <MaskSettings Mask="99999-999" />
                                                                </dx:ASPxTextBox>
                                                            </span><span>
                                                                <dx:ASPxLabel ID="ASPxLabel26" runat="server" Text="Inscrição Cadastral:">
                                                                </dx:ASPxLabel>
                                                                <dx:ASPxTextBox ID="txtIC" runat="server" Width="170px">
                                                                </dx:ASPxTextBox>
                                                            </span>
                                                        </div>
                                                        <div class="divEnderecoLinha">
                                                            <dx:ASPxButton ID="btPesquisar" runat="server" OnClick="btPesquisar_Click" Text="Pesquisar">
                                                            </dx:ASPxButton>
                                                        </div>
                                                    </asp:Panel>
                                                    <asp:Panel ID="pnlResultadoPesquisaImoveis" runat="server" CssClass="pnlResultadoPesquisaImoveis"
                                                        Visible="False">
                                                        <asp:GridView ID="gridResultadoPesquisaImoveis" runat="server" AllowPaging="True"
                                                            AutoGenerateColumns="False" CellPadding="4" CellSpacing="6" EmptyDataText="Não foi encontrado nenhum imóvel que atenda os critérios"
                                                            ForeColor="#333333" GridLines="None" OnPageIndexChanging="gridResultadoPesquisaImoveis_PageIndexChanging"
                                                            OnRowCommand="gridResultadoPesquisaImoveis_RowCommand" OnRowDataBound="gridResultadoPesquisaImoveis_RowDataBound"
                                                            PageSize="20">
                                                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                            <Columns>
                                                                <asp:TemplateField ShowHeader="False">
                                                                    <ItemTemplate>
                                                                        <asp:HiddenField ID="hfId" runat="server" Value='<%# Bind("IdLote") %>' />
                                                                        <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="false" CommandArgument='<%# Bind("IdLote") %>'
                                                                            CommandName="selecionar" Text="Selecionar"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Logradouro">
                                                                    <EditItemTemplate>
                                                                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("LogradouroImovel") %>'></asp:TextBox>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblLogradouro" runat="server" Text='<%# Bind("LogradouroImovel") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="BairroImovel" HeaderText="Bairro" />
                                                                <asp:TemplateField HeaderText="CEP">
                                                                    <EditItemTemplate>
                                                                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("CEPImovel") %>'></asp:TextBox>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="Label1" runat="server" Text='<%# Convert.ToDouble(DataBinder.Eval(Container.DataItem,"CEPImovel")).ToString(@"00000\-000") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="ProprietarioDireito" HeaderText="Proprietário" Visible="false" />
                                                                <asp:BoundField DataField="ComplementoImovel" HeaderText="Complemento" />
                                                            </Columns>
                                                            <EditRowStyle BackColor="#999999" />
                                                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                                            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                        </asp:GridView>
                                                    </asp:Panel>
                                                </asp:View>
                                                <asp:View ID="viewRural" runat="server">
                                                    <div class="secao">
                                                        <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Logradouro (rua, estrada, fazenda, etc.):">
                                                        </dx:ASPxLabel>
                                                        <dx:ASPxTextBox ID="txtImovelRural_Logradouro" runat="server" Width="400px">
                                                        </dx:ASPxTextBox>
                                                    </div>
                                                    <div>
                                                        <dx:ASPxLabel ID="ASPxLabel16" runat="server" Text="Complemento/Ponto de referência:">
                                                        </dx:ASPxLabel>
                                                        <dx:ASPxMemo ID="memoImovelRural_Complemento" runat="server" Height="80px" Width="400px">
                                                        </dx:ASPxMemo>
                                                    </div>
                                                    <div>
                                                        <dx:ASPxLabel ID="ASPxLabel30" runat="server" Text="Número do INCRA:">
                                                        </dx:ASPxLabel>
                                                        <dx:ASPxTextBox ID="txtImovelRural_NumeroINCRA" runat="server" Width="170px">
                                                        </dx:ASPxTextBox>
                                                    </div>
                                                    <div class="secao">
                                                        <ol>
                                                            <li>
                                                                <dx:ASPxButton ID="btImovelRural_OK" runat="server" OnClick="btImovelRural_OK_Click"
                                                                    Text="Prosseguir">
                                                                </dx:ASPxButton>
                                                            </li>
                                                        </ol>
                                                    </div>
                                                </asp:View>
                                            </asp:MultiView>
                                        </dx:ContentControl>
                                    </ContentCollection>
                                </dx:TabPage>
                            </TabPages>
                        </dx:ASPxPageControl>
                    </asp:View>
                </asp:MultiView>
            </asp:View>
            <asp:View ID="viewResponsaveis" runat="server" OnActivate="viewResponsaveis_Activate">
                <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="Informe os responsáveis pelo projeto"
                    Font-Size="Medium" Font-Bold="True">
                </dx:ASPxLabel>
                <div class="pnlBuscaPessoa">
                    <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Responsável pelo projeto:" Font-Bold="True">
                    </dx:ASPxLabel>
                    <div class="identado15px espacado5px">
                        <uc1:Construir_SelecionarProprietarioImovel ID="GerenteProjeto" runat="server" />
                    </div>
                </div>
                <div class="pnlBuscaPessoa">
                    <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Proprietário do terreno:" Font-Bold="True">
                    </dx:ASPxLabel>
                    <div class="identado15px espacado5px">
                        <uc1:Construir_SelecionarProprietarioImovel ID="ProprietarioImovel" runat="server" />
                    </div>
                </div>
                <div class="pnlBuscaPessoa">
                    <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Responsável técnico:" Font-Bold="True">
                    </dx:ASPxLabel>
                    <div class="identado15px espacado5px">
                        <uc1:Construir_SelecionarProprietarioImovel ID="ResponsavelTecnico" runat="server" />
                    </div>
                </div>
                <div class="pnlBuscaPessoa">
                    <dx:ASPxButton ID="btProsseguir2" runat="server" Text="Prosseguir" OnClick="btProsseguir2_Click">
                    </dx:ASPxButton>
                </div>
            </asp:View>
            <asp:View ID="viewResumoProcesso" runat="server">
                <div>
                    <dx:ASPxLabel ID="ASPxLabel19" runat="server" Text="PROJETO PARA CONSTRUIR" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                        CssPostfix="Aqua" Font-Bold="True" Font-Size="Medium" />
                </div>
                <p>
                    Confira os seus dados, e os dados da licença abaixo antes de solicitar a mesma.
                    Em caso de divergência favor entrar em contato com a praça do cidadão através dos
                    telefones 3326-6981 / 3326-6988.</p>
                <div class="secao" id="requerente">
                    <h2>
                        Requerente</h2>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Nome:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_Nome" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="CPF/CNPJ:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_cpfcnpj" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel21" runat="server" Text="Endereço:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_endereco" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel27" runat="server" Text="Telefone:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_telefone" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel29" runat="server" Text="E-mail:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_email" runat="server">
                        </dx:ASPxLabel>
                    </div>
                </div>
                <div class="secao" id="licenca">
                    <h2>
                        Licença</h2>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Tipo:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblAssunto" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel20" runat="server" Text="Endereço:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblResumo_Endereco" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <asp:Panel ID="pnlResumoImovel" runat="server">
                        <div class="espacado5px">
                            <dx:ASPxLabel ID="ASPxLabel31" runat="server" Text="Inscrição cadastral:" Font-Bold="true">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblResumo_IC" runat="server">
                            </dx:ASPxLabel>
                        </div>
                        <div class="espacado5px">
                            <dx:ASPxLabel ID="ASPxLabel32" runat="server" Text="Área do lote:" Font-Bold="true">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblResumo_Area" runat="server">
                            </dx:ASPxLabel>
                        </div>
                    </asp:Panel>
                </div>
                <div class="secao" id="documentos">
                    <h2>
                        Documentação dos processos
                    </h2>
                    <asp:GridView ID="gridDocumentos" runat="server" AutoGenerateColumns="False" EmptyDataText="Não há necessidade de documentos"
                        CellPadding="4" ForeColor="#333333" GridLines="None">
                        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                        <Columns>
                            <asp:TemplateField HeaderText="Documento">
                                <ItemTemplate>
                                    <asp:Label ID="lblDocumento2" Visible="false" runat="server" Text='<%# Bind("Documento.Descricao") %>'></asp:Label>
                                    <dx:ASPxLabel ID="lblDocumento" runat="server" Text='<%# Bind("Documento.Descricao") %>'
                                        ForeColor="Black">
                                    </dx:ASPxLabel>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Descricao") %>'></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <EditRowStyle BackColor="#999999" />
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    </asp:GridView>
                </div>
                <div class="secao" id="licencarequeridas">
                    <h2>
                        Licenças requeridas do processo
                    </h2>
                    <feesc:LicencasRequeridasProjeto ID="LicencasRequeridasProjeto1" runat="server" />
                </div>
                <div class="secao">
                    <dx:ASPxLabel ID="ASPxLabel28" CssClass="semQuebraLinha" runat="server" Text="O valor do processo será lançado após a análise preliminar do projeto.">
                    </dx:ASPxLabel>
                    <div>
                        <dx:ASPxLabel ID="lblResumo_Taxa" runat="server">
                        </dx:ASPxLabel>
                    </div>
                </div>
                <br />
                <div id="secao">
                    <dx:ASPxButton ID="btcriarProcesso" CssClass="semQuebraLinha" runat="server" Text="Criar processo"
                        OnClick="btcriarProcesso_Click">
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton1" runat="server" Text="Cancelar" OnClick="ASPxButton1_Click">
                    </dx:ASPxButton>
                </div>
            </asp:View>
        </asp:MultiView>
    </div>
</asp:Content>
