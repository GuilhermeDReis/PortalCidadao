<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Alvara.aspx.cs"
    Inherits="FEESC.Web.App.Peticoes.Alvara" Title="Petição Alvará Sanitário" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<%@ MasterType VirtualPath="~/Page.Master" %>

<script runat="server">
    
    public object GetValue(object obj)
    {
        if (obj == null)
            return 0;
        else
            return obj;
    }    
</script>

<%@ Register Src="../../../Controls/SelecionaAtos.ascx" TagName="SelecionaAtos" TagPrefix="uc1" %>
<%@ Register Src="../../../Controls/SelecionaClasseProdutosEmpresa.ascx" TagName="SelecionaClasseProdutosEmpresa"
    TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxCallback ID="ASPxCallback2" runat="server" ClientInstanceName="Callback">
        <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
    </dx:ASPxCallback>
    <div class="alinhamentoCentralizado">
        <asp:MultiView ID="MultiViewAlvara" runat="server">
            <asp:View ID="ViewGridAlvara" runat="server" OnActivate="ViewGridAlvara_Activate">
                <asp:Label ID="lbAlvaraInfo" runat="server" Text="lbAlvaraInfo"></asp:Label><br />
                <br />
                <asp:GridView ID="GridAlvara" runat="server" AutoGenerateColumns="false" OnRowDataBound="GridAlvara_RowDataBound"
                    OnRowCommand="GridAlvara_RowCommand" SelectedRowStyle-BackColor="#d4d0c8" BorderWidth="1px"
                    DataKeyNames="Id" OnSelectedIndexChanged="GridAlvara_SelectedIndexChanged" Width="600px">
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" ButtonType="Image" CancelText="Cancelar"
                            DeleteText="Excluir" EditText="Editar" InsertText="Inserir" NewText="Novo" SelectImageUrl="~/Images/icoSelecionar.gif"
                            SelectText="Selecionar" UpdateText="Atualizar" />
                        <asp:BoundField HeaderText="Situa&#231;&#227;o">
                            <ItemStyle Width="80px" HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Tipo Processo">
                            <ItemStyle Width="150px" HorizontalAlign="Left" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Processo" ShowHeader="False">
                            <ItemTemplate>
                                <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="false" CommandName="Processo"
                                    Text='<%# Eval("Processo") %>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Exercicio" HeaderText="Exerc&#237;cio" SortExpression="Exercicio">
                            <ItemStyle Width="80px" HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="DataPeticao" HeaderText="Peti&#231;&#227;o" SortExpression="DataPeticao"
                            DataFormatString="{0:d}">
                            <ItemStyle Width="80px" HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="DataEmissao" HeaderText="Emiss&#227;o" SortExpression="DataEmissao"
                            DataFormatString="{0:d}">
                            <ItemStyle Width="80px" HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="DataValidade" Visible="true" HeaderText="Validade" SortExpression="DataValidade"
                            DataFormatString="{0:d}">
                            <ItemStyle Width="80px" HorizontalAlign="Center" />
                        </asp:BoundField>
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
                <br />
                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/Pages/Visa/Taxas/ImpressaoTaxas.aspx"
                    Target="_parent">Impressão de taxas</asp:HyperLink><br />
                <asp:LinkButton ID="HlEnviar" runat="server" Enabled="false" OnClick="HlEnviar_Click">Enviar Arquivo</asp:LinkButton><br />
                <asp:HyperLink ID="linkFormulario" runat="server" Visible="false" NavigateUrl="~/Pages/Visa/Relatorio/FormularioPeticao.aspx"
                    Target="_parent">Formulário Petição</asp:HyperLink><br />
                <br />
                <br />
                <asp:Label ID="lbAlvaraAcoesInfo" runat="server"></asp:Label><br />
                <asp:Label ID="lbAlteracoesEndereco" runat="server" Font-Bold="True" Font-Overline="False"
                    ForeColor="Red"></asp:Label><br />
                &nbsp;<br />
                <asp:LinkButton ID="lkAlvaraInicial" runat="server" OnClick="lkAlvaraInicial_Click">Alvará Inicial</asp:LinkButton>&nbsp;&nbsp;
                <!--<asp:LinkButton ID="btnRevalidacaoAlvara" runat="server" OnClick="btnRevalidacaoAlvara_Click">Revalidação de Alvará</asp:LinkButton>&nbsp;&nbsp;-->
                <!--<asp:LinkButton ID="btnBaixaAlvara" runat="server" OnClick="btnBaixaAlvara_Click">Baixa de Alvará</asp:LinkButton>&nbsp;&nbsp;-->
                <asp:LinkButton ID="btnAltTecnico" runat="server" Enabled="false" OnClick="btnAltTecnico_Click">Manutenção de Responsável Técnico</asp:LinkButton>&nbsp;&nbsp;
                <asp:LinkButton ID="btnIncluirAto" runat="server" Enabled="false" OnClick="btnIncluirAto_Click">Inclusão de Atividade</asp:LinkButton>&nbsp;&nbsp;
                <asp:LinkButton ID="BtnSegundaVia" runat="server" Enabled="false" OnClick="BtnSegundaVia_Click">Segunda Via</asp:LinkButton>&nbsp;
                <asp:LinkButton ID="btnImprimir" runat="server" OnClick="btnImprimir_Click">Imprimir Alvará</asp:LinkButton><br />
                <br />
                <div class="alinhamentoCentralizado">
                    <ajax:TabContainer ID="TabContainerHistorico" runat="server" ActiveTabIndex="0" Width="99%"
                        AutoPostBack="true" Visible="false">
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
                <asp:Label ID="lbProcessoInfo" runat="server" Width="560px"></asp:Label>
                <br />
                <br />
                <asp:Label ID="lblDocExigida" runat="server" Font-Bold="True" Text="Documentação exigida:"
                    Visible="False"></asp:Label><br />
                <br />
                <asp:BulletedList ID="listaDocConsulta" runat="server" Width="560px">
                </asp:BulletedList>
                <asp:Label ID="lblLancamentos" runat="server" Font-Bold="True" Text="Lançamentos:"></asp:Label><asp:BulletedList
                    ID="ListaLancamentos" runat="server" Width="560px">
                </asp:BulletedList>
                <br />
                <asp:HyperLink ID="HyperLinkAdobe" runat="server" NavigateUrl="http://get.adobe.com/br/reader/"
                    Target="_blank" Visible="False">Você necessita do Adobe Reader instalado em sua máquina. Caso não possua clique aqui.</asp:HyperLink><br />
                <br />
                <asp:Button ID="btnResumoProcessso" runat="server" OnClick="Button1_Click" Text="Imprimir resumo do processo"
                    Visible="False" /></asp:View>
            <asp:View ID="ViewImovel" runat="server" OnActivate="ViewImovel_Activate">
                <asp:Label ID="Label3" runat="server" Text="Escolha o imóvel para o qual será feito a petição do alvará sanitário."></asp:Label>&nbsp;<br />
                <hr />
                <table id="tableEndereco" runat="server" style="width: 560px">
                    <tr>
                        <td style="padding-right: 3px; text-align: right;">
                            <asp:Label ID="Label4" runat="server" Text="CPF/CNPJ proprietário:"></asp:Label>
                        </td>
                        <td style="padding-right: 3px; width: 258px;">
                            <asp:TextBox ID="txtCPF_CNPJ_Imovel" runat="server"></asp:TextBox>
                            <asp:Label ID="Label11" runat="server" Font-Size="XX-Small" Text="Somente números"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding-right: 3px; text-align: right;">
                            <asp:Label ID="Label7" runat="server" Text="Bairro:"></asp:Label>
                        </td>
                        <td style="padding-right: 3px; width: 258px;">
                            <aquarium:DataViewLookup ID="DataViewLookupBairro" runat="server" AllowCreateItems="false"
                                AutoPostBack="true" DataController="BAIRRO" DataTextField="DESCRICAO" DataValueField="ID_BAIRRO">
                            </aquarium:DataViewLookup>
                        </td>
                        <td style="padding-right: 3px; text-align: right;">
                            <asp:Label ID="Label9" runat="server" Text="CEP:"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCep" runat="server"></asp:TextBox>
                            <ajax:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="99999\-999"
                                MaskType="None" TargetControlID="txtCep" ClearMaskOnLostFocus="false">
                            </ajax:MaskedEditExtender>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding-right: 3px; text-align: right;">
                            <asp:Label ID="Label8" runat="server" Text="Logradouro:"></asp:Label>
                        </td>
                        <td style="padding-right: 3px; width: 258px;">
                            <asp:DropDownList ID="DropDownListDescLograd" runat="server" DataSourceID="ODSLogradBairro"
                                DataTextField="DescricaoLogradouro" DataValueField="Id" Width="251px">
                                <asp:ListItem Value="0">SELECIONE</asp:ListItem>
                            </asp:DropDownList>
                            <asp:ObjectDataSource ID="ODSLogradBairro" runat="server" SelectMethod="getLogradourosBairro"
                                TypeName="FEESC.Model.BLL.Siatu.viLogradouroBairroBLL">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="DataViewLookupBairro" Name="idBairro" PropertyName="SelectedValue"
                                        Type="Int32" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        </td>
                        <td style="padding-right: 3px; text-align: right;">
                            <asp:Label ID="Label10" runat="server" Text="Número:"></asp:Label>
                        </td>
                        <td style="padding-right: 3px">
                            <asp:TextBox ID="txtNumero" runat="server"></asp:TextBox><ajax:MaskedEditExtender
                                ID="MaskedEditExtender2" runat="server" Mask="99999" TargetControlID="txtNumero">
                            </ajax:MaskedEditExtender>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:UpdatePanel ID="updatepanelImoveis" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Button ID="btPesquisaImovel" runat="server" OnClick="btPesquisaImovel_Click"
                            Text="Pesquisar  imovel" />
                        <br />
                        <br />
                        <hr />
                        <asp:UpdateProgress ID="UpdateProgressImoveis" runat="server" AssociatedUpdatePanelID="updatepanelImoveis"
                            DisplayAfter="0">
                            <ProgressTemplate>
                                <img src="../../../Images/wait.gif" alt="" />
                                <div class="mensagemprogresso">
                                    AGUARDE PESQUISANDO IMÓVEIS ......
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        <br />
                        <asp:GridView ID="GridImoveis" runat="server" EmptyDataText="Nenhum Imóvel selecionado"
                            AutoGenerateColumns="False" AllowPaging="True" DataKeyNames="Id" OnSelectedIndexChanged="GridImoveis_SelectedIndexChanged"
                            OnPageIndexChanging="GridImoveis_PageIndexChanging" SelectedRowStyle-BackColor="#d4d0c8"
                            BorderWidth="1px" Width="560px">
                            <Columns>
                                <asp:TemplateField ShowHeader="False">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="False" CommandName="Select"
                                            ImageUrl="~/Images/icoSelecionar.gif" Text="Selecionar" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="InscricaoCadastral" HeaderText="Inscri&#231;&#227;o cadastral"
                                    SortExpression="InscricaoCadastral" />
                                <asp:BoundField DataField="ProprietarioDireito" HeaderText="Propriet&#225;rio" SortExpression="ProprietarioDireito"
                                    Visible="False" />
                                <asp:BoundField DataField="LogradouroImovel" HeaderText="Logradouro" SortExpression="LogradouroImovel" />
                                <asp:BoundField DataField="NumeroImovel" HeaderText="N&#250;mero" SortExpression="NumeroImovel" />
                                <asp:BoundField DataField="ComplementoImovel" HeaderText="Complemento" SortExpression="ComplementoImovel" />
                                <asp:BoundField DataField="BairroImovel" HeaderText="Bairro" SortExpression="BairroImovel" />
                                <asp:BoundField DataField="CepImovel" HeaderText="Cep" SortExpression="CepImovel" />
                            </Columns>
                            <SelectedRowStyle BackColor="#D4D0C8" />
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
                &nbsp;
                <br />
                <asp:UpdatePanel ID="updatepanelUnidades" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lbUnidade" runat="server" Text="Escolha a unidade de avaliação:"></asp:Label><br />
                        <br />
                        <asp:GridView ID="gridUnidade" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
                            OnSelectedIndexChanged="gridUnidade_SelectedIndexChanged" DataSourceID="odsUnidade"
                            EmptyDataText="Nenhuma unidade selecionado" SelectedRowStyle-BackColor="#d4d0c8"
                            BorderWidth="1px" Width="560px">
                            <Columns>
                                <asp:TemplateField ShowHeader="False">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="False" CommandName="Select"
                                            ImageUrl="~/Images/icoSelecionar.gif" Text="Selecionar" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="UnidadeAvaliacao" HeaderText="Unidade avalia&#231;&#227;o"
                                    SortExpression="UnidadeAvaliacao" />
                                <asp:BoundField DataField="AreaConstruida" HeaderText="&#193;rea constru&#237;da"
                                    SortExpression="AreaConstruida" />
                                <asp:BoundField DataField="TipoUso" HeaderText="Tipo de uso" SortExpression="TipoUso" />
                                <asp:BoundField DataField="Tipologia" HeaderText="Tipologia" SortExpression="Tipologia" />
                            </Columns>
                            <SelectedRowStyle BackColor="#D4D0C8" />
                        </asp:GridView>
                        <asp:HiddenField ID="HiddenField" runat="server"></asp:HiddenField>
                        <asp:ObjectDataSource ID="odsUnidade" runat="server" SelectMethod="SelectByImovel"
                            TypeName="FEESC.Model.BLL.Siatu.ViImovelUnidadeBLL">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="GridImoveis" Name="idImovel" PropertyName="SelectedValue"
                                    Type="Int32" />
                                <asp:ControlParameter ControlID="HiddenField" Name="idPessoa" PropertyName="Value"
                                    Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                        <asp:UpdateProgress ID="UpdateProgressUnidades" runat="server" AssociatedUpdatePanelID="updatepanelUnidades"
                            DisplayAfter="0">
                            <ProgressTemplate>
                                <img src="../../../Images/wait.gif" alt="" />
                                AGUARDE CARREGANDO UNIDADES ......
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </ContentTemplate>
                </asp:UpdatePanel>
                &nbsp; &nbsp;
                <br />
                <br />
                <asp:Button ID="btnAnteriorImovel" runat="server" Text="Anterior" OnClick="SelecionaViewAnterior" />
                <asp:Button ID="btnProximoImovel" runat="server" Text="Próximo" OnClick="btnProximoImovel_Click" />
            </asp:View>
            <asp:View ID="ViewAto" runat="server" OnActivate="ViewAto_Activate">
                <asp:Label ID="Label5" runat="server" Text="Atividade mapeada conforme Atividade CNAE cadastrada junto a Prefeitura de Blumenau. Em caso de dúvida entre em contato através do número 3326-6807."
                    Width="560px"></asp:Label><br />
                <br />
                <uc1:SelecionaAtos ID="SelecionaAtos1" runat="server" />
                <br />
                <br />
                <asp:Button ID="btnAnteriorAto" runat="server" Text="Anterior" OnClick="SelecionaViewAnterior" />
                <asp:Button ID="btnProximoAto" runat="server" Text="Próximo" OnClick="btnProximoAto_Click" />
            </asp:View>
            <asp:View ID="ViewClasseProdutos" runat="server" OnActivate="ViewClasseProdutos_Activate">
                <br />
                <uc2:SelecionaClasseProdutosEmpresa ID="SelecionaClasseProdutos1" runat="server" />
                <br />
                <br />
                <asp:Button ID="btnAnteriorClasseProdutos" runat="server" Text="Anterior" OnClick="SelecionaViewAnterior" />
                <asp:Button ID="btnProximoClasseProdutos" runat="server" Text="Próximo" OnClick="btnProximoClasseProdutos_Click" />
            </asp:View>
            <asp:View ID="ViewTecnico" runat="server" OnActivate="ViewTecnico_Activate">
                <asp:Label ID="Label2" runat="server" Text="Para a atividade escolhida é necessário informar um Técnico Responsável."></asp:Label><br />
                <br />
                <asp:Label ID="Label1" runat="server" Text="Digite o CPF do Técnico Responsável:"></asp:Label>
                <asp:TextBox ID="txtCPF" runat="server"></asp:TextBox>
                <ajax:MaskedEditExtender ID="MaskedEditExtender3" runat="server" Mask="999\.999\.999\-99"
                    MaskType="None" TargetControlID="txtCPF">
                </ajax:MaskedEditExtender>
                <asp:Button ID="btnAddTec" runat="server" Text="Adicionar Técnico Responsável" OnClick="btnAddTec_Click"
                    Width="193px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:LinkButton ID="LinkButton2" runat="server" OnClick="LinkButton2_Click">Baixar Responsável Técnico</asp:LinkButton>
                <br />
                <br />
                <asp:GridView ID="GridTecnico" runat="server" AutoGenerateColumns="False" BorderWidth="1px"
                    EmptyDataText="Nenhum Responsável Técnico Adicionado" OnRowDataBound="GridTecnico_RowDataBound"
                    OnRowDeleting="GridTecnico_RowDeleting" OnRowUpdating="GridTecnico_RowUpdating"
                    SelectedRowStyle-BackColor="#d4d0c8" Width="550px">
                    <Columns>
                        <asp:TemplateField HeaderText="Nome">
                            <EditItemTemplate>
                                <asp:Label ID="lbPessoa" runat="server" Text='<%# Bind("Pessoa") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbPessoa" runat="server" Text='<%# Bind("Pessoa") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Conselho">
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlConselhoTecnico" runat="server" AppendDataBoundItems="True"
                                    DataSourceID="odsConselho" DataTextField="Sigla" DataValueField="Id" SelectedValue='<%# GetValue(Eval("ConselhoTecnico")) %>'>
                                    <asp:ListItem Value="0">Selecione</asp:ListItem>
                                </asp:DropDownList>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbConselho" runat="server" Text='<%# Bind("ConselhoTecnico") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Nº Conselho">
                            <ItemTemplate>
                                <asp:Label ID="lbNumero" runat="server" Text='<%# Bind("NroConselho") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TxtNrConselho" runat="server" Text='<%# Bind("NroConselho") %>'></asp:TextBox>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ações" ShowHeader="False">
                            <EditItemTemplate>
                                <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" CommandName="Update"
                                    Text="Salvar"></asp:LinkButton>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" CommandName="Delete"
                                    Text="Excluir" Visible="False"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <SelectedRowStyle BackColor="#D4D0C8" />
                </asp:GridView>
                <asp:ObjectDataSource ID="odsConselho" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.ConselhoTecnicoBLL">
                    <SelectParameters>
                        <asp:Parameter Name="ASort" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <br />
                <asp:Button ID="btnAnteriorTecnico" runat="server" OnClick="SelecionaViewAnterior"
                    Text="Anterior" />
                <asp:Button ID="btnProximoTecnico" runat="server" Text="Próximo" OnClick="btnProximoTecnico_Click" /></asp:View>
            <asp:View ID="ViewConcluir" runat="server" OnActivate="ViewConcluir_Activate">
                Ao clicar em Concluir o Sistema irá criar um processo de alvará sanitário com os
                seguintes dados:<br />
                <b>Tipo do Processo:</b>
                <asp:Label ID="lbTipoProcesso" runat="server" Text="Tipo do Processo" Width="462px"></asp:Label><br />
                <asp:Panel runat="server" ID="pnAtividades" Width="586px">
                    <b>Atividades:</b><br />
                    <asp:BulletedList ID="blAtividades" runat="server" Width="560px">
                    </asp:BulletedList>
                    <br />
                </asp:Panel>
                <asp:Panel runat="server" ID="pnClasseProdutos" Width="586px">
                    <b>Classe de Produtos que a empresa irá trabalhar:</b><br />
                    <asp:BulletedList ID="blClasseProdutos" runat="server" Width="560px">
                    </asp:BulletedList>
                    <br />
                </asp:Panel>
                <asp:Panel runat="server" ID="pnTecnico" Width="585px">
                    <b>Responsáveis Técnicos:</b><br />
                    <asp:BulletedList ID="blTecnicos" runat="server" Width="560px">
                    </asp:BulletedList>
                    <br />
                </asp:Panel>
                <asp:Panel runat="server" ID="pnDocumentos" Width="583px">
                    <asp:Label ID="lbDocInfo" runat="server" Font-Bold="True" Font-Size="14px" ForeColor="Navy"
                        Text="Esses são os documentos que devem ser anexados ao processo."></asp:Label><br />
                    <b>Documentos Necessários:</b><br />
                    <asp:BulletedList ID="blDocumentos" runat="server" Width="539px">
                    </asp:BulletedList>
                </asp:Panel>
                <div style="text-align: right; width: 40%">
                    <asp:Label ID="lblValorTotalAtos" runat="server" Font-Bold="False" Text="lblValorTotalAtos"
                        Font-Size="Small"></asp:Label><br />
                </div>
                <asp:Label ID="Label12" runat="server" Text="*Valor nominal, multa e juros serão calculados no momento da impressão, caso existam."></asp:Label><br />
                <asp:Label ID="lbConclusaoInfo" runat="server" Font-Bold="True" Font-Size="14px"
                    ForeColor="Green" Visible="False"></asp:Label>
                <asp:Label ID="lbProcesso" runat="server" Font-Bold="True" Font-Size="20px" ForeColor="Blue"
                    Visible="False" EnableTheming="False" Font-Names="Tahoma"></asp:Label><br />
                <asp:UpdatePanel ID="UpdatePanelIsencao" runat="server">
                    <ContentTemplate>
                        <asp:CheckBox ID="cbIsencao" runat="server" AutoPostBack="True" Font-Bold="True"
                            OnCheckedChanged="cbIsencao_CheckedChanged" Text="  Requerer isenção" Width="554px" /><br />
                        <asp:Label ID="lblDescIsencao" Text="Após requerer isenção o processo será analisado e sendo DEFERIDO os lançamentos serão cancelados."
                            runat="server" />
                        <br />
                        <br style="line-height: 5px" />
                        <asp:Label ID="lblIsencao" runat="server" Font-Names="Arial" Font-Size="8px" Width="548px"
                            BackColor="WhiteSmoke" ForeColor="Black"></asp:Label>
                        <br />
                        <br />
                        <asp:CheckBox ID="cbAceite" runat="server" AutoPostBack="True" Font-Bold="True" Text="  Aceito"
                            Visible="False" />
                        &nbsp;
                        <asp:CheckBox ID="cbNaoAceito" runat="server" AutoPostBack="True" Font-Bold="True"
                            OnCheckedChanged="cbNaoAceito_CheckedChanged" Text="  Não Aceito" Visible="False" />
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
                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="http://get.adobe.com/br/reader/"
                    Target="_blank">É necessario ter o Adobe Reader instalado em sua máquina. Caso não possua clique aqui.</asp:HyperLink><br />
                <br />
                <asp:Label ID="Label6" runat="server" Font-Bold="True" Font-Size="12px" ForeColor="Navy"
                    Text="Ao concluir você será direcionado para imprimir o resumo do processo e as taxas."></asp:Label><br />
                <br />
                <div style="width: 100%">
                    <div style="width: 80px; float: left;">
                        <asp:Button ID="btnDocAnterior" runat="server" Text="Anterior" OnClick="SelecionaViewAnterior" />
                    </div>
                    <div style="width: 100px; float: left;">
                        <dx:ASPxButton runat="server" ID="btConcluir" ClientInstanceName="btConcluir" Text="Concluir" AutoPostBack="true"
                            CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                            CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                            Width="80px" EnableCallBacks="False" OnClick="btConcluir_Click">
                            <ClientSideEvents Click="function(s, e) {
    //e.processOnServer = true;
     //btConcluir.SetEnabled(false);
     //Callback.PerformCallback();
     LoadingPanel.Show();
}" />
                        </dx:ASPxButton>
                    </div>
                </div>
            </asp:View>
            <asp:View ID="ViewFinal" runat="server">
            </asp:View>
        </asp:MultiView>
    </div>
    <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" Text="Aguarde..." ClientInstanceName="LoadingPanel"
        Modal="True" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
