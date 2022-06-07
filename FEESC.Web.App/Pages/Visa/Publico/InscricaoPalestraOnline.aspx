<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="InscricaoPalestraOnline.aspx.cs"
    Inherits="FEESC.Web.App.Pages.InscricaoPalestraOnline" Title="Inscrição de Palestra Online" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script language="javascript" type="text/javascript">
    </script>

    <div class="divConteudo" style="width: 565">
        <asp:MultiView ID="MultiView1" runat="server">
            <asp:View ID="ViewCPF" runat="server">
                        <table style="border-bottom-style: none;">
                            <tr>
                                <td class="tdTitulo">
                                    <asp:Label ID="Label1" runat="server" Text="Informe seu CPF:" Font-Bold="True" Width="120px"></asp:Label>
                                </td>
                                <td class="tdLinha">
                                    <asp:TextBox ID="txtCPFc" runat="server" Width="120px" Height="15px" MaxLength="11"></asp:TextBox>
                                    <asp:Button ID="btnVerificarCPF" runat="server" OnClick="btnVerificarCPF_Click" Text="Verificar" Width="80px" />
                                    <ajax:MaskedEditExtender ID="MaskedEditExtender6" runat="server" AutoComplete="False"
                                        AutoCompleteValue="false" ClipboardEnabled="False" Mask="999.999.999-99" TargetControlID="txtCPFc">
                                    </ajax:MaskedEditExtender>
                                    <asp:Button ID="btnCadPessFisica" runat="server" OnClick="btnCadPessFisica_Click"
                                        Text="Cadastro de Pessoa Física" Visible="False" Width="180px" />
                                </td>
                            </tr>
                            <tr>
                                <td class="tdLinha" colspan="2">
                                    <asp:GridView ID="GvCPF" runat="server" AutoGenerateColumns="False" DataSourceID="ObjectDataSourceCPF"
                                        EmptyDataText="A consulta não retornou dados." SelectedRowStyle-BackColor="#d4d0c8"
                                        DataKeyNames="IdPessoa">
                                        <Columns>
                                            <asp:CommandField SelectText="Selecionar" ShowSelectButton="True">
                                                <HeaderStyle Font-Bold="True" />
                                            </asp:CommandField>
                                            <asp:BoundField DataField="CpfCnpj" HeaderText="CPF" SortExpression="CpfCnpj">
                                                <HeaderStyle Font-Bold="True" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Nome" HeaderText="Nome" SortExpression="Nome">
                                                <HeaderStyle Font-Bold="True" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="EnderecoCorrespondencia" HeaderText="Endere&#231;o" SortExpression="EnderecoCorrespondencia">
                                                <HeaderStyle Font-Bold="True" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Telefone" HeaderText="Telefone" SortExpression="Telefone">
                                                <HeaderStyle Font-Bold="True" />
                                            </asp:BoundField>
                                        </Columns>
                                        <HeaderStyle Wrap="False" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        <AlternatingRowStyle HorizontalAlign="Center" />
                                        <SelectedRowStyle BackColor="#D4D0C8" />
                                    </asp:GridView>
                                    <asp:ObjectDataSource ID="ObjectDataSourceCPF" runat="server" SelectMethod="SelectByCPF"
                                        TypeName="FEESC.Model.BLL.Visa.ViPessoaPfPjSiatuBLL">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="txtCPFc" Name="cpf" PropertyName="Text" Type="String" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </td>
                            </tr>
                        </table>
                        <br />
                        <asp:RadioButtonList ID="rblAutonomoFuncionario" runat="server" AutoPostBack="True"
                            RepeatColumns="2" Width="300px" OnSelectedIndexChanged="rblAutonomoFuncionario_SelectedIndexChanged">
                            <asp:ListItem Value="A">Autônomo</asp:ListItem>
                            <asp:ListItem Value="F">Funcionário</asp:ListItem>
                        </asp:RadioButtonList>
                        <br />
                        <fieldset>
                            <table>
                                <tr>
                                    <td class="tdTitulo;">
                                        <asp:Label ID="lbInformeCNPJEmpresa" runat="server" Text="Informe o CNPJ de sua Empresa:"
                                            Width="200px" Font-Bold="True"></asp:Label>&nbsp;
                                    </td>
                                    <td class="tdLinha;">
                                        <asp:TextBox ID="txtCNPJPalestra" runat="server" Width="120px" MaxLength="14" Enabled="False"></asp:TextBox>
                                        <asp:Button ID="btnVerificarCNPJ" runat="server" Text="Verificar" OnClick="btnVerificarCNPJ_Click" Enabled="False" Width="80px" />
                                        <ajax:MaskedEditExtender ID="MaskCNPJ" runat="server" AutoComplete="False" Mask="99.999.999/9999-99"
                                            TargetControlID="txtCNPJPalestra">
                                        </ajax:MaskedEditExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdLinha;" colspan="2">
                                        <asp:GridView ID="GridViewCNPJ" runat="server" AutoGenerateColumns="False" DataSourceID="ObjectDataSourceCNPJ"
                                            EmptyDataText="A consulta não retornou dados." SelectedRowStyle-BackColor="#d4d0c8"
                                            DataKeyNames="IdPessoa">
                                            <Columns>
                                                <asp:CommandField SelectText="Selecionar" ShowSelectButton="True">
                                                    <HeaderStyle Font-Bold="True" />
                                                </asp:CommandField>
                                                <asp:BoundField DataField="CpfCnpj" HeaderText="CNPJ" SortExpression="CpfCnpj">
                                                    <HeaderStyle Font-Bold="True" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Nome" HeaderText="Nome" SortExpression="Nome">
                                                    <HeaderStyle Font-Bold="True" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EnderecoCorrespondencia" HeaderText="Endere&#231;o" SortExpression="EnderecoCorrespondencia">
                                                    <HeaderStyle Font-Bold="True" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Atividade" HeaderText="Atividade" SortExpression="Atividade">
                                                    <HeaderStyle Font-Bold="True" />
                                                </asp:BoundField>
                                            </Columns>
                                            <SelectedRowStyle BackColor="#D4D0C8" />
                                        </asp:GridView>
                                        <asp:ObjectDataSource ID="ObjectDataSourceCNPJ" runat="server" SelectMethod="SelectByCPFAtivo"
                                            TypeName="FEESC.Model.BLL.Visa.ViPessoaPfPjSiatuBLL">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="txtCNPJPalestra" Name="cpf" PropertyName="Text"
                                                    Type="String" />
                                            </SelectParameters>
                                        </asp:ObjectDataSource>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                <br />
                <table>
                    <tr>
                        <td style="text-align: right" colspan="2">
                            <asp:Button ID="btnAvancarCPF" runat="server" OnClick="btnAvancarCPF_Click" Text="Avançar" Enabled="true" Width="80px" />
                        </td>
                    </tr>
                </table>
            </asp:View>
            
            <!--Inicio do cod CadastroPessoa.aspx-->
            
            <asp:View ID="ViewCadastroCPF" runat="server">
                <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                <br />
                <hr />
                <table style="height: 762px">
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label8" runat="server" Text="Digite o CPF (Somente números)*:" Font-Bold="True"
                                Width="198px" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtCPF" AutoPostBack="true" runat="server" Columns="15" MaxLength="11"
                                OnTextChanged="txtCPF_TextChanged" />
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Verificar CPF"
                                Visible="false" />&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label12" runat="server" Text="RG:*" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtRG" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label9" runat="server" Text="Digite o Nome:*" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtNome" runat="server" Columns="30" MaxLength="100" />
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="lblCidade" runat="server" Text="Cidade de Blumenau" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:RadioButtonList ID="RadioButtonList" runat="server" OnSelectedIndexChanged="RadioButtonList_SelectedIndexChanged"
                                AutoPostBack="True" RepeatColumns="2" RepeatLayout="Flow" Width="179px">
                                <asp:ListItem Value="1">Sim</asp:ListItem>
                                <asp:ListItem Value="0">N&#227;o</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label10" runat="server" Text="Selecione o estado*: " Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <aquarium:DataViewLookup ID="DataViewLookupEstado" runat="server" AllowCreateItems="False"
                                DataController="ESTADO" DataTextField="SIGLA" DataValueField="ID_ESTADO" OnSelectedValueChanged="DataViewLookupEstado_SelectedValueChanged">
                            </aquarium:DataViewLookup>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="lblDescricaoEcon" runat="server" Text="Selecione o município*:" Font-Bold="True"
                                Width="192px" />
                        </td>
                        <td style="width: 108px">
                            <aquarium:DataViewLookup ID="DataViewLookupMunicipio" runat="server" DataController="MUNICIPIO"
                                DataTextField="DESCRICAO" DataValueField="ID_MUNICIPIO" OnSelectedValueChanged="DataViewLookupMunicipio_SelectedValueChanged">
                            </aquarium:DataViewLookup>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="lblDescBairro" runat="server" Text="Selecione o Bairro*:" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtDescBairro" runat="server" Columns="30" MaxLength="100" Visible="false" />
                            <aquarium:DataViewLookup ID="DataViewLookupBairro" runat="server" AllowCreateItems="false"
                                DataController="BAIRRO" DataTextField="DESCRICAO" DataValueField="ID_BAIRRO"
                                AutoPostBack="True" OnSelectedValueChanged="DataViewLookupBairro_SelectedValueChanged">
                            </aquarium:DataViewLookup>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="lblDescLogradouro" runat="server" Text="Selecione o Logradouro*:"
                                Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtDescLogradouro" runat="server" Columns="30" MaxLength="100" Visible="false" />
                            <div id="LogradBairro" runat="server" />
                            <asp:DropDownList ID="DropDownListDescLograd" runat="server" DataSourceID="ODSLogradBairro"
                                DataTextField="DescricaoLogradouro" DataValueField="Id" Width="342px">
                                <asp:ListItem Value="0">SELECIONE</asp:ListItem>
                            </asp:DropDownList>
                            <asp:ObjectDataSource ID="ODSLogradBairro" runat="server" SelectMethod="getLogradourosBairro"
                                TypeName="FEESC.Model.BLL.Siatu.ViLogradouroBairroBLL">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="DataViewLookupBairro" Name="idBairro" PropertyName="SelectedValue"
                                        Type="Int32" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label5" runat="server" Text="Número*:" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtNumero" runat="server" />
                            <ajax:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Mask="99999" TargetControlID="txtNumero">
                            </ajax:MaskedEditExtender>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label4" runat="server" Text="Complemento" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtComplemento" runat="server" Width="338px" />
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label6" runat="server" Text="CEP*" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtCep" runat="server" />
                            <ajax:MaskedEditExtender ID="MaskedEditExtender3" runat="server" Mask="99999-999"
                                TargetControlID="txtCep" MaskType="Number">
                            </ajax:MaskedEditExtender>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label11" runat="server" Text="Telefone" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtFone" runat="server" />
                            <ajax:MaskedEditExtender ID="MaskedEditExtender4" runat="server" Mask="(99)9999-9999"
                                TargetControlID="txtFone" MaskType="Number">
                            </ajax:MaskedEditExtender>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label7" runat="server" Text="E-mail:" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtEmail" runat="server" Columns="30" MaxLength="80" />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmail"
                                ErrorMessage="E-mail inválido" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                SetFocusOnError="True">
                            </asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label13" runat="server" Text="Data de nascimento*" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtDataNasc" runat="server" />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtDataNasc"
                                ErrorMessage="Data inválida" ValidationExpression="(0[1-9]|[12][0-9]|3[01]|[1-9])[- /.]([1-9]|0[1-9]|1[012])[- /.](19|20)\d\d">
                            </asp:RegularExpressionValidator>
                            <ajax:MaskedEditExtender ID="MaskedEditExtender5" runat="server" Mask="99/99/9999"
                                TargetControlID="txtDataNasc" MaskType="Date">
                            </ajax:MaskedEditExtender>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 201px">
                            <asp:Label ID="Label14" runat="server" Text="Nome da mãe*:" Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:TextBox ID="txtNomeMae" runat="server" Width="343px" />
                        </td>
                    </tr>
                    <tr>
                        <td dir="rtl" style="width: 201px">
                        </td>
                        <td style="width: 108px">
                            <asp:Button ID="btnSalva" runat="server" Text="Salvar" OnClick="btnSalva_Click" />
                            <asp:Button ID="btnCancela" runat="server" Text="Limpar campos" OnClick="btnCancela_Click" />
                            <asp:Button ID="btnVoltarCadPesFisica" runat="server" Text="Voltar" OnClick="btnVoltarCadPesFisica_Click" /><br />
                            &nbsp;<asp:Label ID="lblObrigatorio" runat="server" Text="* Itens obrigatórios."
                                Width="135px" />
                        </td>
                    </tr>
                </table>
                <hr />
            </asp:View>
            <!--
Fim CadastroPessoa.aspx
-->
            <asp:View ID="ViewCadComplementoPessoal" runat="server" 
                    oninit="ViewCadComplementoPessoal_Init">
                <div id="PESSOA_VISA_PORTAL" runat="server" />
                <br />
                <asp:Label ID="lblEr" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label><br />
                <hr />
                <table>
                    <tr>
                        <td style="width: 795px; height: 24px;">
                            <asp:Label ID="Label15" runat="server" Text="CPF:" Font-Bold="True" Width="38px" />
                        </td>
                        <td style="width: 511px; height: 24px;">
                            <asp:TextBox ID="txtCPFf" AutoPostBack="true" runat="server" Columns="15" MaxLength="11"
                                Enabled="False" />
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px">
                            <asp:Label ID="Label16" runat="server" Text="CNPJ:" Font-Bold="True" />
                        </td>
                        <td style="width: 511px">
                            <asp:TextBox ID="txtCNPJC" runat="server" Columns="20" MaxLength="14" Enabled="False" />&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px; height: 26px;">
                            <asp:Label ID="Label17" runat="server" Text="Profissão:" Font-Bold="True" />
                        </td>
                        <td style="width: 511px; height: 26px;">
                            <aquarium:DataViewLookup ID="DataViewLookup1" runat="server" DataController="SIATUBLU.ATIVIDADE_ECONOMICA_CBO"
                                DataTextField="DESCRICAO" DataValueField="ID_ATIV_CBO">
                            </aquarium:DataViewLookup>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px">
                            <asp:Label ID="lblPaises" runat="server" Text="Pais: " Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:DropDownList ID="ddlPais" Width="230px" runat="server" DataSourceID="OdsPais"
                                DataTextField="Descricao" DataValueField="Id">
                            </asp:DropDownList>
                            <asp:ObjectDataSource ID="OdsPais" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.VsPaisesBLL">
                            </asp:ObjectDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px">
                            <asp:Label ID="lblEstados" runat="server" Text="Estado: " Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:DropDownList ID="ddlEstado" Width="230px" runat="server" DataSourceID="OdsEstado"
                                DataTextField="Descricao" DataValueField="Id">
                            </asp:DropDownList>
                            <asp:ObjectDataSource ID="OdsEstado" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.EstadoBLL">
                            </asp:ObjectDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px">
                            <asp:Label ID="lblMunicipios" runat="server" Text="Município: " Font-Bold="True" />
                        </td>
                        <td style="width: 108px">
                            <asp:DropDownList ID="ddlMunicipio" Width="230px" runat="server" DataSourceID="OdsMunicipio"
                                DataTextField="Descricao" DataValueField="Id">
                            </asp:DropDownList>
                            <asp:ObjectDataSource ID="OdsMunicipio" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.MunicipioBLL">
                            </asp:ObjectDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px;">
                            <asp:Label ID="Label24" runat="server" Text="Grau de Instrução:" Font-Bold="True" />
                        </td>
                        <td style="width: 511px;">
                            <asp:DropDownList ID="DDLEscolaridade" runat="server" Font-Size="8pt">
                                <asp:ListItem Selected="True" Value="99">Selecione Escolaridade</asp:ListItem>
                                <asp:ListItem Value="0">1&#176; Grau Incompleto</asp:ListItem>
                                <asp:ListItem Value="1">1&#176; Grau Completo</asp:ListItem>
                                <asp:ListItem Value="2">2&#176; Grau Completo</asp:ListItem>
                                <asp:ListItem Value="3">2&#176; Grau T&#233;cnico</asp:ListItem>
                                <asp:ListItem Value="4">Superior</asp:ListItem>
                                <asp:ListItem Value="5">P&#243;s-Gradua&#231;&#227;o</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px">
                            <asp:Label ID="Label18" runat="server" Text="Telefone: (somente números)" Font-Bold="True" />
                        </td>
                        <td style="width: 511px">
                            <asp:TextBox ID="txtCelula" runat="server" Width="140px" />
                            <ajax:MaskedEditExtender ID="MaskedEditEx8" runat="server" Mask="(99)9999-9999" TargetControlID="txtCelula"
                                MaskType="Number">
                            </ajax:MaskedEditExtender>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px;">
                            <asp:Label ID="Label27" runat="server" Text="Possui Curso na Área:" Font-Bold="True" />
                        </td>
                        <td style="width: 511px;">
                            <asp:DropDownList ID="DDLCursoArea" runat="server" Font-Size="9pt">
                                <asp:ListItem Selected="True" Value="0">N&#227;o</asp:ListItem>
                                <asp:ListItem Value="1">Sim</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px;">
                            <asp:Label ID="Label28" runat="server" Text="Tempo de atuação na área da alimentação:"
                                Font-Bold="True" />
                        </td>
                        <td style="width: 511px;">
                            <asp:RadioButtonList ID="rblTempoAtuacao" runat="server" BorderStyle="Solid" 
                                BorderWidth="1px" RepeatColumns="3" Width="100%">
                                <asp:ListItem Value="0">0 - 2  anos</asp:ListItem>
                                <asp:ListItem Value="1">2 - 4 anos</asp:ListItem>
                                <asp:ListItem Value="2">4 - 6 anos</asp:ListItem>
                                <asp:ListItem Value="3">6 - 8 anos</asp:ListItem>
                                <asp:ListItem Value="4">8 - 10 anos</asp:ListItem>
                                <asp:ListItem Value="5">10 - 15 anos</asp:ListItem>
                                <asp:ListItem Value="6">15 - 20 anos</asp:ListItem>
                                <asp:ListItem Value="7">20 - 25 anos</asp:ListItem>
                                <asp:ListItem Value="8">25 - 30 anos</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px;">
                            <asp:Label ID="Label29" runat="server" Text="Se informa periodicamente com notícias sobre alimentação?"
                                Font-Bold="True" />
                        </td>
                        <td style="width: 511px;">
                            <asp:DropDownList ID="DDLInformaNoticias" runat="server" Font-Size="9pt">
                                <asp:ListItem Selected="True" Value="0">N&#227;o</asp:ListItem>
                                <asp:ListItem Value="1">Sim</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 795px">
                            <asp:Label ID="Label19" runat="server" Text="Exerceu outra atividade fora da área de alimentos?"
                                Font-Bold="True" />
                        </td>
                        <td style="width: 511px">
                            <asp:DropDownList ID="DDLOutraAtividade" runat="server" Font-Size="9pt">
                                <asp:ListItem Selected="True" Value="0">N&#227;o</asp:ListItem>
                                <asp:ListItem Value="1">Sim</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td dir="rtl" style="width: 795px">
                        </td>
                        <td style="width: 511px">
                            <asp:Button ID="btnSal" runat="server" Text="Avançar" OnClick="btnSal_Click" Width="80px"/>
                            <asp:Button ID="btnCan" runat="server" Text="Limpar campos" OnClick="btnCan_Click" />
                            <asp:Button ID="btnVoltaCCP" runat="server" OnClick="btnVoltaCCP_Click" Text="Voltar" Width="80px"/>
                        </td>
                    </tr>
                </table>
            </asp:View>
            <asp:View ID="ViewAgenda" runat="server" onactivate="ViewAgenda_Activate">
                            <asp:Label ID="Label2" runat="server" Text="Selecione a Palestra desejada e clique em 'Agendar Palestra'" ></asp:Label>
                            <br /><br />
                            <asp:GridView ID="GvAgenda" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                DataSourceID="ObjectDataSource1" Width="100%" OnRowDataBound="GvAgenda_RowDataBound"
                                SelectedRowStyle-BackColor="#d4d0c8" EmptyDataText="A consulta não retornou dados."
                                DataKeyNames="Id">
                                <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="Selecionar">
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    </asp:CommandField>
                                    <asp:BoundField DataField="Palestra" HeaderText="Tema da Palestra" SortExpression="Palestra">
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="DataPalestra" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Data da Palestra"
                                        SortExpression="DataPalestra">
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="HoraPalestra" DataFormatString="{0:t}" HeaderText="Hora da Palestra"
                                        SortExpression="HoraPalestra">
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Vagas restantes">
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                        <HeaderStyle Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id" Visible="False" />
                                </Columns>
                                <SelectedRowStyle BackColor="#D4D0C8" />
                            </asp:GridView>
                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="PalestrasParaAgendamento"
                                TypeName="FEESC.Model.BLL.Visa.PalestraAgendaBLL">
                            </asp:ObjectDataSource>
                <div style="padding-top: 30px; margin-right: 15px; text-align: right;">
                    <asp:Button ID="btnCadPalestra" runat="server" OnClick="btnCadPalestra_Click" Text="Agendar Palestra" Width="131px" />
                    <asp:Button ID="btnAnte" runat="server" OnClick="btnAnte_Click" Text="Voltar" Width="80px"/>                    
                </div>
            </asp:View>
                <asp:View ID="ViewComprovante" runat="server">
                    <asp:Label ID="Label30" runat="server" Font-Bold="True" 
                        Text="Agendamento realizado com sucesso!"></asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="lbComparecer" runat="server" 
                        Text="COMPARECER NO DIA 99/99/9999 ÀS 99:99 MUNIDO DE CANETA ESFEROGRÁFICA PRETA OU AZUL, DOCUMENTO DE IDENTIDADE E CPF."></asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="Label32" runat="server" 
                        Text="LOCAL DA PALESTRA: AUDITÓRIO DA VIGILÂNCIA SANITÁRIA, RUA ALWIN SCHRADER, 92, BAIRRO CENTRO, BLUMENAU (SC). "></asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="Label33" runat="server" 
                        Text="A CONSULTA MÉDICA SERÁ AGENDADA NO DIA DA PALESTRA."></asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="Label34" runat="server" Text="INFORMAÇÕES FONE 3326-6807."></asp:Label>
                    <br />
                    <br />
                    <asp:Button ID="btImprimirComprovante" runat="server" 
                        onclick="btImprimirComprovante_Click" 
                        Text="Imprimir comprovante de inscrição em Palestra" />
                    <br />
                    <br />
                </asp:View>
            <br /><br />
        </asp:MultiView>
    </div>
</asp:Content>
