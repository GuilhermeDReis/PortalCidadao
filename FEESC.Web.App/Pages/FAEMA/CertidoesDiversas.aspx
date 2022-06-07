<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="CertidoesDiversas.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.CertidoesDiversas" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">
        function CheckOtherIsCheckedByGVID(spanChk) {

            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById('<%= gridClassificacao.ClientID %>');
            var items = Parent.getElementsByTagName('input');

            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                    }
                }
            }
        }
    </script>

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
            padding-top: 5px;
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
            padding-top: 15px;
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
                    <dx:ASPxLabel ID="lblTitulo" runat="server" Text="CERTIDÕES DIVERSAS" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                        CssPostfix="Aqua" Font-Bold="True" Font-Size="Medium">
                    </dx:ASPxLabel>
                </div>
                <asp:MultiView ID="mvLocalizacaoImovel" runat="server" ActiveViewIndex="0">
                    <asp:View ID="viewLocalizacaoImovel" runat="server">
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" 
                            Text="Localize o imóvel abaixo para dar entrada na solicitação da certidão.">
                        </dx:ASPxLabel>
                        <dx:ASPxPageControl ID="pcLocalizacao" runat="server" ActiveTabIndex="1" 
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
                                                            </span>
                                                            <span>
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
                                                                OnRowDataBound="gridResultadoPesquisaImoveis_RowDataBound" 
                                                                AllowPaging="True" 
                                                                OnPageIndexChanging="gridResultadoPesquisaImoveis_PageIndexChanging" 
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
                                                                    <asp:BoundField DataField="ProprietarioDireito" HeaderText="Proprietário" />
                                                                </Columns>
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
                            <asp:Panel ID="pnlGridClassificacao" CssClass="secao" Visible="false" runat="server">
                                <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Selecione o tipo da certidão abaixo:"
                                    Font-Bold="True">
                                </dx:ASPxLabel>
                                <div class="identado15px">
                                    <asp:GridView ID="gridClassificacao" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                        ForeColor="#333333" GridLines="None" CellSpacing="4" EmptyDataText="Não existem classificações cadastradas">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                        <EditRowStyle BackColor="#999999" />
                                        <Columns>
                                            <asp:TemplateField ShowHeader="False">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hfId" runat="server" Value='<%# Bind("Id") %>' />
                                                    <asp:LinkButton ID="LinkButton1" Visible="false" runat="server" CausesValidation="false"
                                                        CommandName="selecionar" Text="Selecionar"></asp:LinkButton>
                                                    <asp:RadioButton ID="rbSelecionar" runat="server" OnClick='javascript:CheckOtherIsCheckedByGVID(this);'
                                                        AutoPostBack="True" OnCheckedChanged="rbSelecionar_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Nome" HeaderText="Classificação" />
                                        </Columns>
                                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    </asp:GridView>
                                    <asp:LinkButton ID="linkDownloadNorma" runat="server" OnClick="linkDownloadNorma_Click">Clique aqui para realizar o download da instrução normativa referente a classificação selecionada</asp:LinkButton>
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
                <asp:Panel ID="pnlDescricaoProcesso" runat="server" CssClass="secao">
                    <dx:ASPxLabel ID="ASPxLabel18" runat="server" 
                        Text="Detalhes da certidão e outras informações relevantes:">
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
                    <dx:ASPxLabel ID="lblTitulo2" runat="server" Text="Certidões diversas" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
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
                        <dx:ASPxLabel ID="ASPxLabel27" runat="server" Text="Nome:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_Nome" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel31" runat="server" Text="CPF/CNPJ:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_cpfcnpj" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel32" runat="server" Text="Endereço:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_endereco" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel33" runat="server" Text="Telefone:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblRequerente_telefone" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel34" runat="server" Text="E-mail:" Font-Bold="true">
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
                            <dx:ASPxLabel ID="ASPxLabel35" runat="server" Text="Inscrição cadastral:" Font-Bold="true">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblResumo_IC" runat="server">
                            </dx:ASPxLabel>
                        </div>
                    </asp:Panel>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel21" runat="server" Text="Classificação:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="lblResumo_Classificacao" runat="server">
                        </dx:ASPxLabel>
                    </div>
                    <div class="espacado5px">
                        <dx:ASPxLabel ID="ASPxLabel25" runat="server" Text="Detalhes do processo:" Font-Bold="true">
                        </dx:ASPxLabel>
                        <div class="identado15px">
                            <dx:ASPxLabel ID="lblResumo_DetalhesProcesso" runat="server">
                            </dx:ASPxLabel>
                        </div>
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
                <div class="secao">
                    <dx:ASPxButton ID="btcriarProcesso" runat="server" Text="Criar processo" OnClick="btcriarProcesso_Click">
                    </dx:ASPxButton>
                </div>
            </asp:View>
        </asp:MultiView>
    </div>
</asp:Content>
