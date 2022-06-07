<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
 CodeBehind="obterLicenciamentoAmbiental.aspx.cs"
    Inherits="FEESC.Web.App.Pages.FAEMA.obterLicenciamentoAmbiental" Title="Obter Licenciamento" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxScheduler.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxScheduler.Controls" TagPrefix="dxwschsc" %>








<%@ Register Src="../../UserControl/Siatu/Pesquisa/UcPesquisaPessoaFAEMA.ascx" TagName="UcPesquisaPessoa" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .pnlTermo
        {
            margin-top: 15px;
        }
        .pnlLPLI
        {
            margin-left: 35px;
            padding: 5px 0px 15px 0px;
        }
        .listaDocumentos
        {
            padding-bottom: 15px;
        }
        .grid
        {
            padding: 5px 5px 5px 5px;
        }
    </style>
    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" ClientInstanceName="lp"
        Text="Aguarde... " Modal="True">
    </dx:ASPxLoadingPanel>
    <div class="divConteudo">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:Label ID="lblErro" runat="server" ForeColor="#FF3300" Visible="False"></asp:Label>
                <br />
                <asp:Panel ID="pnlDetalhesConsulta" runat="server" Visible="false">
                    <asp:Panel ID="pnlPesquisaConsulta" runat="server">
                        <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Selecione abaixo uma das consultas abertas em seu nome para ver a necessida de licenciamento ambiental.:"></asp:Label>
                        <br />
                        <dx:ASPxGridView ID="gridConsultas1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" AutoGenerateColumns="False" KeyFieldName="Id" OnSelectionChanged="gridConsultas1_SelectionChanged"
                            EnableCallBacks="False">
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
                                <dx:GridViewDataTextColumn FieldName="NumeroConsulta" VisibleIndex="1" Caption="Consulta">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="DataConsulta" VisibleIndex="1" Caption="Data">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="DataValidade" Visible="false" VisibleIndex="1"
                                    Caption="Data validade">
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
                        <br />
                        <asp:Label ID="Label2" runat="server" Font-Bold="true" Text="Listagem de licenças requeridas para a consulta selecionada:"></asp:Label>
                        <br />
                        <feesc:LicencasRequeridasProjeto ID="LicencasRequeridasProjeto1" runat="server" />
                        <br />
                    </asp:Panel>
                    <asp:Panel ID="pnlConsultaSelecionada" runat="server" Visible="False">
                        <feesc:DetalhesProcesso ID="DetalhesProcesso1" runat="server" />
                    </asp:Panel>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="pnlLicencasRequeridas" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="pnlLI" runat="server" CssClass="pnlTermo">
                    <asp:MultiView ID="mvLI" runat="server">
                        <asp:View ID="viewLIEncontrada" runat="server">
                            <div>
                                <dx:ASPxLabel ID="lblLI" runat="server" Text="Licença de instalação: ">
                                </dx:ASPxLabel>
                                <dx:ASPxHyperLink ID="linkLI" runat="server" Text="">
                                </dx:ASPxHyperLink>
                            </div>
                        </asp:View>
                        <asp:View ID="viewLINaoEncontrada" runat="server">
                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="O sistema não pôde encontrar uma licença de instalação. Você possui esta licença?"
                                Font-Bold="True">
                            </dx:ASPxLabel>
                            <dx:ASPxRadioButton ID="rbPossuiLI" runat="server" GroupName="LI" Checked="True"
                                Text="Sim (deverá ser encaminhada como documento do processo)" AutoPostBack="True"
                                OnCheckedChanged="rbPossuiLI_CheckedChanged">
                            </dx:ASPxRadioButton>
                            <dx:ASPxRadioButton ID="rbLINaoPossuiLI_AbrirLicencaConjunta" runat="server" GroupName="LI"
                                Text="Não, desejo abrir em conjunto com esta licença (Licença de instalação/Licença de operação)"
                                AutoPostBack="True" OnCheckedChanged="rbLINaoPossuiLI_AbrirLicencaConjunta_CheckedChanged">
                            </dx:ASPxRadioButton>
                            <asp:Panel ID="pnlLILP_AbrirLicencaConjunta" CssClass="pnlLPLI" runat="server" Visible="False">
                                <asp:MultiView ID="mvLILP" runat="server">
                                    <asp:View ID="viewLILPPossuiLI" runat="server">
                                        <dx:ASPxLabel ID="lblLILP" runat="server" Text="Licença prévia: ">
                                        </dx:ASPxLabel>
                                        <dx:ASPxHyperLink ID="linkLILPLI" runat="server" Text="">
                                        </dx:ASPxHyperLink>
                                    </asp:View>
                                    <asp:View ID="viewLILONaoPossuiLI" runat="server">
                                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Você possui licença prévia?" Font-Bold="True">
                                        </dx:ASPxLabel>
                                        <dx:ASPxRadioButton ID="rbNaoPossuiLI_AbrirLicencaConjunta_Sim" runat="server" GroupName="LILP"
                                            Text="Sim (deverá ser encaminhada como documento do processo)" Checked="True"
                                            AutoPostBack="True">
                                        </dx:ASPxRadioButton>
                                        <dx:ASPxRadioButton ID="rbNaoPossuiLI_AbrirLicencaConjunta_Nao_AbrirConjunta" runat="server"
                                            AutoPostBack="True" GroupName="LILP" OnCheckedChanged="rbLINaoPossuiLI_AbrirLicencaConjunta_CheckedChanged"
                                            Text="Não, desejo abrir em conjunto com esta licença (Licença prévia/Licença de instalação/Licença de operação)">
                                        </dx:ASPxRadioButton>
                                    </asp:View>
                                </asp:MultiView>
                            </asp:Panel>
                        </asp:View>
                    </asp:MultiView>
                    <div id="div_prossegui_voltar" style="border: thin hidden #99CCFF">                        
                        <asp:LinkButton ID="linkConfigurarLO" runat="server" OnClick="linkConfigurarLO_Click">Prosseguir</asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="LinkButton6" runat="server" OnClientClick="javascript:history.back()">Voltar</asp:LinkButton>
                        &nbsp;
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlLP" runat="server" Visible="False">
                    <asp:MultiView ID="mvLP" runat="server" ActiveViewIndex="0">
                        <asp:View ID="viewLPEncontrada" runat="server">
                            <div>
                                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Licença prévia: ">
                                </dx:ASPxLabel>
                                <dx:ASPxHyperLink ID="linkLP" runat="server" Text="">
                                </dx:ASPxHyperLink>
                            </div>
                        </asp:View>
                        <asp:View ID="viewLPNaoEncontrada" runat="server">
                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="O sistema não pôde encontrar uma licença prévia. Você possui esta licença?"
                                Font-Bold="True">
                            </dx:ASPxLabel>
                            <dx:ASPxRadioButton ID="rbLPPossuiLP" runat="server" GroupName="LP" Checked="True"
                                Text="Sim (deverá ser encaminhada como documento do processo)" OnCheckedChanged="rbLPPossuiLP_CheckedChanged">
                            </dx:ASPxRadioButton>
                            <dx:ASPxRadioButton ID="rbLPNaoPossuiLP_AbrirLicencaConjunta" runat="server" GroupName="LP"
                                Text="Não, desejo abrir em conjunto com esta licença (Licença prévia/Licença de instalação)">
                            </dx:ASPxRadioButton>
                        </asp:View>
                        <asp:View ID="viewOperandoAtividade" runat="server">
                            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="A atividade a ser licenciada já encontra-se em operação?"
                                Font-Bold="True">
                            </dx:ASPxLabel>
                            <dx:ASPxRadioButtonList ID="rlbExercerAtividade" runat="server" SelectedIndex="1"
                                Height="20px" Width="337px" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                                CssPostfix="Office2003Blue" RepeatDirection="Horizontal" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css">
                                <Items>
                                    <dx:ListEditItem Text="Sim" Value="1" />
                                    <dx:ListEditItem Selected="True" Text="Não" Value="0" />
                                </Items>
                            </dx:ASPxRadioButtonList>
                            <asp:UpdatePanel ID="upRequerente" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="O requerente do projeto é o mesmo da consulta ?"
                                        Font-Bold="True">
                                    </dx:ASPxLabel>
                                    <dx:ASPxRadioButtonList ID="rblRequerenteMesmoConsulta" runat="server" SelectedIndex="0"
                                        Height="20px" Width="337px" AutoPostBack="True" OnSelectedIndexChanged="rblRequerenteMesmoConsulta_SelectedIndexChanged"
                                        CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue"
                                        RepeatDirection="Horizontal" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css">
                                        <Items>
                                            <dx:ListEditItem Text="Sim" Value="1" />
                                            <dx:ListEditItem Selected="false" Text="Não" Value="0" />
                                        </Items>
                                    </dx:ASPxRadioButtonList>
                                    <uc1:UcPesquisaPessoa ID="UcPesquisaPessoaFAEMA" runat="server" Visible="False" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <br />
                        </asp:View>
                    </asp:MultiView>                              
                    <div id="div_prox_prossg_voltar" style="border: thin solid #99CCFF">                      
                        <asp:LinkButton ID="lknProximoExercendoAtiv" runat="server" OnClick="LinkButton1_Click">Próximo</asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="linkConfigurarLI" runat="server" OnClick="linkConfigurarLI_Click">Prosseguir</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="LinkButton5" runat="server" OnClientClick="javascript:history.back()">Voltar</asp:LinkButton>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="updatePanelOpcoes" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlOpcoes" runat="server" Visible="False">
                    <div id="divDocumentos" class="listaDocumentos">
                        <feesc:ListaDocumentosRequeridos ID="ListaDocumentosRequeridos1" runat="server" />
                    </div>
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Bold="true" Text="O valor da taxa para análise do processo de licenciamento ambiental é de ">
                    </dx:ASPxLabel>
                    <dx:ASPxLabel ID="lblValor" runat="server" Text="R$">
                    </dx:ASPxLabel>
                    <br />                   
                    <div id="div_cria_processo" style="border: thin solid #99CCFF">
                        <asp:LinkButton ID="linkCriarProcessoLicenciamento" runat="server" OnClick="linkCriarProcessoLicenciamento_Click"
                            Enabled="False">Criar processo de licenciamento</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;<asp:LinkButton ID="LinkButton4" runat="server" 
                            OnClientClick="javascript:history.back()">Cancelar/Voltar</asp:LinkButton>
                    </div>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="linkConfigurarLO" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript" language="javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            lp.Show();
        }
        function EndRequestHandler(sender, args) {
            lp.Hide();
        }
    </script>

</asp:Content>
