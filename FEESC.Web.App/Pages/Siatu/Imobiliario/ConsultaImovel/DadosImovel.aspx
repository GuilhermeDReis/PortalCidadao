<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="DadosImovel.aspx.cs"
    Inherits="FEESC.Web.App.Pages.Siatu.Imobiliario.ConsultaImovel.DadosImovel" Title="Dados do Imóvel"
    StylesheetTheme="Padrao" %>

<%@ Register Assembly="GoogleMap" Namespace="Reimers.Map" TagPrefix="Reimers" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

	<script type="text/javascript">
	    var renderNome = function(value, p, r) {
	        return String.format('{0}<br/>{1}', r.data['Nome'], r.data['NomeFantasia']);
	    };
    </script>
    
    <div class="divConteudo">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="Label57" runat="server" Text="Número Imóvel"></asp:Label>
                            <asp:TextBox ID="tbNumeroCadastroTop" runat="server" Width="91px" ReadOnly="True"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Button ID="btGoogleMaps" runat="server" OnClick="btGoogleMaps_Click" Text="Verificar Mapa"
                                Width="113px" />
                            <td>
                                <asp:Button ID="btnRelImovel" runat="server" Text="Imprimir Relatório" Width="113px"
                                    OnClick="btnRelImovel_Click" />
                            </td>
                    </tr>
                </table>
                <ajax:TabContainer ID="TabContainerImovel" runat="server" ActiveTabIndex="0" Width="99%"
                    AutoPostBack="True" OnActiveTabChanged="TabContainerImovel_ActiveTabChanged">
                    <ajax:TabPanel ID="TabPanel6" runat="server" HeaderText="TabPanel6">
                        <HeaderTemplate>
                            Lote
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:Label ID="Label45" runat="server" Text="Área do Terreno" Width="120px"></asp:Label>
                            <asp:TextBox ID="tbAreaTerreno" runat="server" Width="80px" ReadOnly="True"></asp:TextBox>
                            <asp:Label ID="Label34" runat="server" Text="Testada Principal" Width="150px"></asp:Label><asp:TextBox
                                ID="tbAreaTestadaPrinc" runat="server" Width="80px" ReadOnly="True"></asp:TextBox><br />
                            <asp:Label ID="Label35" runat="server" Text="Perc. Área Urbana" Width="120px"></asp:Label>
                            <asp:TextBox ID="tbPercAreaUrbana" runat="server" Width="80px" ReadOnly="True"></asp:TextBox>
                            <asp:Label ID="Label36" runat="server" Text="Perc. Área Rural" Width="150px"></asp:Label><asp:TextBox
                                ID="tbPercAreaRural" runat="server" Width="80px" ReadOnly="True"></asp:TextBox>
                            <br />
                            <asp:Label ID="Label37" runat="server" Text="Zona Fiscal" Width="120px"></asp:Label>
                            <asp:TextBox ID="tbZonaFiscal" runat="server" Width="80px" ReadOnly="True"></asp:TextBox>
                            <asp:Label ID="Label38" runat="server" Text="Setor Fiscal" Width="150px"></asp:Label><asp:TextBox
                                ID="tbSetorFiscal" runat="server" Width="80px" ReadOnly="True"></asp:TextBox>
                            <br />
                            <br />
                            <asp:Label ID="Label39" runat="server" Text="Patrimônio" Width="90px"></asp:Label>
                            <asp:TextBox ID="tbPatrimonio" runat="server" Width="145px" ReadOnly="True"></asp:TextBox>
                            <asp:Label ID="Label40" runat="server" Text="Tipo de Inserção" Width="120px"></asp:Label>
                            <asp:TextBox ID="tbTipoInsercao" runat="server" Width="145px" ReadOnly="True"></asp:TextBox>
                            <br />
                            <asp:Label ID="Label41" runat="server" Text="Calçadas" Width="90px"></asp:Label>
                            <asp:TextBox ID="tbCalcadas" runat="server" Width="145px" ReadOnly="True"></asp:TextBox>
                            <asp:Label ID="Label42" runat="server" Text="Ocupação" Width="120px"></asp:Label>
                            <asp:TextBox ID="tbOcupacao" runat="server" Width="145px" ReadOnly="True"></asp:TextBox>
                            <br />
                            <asp:Label ID="Label43" runat="server" Text="Limites" Width="90px"></asp:Label>
                            <asp:TextBox ID="tbLimites" runat="server" Width="145px" ReadOnly="True"></asp:TextBox>
                            <asp:Label ID="Label44" runat="server" Text="Irregularidades" Width="120px"></asp:Label>
                            <asp:TextBox ID="tbIrregularidades" runat="server" Width="145px" ReadOnly="True"></asp:TextBox><br />
                            <br />
                            <fieldset style="width: 99%">
                                <legend>Loteamento</legend>
                                <asp:Label ID="Label30" runat="server" Text="Nome" Width="50px"></asp:Label><asp:TextBox
                                    ID="tbLoteamNome" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label12" runat="server" Text="Número" Width="50px"></asp:Label><asp:TextBox
                                    ID="tbNumeroLoteamento" runat="server" Width="50px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label29" runat="server" Text="Quadra" Width="50px"></asp:Label><asp:TextBox
                                    ID="tbLoteamQuadra" runat="server" Width="39px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label31" runat="server" Text="Lote" Width="40px"></asp:Label><asp:TextBox
                                    ID="tbLoteamLote" runat="server" Width="37px" ReadOnly="True"></asp:TextBox></fieldset>
                            <br />
                            <fieldset style="width: 99%">
                                <legend>Desmembramento</legend>
                                <asp:Label ID="Label13" runat="server" Text="Número" Width="50px"></asp:Label><asp:TextBox
                                    ID="tbDesmembNumero" runat="server" Width="470px" ReadOnly="True"></asp:TextBox>
                                </fieldset>
                            <br />
                            <fieldset style="width: 99%">
                                <legend>Condomínio</legend>
                                <asp:Label ID="Label32" runat="server" Text="Nome" Width="50px"></asp:Label><asp:TextBox
                                    ID="tbCondomNome" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label33" runat="server" Text="Blocos" Width="40px"></asp:Label>&nbsp;
                                <asp:TextBox ID="tbCondomBlocos" runat="server" Width="50px" ReadOnly="True"></asp:TextBox></fieldset>
                            <br />
                            <fieldset style="width: 99%">
                                <legend>Características do Terreno</legend>
                                <asp:Label ID="Label3" runat="server" Text="Situação" Width="120px"></asp:Label><asp:TextBox
                                    ID="tbCaractSituacao" runat="server" Width="90px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label4" runat="server" Text="Pedologia" Width="69px"></asp:Label><asp:TextBox
                                    ID="tbCaractPedologia" runat="server" Width="90px" ReadOnly="True"></asp:TextBox>
                                <br />
                                <asp:Label ID="Label5" runat="server" Text="Topografia" Width="120px"></asp:Label><asp:TextBox
                                    ID="tbCaractTopografia" runat="server" Width="90px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label6" runat="server" Text="Geometria" Width="69px"></asp:Label><asp:TextBox
                                    ID="tbCaractGeometria" runat="server" Width="90px" ReadOnly="True"></asp:TextBox><br />
                                <asp:Label ID="Label7" runat="server" Text="Quota Inundação" Width="120px"></asp:Label><asp:TextBox
                                    ID="tbCaractCotaInundacao" runat="server" Width="90px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label8" runat="server" Text="Calçada" Width="69px"></asp:Label><asp:TextBox
                                    ID="tbCaractCalcada" runat="server" Width="90px" ReadOnly="True"></asp:TextBox></fieldset>
                            <br />
                            <fieldset style="width: 99%">
                                <legend>Testadas</legend>
                                <asp:Label ID="Label10" runat="server" Text="Logradouro 1" Width="90px"></asp:Label><asp:TextBox
                                    ID="tbLogradouro1" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label11" runat="server" Text="Testada1" Width="70px"></asp:Label><asp:TextBox
                                    ID="tbMedidaTestada1" runat="server" Width="60px" ReadOnly="True"></asp:TextBox><br />
                                <asp:Label ID="Label20" runat="server" Text="Logradouro 2" Width="90px"></asp:Label><asp:TextBox
                                    ID="tbLogradouro2" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label27" runat="server" Text="Testada2" Width="70px"></asp:Label><asp:TextBox
                                    ID="tbMedidaTestada2" runat="server" Width="60px" ReadOnly="True"></asp:TextBox><br />
                                <asp:Label ID="Label46" runat="server" Text="Logradouro 3" Width="90px"></asp:Label><asp:TextBox
                                    ID="tbLogradouro3" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label47" runat="server" Text="Testada3" Width="70px"></asp:Label><asp:TextBox
                                    ID="tbMedidaTestada3" runat="server" Width="60px" ReadOnly="True"></asp:TextBox><br />
                                <asp:Label ID="Label48" runat="server" Text="Logradouro 4" Width="90px"></asp:Label><asp:TextBox
                                    ID="tbLogradouro4" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label49" runat="server" Text="Testada4" Width="70px"></asp:Label><asp:TextBox
                                    ID="tbMedidaTestada4" runat="server" Width="60px" ReadOnly="True"></asp:TextBox></fieldset>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="TabPanel1" runat="server" HeaderText="TabPanel1">
                        <ContentTemplate>
                            <asp:Label ID="Label1" runat="server" Text="Número Imóvel" Width="150px"></asp:Label>
                            <asp:TextBox ID="tbNumeroCadastro" runat="server" Width="80px" ReadOnly="True"></asp:TextBox><br />
                            <asp:Label ID="Label2" runat="server" Text="Inscrição Cadastral" Width="150px"></asp:Label>
                            <asp:TextBox ID="tbInscricaoCadastral" runat="server" Width="160px" ReadOnly="True"></asp:TextBox><br />
                            <asp:Label ID="Label19" runat="server" Text="Data de Cadastro" Width="150px"></asp:Label>
                            <asp:TextBox ID="tbDataCadastro" runat="server" Width="80px" ReadOnly="True"></asp:TextBox><br />
                            <br />
                            <fieldset style="width: 99%">
                                <legend>Registro do Imóvel - Ofício</legend>
                                <asp:Label ID="Label28" runat="server" Text="Matrícula" Width="80px"></asp:Label>
                                <asp:TextBox ID="tbMatriculaRI" runat="server" Width="100px" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="Label25" runat="server" Text="CPF/CNPJ" Width="80px"></asp:Label>
                                <asp:TextBox ID="tbCpfCnpjRI" runat="server" Width="120px" ReadOnly="True"></asp:TextBox>
                                <br />
                                <asp:Label ID="Label26" runat="server" Text="Nome" Width="80px"></asp:Label>
                                <asp:TextBox ID="tbNomeRI" runat="server" Width="400px" ReadOnly="True"></asp:TextBox>
                                <br />
                                <asp:Button ID="btnAlterar" runat="server" Text="Alterar" OnClick="btnAlterar_Click"
                                    Visible="false" />
                                <asp:Button ID="btnSalvar" runat="server" Text="Salvar" Visible="false" OnClick="btnSalvar_Click" />
                                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" Visible="false" OnClick="btnCancelar_Click" />
                            </fieldset>
                            <br />
                            <fieldset style="width: 99%">
                                <legend>Imobiliária</legend>
                                <asp:Label ID="Label23" runat="server" Text="CPF/CNPJ" Width="80px"></asp:Label>
                                <asp:TextBox ID="tbCpfCnpjImobiliaria" runat="server" Width="120px" ReadOnly="True"></asp:TextBox>
                                <br />
                                <asp:Label ID="Label24" runat="server" Text="Nome" Width="80px"></asp:Label>
                                <asp:TextBox ID="tbNomeImobiliaria" runat="server" Width="400px" ReadOnly="True"></asp:TextBox>
                            </fieldset>
                        </ContentTemplate>
                        <HeaderTemplate>
                            Edificação
                        </HeaderTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel3">
                        <ContentTemplate>
                            <br />
                            <fieldset style="width: 99%">
                                <legend>Endereço Físico</legend>
                                <table style="width: 516px">
                                    <tr>
                                        <td class="td_direita" style="width: 66px; height: 22px;">
                                            Logradouro
                                        </td>
                                        <td style="width: 98px; height: 22px;">
                                            <asp:TextBox ID="tbLogradouro" runat="server" Width="260px" ReadOnly="True"></asp:TextBox>
                                            <td class="td_direita" style="width: 76px; height: 22px;">
                                                Número
                                            </td>
                                            <td style="width: 38px; height: 22px">
                                                <asp:TextBox ID="tbNumero" runat="server" Width="55px" ReadOnly="True"></asp:TextBox>
                                            </td>
                                    </tr>
                                    <tr>
                                        <td class="td_direita" style="width: 66px">
                                            Complemento
                                        </td>
                                        <td style="width: 98px">
                                            <asp:TextBox ID="tbComplemento" runat="server" Width="260px" ReadOnly="True"></asp:TextBox>
                                        </td>
                                        <td class="td_direita" style="width: 76px">
                                            Bairro
                                        </td>
                                        <td class="td_esquerda" style="width: 38px">
                                            <asp:TextBox ID="tbBairro" runat="server" Width="112px" ReadOnly="True"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td_direita" style="width: 66px">
                                            CEP
                                        </td>
                                        <td style="width: 98px">
                                            <asp:TextBox ID="tbCEP" runat="server" Width="100px" ReadOnly="True"></asp:TextBox>
                                        </td>
                                        <td class="td_direita" style="width: 76px">
                                            CP
                                        </td>
                                        <td class="td_esquerda" style="width: 38px">
                                            <asp:TextBox ID="tbCaixaPostal" runat="server" Width="55px" ReadOnly="True"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="td_direita" style="width: 66px">
                                            Município
                                        </td>
                                        <td style="width: 98px">
                                            <asp:TextBox ID="tbMunicipio" runat="server" Width="260px" ReadOnly="True"></asp:TextBox>
                                        </td>
                                        <td class="td_direita" style="width: 76px">
                                            UF
                                        </td>
                                        <td style="width: 38px">
                                            <asp:TextBox ID="tbUF" runat="server" Width="55px" ReadOnly="True"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                            <br />
                            <br />
                            <fieldset style="width: 99%">
                                <legend>Endereço de Correspondência</legend>
                                <table>
                                    <tr>
                                        <td class="td_direita" style="width: 66px">
                                            Logradouro
                                        </td>
                                        <td style="width: 245px">
                                            <asp:TextBox ID="tbLogradouroCor" runat="server" Width="260px" ReadOnly="True"></asp:TextBox><td
                                                class="td_direita" style="width: 42px">
                                                Número
                                            </td>
                                            <td style="width: 101px">
                                                <asp:TextBox ID="tbNumeroCor" runat="server" Width="55px" ReadOnly="True"></asp:TextBox>
                                    </tr>
                                    <tr>
                                        <td class="td_direita" style="width: 66px">
                                            Complemento
                                        </td>
                                        <td style="width: 245px">
                                            <asp:TextBox ID="tbComplementoCor" runat="server" Width="260px" ReadOnly="True"></asp:TextBox><td
                                                class="td_direita" style="width: 42px">
                                                Bairro
                                            </td>
                                            <td class="td_esquerda" style="width: 101px">
                                                <asp:TextBox ID="tbBairroCor" runat="server" Width="112px" ReadOnly="True"></asp:TextBox>
                                    </tr>
                                    <tr>
                                        <td class="td_direita" style="width: 66px">
                                            CEP
                                        </td>
                                        <td style="width: 245px">
                                            <asp:TextBox ID="tbCEPCor" runat="server" Width="100px" ReadOnly="True"></asp:TextBox><td
                                                class="td_direita" style="width: 42px">
                                                CP
                                            </td>
                                            <td class="td_esquerda" style="width: 101px">
                                                <asp:TextBox ID="tbCaixaPostalCor" runat="server" Width="55px" ReadOnly="True"></asp:TextBox>
                                    </tr>
                                    <tr>
                                        <td class="td_direita" style="width: 66px">
                                            Município
                                        </td>
                                        <td style="width: 245px">
                                            <asp:TextBox ID="tbMunicipioCor" runat="server" Width="260px" ReadOnly="True"></asp:TextBox><td
                                                class="td_direita" style="width: 42px">
                                                UF
                                            </td>
                                            <td style="width: 101px">
                                                <asp:TextBox ID="tbUFCor" runat="server" Width="55px" ReadOnly="True"></asp:TextBox>
                                    </tr>
                                </table>
                            </fieldset>
                        </ContentTemplate>
                        <HeaderTemplate>
                            Endereços
                        </HeaderTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="TabPanel5" runat="server" HeaderText="TabPanel5">
                        <HeaderTemplate>
                            Unidades Avaliação
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:MultiView ID="MultiViewUnidades" runat="server" ActiveViewIndex="0">
                                <asp:View ID="View1" runat="server">
                                    <asp:GridView ID="GridViewImovelUnidades" runat="server" Width="25%" AutoGenerateColumns="False"
                                        DataKeyNames="Id" DataSourceID="ODSImovelUnidades" OnSelectedIndexChanged="GridViewImovelUnidades_SelectedIndexChanged"
                                        EnableTheming="False" Height="69px">
                                        <Columns>
                                            <asp:CommandField SelectText="+" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/btAbrir.gif" />
                                            <asp:BoundField DataField="UnidadeAvaliacao" HeaderText="Uni." SortExpression="UnidadeAvaliacao" />
                                            <asp:BoundField DataField="Tipologia" HeaderText="Tipologia" SortExpression="Tipologia" />
                                            <asp:BoundField DataField="TipoUso" HeaderText="Tipo Uso" SortExpression="TipoUso" />
                                            <asp:BoundField DataField="PadraoAcabamento" HeaderText="Acabamento" SortExpression="PadraoAcabamento" />
                                            <asp:BoundField DataField="MaterialPredominante" HeaderText="Material" SortExpression="MaterialPredominante" />
                                            <asp:BoundField DataField="Estrutura" HeaderText="Estrutura" SortExpression="Estrutura" />
                                            <asp:BoundField DataField="AreaConstruida" HeaderText="&#193;rea" SortExpression="AreaConstruida" />
                                        </Columns>
                                    </asp:GridView>
                                    <asp:ObjectDataSource ID="ODSImovelUnidades" runat="server" SelectMethod="SelectUnidadeAtivaByImovel"
                                        TypeName="FEESC.Model.BLL.Siatu.ViImovelUnidadeBLL">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HFIdImovel" Name="idImovel" PropertyName="Value"
                                                Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </asp:View>
                                <asp:View ID="View2" runat="server">
                                    <br />
                                    <asp:Label ID="Label50" runat="server" Text="Unidade de Avaliação" Width="186px"></asp:Label><asp:TextBox
                                        ID="tbUnidadeAvaliacao" runat="server" Width="75px" ReadOnly="True"></asp:TextBox>
                                    <br />
                                    <asp:Label ID="Label62" runat="server" Text="Ano Construção" Width="106px"></asp:Label><asp:TextBox
                                        ID="tbAnoConstrucao" runat="server" Width="75px" ReadOnly="True"></asp:TextBox>
                                    &nbsp;
                                    <asp:Label ID="Label63" runat="server" Text="Ano Reforma" Width="82px"></asp:Label><asp:TextBox
                                        ID="tbAnoReforma" runat="server" Width="75px" ReadOnly="True"></asp:TextBox>&nbsp;
                                    &nbsp;<asp:Label ID="Label64" runat="server" Text="Nº Projeto" Width="100px"></asp:Label><asp:TextBox
                                        ID="tbNroProjeto" runat="server" Width="54px" ReadOnly="True"></asp:TextBox><br />
                                    <br />
                                    <asp:Label ID="Label51" runat="server" Text="Tipologia" Width="90px"></asp:Label><asp:TextBox
                                        ID="tbTipologiaUnid" runat="server" Width="150px" ReadOnly="True"></asp:TextBox>
                                    &nbsp;
                                    <asp:Label ID="Label52" runat="server" Text="Tipo de Uso" Width="150px"></asp:Label><asp:TextBox
                                        ID="tbTipoUsoUnid" runat="server" Width="126px" ReadOnly="True"></asp:TextBox><br />
                                    <asp:Label ID="Label53" runat="server" Text="Ocupação" Width="90px"></asp:Label><asp:TextBox
                                        ID="tbOcupacaoUnid" runat="server" Width="150px" ReadOnly="True"></asp:TextBox>
                                    &nbsp;
                                    <asp:Label ID="Label54" runat="server" Text="Regime de Utilização" Width="150px"></asp:Label><asp:TextBox
                                        ID="tbRegimeUtilizacao" runat="server" Width="125px" ReadOnly="True"></asp:TextBox><br />
                                    <asp:Label ID="Label55" runat="server" Text="Localização" Width="90px"></asp:Label><asp:TextBox
                                        ID="tbLocalizacao" runat="server" Width="150px" ReadOnly="True"></asp:TextBox>
                                    &nbsp;
                                    <asp:Label ID="Label56" runat="server" Text="Localização Unidade Lote" Width="150px"></asp:Label><asp:TextBox
                                        ID="tbLocalizacaoUnidadeLote" runat="server" Width="126px" ReadOnly="True"></asp:TextBox><br />
                                    <asp:Label ID="Label58" runat="server" Text="Disposição" Width="90px"></asp:Label><asp:TextBox
                                        ID="tbDisposicao" runat="server" Width="150px" ReadOnly="True"></asp:TextBox>
                                    &nbsp;
                                    <asp:Label ID="Label59" runat="server" Text="Estado de Conservação" Width="150px"></asp:Label><asp:TextBox
                                        ID="tbEstadoConservacao" runat="server" Width="126px" ReadOnly="True"></asp:TextBox><br />
                                    <asp:Label ID="Label60" runat="server" Text="Situação" Width="90px"></asp:Label><asp:TextBox
                                        ID="tbSituacaoUnid" runat="server" Width="150px" ReadOnly="True"></asp:TextBox><br />
                                    &nbsp; &nbsp; &nbsp;&nbsp;<br />
                                    <fieldset style="width: 78%">
                                        <legend>Pavimentos</legend>
                                        <asp:Label ID="Label65" runat="server" Text="Nº Total" Width="58px"></asp:Label><asp:TextBox
                                            ID="tbPavimNroTotal" runat="server" Width="50px" ReadOnly="True"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="Label77" runat="server" Text="Nº na Unid." Width="71px"></asp:Label><asp:TextBox
                                            ID="tbPavimNroUnidade" runat="server" Width="50px" ReadOnly="True"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="Label78" runat="server" Text="Local. Unidade" Width="89px"></asp:Label><asp:TextBox
                                            ID="tbPavimLocalizacao" runat="server" Width="26px" ReadOnly="True"></asp:TextBox></fieldset>
                                    <br />
                                    <fieldset style="width: 78%">
                                        <legend>Dados de Concessionárias</legend>
                                        <asp:Label ID="Label66" runat="server" Text="Nº Hidrômetro SAMAE" Width="120px"></asp:Label><asp:TextBox
                                            ID="tbNroHidrometroSAMAE" runat="server" Width="83px" ReadOnly="True"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="Label67" runat="server" Text="Nº Contador CELESC" Width="117px"></asp:Label><asp:TextBox
                                            ID="tbNroContadorCELESC" runat="server" Width="80px" ReadOnly="True"></asp:TextBox></fieldset>
                                    <br />
                                    <fieldset style="width: 78%">
                                        <legend>Dimensões</legend>
                                        <asp:Label ID="Label68" runat="server" Text="Área Tributável" Width="100px"></asp:Label><asp:TextBox
                                            ID="tbAreaTributavel" runat="server" Width="75px" ReadOnly="True"></asp:TextBox>&nbsp;
                                        <asp:Label ID="Label69" runat="server" Text="Área Real" Width="60px"></asp:Label><asp:TextBox
                                            ID="tbAreaReal" runat="server" Width="75px" ReadOnly="True"></asp:TextBox>&nbsp;
                                        &nbsp;<asp:Label ID="Label70" runat="server" Text="Fração" Width="39px"></asp:Label><asp:TextBox
                                            ID="tbFracaoIdeal" runat="server" Width="34px" ReadOnly="True"></asp:TextBox></fieldset>
                                    <br />
                                    <br />
                                    <fieldset style="width: 78%">
                                        <legend>Características da Edificação</legend>
                                        <asp:Label ID="Label71" runat="server" Text="Revest. Ext." Width="70px"></asp:Label><asp:TextBox
                                            ID="tbRevestimentoExterno" runat="server" Width="130px" ReadOnly="True"></asp:TextBox>&nbsp;
                                        <asp:Label ID="Label72" runat="server" Text="Pintura Ext." Width="65px"></asp:Label><asp:TextBox
                                            ID="tbPinturaExterna" runat="server" Width="130px" ReadOnly="True"></asp:TextBox><br />
                                        <asp:Label ID="Label73" runat="server" Text="Material" Width="70px"></asp:Label><asp:TextBox
                                            ID="tbMaterialPredominante" runat="server" Width="130px" ReadOnly="True"></asp:TextBox>&nbsp;
                                        <asp:Label ID="Label74" runat="server" Text="Estrutura" Width="65px"></asp:Label><asp:TextBox
                                            ID="tbEstrutura" runat="server" Width="130px" ReadOnly="True"></asp:TextBox><br />
                                        <asp:Label ID="Label75" runat="server" Text="Cobertura" Width="70px"></asp:Label><asp:TextBox
                                            ID="tbCobertura" runat="server" Width="130px" ReadOnly="True"></asp:TextBox>&nbsp;
                                        <asp:Label ID="Label76" runat="server" Text="Esquadrias" Width="65px"></asp:Label><asp:TextBox
                                            ID="tbEsquadrias" runat="server" Width="130px" ReadOnly="True"></asp:TextBox>
                                    </fieldset>
                                    <br />
                                    <fieldset style="width: 78%">
                                        <legend>Endereço</legend>
                                    </fieldset>
                                    <br />
                                    <fieldset style="width: 78%">
                                        <legend>Habite-se</legend>
                                        <asp:GridView ID="GridViewHabitese" runat="server" AutoGenerateColumns="False" DataSourceID="ODSHabitese"
                                            OnRowDataBound="GridViewHabitese_RowDataBound">
                                            <Columns>
                                                <asp:BoundField DataField="DataHabitese" HeaderText="Data do Habite-se" SortExpression="DataHabitese" />
                                                <asp:BoundField DataField="NroHabitese" HeaderText="N&#250;mero do Habite-se" SortExpression="NroHabitese" />
                                                <asp:BoundField DataField="AreaConstrucaoHabitese" HeaderText="&#193;rea da Constru&#231;&#227;o"
                                                    SortExpression="AreaConstrucaoHabitese" />
                                            </Columns>
                                        </asp:GridView>
                                        <asp:ObjectDataSource ID="ODSHabitese" runat="server" SelectMethod="SelectHabitese"
                                            TypeName="FEESC.Model.BLL.Siatu.ImovelUnidadeHabiteseBLL">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="HFIdImovelUnidade" Name="IdImovelUnidade" PropertyName="Value"
                                                    Type="Int32" />
                                            </SelectParameters>
                                        </asp:ObjectDataSource>
                                    </fieldset>
                                    <br />
                                    <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Voltar" /></asp:View>
                            </asp:MultiView>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
                        <ContentTemplate>
                            <asp:Panel ID="PanelProprietarios" runat="server" Height="265px" Visible="False"
                                Width="100%">
                                <br />
                                <fieldset style="width: 100%">
                                    <legend>Proprietários de Direito</legend>
                                    <asp:GridView ID="GridViewProprietarios" runat="server" Width="100%" AutoGenerateColumns="False"
                                        DataSourceID="ODSProprietarios">
                                        <Columns>
                                            <asp:BoundField DataField="Principal" HeaderText="Principal" SortExpression="Principal" />
                                            <asp:BoundField DataField="Pessoa" HeaderText="Nome" SortExpression="Id" />
                                            <asp:BoundField DataField="Percentual" HeaderText="Percentual" SortExpression="Percentual" />
                                        </Columns>
                                    </asp:GridView>
                                    <asp:ObjectDataSource ID="ODSProprietarios" runat="server" SelectMethod="SelectProprietarios"
                                        TypeName="FEESC.Model.BLL.Siatu.ImovelProprietarioBLL">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HFIdImovel" Name="IdImovel" PropertyName="Value"
                                                Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                    &nbsp; &nbsp;&nbsp;
                                </fieldset>
                                &nbsp;&nbsp;&nbsp;&nbsp;<br />
                                <br />
                                <fieldset style="width: 100%">
                                    <legend>Proprietário de Fato</legend>
                                    <asp:Label ID="Label21" runat="server" Text="CPF/CNPJ" Width="10%"></asp:Label>
                                    <asp:TextBox ID="tbCpfCnpjPropFato" runat="server" Width="20%" ReadOnly="True"></asp:TextBox>
                                    <asp:Label ID="Label22" runat="server" Text="Nome" Width="10%"></asp:Label>
                                    <asp:TextBox ID="tbNomePropFato" runat="server" Width="55%" ReadOnly="True"></asp:TextBox>
                                </fieldset>
                                <br />
                            </asp:Panel>
                            <asp:Panel ID="PanelMsgProprietarios" runat="server" Height="50px" Width="100%" Visible="False">
                                <center>
                                    &nbsp;</center>
                                <center>
                                    <asp:Label ID="Label61x" runat="server" Font-Bold="True" Text="Dados disponíveis somente para proprietários do Imóvel"
                                        Width="100%" EnableTheming="True" ForeColor="Red"></asp:Label>
                                </center>
                                <center>
                                    &nbsp;</center>
                            </asp:Panel>
                        </ContentTemplate>
                        <HeaderTemplate>
                            Proprietários
                        </HeaderTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="TabPanel4" runat="server" HeaderText="TabPanel4" ScrollBars="Both">
                        <HeaderTemplate>
                            Isenções
                        </HeaderTemplate>
                        <ContentTemplate>
                            <br />
                            <asp:Panel ID="PanelIsencoes" runat="server" Visible="False" Width="125px">
                                <fieldset style="width: 100%">
                                    <legend>Isenção</legend>
                                    <asp:GridView ID="GridViewIsencoes" runat="server" AutoGenerateColumns="False" DataSourceID="ODSIsencoes"
                                        EmptyDataText="< Sem isenção >">
                                        <Columns>
                                            <asp:BoundField DataField="IsencaoTipo" HeaderText="Tipo de Isen&#231;&#227;o" SortExpression="IsencaoTipo" />
                                            <asp:BoundField DataField="PeriodoIndeterminado" HeaderText="PeriodoIndeterminado"
                                                SortExpression="PeriodoIndeterminado" />
                                            <asp:BoundField DataField="ExercicioInicial" HeaderText="ExercicioInicial" SortExpression="ExercicioInicial" />
                                            <asp:BoundField DataField="ExercicioFinal" HeaderText="ExercicioFinal" SortExpression="ExercicioFinal" />
                                            <asp:BoundField DataField="PercentualMobiliario" HeaderText="PercentualMobiliario"
                                                SortExpression="PercentualMobiliario" />
                                            <asp:BoundField DataField="PercentualVenalTerreno" HeaderText="PercentualVenalTerreno"
                                                SortExpression="PercentualVenalTerreno" />
                                            <asp:BoundField DataField="PercentualVenalConstrucao" HeaderText="PercentualVenalConstrucao"
                                                SortExpression="PercentualVenalConstrucao" />
                                            <asp:BoundField DataField="Taxas" HeaderText="Taxas" SortExpression="Taxas" />
                                        </Columns>
                                    </asp:GridView>
                                    <asp:ObjectDataSource ID="ODSIsencoes" runat="server" SelectMethod="SelectIsencoes"
                                        TypeName="FEESC.Model.BLL.Siatu.IsencaoBLL">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HFIdImovel" Name="IdImovel" PropertyName="Value"
                                                Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </fieldset>
                                <br />
                                <fieldset style="width: 100%">
                                    <legend>Isenção Aposentado</legend>
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataSourceID="ODSIsencoesAposentado"
                                        EmptyDataText="< Sem isenção >">
                                        <Columns>
                                            <asp:BoundField DataField="IsencaoTipo" HeaderText="Tipo de Isen&#231;&#227;o" SortExpression="IsencaoTipo" />
                                            <asp:BoundField DataField="PeriodoIndeterminado" HeaderText="PeriodoIndeterminado"
                                                SortExpression="PeriodoIndeterminado" />
                                            <asp:BoundField DataField="ExercicioInicial" HeaderText="ExercicioInicial" SortExpression="ExercicioInicial" />
                                            <asp:BoundField DataField="ExercicioFinal" HeaderText="ExercicioFinal" SortExpression="ExercicioFinal" />
                                            <asp:BoundField DataField="PercentualMobiliario" HeaderText="PercentualMobiliario"
                                                SortExpression="PercentualMobiliario" />
                                            <asp:BoundField DataField="PercentualVenalTerreno" HeaderText="PercentualVenalTerreno"
                                                SortExpression="PercentualVenalTerreno" />
                                            <asp:BoundField DataField="PercentualVenalConstrucao" HeaderText="PercentualVenalConstrucao"
                                                SortExpression="PercentualVenalConstrucao" />
                                            <asp:BoundField DataField="Taxas" HeaderText="Taxas" SortExpression="Taxas" />
                                        </Columns>
                                    </asp:GridView>
                                    <asp:ObjectDataSource ID="ODSIsencoesAposentado" runat="server" SelectMethod="SelectIsencoesAposentado"
                                        TypeName="FEESC.Model.BLL.Siatu.IsencaoBLL">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HFIdImovel" Name="IdImovel" PropertyName="Value"
                                                Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </fieldset>
                                <br />
                                <fieldset style="width: 100%">
                                    <legend>Imunidade</legend>
                                    <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" DataSourceID="ODSImunidade"
                                        EmptyDataText="< Sem imunidade >">
                                        <Columns>
                                            <asp:BoundField DataField="ImunidadeTipo" HeaderText="Tipo de Imunidade" SortExpression="ImunidadeTipo" />
                                            <asp:BoundField DataField="ExercicioInicial" HeaderText="ExercicioInicial" SortExpression="ExercicioInicial" />
                                            <asp:BoundField DataField="ExercicioFinal" HeaderText="ExercicioFinal" SortExpression="ExercicioFinal" />
                                            <asp:BoundField DataField="ValorVenalTerreno" HeaderText="ValorVenalTerreno" SortExpression="ValorVenalTerreno" />
                                            <asp:BoundField DataField="ValorVenalConstrucao" HeaderText="ValorVenalConstrucao"
                                                SortExpression="ValorVenalConstrucao" />
                                            <asp:BoundField DataField="Taxas" HeaderText="Taxas" SortExpression="Taxas" />
                                        </Columns>
                                    </asp:GridView>
                                    <asp:ObjectDataSource ID="ODSImunidade" runat="server" SelectMethod="SelectImunidades"
                                        TypeName="FEESC.Model.BLL.Siatu.ImunidadeBLL">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="HFIdImovel" Name="IdImovel" PropertyName="Value"
                                                Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </fieldset>
                            </asp:Panel>
                            <asp:Panel ID="PanelMsgIsencoes" runat="server" Height="50px" Width="100%" Visible="False">
                                <center>
                                    &nbsp;</center>
                                <center>
                                    <asp:Label ID="Label61" runat="server" Font-Bold="True" Text="Dados disponíveis somente para proprietários do Imóvel"
                                        Width="100%" EnableTheming="True" ForeColor="Red"></asp:Label>
                                </center>
                                <center>
                                    &nbsp;</center>
                            </asp:Panel>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    
                    <ajax:TabPanel ID="TabPanel7" runat="server" HeaderText="TabPanel4" ScrollBars="Both">
                        <HeaderTemplate>
                            Mobiliário
                        </HeaderTemplate>
                        <ContentTemplate>
                            <asp:ObjectDataSource ID="ODSMobiliario" runat="server" SelectMethod="SelectByIdImovel"
                                TypeName="FEESC.Model.BLL.SiatuWeb.UnidadeAvaliacaoPessoaBLL">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="HFIdImovel" Name="IdImovel" PropertyName="Value" Type="Int32" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        
                            <ext:Store ID="StoreMobiliario" runat="server" DataSourceID="ODSMobiliario" AutoLoad="True" SerializationMode="Simple" >
                                <Reader>
                                    <ext:JsonReader ReaderID="Id">
                                        <Fields>
                                            <ext:RecordField Name="UnidadeAvaliacao" />
                                            <ext:RecordField Name="Cmc" />
                                            <ext:RecordField Name="CpfCnpj" />
                                            <ext:RecordField Name="Nome" />
                                            <ext:RecordField Name="NomeFantasia" />
                                        </Fields>
                                    </ext:JsonReader>
                                </Reader>
                            </ext:Store>
                            
                            <ext:GridPanel runat="server" ID="GridPanelMobiliario" StoreID="StoreMobiliario" Title="Mobiliario" Header="False" 
                                AutoExpandColumn="Nome" Height="480" Width="520px" >
                                <ColumnModel ID="ColumnModel1">
                                    <Columns>
                                        <ext:Column DataIndex="UnidadeAvaliacao" Header="Un.Av." Width="50px" Sortable="True" MenuDisabled="true">
                                            <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                                            </PrepareCommand>
                                        </ext:Column>
                                        <ext:Column DataIndex="Cmc" Header="CMC" Width="50px" Sortable="True" MenuDisabled="true">
                                            <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                                            </PrepareCommand>
                                        </ext:Column>
                                        <ext:Column DataIndex="CpfCnpj" Header="CNPJ" Width="110px" Sortable="True" Hidden="true" MenuDisabled="true">
                                            <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                                            </PrepareCommand>
                                        </ext:Column> 
                                        <ext:Column ColumnID="Nome" DataIndex="Nome" Header="Razão Social / Nome Fantasia" Sortable="True" MenuDisabled="true">
                                            <Renderer Fn="renderNome" />
                                        </ext:Column>
                                    </Columns>
                                </ColumnModel>
                                <SelectionModel>
                                    <ext:RowSelectionModel ID="RowSelectionModel1" runat="server" 
                                        SelectedIndex="-1" SelectedRecordID="" />
                                </SelectionModel>
                                <BottomBar>
                                    <ext:PagingToolbar ID="PagingToolBar1" runat="server" PageSize="15" StoreID="StoreMobiliario"
                                        DisplayInfo="true" DisplayMsg="Exibindo {0} - {1} de {2} itens" EmptyMsg="Nenhuma empresa" />
                                </BottomBar>                                
                            </ext:GridPanel>
                        </ContentTemplate>
                    </ajax:TabPanel>                    
                </ajax:TabContainer>
                <asp:Label ID="Label9" runat="server" Text=" " Visible="False" Width="706px"></asp:Label>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
        <asp:HiddenField ID="HFIdImovel" runat="server" />
        <asp:HiddenField ID="HFIdImovelUnidade" runat="server" />
    </div>
</asp:Content>
