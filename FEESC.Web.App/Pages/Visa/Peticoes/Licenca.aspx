<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Licenca.aspx.cs"
    Inherits="FEESC.Web.App.Peticoes.Licenca" Title="Petição Alvará Sanitário" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Src="../../../Controls/SelecionaAtos.ascx" TagName="SelecionaAtos" TagPrefix="uc1" %>
<%@ Register Src="../../../Controls/SelecionaClasseProdutosEmpresa.ascx" TagName="SelecionaClasseProdutosEmpresa"
    TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxCallback ID="ASPxCallback2" runat="server" ClientInstanceName="Callback">
        <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
    </dx:ASPxCallback>
    <div class="alinhamentoCentralizado">
        <asp:MultiView ID="MultiViewLicenca" runat="server">
            <asp:View ID="ViewInicial" runat="server" OnActivate="ViewInicial_Activate">
                <asp:GridView ID="GridLicenca" runat="server" AutoGenerateColumns="False" AllowPaging="True"
                    DataSourceID="odsLicenca" OnRowCommand="GridLicenca_RowCommand" EmptyDataText="Sua empresa ainda não possui uma Licença de Transporte"
                    DataKeyNames="Id" SelectedRowStyle-BackColor="#d4d0c8" OnSelectedIndexChanged="GridLicenca_SelectedIndexChanged"
                    OnRowDataBound="GridLicenca_RowDataBound" Width="100%" PageSize="20">
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" ButtonType="Image" CancelText="Cancelar"
                            DeleteText="Excluir" EditText="Editar" InsertText="Inserir" NewText="Novo" SelectImageUrl="~/Images/icoSelecionar.gif"
                            SelectText="Selecionar" UpdateText="Atualizar" />
                        <asp:BoundField HeaderText="Situa&#231;&#227;o" />
                        <asp:TemplateField HeaderText="Processo" ShowHeader="False">
                            <ItemTemplate>
                                <asp:LinkButton ID="lkProcesso" runat="server" CausesValidation="false" CommandName="Select"
                                    Text='<%# Eval("Processo")%>' CommandArgument="Processo"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Exercicio" HeaderText="Ano" SortExpression="Exercicio" />
                        <asp:BoundField DataField="DataPeticao" HeaderText="Peti&#231;&#227;o" SortExpression="DataPeticao"
                            DataFormatString="{0:d}" />
                        <asp:BoundField DataField="DataEmissao" HeaderText="Emiss&#227;o" SortExpression="DataEmissao"
                            DataFormatString="{0:d}" />
                        <asp:BoundField DataField="DataValidade" Visible="true" HeaderText="Validade" SortExpression="DataValidade"
                            DataFormatString="{0:d}" />
                        <asp:BoundField DataField="Placa" HeaderText="Placa" SortExpression="Placa" />
                        <asp:TemplateField HeaderText="Revalidar" ShowHeader="False">
                            <ItemTemplate>
                                <asp:LinkButton ID="lkRevalidar" runat="server" CausesValidation="false" CommandArgument="Revalidar"
                                    CommandName="Select" Text="Revalidar"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Baixar" ShowHeader="False">
                            <ItemTemplate>
                                <asp:LinkButton ID="lkBaixar" runat="server" CausesValidation="false" CommandArgument="Baixar"
                                    CommandName="Select" Text="Baixar"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <SelectedRowStyle BackColor="#D4D0C8" />
                </asp:GridView>
                <asp:ObjectDataSource ID="odsLicenca" runat="server" SelectMethod="GetLicencaTransportesPortal"
                    TypeName="FEESC.Model.BLL.Visa.LicencaTransporteBLL" OnSelecting="odsLicenca_Selecting">
                    <SelectParameters>
                        <asp:SessionParameter Name="pessoa" SessionField="PESSOA_LOGADA_PORTAL" Type="Object" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <br />
                <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/Pages/ArquivoUpload.aspx"
                    Target="_parent">Enviar Arquivo</asp:HyperLink><br />
                <asp:HyperLink ID="linkFormulario" runat="server" Visible="true" NavigateUrl="~/Pages/Visa/Relatorio/FormularioPeticao.aspx"
                    Target="_parent">Formulário Petição</asp:HyperLink><br />
                Clique no link Licença Inicial para fazer a primeira Licença de Transporte do seu
                veículo.<br />
                <asp:LinkButton ID="lkLicencaInicial" runat="server" OnClick="lkLicencaInicial_Click"
                    Enabled="true">Licença Inicial</asp:LinkButton>&nbsp;&nbsp;
                <asp:LinkButton ID="btnSegundaVia" runat="server" OnClick="btnSegundaVia_Click" Enabled="False">Segunda Via</asp:LinkButton>
                &nbsp;
                <asp:LinkButton ID="btnImpressao" runat="server" OnClick="btnImpressao_Click" Enabled="False">Impressão de licença</asp:LinkButton><br />
                <br />
                <div class="alinhamentoCentralizado">
                    <ajax:TabContainer ID="TabContainerHistorico" runat="server" ActiveTabIndex="0" Width="99%"
                        AutoPostBack="true" Visible="false">
                        <ajax:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel1">
                            <HeaderTemplate>
                                Histórico do Processo
                            </HeaderTemplate>
                            <ContentTemplate>
                                <div id="div1" runat="server" />
                                <aquarium:DataViewExtender ID="DataViewExtender2" runat="server" Controller="HISTORICO_PROCESSO"
                                    TargetControlID="div1" />
                            </ContentTemplate>
                        </ajax:TabPanel>
                    </ajax:TabContainer>
                </div>
                <asp:Label ID="lbProcessoInfo" runat="server"></asp:Label><br />
            </asp:View>
            &nbsp;&nbsp;&nbsp;
            <asp:View ID="ViewAto" runat="server" OnActivate="ViewAto_Activate">
                <asp:Label ID="Label5" runat="server" Text="Atividades mapeadas conforme Atividade CNAE cadastrada junto a Prefeitura de Blumenau. Em caso de dúvida entre em contato através do número 3326-6807."
                    Width="100%"></asp:Label><br />
                <br />
                <uc1:SelecionaAtos ID="SelecionaAtos1" runat="server" />
                <br />
                <asp:Button ID="btnAnteriorAto" runat="server" OnClick="SelecionaViewAnterior" Text="Anterior" /><asp:Button
                    ID="btnProximoAto" runat="server" OnClick="btnProximoAto_Click" Text="Próximo" />
            </asp:View>
            <asp:View ID="ViewClasseProdutos" runat="server" OnActivate="ViewClasseProdutos_Activate">
                <br />
                <uc2:SelecionaClasseProdutosEmpresa ID="SelecionaClasseProdutos1" runat="server" />
                <br />
                <br />
                <asp:Button ID="btnAnteriorClasseProdutos" runat="server" Text="Anterior" OnClick="SelecionaViewAnterior" />
                <asp:Button ID="btnProximoClasseProdutos" runat="server" Text="Próximo" OnClick="btnProximoClasseProdutos_Click" />
            </asp:View>
            <asp:View ID="ViewVeiculo" runat="server">
                Preencha as informações do seu veículo:<br />
                <table cellpadding="0" cellspacing="0">
                    <tr>
                        <td style="height: 23px">
                            <asp:Label ID="Label1" runat="server" Text="Placa:"></asp:Label>
                        </td>
                        <td style="width: 200px; height: 23px;">
                            <asp:TextBox ID="txtPlaca" runat="server" Width="200px" MaxLength="7"></asp:TextBox>
                            <ajax:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Mask="AAA9999" MaskType="None"
                                TargetControlID="txtPlaca" PromptCharacter="">
                            </ajax:MaskedEditExtender>
                        </td>
                        <td style="width: 200px; height: 23px;">
                            &nbsp;<asp:TextBox ID="TextBox1" runat="server" ForeColor="Red" Width="187px" ReadOnly="true"
                                BorderStyle="None">Esse campo &#233; obrigat&#243;rio.</asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 23px">
                            <asp:Label ID="Label2" runat="server" Text="Renavam:"></asp:Label>
                        </td>
                        <td style="height: 23px; width: 200px;">
                            <asp:TextBox ID="txtRenavam" runat="server" Width="200px" MaxLength="9"></asp:TextBox>
                            <ajax:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="999999999"
                                MaskType="None" TargetControlID="txtRenavam" PromptCharacter="">
                            </ajax:MaskedEditExtender>
                        </td>
                        <td style="width: 200px; height: 23px">
                            &nbsp;<asp:TextBox ID="TextBox2" runat="server" ForeColor="Red" Width="186px" ReadOnly="true"
                                BorderStyle="None">Esse campo &#233; obrigat&#243;rio.</asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 23px">
                            <asp:Label ID="Label3" runat="server" Text="Marca/Modelo:"></asp:Label>
                        </td>
                        <td style="height: 23px; width: 200px;">
                            <asp:TextBox ID="txtModelo" runat="server" Width="200px"></asp:TextBox>
                        </td>
                        <td style="width: 200; height: 23px">
                            &nbsp;<asp:TextBox ID="TextBox3" runat="server" ForeColor="Red" Width="187px" ReadOnly="true"
                                BorderStyle="None">Esse campo &#233; obrigat&#243;rio.</asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 23px">
                            <asp:Label ID="Label4" runat="server" Text="Nome do Proprietário:"></asp:Label>
                        </td>
                        <td style="height: 23px; width: 200px;">
                            <asp:TextBox ID="txtProprietario" runat="server" Width="200px"></asp:TextBox>
                        </td>
                        <td style="width: 200px; height: 23px">
                            &nbsp;<asp:TextBox ID="TextBox4" runat="server" ForeColor="Red" Width="188px" ReadOnly="true"
                                BorderStyle="None">Esse campo &#233; obrigat&#243;rio.</asp:TextBox>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:Button ID="btnAnteriorVeiculo" runat="server" OnClick="SelecionaViewAnterior"
                    Text="Anterior" />
                <asp:Button ID="btnProximoVeiculo" runat="server" OnClick="btnProximoVeiculo_Click"
                    Text="Próximo" />
            </asp:View>
            <asp:View ID="ViewFinal" runat="server" OnActivate="ViewFinal_Activate">
                Ao clicar em Concluir será criado um processo de Licença de Transporte com os seguintes
                dados:<br />
                <b>Tipo do Processo:</b>
                <asp:Label ID="lbTipoProcesso" runat="server" Text="Tipo do Processo"></asp:Label><br />
                <b>Placa:</b>
                <asp:Label ID="lbPlaca" runat="server" Text="Placa"></asp:Label><br />
                <b>Renavam:</b>
                <asp:Label ID="lbRenavam" runat="server" Text="Renavam"></asp:Label><br />
                <b>Marca/Modelo:</b>
                <asp:Label ID="lbMarca" runat="server" Text="Marca"></asp:Label><br />
                <b>Nome do Proprietário:</b>
                <asp:Label ID="lbProprietario" runat="server" Text="Nome do Proprietário"></asp:Label><br />
                <br />
                <asp:Panel runat="server" ID="pnAtividades" Width="100%">
                    <b>Atividades:</b><br />
                    <asp:BulletedList ID="blAtividades" runat="server" Width="100%">
                    </asp:BulletedList>
                    <br />
                </asp:Panel>
                <asp:Panel runat="server" ID="pnClasseProdutos" Width="586px">
                    <b>Classe de Produtos que a empresa irá trabalhar:</b><br />
                    <asp:BulletedList ID="blClasseProdutos" runat="server" Width="560px">
                    </asp:BulletedList>
                    <br />
                </asp:Panel>
                <br />
                <asp:Panel runat="server" ID="pnDocumentos" Width="100%">
                    <asp:Label ID="lbDocInfo" runat="server" Font-Bold="True" Font-Size="12px" ForeColor="Navy"
                        Text="Esses são os documentos que devem ser anexados ao processo." Width="100%"></asp:Label><br />
                    <b>Documentos Necessários:</b><br />
                    <asp:BulletedList ID="blDocumentos" runat="server" Width="100%">
                    </asp:BulletedList>
                </asp:Panel>
                <br />
                <div style="text-align: right; width: 40%">
                    <asp:Label ID="lblValorTotalAtos" runat="server" Text="lblValorTotalAtos" Font-Bold="False"
                        Font-Size="Small" BorderStyle="None" Font-Strikeout="False"></asp:Label>
                </div>
                <asp:Label ID="Label12" runat="server" Text="*Valor nominal, multa e juros serão calculados no momento da impressão, caso existam."></asp:Label><br />
                &nbsp;<br />
                <asp:Label ID="lbConclusaoInfo" runat="server" Font-Bold="True" Font-Size="14px"
                    ForeColor="Green" Visible="False"></asp:Label>
                <asp:Label ID="lbProcesso" runat="server" Font-Bold="True" Font-Size="20px" ForeColor="Blue"
                    Visible="False" EnableTheming="False" Font-Names="Tahoma"></asp:Label>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:CheckBox ID="cbIsencao" runat="server" Font-Bold="True" Text="  Requerer isenção"
                            Width="200px" AutoPostBack="True" OnCheckedChanged="cbIsencao_CheckedChanged" /><br />
                        <br />
                        <br style="line-height: 5px;" />
                        <asp:Label ID="lblIsencao" runat="server" Width="548px" Font-Size="10px" Font-Names="Arial"
                            BackColor="WhiteSmoke"></asp:Label>
                        <br />
                        <br />
                        <asp:CheckBox ID="cbAceite" runat="server" Font-Bold="True" Text="  Aceito" AutoPostBack="True"
                            Visible="False" />&nbsp;&nbsp;
                        <asp:CheckBox ID="cbNaoAceito" runat="server" Font-Bold="True" OnCheckedChanged="cbNaoAceito_CheckedChanged"
                            Text="  Não Aceito" AutoPostBack="True" Visible="False" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <dx:ASPxPanel ID="pnlSolicitacaoUsoSaldo" runat="server" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent>
                            <asp:CheckBox ID="chkSolicitarUsoSaldo" Font-Bold="true" Text="Solicitar uso do saldo disponível"
                                runat="server" /><br />
                            Existe um saldo oriundo de alvarás anteriores que pode ser utilizado para reduzir
                            o valor da taxa do alvará atual. Ao solicitar utilização deste saldo, somente será
                            emitida a taxa de expediente. A taxa do alvará será emitida após a análise da solicitação.
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
                <br />
                <div style="width: 100%">
                    <div style="width: 80px; float: left;">
                        <asp:Button ID="btnAnteriorFinal" runat="server" OnClick="SelecionaViewAnterior"
                            Text="Anterior" />
                    </div>
                    <div style="width: 100px; float: left;">
                        <dx:ASPxButton runat="server" ID="btConcluir" ClientInstanceName="btConcluir" Text="Concluir"
                            UseSubmitBehavior="False" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                            CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                            Width="80px" EnableCallBacks="False" OnClick="btConcluir_Click">
                            <ClientSideEvents CheckedChanged="function(s, e) {
}" Click="function(s, e) {
     Callback.PerformCallback();
     LoadingPanel.Show();
}" />
                        </dx:ASPxButton>
                    </div>
                </div>
            </asp:View>
            <asp:View ID="ViewResumo" runat="server">
                <b>
                    <div class="alinhamentoCentralizado">
                        <ajax:TabContainer ID="TabContainerHistorico1" runat="server" ActiveTabIndex="0"
                            Width="99%" AutoPostBack="true" Visible="false">
                            <ajax:TabPanel ID="TabPanel1" runat="server" HeaderText="TabPanel1">
                                <HeaderTemplate>
                                    Histórico do Processo
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <div id="div5" runat="server" />
                                    <aquarium:DataViewExtender ID="DataViewExtender1" runat="server" Controller="HISTORICO_PROCESSO"
                                        TargetControlID="div5" />
                                </ContentTemplate>
                            </ajax:TabPanel>
                        </ajax:TabContainer>
                    </div>
                    <asp:Label ID="lblResumoERP" runat="server" Font-Bold="False"></asp:Label><br />
                    <br />
                    Tipo do Processo:</b>
                <asp:Label ID="Label6" runat="server" Text="Tipo do Processo"></asp:Label><br />
                <b>Placa:</b>
                <asp:Label ID="Label7" runat="server" Text="Placa"></asp:Label><br />
                <b>Renavam:</b>
                <asp:Label ID="Label8" runat="server" Text="Renavam"></asp:Label><br />
                <b>Marca/Modelo:</b>
                <asp:Label ID="Label9" runat="server" Text="Marca"></asp:Label><br />
                <b>Nome do Proprietário:</b>
                <asp:Label ID="Label10" runat="server" Text="Nome do Proprietário"></asp:Label><br />
                <br />
                <asp:Panel runat="server" ID="Panel1" Width="554px">
                    <b>Atividades:</b><br />
                    <asp:BulletedList ID="blAtividadeResumo" runat="server" Width="560px">
                    </asp:BulletedList>
                    <br />
                </asp:Panel>
                <asp:Panel runat="server" ID="Panel2" Width="554px">
                    <b>Documentos Necessários:</b><br />
                    <asp:BulletedList ID="blDocResumo" runat="server" Width="560px">
                    </asp:BulletedList>
                </asp:Panel>
                <br />
                <asp:Label ID="lblLancamentos" runat="server" Font-Bold="True" Text="Lançamentos:"></asp:Label><asp:BulletedList
                    ID="ListaLancamentos" runat="server" Width="560px">
                </asp:BulletedList>
                <asp:HyperLink ID="HyperLinkAdobe" runat="server" NavigateUrl="http://get.adobe.com/br/reader/"
                    Target="_blank" Visible="False">Você necessita do Adobe Reader instalado em sua máquina. Caso não possua click aqui.</asp:HyperLink><br />
                <br />
                <asp:Button ID="btnResumoProcessso" runat="server" OnClick="Button1_Click" Text="Imprimir resumo do processo" />&nbsp;
                <asp:Button ID="Button1" runat="server" OnClick="SelecionaViewAnterior" Text="Anterior" /></asp:View>
        </asp:MultiView>
    </div>
    <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" Text="Aguarde..." ClientInstanceName="LoadingPanel"
        Modal="True" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
