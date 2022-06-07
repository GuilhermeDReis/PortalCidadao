<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="Terraplanagem.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.Terraplanagem" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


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
            padding-left: 15px;
        }
        .secao
        {
            padding-top: 25px;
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
    </style>
    <div class="divConteudo2">
        <asp:MultiView ID="mvAberturaDetalhes" runat="server" ActiveViewIndex="0">
            <asp:View ID="viewAbertura" runat="server">
                <div id="titulo">
                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="LICENÇA PARA TERRAPLANAGEM" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                        CssPostfix="Aqua" Font-Bold="True" Font-Size="Medium">
                    </dx:ASPxLabel>
                </div>
                <asp:MultiView ID="mvLocalizacaoImovel" runat="server" ActiveViewIndex="0">
                    <asp:View ID="viewLocalizacaoImovel" runat="server">
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Localize o imóvel abaixo para dar entrada na solicitação de licença para corte de vegetação.">
                        </dx:ASPxLabel>
                        <dx:ASPxPageControl ID="pcLocalizacao" runat="server" ActiveTabIndex="0" 
                            Width="100%">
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
                                                            <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="false" CommandName="Selecionar"
                                                                Text="Selecionar" CommandArgument='<%# Bind("Id") %>'></asp:LinkButton></ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="LogradouroImovel" HeaderText="Logradouro" />
                                                    <asp:BoundField DataField="NumeroImovel" HeaderText="Número" />
                                                    <asp:BoundField DataField="BairroImovel" HeaderText="Bairro" />
                                                    <asp:BoundField DataField="CepImovel" HeaderText="CEP" />
                                                </Columns>
                                                <EmptyDataTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text="Não foi encontrado um imóvel em seu nome."></asp:Label><br />
                                                    <asp:LinkButton ID="linkLocalizarImovel" runat="server" OnClick="linkLocalizarImovel_Click">Clique 
                                                    aqui para localizar um imóvel</asp:LinkButton></EmptyDataTemplate>
                                            </asp:GridView>
                                        </dx:ContentControl>
                                    </ContentCollection>
                                </dx:TabPage>
                                <dx:TabPage Name="tabLocalizar" Text="Localizar imóvel">
                                    <ContentCollection>
                                        <dx:ContentControl ID="ContentControl2" runat="server">
                                            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Zona:" Font-Bold="True">
                                            </dx:ASPxLabel>
                                            <div class="identado15px">
                                                <dx:ASPxRadioButton ID="rbUrbana" CssClass="semQuebraLinha" runat="server" GroupName="zona"
                                                    Text="Urbana" AutoPostBack="True" OnCheckedChanged="rbUrbana_CheckedChanged">
                                                </dx:ASPxRadioButton>
                                                <dx:ASPxRadioButton ID="rbRural" CssClass="semQuebraLinha" runat="server" GroupName="zona"
                                                    Text="Rural" AutoPostBack="True" OnCheckedChanged="rbRural_CheckedChanged">
                                                </dx:ASPxRadioButton>
                                            </div>
                                            <asp:MultiView ID="mvZonaImovel" runat="server">
                                                <asp:View ID="viewUrbano" runat="server">
                                                    <asp:Panel ID="pnlImovelUrbano" CssClass="secao" runat="server">
                                                        <div class="divEnderecoLinha">
                                                            <span class="semQuebraLinha">
                                                                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Bairro:">
                                                                </dx:ASPxLabel>
                                                                <br />
                                                                <asp:DropDownList ID="comboBairro" runat="server" AutoPostBack="True" DataTextField="Descricao"
                                                                    DataValueField="Id" Font-Size="X-Small" OnSelectedIndexChanged="comboBairro_SelectedIndexChanged"
                                                                    Width="152px">
                                                                </asp:DropDownList>
                                                            </span><span class="semQuebraLinha">
                                                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Logradouro:">
                                                                </dx:ASPxLabel>
                                                                <br />
                                                                <asp:DropDownList ID="comboLogradouro" runat="server" DataTextField="Descricao" DataValueField="Id"
                                                                    Enabled="False" Font-Size="X-Small" Width="210px">
                                                                </asp:DropDownList>
                                                            </span><span>
                                                                <dx:ASPxLabel ID="ASPxLabel38" runat="server" Text="Número:">
                                                                </dx:ASPxLabel>
                                                                <br />
                                                                <dx:ASPxTextBox ID="txtNumero" runat="server" MaxLength="8" Width="50px">
                                                                </dx:ASPxTextBox>
                                                            </span>
                                                        </div>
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
                                                        <asp:Panel ID="pnlResultadoPesquisaImoveis" runat="server" CssClass="pnlResultadoPesquisaImoveis"
                                                            Visible="False">
                                                            <asp:GridView ID="gridResultadoPesquisaImoveis" runat="server" AutoGenerateColumns="False"
                                                                CellPadding="4" CellSpacing="6" EmptyDataText="Não foi encontrado nenhum imóvel que atenda os critérios"
                                                                ForeColor="#333333" GridLines="None" OnRowCommand="gridResultadoPesquisaImoveis_RowCommand"
                                                                OnRowDataBound="gridResultadoPesquisaImoveis_RowDataBound" AllowPaging="True"
                                                                OnPageIndexChanging="gridResultadoPesquisaImoveis_PageIndexChanging" 
                                                                PageSize="20">
                                                                <Columns>
                                                                    <asp:TemplateField ShowHeader="False">
                                                                        <ItemTemplate>
                                                                            <asp:HiddenField ID="hfId" runat="server" Value='<%# Bind("IdLote") %>' />
                                                                            <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="false" CommandArgument='<%# Bind("IdLote") %>'
                                                                                CommandName="selecionar" Text="Selecionar"></asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Logradouro">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblLogradouro" runat="server" Text='<%# Bind("LogradouroImovel") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                        <EditItemTemplate>
                                                                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("LogradouroImovel") %>'></asp:TextBox>
                                                                        </EditItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="BairroImovel" HeaderText="Bairro" />
                                                                    <asp:TemplateField HeaderText="CEP">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="Label1" runat="server" Text='<%# Convert.ToDouble(DataBinder.Eval(Container.DataItem,"CEPImovel")).ToString(@"00000\-000") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                        <EditItemTemplate>
                                                                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("CEPImovel") %>'></asp:TextBox>
                                                                        </EditItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="ProprietarioDireito" HeaderText="Proprietário" />
                                                                </Columns>
                                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                                <EditRowStyle BackColor="#999999" />
                                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                            </asp:GridView>
                                                        </asp:Panel>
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
                                            </asp:MultiView></dx:ContentControl></ContentCollection>
                                </dx:TabPage>
                            </TabPages>
                        </dx:ASPxPageControl>
                    </asp:View>
                    <asp:View ID="viewDetalhesImovel" runat="server">
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" Font-Bold="True" Text="Endereço do imóvel:">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblEndereco" runat="server" Wrap="True">
                            </dx:ASPxLabel>
                        </div>
                        <div class="secao">
                            <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Preencha os dados abaixo:" Font-Bold="True">
                            </dx:ASPxLabel>
                            <br />
                            <asp:Panel ID="pnlArea" CssClass="secao" runat="server">
                                <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Dados da terraplanagem:" Font-Bold="True">
                                </dx:ASPxLabel>
                                <asp:Panel CssClass="identado15px" ID="pnlRural" runat="server">
                                    <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Área total do imóvel (m²):" Font-Bold="False"
                                        Font-Italic="False" Font-Overline="False">
                                    </dx:ASPxLabel>
                                    <dx:ASPxTextBox ID="txtAreaImovelRural" runat="server" Width="170px">
                                        <MaskSettings Mask="&lt;0..999999g&gt;.&lt;00..99&gt;" />
                                    </dx:ASPxTextBox>
                                </asp:Panel>
                                <asp:Panel ID="pnlAreaLote" runat="server" CssClass="identado15px" Visible="false">
                                    <dx:ASPxLabel ID="ASPxLabel37" runat="server" Text="Área do lote:" Font-Bold="False"
                                        Font-Italic="False" Font-Overline="False">
                                    </dx:ASPxLabel>
                                    <br />
                                    <dx:ASPxLabel ID="lblAreaLote" runat="server" Text="xxm²" Font-Bold="True" Font-Italic="False"
                                        Font-Overline="False">
                                    </dx:ASPxLabel>
                                </asp:Panel>
                                <div class="identado15px">
                                    <dx:ASPxLabel ID="lblAreaTerraplanagem" runat="server" Text="Área da terraplanagem (m²)*:"
                                        Font-Bold="False" Font-Italic="False" Font-Overline="False">
                                    </dx:ASPxLabel>
                                    <dx:ASPxTextBox ID="txtArea" runat="server" Width="170px">
                                        <MaskSettings Mask="&lt;0..999999g&gt;.&lt;00..99&gt;" />
                                    </dx:ASPxTextBox>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlFinalidades" CssClass="secao" runat="server">
                                <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Selecione as finalidades (mais de uma pode ser selecionada):"
                                    Font-Bold="true">
                                </dx:ASPxLabel>
                                <div class="identado15px">
                                    <feesc:SelecionarFinalidades ID="SelecionarFinalidades1" runat="server" />
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="secao">
                            <dx:ASPxButton ID="btProsseguir" runat="server" Text="Prosseguir" OnClick="btProsseguir_Click">
                            </dx:ASPxButton>
                        </div>
                    </asp:View>
                </asp:MultiView>
            </asp:View>
            <asp:View ID="viewDetalhesProcesso2" runat="server">
                <asp:Panel ID="pnlDescricaoFinalidade" runat="server" CssClass="secao" Visible="false">
                    <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Informe a descrição para a finalidade &quot;Outros&quot;:">
                    </dx:ASPxLabel>
                    <dx:ASPxMemo ID="memoDescricaoFinalidade" runat="server" Height="97px" Width="400px">
                    </dx:ASPxMemo>
                </asp:Panel>
                <asp:Panel ID="pnlDescricaoProcesso" runat="server" CssClass="secao">
                    <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="Outras informações relevantes ao processo:">
                    </dx:ASPxLabel>
                    <dx:ASPxMemo ID="memoDetalhesProcesso" runat="server" Height="97px" Width="400px">
                    </dx:ASPxMemo>
                </asp:Panel>
                <div class="secao">
                    <dx:ASPxButton ID="btProsseguir2" runat="server" Text="Prosseguir" OnClick="btProsseguir2_Click">
                    </dx:ASPxButton>
                </div>
            </asp:View>
            <asp:View ID="viewResumoProcesso" runat="server">
                <div>
                    <dx:ASPxLabel ID="ASPxLabel19" runat="server" Text="Licença para terraplanagem" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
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
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="lblResumo_lblTerraplanagem" runat="server" Text="Área de terraplanagem:"
                            Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblResumo_AreaTerraplanagem" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel24" runat="server" Text="Finalidades:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <div class="identado15px">
                            <dx:ASPxLabel ID="lblResumo_Finalidades" runat="server">
                            </dx:ASPxLabel>
                        </div>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel25" runat="server" Text="Detalhes do processo:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <div class="identado15px">
                            <dx:ASPxLabel ID="lblResumo_DetalhesProcesso" runat="server">
                            </dx:ASPxLabel>
                        </div>
                    </div>
                    <div class="secao">
                        <dx:ASPxLabel ID="ASPxLabel28" CssClass="semQuebraLinha" runat="server" Text="A taxa para análise do processo é de R$">
                        </dx:ASPxLabel>
                        <div>
                            <dx:ASPxLabel ID="lblResumo_Taxa" runat="server">
                            </dx:ASPxLabel>
                        </div>
                    </div>
                    <div class="secao">
                        <feesc:SolicitacaoIsencao ID="SolicitacaoIsencao1" runat="server" />
                    </div>
                </div>
                <div class="secao">
                    <dx:ASPxButton ID="btcriarProcesso" runat="server" Text="Criar processo" OnClick="btcriarProcesso_Click">
                    </dx:ASPxButton>
                </div>
            </asp:View>
            <asp:View ID="viewErro" runat="server">
                <asp:Panel ID="pnlErroProcessoDerivadoJaExistente" runat="server" Visible="False">
                    <h3>
                        <dx:ASPxLabel ID="ASPxLabel22" runat="server" Text="Não é possível abrir um processo vinculado ao processo"
                            Font-Size="Large">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblErroProcDerivado_numero" runat="server" Text="xxx/xxxx" Font-Size="Large">
                        </dx:ASPxLabel>
                    </h3>
                    <p>
                        O processo de origem já possui um processo do tipo
                        <dx:ASPxLabel ID="lblErroProcDerivado_tipo" runat="server" Text="Averbação de Área Verde ">
                        </dx:ASPxLabel>
                        derivado.</p>
                    <p>
                        Os processos derivados do processo escolhido podem ser visualizados
                        <dx:ASPxHyperLink ID="linkErroProcDerivado_procOrigem" runat="server" Font-Size="Small"
                            Text="neste link." />
                    </p>
                    <p>
                        Em caso de dúvidas, favor entrar em contato com a Prefeitura Municipal de Blumenau.</p>
                </asp:Panel>
                <asp:Panel ID="pnlErroProcessoDerivadoTipo" runat="server" Visible="False">
                    <dx:ASPxLabel ID="ASPxLabel23" runat="server" Text="O processo de origem deve ser um processo do tipo Corte de Vegetação"
                        Font-Size="Large">
                    </dx:ASPxLabel>
                </asp:Panel>
            </asp:View>
        </asp:MultiView>
    </div>
</asp:Content>
