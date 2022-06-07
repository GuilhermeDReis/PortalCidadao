<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" AutoEventWireup="true" CodeBehind="DetalhesProcesso.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.RecursosNaturais.DetalhesProcesso" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>





<%@ Register Src="~/WebUserControls/ListaDocsRequeridosProcesso.ascx" TagName="ListaDocsRequeridosProcesso" TagPrefix="uc1" %>
<%@ Register Src="~/WebUserControls/DocumentosRequeridosProcesso.ascx" TagPrefix="uc1" TagName="DocumentosRequeridosProcesso" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" Theme="Office2010Silver" HeaderText="Resumo e finalização da abertura do processo">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <fieldset style="padding-bottom: 10px;">
                    <legend>
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="true" Font-Size="Small" Text="Dados do requerente" Theme="Office2010Silver">
                        </dx:ASPxLabel>
                    </legend>
                    <div style="padding: 7px;">
                        <div style="float: left; margin-right: 20px; width: 300px;">
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Nome:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 10px;">
                                <dx:ASPxLabel ID="lblNomeRequerente" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="CPF/CNPJ:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 10px;">
                                <dx:ASPxLabel ID="lblCPFCNPJRequerente" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                        </div>
                        <div>
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="E-mail:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 330px;">
                                <dx:ASPxLabel ID="lblEmailRequerente" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Telefone:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 330px;">
                                <dx:ASPxLabel ID="lblTelefoneRequerente" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                        </div>
                    </div>
                    <br />
                </fieldset>
                <br />
                <fieldset style="padding-bottom: 10px;">
                    <legend>
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Font-Bold="true" Font-Size="Small" Text="Dados do imóvel/lote" Theme="Office2010Silver">
                        </dx:ASPxLabel>
                    </legend>
                    <div style="padding: 7px;">
                        <div style="float: left; margin-right: 20px; width: 300px;">
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Endereço:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 10px;">
                                <dx:ASPxLabel ID="lblEnderecoImovel" runat="server" Wrap="True" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Inscrição cadastral:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 10px;">
                                <dx:ASPxLabel ID="lblInscCadastral" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel20" runat="server" Text="Matrícula:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 10px;">
                                <dx:ASPxLabel ID="lblMatricula" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                        </div>
                        <div>
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Área total (m²):" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 330px;">
                                <dx:ASPxLabel ID="lblAreaTotal" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Área utilizada (m²):" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 330px;">
                                <dx:ASPxLabel ID="lblAreaUtilizada" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                        </div>
                    </div>
                    <br />
                </fieldset>
                <br />
                <fieldset>
                    <legend>
                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Font-Bold="true" Font-Size="Small" Text="Dados do processo" Theme="Office2010Silver">
                        </dx:ASPxLabel>
                    </legend>
                    <div style="padding: 7px;">
                        <div style="float: left; margin-right: 20px; width: 300px;height:215px">
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Tipo:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 10px;">
                                <dx:ASPxLabel ID="lblTipoProcesso" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Classificação:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 10px;">
                                <dx:ASPxLabel ID="lblClassificacaoProcesso" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Finalidades:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 10px;">
                                <dx:ASPxLabel ID="lblFinalidadesProcesso" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <div style="margin-left: 10px;">
                                <dx:ASPxListBox ID="lstFinalidades" runat="server" EnableTheming="True" ReadOnly="True" TextField="Descricao" Theme="Office2010Silver" Width="100%">
                                </dx:ASPxListBox>
                            </div>
                        </div>
                        <div>
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel16" runat="server" Text="Haverá reutilização da madeira?:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 330px;">
                                <dx:ASPxLabel ID="lblReutilizacaoMadeira" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="Nº cadastro técnico federal - IBAMA:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 330px;">
                                <dx:ASPxLabel ID="lblNroCadastroIBAMA" runat="server" Text="" Theme="Office2010Silver" Font-Bold="True"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel19" runat="server" Text="Pequeno produtor?:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 330px;">
                                <dx:ASPxLabel ID="lblPequenoProdutor" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="float: left;">
                                <dx:ASPxLabel ID="ASPxLabel21" runat="server" Text="Quantidade de árvores:" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                            <br />
                            <div style="margin-left: 330px;">
                                <dx:ASPxLabel ID="lblQuantidadeArvores" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                            </div>
                        </div>
                    </div>
                    <div style="padding: 7px;">
                        <div style="float: left;">
                            <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Informações adicionais:" Theme="Office2010Silver"></dx:ASPxLabel>
                        </div>
                        <br />
                        <div style="margin-left: 330px;">
                            <dx:ASPxMemo ID="memoInfoAdicional" runat="server" Height="71px" ReadOnly="True" Theme="Office2010Silver" Width="400px">
                            </dx:ASPxMemo>
                        </div>
                        <br />
                        <br />
                        <div style="float: left; width: 250px;">
                            <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Valor da taxa para a análise do processo:" Theme="Office2010Silver"></dx:ASPxLabel>
                        </div>
                        <div style="display: inline-block;">
                            <dx:ASPxLabel ID="lblValorTaxaProcesso" runat="server" Font-Bold="true" Text="" Theme="Office2010Silver"></dx:ASPxLabel>
                        </div>
                        <br />
                        <br />
                        <div>
                            <uc1:DocumentosRequeridosProcesso runat="server" id="DocumentosRequeridosProcesso" />
                        </div>
                    </div>
                    <br />
                </fieldset>
                <br />
                <br />
                <div>
                    <dx:ASPxRoundPanel ID="rpCiencia" runat="server" Width="100%" HeaderText="Considerações Legais" Theme="Office2010Silver">
                        <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px"></ContentPaddings>
                        <PanelCollection>
                            <dx:PanelContent ID="PanelContent1" runat="server">
                                <dx:ASPxMemo ID="MemoCiencia" runat="server" Height="80px" Width="100%" Text="É crime previsto na Lei n. 9.605/98 art. 69-A - Elaborar ou apresentar,no licenciamento, concessão florestal ou qualquer outro procedimento administrativo, estudo, laudo ou relatório total ou parcial falso ou enganoso, inclusive por omissão.
 
Caso o requerente informe porte ou potencial poluidor ou licença errada será cobrada complementação da taxa de análise, a fim de atender ao valor expressa na Tabela n. 01 do Decreto n. 9316/10."
                                    ReadOnly="True" RightToLeft="False" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                                    CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Theme="Office2010Silver">
                                </dx:ASPxMemo>
                                <dx:ASPxCheckBox ID="cbCiencia" runat="server" ClientInstanceName="cbCiencia" Text="Concordo"
                                    CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
                                    SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css" Theme="Office2010Silver">
                                    <ClientSideEvents CheckedChanged='function(s, e) {
                                                                                      btCriarProcesso.SetEnabled(cbCiencia.GetChecked());	
                                                                                      }' />
                                </dx:ASPxCheckBox>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxRoundPanel>
                </div>
                <br />
                <div style="float: left; width: 41%;">
                    <dx:ASPxButton ID="btnVoltar" runat="server" Text="Voltar" Theme="Office2010Silver" OnClick="btnVoltar_Click" Height="25px">
                    <ClientSideEvents Click="function(s, e) {
	lpPadrao.Show();
}" />
                    </dx:ASPxButton>
                </div>
                <div style="display: inline-block;">
                    <dx:ASPxButton ID="btCriarProcesso" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                        CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                        Text="Abrir processo" ClientInstanceName="btCriarProcesso"
                        ClientEnabled="False" OnClick="btCriarProcesso_Click" Height="25px">
                        <ClientSideEvents Click="function(s, e) {
                                                                            lpCriarProcesso.Show();
e.processOnServer = true;
                                                                            }" />
                        <Image Url="~/Images/btAbrir.gif" Width="20px">
                        </Image>
                    </dx:ASPxButton>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <dx:ASPxLoadingPanel ID="lpCriarProcesso" runat="server" ClientInstanceName="lpCriarProcesso"
        Modal="True" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
        ImageSpacing="5px" Text="Criando o processo de licenciamento, por favor aguarde...&lt;br /&gt;Esta operação pode levar alguns segundos, quando o processo for concluído&lt;br /&gt; você será redirecionado automaticamente." Theme="Office2010Silver">
        <Image Url="~/App_Themes/Office2010Silver/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
