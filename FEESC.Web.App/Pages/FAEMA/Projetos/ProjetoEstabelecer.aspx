<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="ProjetoEstabelecer.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.Projetos.AberturaProjeto" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Src="../../../WebUserControls/Licencas_LP_LI_LO.ascx" TagName="Licencas_LP_LI_LO"
    TagPrefix="uc1" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .floatLeft
        {
            float: left;
        }
        .grid
        {
            padding: 5px 5px 5px 5px;
        }
        .chkPermitirAbertura
        {
            padding-top: 10px;
            width: 100%;
        }
    </style>
    <div class="divConteudo">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" ClientInstanceName="lp"
                    Modal="True">
                </dx:ASPxLoadingPanel>
                <asp:Label ID="lblErro" runat="server" ForeColor="#CC0000" Visible="False" Width="100%"></asp:Label>
                <asp:Panel ID="pnlDetalhesProcesso" runat="server" Visible="False">
                    <feesc:DetalhesProcesso ID="DetalhesProcesso1" runat="server" />
                    <!-- <asp:LinkButton ID="linkVoltarConsulta" runat="server" OnClick="linkVoltarConsulta_Click"> 
                       (Clique aqui para selecionar outra consulta)</asp:LinkButton> -->
                </asp:Panel>
                <asp:MultiView ID="multiViewConsulta" runat="server" ActiveViewIndex="0">
                    <asp:View ID="viewConsulta" runat="server">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Listagem de consultas para Estabelecer realizadas."
                            Font-Size="Medium">
                        </dx:ASPxLabel>
                        <br />                     
                        <br />
                        <dx:ASPxGridView ID="gridConsultas1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" AutoGenerateColumns="False" KeyFieldName="Id" OnSelectionChanged="gridConsultas1_SelectionChanged">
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
                        <asp:Label ID="lblDesc" runat="server" Text="Para dar prosseguimento ao processo deve-se selecionar uma consulta."
                            Font-Bold="True" />
                        <br />
                        <br />
                        <dx:ASPxButton ID="btnProsseguir" runat="server" Text="Prosseguir" OnClick="btnProsseguir_Click"
                            Width="91px">
                        </dx:ASPxButton>
                    </asp:View>
                    <asp:View ID="viewDados" runat="server">
                        <div class="chkPermitirAbertura">
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Licenças requeridas" Font-Bold="False"
                                Font-Size="Medium">
                            </dx:ASPxLabel>
                            <feesc:LicencasRequeridasProjeto ID="LicencasRequeridasProjeto1" runat="server" />
                        </div>
                        <div class="chkPermitirAbertura">
                            <asp:CheckBox ID="chkPermitirAberturaProcesso" runat="server" AutoPostBack="True"
                                OnCheckedChanged="chkPermitirAberturaProcesso_CheckedChanged" Text="Já possuo as demais licenças e enviarei os arquivos digitalizados junto ao processo"
                                Visible="False" />
                            <br />
                            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Os processos para as licenças requeridas devem ser realizadas antes de dar prosseguimento ao processo.  "
                                Font-Bold="False" Font-Size="Smaller">
                            </dx:ASPxLabel>
                            <br />
                            <br />
                            <asp:LinkButton ID="linkProsseguir" runat="server" OnClick="linkProsseguir_Click"
                                BorderColor="#99CCFF" BorderStyle="Inset">Prosseguir</asp:LinkButton>
                        </div>
                    </asp:View>
                    <asp:View ID="viewResumoProcesso" runat="server">
                        <asp:Panel ID="pnlListaDocumentos" CssClass="chkPermitirAbertura" runat="server">
                            <feesc:ListaDocumentosRequeridos ID="ListaDocumentosRequeridos1" runat="server" />
                            <br />
                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Font-Bold="True" Text="O valor da taxa para análise do processo de licenciamento ambiental é de ">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblTaxa" runat="server" Text="R$">
                            </dx:ASPxLabel>
                            <br />
                            <br />
                            <asp:Button ID="btCriarProjeto" runat="server" OnClick="btCriarProjeto_Click" Text="Criar projeto" />
                        </asp:Panel>
                    </asp:View>
                </asp:MultiView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
