<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="dadosLicenca.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.dadosLicenca" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>






<%@ Register Assembly="DevExpress.XtraReports.v15.2.Web, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.XtraReports.Web" TagPrefix="dx" %>




<%@ Register Src="../../UserControl/Faema/Selecao/UploadArquivosFaema.ascx" TagName="UploadArquivosFaema" TagPrefix="uc1" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/Faema/Selecao/UcNovasSolicitacoes.ascx" TagPrefix="uc1" TagName="UcNovasSolicitacoes" %>

<%@ Register Src="../../UserControl/Faema/Selecao/LicenciamentoAmbiental/DocumentosFisicosProcesso.ascx" TagName="DocumentosFisicosProcesso" TagPrefix="uc2" %>
<%@ Register Src="~/UserControl/Generico/Formularios/FormFactory.ascx" TagPrefix="uc1" TagName="FormFactory" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .divEspacadoAbaixo {
            padding-bottom: 15px;
        }

        .divControl {
            padding-top: 15px;
        }

        .divConteudo2 {
            padding-left: 220px;
            font-size: 1.2em;
        }

        .semQuebra {
            float: left;
        }
    </style>
    <div class="divConteudo2">
        <asp:Label ID="lblErro" runat="server" Visible="False"></asp:Label>
        <asp:Panel ID="pnlProcesso" runat="server">
            <asp:Panel ID="pnlConsultaSelecionada" CssClass="divControl" runat="server" Visible="True">
                <feesc:DetalhesProcesso ID="DetalhesProcesso1" runat="server" />
            </asp:Panel>
            <dx:ASPxPanel ID="pnlProrrogacaoPrazo" runat="server" Width="620px" Visible="false">
                <PanelCollection>
                    <dx:PanelContent>
                        <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Prazo da documentação:"
                            Font-Size="Medium" Font-Bold="True">
                        </dx:ASPxLabel>
                        <br />
                        &nbsp;&nbsp;&nbsp;
                    <dx:ASPxLabel ID="ASPxLabel16" runat="server" Text="Data Limite para entrega da documentação: ">
                    </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblDataLimiteDocumentacao" runat="server" Text="ASPxLabel" Font-Bold="true">
                        </dx:ASPxLabel>
                        <br />
                        &nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lnkSolicitarProrrogacao" runat="server" OnClick="LinkButton2_Click">Solicitar prorrogação para cumprimento do parecer.</asp:LinkButton>
                        <dx:ASPxMemo ID="MemoProrog" runat="server" Text=" " AutoResizeWithContainer="True" Height="30px" ReadOnly="True" Width="616px">
                        </dx:ASPxMemo>
                    </dx:PanelContent>
                </PanelCollection>

            </dx:ASPxPanel>
            <br />
            <dx:ASPxPanel ID="pnlAlterarParametrosProcesso" runat="server" Width="80%" Theme="Office2010Silver" ClientVisible="False">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxLabel runat="server" Font-Bold="true" Font-Size="Large" Text="ATENÇÃO!: Foi solicitada a alteração dos parâmetros do requerimento do processo." Theme="Office2010Silver" ForeColor="#CC0000"></dx:ASPxLabel>
                        <br />
                        <br />
                        <dx:ASPxHyperLink ID="lnkAlterarParametroProcesso" Cursor="pointer" runat="server" Text="Clique aqui para fazer a alteração" Theme="Office2010Silver" Font-Size="Medium">
                        </dx:ASPxHyperLink>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
            <br />
            <asp:Panel ID="pnlProcessoDerivado" CssClass="divControl" runat="server" Visible="False">
                <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Processos complementares" Font-Size="Medium"
                    Font-Bold="True">
                </dx:ASPxLabel>
                <asp:GridView ID="gridProcessosDerivados" runat="server" AutoGenerateColumns="False"
                    CellPadding="4" ForeColor="#333333" GridLines="None" OnRowDataBound="gridProcessosDerivados_RowDataBound"
                    ShowHeader="False">
                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                    <Columns>
                        <asp:TemplateField HeaderText="Processo">
                            <ItemTemplate>
                                <dx:ASPxHyperLink ID="linkProcesso" runat="server" Text="Corte de vegetação 999/2011" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                    <EmptyDataTemplate>
                        &nbsp;&nbsp;&nbsp;<dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Não existe nenhum projeto complementar a este processo. Para abrir um processo complementar">
                        </dx:ASPxLabel>
                        <asp:LinkButton ID="linkAbrirProcessoComplementar" runat="server" Font-Bold="False"
                            Font-Names="Arial" Font-Size="9pt" OnClick="linkAbrirProcessoComplementar_Click">clique aqui.</asp:LinkButton>
                    </EmptyDataTemplate>
                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <EditRowStyle BackColor="#999999" />
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                </asp:GridView>
            </asp:Panel>
            <br />
            <asp:Label ID="lbCLAR" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red" Text="Informações sobre o CLAR: " Visible="False"></asp:Label>
            <br />
            <br />
            <asp:Label ID="LbIndefirido" runat="server" Font-Size="Small" ForeColor="Black" Text="Nos termos do art. 23-B do Código de Meio Ambiente de Blumenau (LC n.º747/2010) compete a Comissão de Licenciamento Ambiental e Recursos - CLAR: Art. 23-B Fica criada a Comissão de Licenciamento Ambiental e Recursos - CLAR, com as seguintes competências:&lt;br&gt;I - decidir, em grau de recurso, sobre o deferimento ou indeferimento de licença ambiental de atividades submetidas à realização de EIA/RIMA, de Estudo Ambiental Simplificado - EAS, de Estudo de Conformidade Ambiental - ECA, de Relatório Ambiental Prévio - RAP, Autorização Ambiental - AuA, de Autorização para Corte - AuC, Manejo de Vegetação, de Autorização de Terraplanagem - AuT e de parecer técnico conclusivo;&lt;br&gt;II - requerer complementação do parecer técnico conclusivo ou novas informações, ao responsável pelo processo;&lt;br&gt;III - julgar, no prazo de 60 (sessenta) dias, contados de sua protocolização, os recursos contra o deferimento ou indeferimento do pedido de licença ou autorização ambiental.&lt;br&gt;IV - julgar os Recursos Administrativos de Multas apresentado em julgamento de defesa administrativa." Visible="False" Font-Bold="True"></asp:Label>
            <br />
            <br />
            <br />
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="True" Font-Size="Medium" Text="Documentos exigidos: On-line">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text=" 1 - Somente arquivos PDF com o tamnaho máximo de 4MB cada.">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxLabel ID="ASPxLabel73" runat="server" Text="2 - Somente será possível reenviar arquivos enquanto a situação do processo for Aguardando Envio de Documentos e toda a documentação ON-LINE ainda não tiver sido enviada.">
            </dx:ASPxLabel>
            <br />
            <uc1:UploadArquivosFaema ID="UploadArquivosFaema1" runat="server" />
            <br />
            <br />
            <br />
            <br />

            <div id="divDocumentacaoFisica" class="divEspacadoAbaixo">
                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Font-Bold="True" Font-Size="Medium" Text="Documentos exigidos: Físicos">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxLabel ID="lblMsgDocumentacaoFisica" runat="server" ForeColor="Black" Text=" 1- Imprima as orientações para entrega da documentação física.">
                </dx:ASPxLabel>
                <br />
                <uc2:DocumentosFisicosProcesso ID="UcDocumentosFisicos" runat="server" />
                <br />
                <br />
                <asp:LinkButton ID="linkImprimirCapa" runat="server" OnClick="linkImprimirCapa_Click">Clique aqui para imprimir orientações para entrega da documentação</asp:LinkButton>
            </div>
            <dx:ASPxLabel ID="ASPxLabel71" runat="server" Font-Bold="True" Font-Size="Medium" Text="Solicitações do processo">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="As solicitações devem ser realizadas e logo após informar para dar prosseguimento ao processo. ">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="É possível anexar arquivos as solicitações realizadas. Obs: o envio de arquivo é opcional.">
            </dx:ASPxLabel>
            <br />
            <uc1:UcNovasSolicitacoes runat="server" ID="UcNovasSolicitacoes" />
            <br />
            <asp:Panel ID="Panel1" runat="server" Visible="false">
                <div id="pendencias-documentacao" class="divEspacadoAbaixo">
                    <dx:ASPxLabel ID="ASPxLabel10" runat="server" Font-Bold="True" Font-Size="Medium" Text="Pendências na documentação">
                    </dx:ASPxLabel>
                    <asp:GridView ID="gridPendencias" runat="server" AutoGenerateColumns="False" CellPadding="4" CellSpacing="8" ForeColor="#333333" GridLines="None" OnRowDataBound="gridPendencias_RowDataBound" ShowHeader="False">
                        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                        <Columns>
                            <asp:TemplateField HeaderText="Documento">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblDocumento" runat="server">Documento</asp:Label>
                                </ItemTemplate>
                                <ControlStyle ForeColor="Black" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Data de envio">
                                <ItemTemplate>
                                    <asp:Label ID="lblDataEnvio" runat="server" ForeColor="Black"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Parecer" HeaderText="Pendencia">
                                <ControlStyle ForeColor="Black" />
                                <ItemStyle ForeColor="Black" />
                            </asp:BoundField>
                        </Columns>
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <EditRowStyle BackColor="#999999" />
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    </asp:GridView>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlLicencasRequeridas" runat="server" CssClass="divEspacadoAbaixo">
                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Font-Bold="False" Font-Size="Medium" Text="Licenciamentos requeridos">
                </dx:ASPxLabel>
                <feesc:LicencasRequeridasProjeto ID="LicencasRequeridasProjeto1" runat="server" />
            </asp:Panel>
            <asp:Panel ID="pnlAlvaras" runat="server" CssClass="divEspacadoAbaixo" Font-Size="Medium">
                <dx:ASPxLabel ID="lblDocumentosDisponiveis" runat="server" Font-Bold="False" Font-Size="Medium" Text="Alvarás disponíves">
                </dx:ASPxLabel>
                <br />
                <asp:MultiView ID="mvAlvaras" runat="server">
                    <asp:View ID="viewAlvaraInstalacaoLocalizacao" runat="server" OnActivate="viewAlvaraInstalacaoLocalizacao_Activate">
                        <asp:LinkButton ID="linkAlvaraLocalizacao" runat="server" OnClick="linkAlvaraLocalizacao_Click">Alvará de localização/instalação</asp:LinkButton>
                        <br />
                        <asp:Label ID="lblAlvLocalizacao" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Small" Text="Label"></asp:Label>
                    </asp:View>
                    <asp:View ID="viewAlvaraFuncionamento" runat="server" OnActivate="viewAlvaraFuncionamento_Activate">
                        <asp:LinkButton ID="linkAlvaraFuncionamento" runat="server" OnClick="linkAlvaraFuncionamento_Click">Alvará de funcionamento</asp:LinkButton>
                        <br />
                        <asp:Label ID="lblAlvaraFuncionamento" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Small" Text="Label"></asp:Label>
                    </asp:View>
                    <asp:View ID="viewLicencaAmbiental" runat="server">
                        <asp:LinkButton ID="linkLicencaAmbiental" runat="server" OnClick="linkLicencaAmbiental_Click">Licença de operação</asp:LinkButton>
                    </asp:View>
                </asp:MultiView>
            </asp:Panel>
            <div class="divEspacadoAbaixo">
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Bold="True" Font-Size="Medium" Text="Ocorrências do processo">
                </dx:ASPxLabel>
                <br />
                <faema:listaOcorrenciasProcesso ID="listaOcorrenciasProcesso1" runat="server" />
            </div>
            <div class="divEspacadoAbaixo">
                <dx:ASPxLabel ID="ASPxLabel6" runat="server" Font-Bold="True" Font-Size="Medium" Text="Taxas">
                </dx:ASPxLabel>
                <feesc:LancamentosProcesso ID="lancamentosProcesso" runat="server" />
                 <asp:Label ID="lbTarifa" runat="server" Font-Bold="True" Font-Size="X-Small" Text="PARA RECORRER AO INDEFERIMENTO SERÁ COBRADO UMA TARIFA  NO VALOR DE R$300.00" Visible="False"></asp:Label>
                 <dx:ASPxButton ID="btnRecorrer" runat="server" Height="22px" Text="Recorrer ao Indeferimento"
                    Width="130px" OnClick="btnRecorrer_click" Theme="Office2010Silver" Visible="False">
                </dx:ASPxButton>
            </div>
            </asp:Panel>
        <asp:Panel ID="pnlOpcoes" CssClass="divControl" runat="server">
            <dx:ASPxButton ID="btnImprimirResumo" runat="server" Height="22px" Text="Imprimir resumo do processo"
                Width="190px" OnClick="btnImprimirResumo_Click" CssClass="semQuebra" Theme="Office2010Silver">
            </dx:ASPxButton>
            <div style="float: left">
                <dx:ASPxButton ID="btImprimirLicenca" runat="server" Height="22px" Text="Imprimir licença"
                    Width="130px" OnClick="btImprimirLicenca_Click" Theme="Office2010Silver">
                </dx:ASPxButton>
            </div>
            <dx:ASPxButton ID="btRequerimento" runat="server" Text="Requerimento" Height="22px" Width="130px"
                OnClick="btRequerimento_Click" Visible="False" Theme="Office2010Silver">
            </dx:ASPxButton>
            <dx:ASPxButton ID="btnCancelarProcesso" runat="server" ClientInstanceName="btnCancelarProcesso" Height="22px" OnClick="btnCancelarProcesso_Click" Text="Cancelar processo" Theme="Office2010Silver">
            </dx:ASPxButton>
        </asp:Panel>
        <asp:Panel ID="divRenovacao" CssClass="divControl" runat="server" Visible="False">
            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Validade" Font-Bold="False" Font-Size="Medium">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxLabel ID="lblValidadeLicenca" runat="server" Text="Esta licença é válida até o dia 05/01/2000, tendo como data limite para solicitar a renovação o dia 25/12/2005.">
            </dx:ASPxLabel>
            <br />
            <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">Clique 
            aqui para solicitar a renovação.</asp:LinkButton>
        </asp:Panel>
        <br />
    </div>
</asp:Content>
