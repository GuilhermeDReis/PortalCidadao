<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedorConsulta.aspx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorConsulta" %>


<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <script type="text/javascript">

        function OnInitPopupVisualizar(s, e) {
            if (s.cpSize) {
                var size = s.cpSize.split('|');
                var width = size[0];
                var height = size[1];
                bimConteudo.SetWidth(width);
                bimConteudo.SetHeight(height);
                pupAviso.SetWidth(width);
                pupAviso.SetHeight(height);
                pupAviso.UpdatePosition();
            }
        }

        function AbrirRascunho(id) {
            location.href = 'PracaEmpreendedor.aspx?idbl=' + id;
        }

        function SalvarIdRascunho(values) {
            lblDesejaExcluirRascunho.SetText('Deseja realmente excluir o rascunho para ' + values[1] + '?');
            hfRascunho.Set('id', values[0]);
            loadPanelPopupConfirmaExcRasc.Hide();
        }

        function VisualizarBicim(id) {
            popupVisualizarBicim.SetContentUrl('PracaEmpreendedorVisualizarBoletim.aspx?idbl=' + id);
            popupVisualizarBicim.Show();
        }

        function AplicarMascaraCnpj(o, f) {
            v_obj = o
            v_fun = f
            setTimeout('execmascaraCnpj()', 1)
        }

        function execmascaraCnpj() {
            v_obj.SetText(cnpj(v_obj.GetText()));
        }

        function cnpj(v) {

            //Remove tudo o que não é dígito
            v = v.replace(/\D/g, "")

            //Coloca ponto entre o segundo e o terceiro dígitos
            v = v.replace(/^(\d{2})(\d)/, "$1.$2")

            //Coloca ponto entre o quinto e o sexto dígitos
            v = v.replace(/^(\d{2})\.(\d{3})(\d)/, "$1.$2.$3")

            //Coloca uma barra entre o oitavo e o nono dígitos
            v = v.replace(/\.(\d{3})(\d)/, ".$1/$2")

            //Coloca um hífen depois do bloco de quatro dígitos
            v = v.replace(/(\d{4})(\d)/, "$1-$2")

            return v

        }

        function cnpjEhValido(cnpj) {

            cnpj = cnpj.replace(/[^\d]+/g, '');

            if (cnpj == '') return false;

            if (cnpj.length != 14)
                return false;

            // Elimina CNPJs invalidos conhecidos
            if (cnpj == "00000000000000" ||
                cnpj == "11111111111111" ||
                cnpj == "22222222222222" ||
                cnpj == "33333333333333" ||
                cnpj == "44444444444444" ||
                cnpj == "55555555555555" ||
                cnpj == "66666666666666" ||
                cnpj == "77777777777777" ||
                cnpj == "88888888888888" ||
                cnpj == "99999999999999")
                return false;

            // Valida DVs
            tamanho = cnpj.length - 2
            numeros = cnpj.substring(0, tamanho);
            digitos = cnpj.substring(tamanho);
            soma = 0;
            pos = tamanho - 7;
            for (i = tamanho; i >= 1; i--) {
                soma += numeros.charAt(tamanho - i) * pos--;
                if (pos < 2)
                    pos = 9;
            }
            resultado = soma % 11 < 2 ? 0 : 11 - soma % 11;
            if (resultado != digitos.charAt(0))
                return false;

            tamanho = tamanho + 1;
            numeros = cnpj.substring(0, tamanho);
            soma = 0;
            pos = tamanho - 7;
            for (i = tamanho; i >= 1; i--) {
                soma += numeros.charAt(tamanho - i) * pos--;
                if (pos < 2)
                    pos = 9;
            }
            resultado = soma % 11 < 2 ? 0 : 11 - soma % 11;
            if (resultado != digitos.charAt(1))
                return false;

            return true;
        }

        function CancelarBicim(values) {
            hfCancelamentoBicim.Set('idBoletim', values[0]);
            var text = values[1] + ' (' + values[2] + ')';
            lblCancelamentoBicim.SetText(lblCancelamentoBicim.GetText().replace('{0}', text));
            popupCancelarBicim.Show();
        }

        function DeletarBicim(value) {
            hfIdDeletarBicim.Set('idBoletim', value);
            popupDeletarBicim.Show();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="padding-left: 200px; padding-right: 15px;">
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="800px" Theme="MetropolisBlue" HeaderText="Praça do Empreendedor - Consulta de Boletins">
            <PanelCollection>
                <dx:PanelContent runat="server">

                    <%--CALLBACK--%>
                    <dx:ASPxCallback ID="cbBtProcessosBaixa" runat="server" ClientInstanceName="cbBtProcessosBaixa"
                        OnCallback="cbBtProcessosBaixa_Callback">
                         <ClientSideEvents CallbackComplete="function(s, e) {
                             console.log('entrou no callback complete cbBtProcessosBaixa');
                                                            if(e.result){                                                                 
                                                                 MostrarAvisoPopupBarra(e.result, '#FF0000', '#000000', 5000); 
                                                            }else{
                                                                location.href = 'PracaEmpreendedorBaixa/PracaEmpreendedorBaixa.aspx';
                                                            }
                                                        }" />
                    </dx:ASPxCallback>

                    <table>
                        <tr>
                            <td>
                                <dx:ASPxButton ID="btPreencherNovo" runat="server" Text="Preencher novo BICIM" Height="30px" AutoPostBack="false" Theme="MetropolisBlue" Width="230px">
                                    <ClientSideEvents Click="function(s, e) { location.href = 'PracaEmpreendedor.aspx'; }" />
                                    <Image IconID="actions_insert_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </td>
                            <td>
                                <dx:ASPxButton ID="btPreencherNovoBicimBaixa" ClientInstanceName="btPreencherNovoBicimBaixa" AutoPostBack="false" runat="server" Text="Preencher novo BICIM para baixa"
                                    Theme="MetropolisBlue" Height="30px" Width="230px" ClientVisible="true">
                                    <ClientSideEvents Click="function(s, e) {  
                                        btPreencherNovoBicimBaixa.SetEnabled(false);                                                                                
                                        cbBtProcessosBaixa.PerformCallback();
                                        }" />
                                    <Image IconID="actions_insert_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <br />

                    <dx:ASPxGridView ID="gvConsultas" ClientInstanceName="gvConsultas" runat="server" Width="100%" Theme="MetropolisBlue" AutoGenerateColumns="False" DataSourceID="odsBoletins" KeyFieldName="Id" OnCustomButtonCallback="gvConsultas_CustomButtonCallback" OnHtmlRowPrepared="gvConsultas_HtmlRowPrepared" OnCustomButtonInitialize="gvConsultas_CustomButtonInitialize">
                        <ClientSideEvents CustomButtonClick="function(s, e) {
                                                                 if (e.buttonID == 'cancelar_bicim') {
                                                                     loadPanelCancelamentoBicim.SetText('Carregando...');
                                                                     loadPanelCancelamentoBicim.Show();
                                                                     s.GetRowValues(e.visibleIndex, 'Id;RazaoSocial;CpfCnpjFormatado', CancelarBicim);
                                                                     e.processOnServer = false;
                                                                 } else if (e.buttonID == 'deletar_bicim') {
                                                                     MostrarFLoadingPanel();
                                                                     s.GetRowValues(e.visibleIndex, 'Id', DeletarBicim);
                                                                     e.processOnServer = false;
                                                                 } else if (e.buttonID == 'visualizar') {
                                                                     loadVisualizarBicim.Show();
                                                                     e.processOnServer = false;
                                                                     s.GetRowValues(e.visibleIndex, 'Id', VisualizarBicim);
                                                                 } else if (e.buttonID == 'motivo_cancelamento') {
                                                                     e.processOnServer = false;
                                                                     popupVisualizarMotivCanc.Show();
                                                                     callbackVisualizarMotivoCancBicim.PerformCallback(e.visibleIndex);
                                                                 } else {
                                                                     e.processOnServer = true;
                                                                 }
                                                             }" />
                        <Columns>
                            <dx:GridViewDataTextColumn Caption="Razão Social" FieldName="RazaoSocial" ShowInCustomizationForm="True" VisibleIndex="8">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="CNPJ" FieldName="CpfCnpjFormatado" ShowInCustomizationForm="True" VisibleIndex="11" Width="110px">
                            </dx:GridViewDataTextColumn>
                            <%--<dx:GridViewDataTextColumn Caption="Contador" FieldName="NomeContador" ShowInCustomizationForm="True" VisibleIndex="19">
                                <CellStyle Wrap="False">
                                </CellStyle>
                            </dx:GridViewDataTextColumn>--%>
                            <dx:GridViewDataComboBoxColumn Caption="Estágio" ShowInCustomizationForm="True" VisibleIndex="15" FieldName="Status" Width="115px">
                                <PropertiesComboBox>
                                    <Items>
                                        <dx:ListEditItem Text="Aguard. envio de docs." Value="1" />
                                        <dx:ListEditItem Text="Aguard. análise de docs." Value="2" />
                                        <dx:ListEditItem Text="Aguard. retificação de docs." Value="3" />
                                        <dx:ListEditItem Text="Empreend. inscrito" Value="4" />
                                        <dx:ListEditItem Text="Cancelado" Value="5" />
                                        <dx:ListEditItem Text="Salvo como rascunho" Value="6" />
                                        <dx:ListEditItem Text="Aguard. análise" Value="7" />
                                        <dx:ListEditItem Text="Empreend. baixado" Value="8" />
                                    </Items>
                                </PropertiesComboBox>
                            </dx:GridViewDataComboBoxColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="25">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Consulta" FieldName="Consulta.NumeroConsulta" ShowInCustomizationForm="True" VisibleIndex="7" Width="60px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="6" Width="100px">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton ID="documentos" Text="Documentos">
                                    </dx:GridViewCommandColumnCustomButton>
                                    <dx:GridViewCommandColumnCustomButton ID="visualizar" Text="Visualizar">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                                <HeaderStyle Font-Size="Medium" />
                                <CellStyle Font-Size="Medium">
                                </CellStyle>
                                <FooterCellStyle Font-Size="Medium">
                                </FooterCellStyle>
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Serviço" ShowInCustomizationForm="True" VisibleIndex="24" Width="90px" FieldName="TipoServicoTexto">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn Caption="#" ShowInCustomizationForm="True" VisibleIndex="26" Width="100px">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton ID="cancelar_bicim" Text="Cancelar">
                                    </dx:GridViewCommandColumnCustomButton>
                                    <dx:GridViewCommandColumnCustomButton ID="motivo_cancelamento" Text="Sobre o cancelamento">
                                    </dx:GridViewCommandColumnCustomButton>
                                    <dx:GridViewCommandColumnCustomButton ID="deletar_bicim" Text="Deletar">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                            </dx:GridViewCommandColumn>
                        </Columns>
                        <SettingsBehavior ColumnResizeMode="NextColumn" />
                        <Settings ShowTitlePanel="True" />
                        <SettingsText Title="Boletins" />
                        <Styles>
                            <CommandColumn Spacing="3px">
                            </CommandColumn>
                        </Styles>
                    </dx:ASPxGridView>
                    <asp:ObjectDataSource ID="odsBoletins" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcBoletimInformacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaBoletinsNaoConcluidosPorIdPessoaCadastro" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcBoletimInformacaoBLL" UpdateMethod="Update" OnSelecting="odsBoletins_Selecting">
                        <SelectParameters>
                            <asp:Parameter Name="idPessoa" Type="Int32"></asp:Parameter>
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%" Height="30px">
                        <Paddings Padding="5px" />
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <div align="right">
                                    <table>
                                        <tr>
                                            <td>
                                                <dx:ASPxPanel ID="ASPxPanel6" runat="server" Height="15px" Width="30px" BackColor="#b3e5fc">
                                                    <Styles>
                                                        <Panel BackColor="Tomato">
                                                        </Panel>
                                                    </Styles>
                                                    <PanelCollection>
                                                        <dx:PanelContent runat="server">
                                                        </dx:PanelContent>
                                                    </PanelCollection>
                                                    <Border BorderColor="Black" BorderWidth="1px" />
                                                </dx:ASPxPanel>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel17" runat="server" Text="Aguardando Pagamento">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxPanel ID="ASPxPanel2" runat="server" BackColor="#B3E5FC" Height="15px" Width="30px">
                                                    <PanelCollection>
                                                        <dx:PanelContent runat="server">
                                                        </dx:PanelContent>
                                                    </PanelCollection>
                                                    <Border BorderColor="Black" BorderWidth="1px" />
                                                </dx:ASPxPanel>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Aguardando envio documentos" Theme="MetropolisBlue">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxPanel ID="ASPxPanel3" runat="server" Height="15px" Width="30px" BackColor="#fff59d">
                                                    <PanelCollection>
                                                        <dx:PanelContent runat="server">
                                                        </dx:PanelContent>
                                                    </PanelCollection>
                                                    <Border BorderColor="Black" BorderWidth="1px" />
                                                </dx:ASPxPanel>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel3" runat="server" Text="Aguardando retificação documentos">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxPanel ID="ASPxPanel5" runat="server" Height="15px" Width="30px" BackColor="#79FFE5">
                                                    <PanelCollection>
                                                        <dx:PanelContent runat="server">
                                                        </dx:PanelContent>
                                                    </PanelCollection>
                                                    <Border BorderColor="Black" BorderWidth="1px" />
                                                </dx:ASPxPanel>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel8" runat="server" Text="Cancelado">
                                                </dx:ASPxLabel>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </dx:PanelContent>
                        </PanelCollection>
                        <Border BorderColor="Black" />
                    </dx:ASPxPanel>
                    <br />
                    <hr />
                    <dx:ASPxPanel ID="panelConcluídos" ClientInstanceName="panelConcluídos" runat="server" Width="100%" Theme="MetropolisBlue" DefaultButton="btFiltrar">
                        <PanelCollection>
                            <dx:PanelContent>
                                <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" Width="100%" Font-Size="14pt" HeaderText="Boletins concluídos" Theme="MetropolisBlue" Font-Bold="True">
                                    <ContentPaddings PaddingTop="0px" PaddingLeft="0px" PaddingRight="0px" />
                                    <HeaderStyle>
                                        <Paddings PaddingLeft="0px" />
                                    </HeaderStyle>
                                    <PanelCollection>
                                        <dx:PanelContent runat="server">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="CNPJ" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                    </td>
                                                    <td>
                                                        <dx:ASPxTextBox ID="tbxCnpj" ClientInstanceName="tbxCnpj" MaxLength="18" runat="server" Width="120px" Theme="MetropolisBlue">
                                                            <ClientSideEvents KeyPress="function(s,e){AplicarMascaraCnpj(s);}" />
                                                        </dx:ASPxTextBox>
                                                    </td>
                                                    <td>
                                                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Razão social" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                    </td>
                                                    <td>
                                                        <dx:ASPxTextBox ID="tbxRazaoSocial" runat="server" Width="300px" Theme="MetropolisBlue">
                                                            <ClientSideEvents />
                                                        </dx:ASPxTextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Número da consulta" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                    </td>
                                                    <td>
                                                        <dx:ASPxTextBox ID="tbxNumConsulta" runat="server" Width="120px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                                                    </td>
                                                    <td>
                                                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="CMC" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                    </td>
                                                    <td style="width: 80px">
                                                        <dx:ASPxSpinEdit ID="spinCmc" runat="server" Theme="MetropolisBlue" RightToLeft="True" Width="80px" MaxValue="9999999" NumberType="Integer">
                                                            <SpinButtons Enabled="False" ShowIncrementButtons="False">
                                                            </SpinButtons>
                                                        </dx:ASPxSpinEdit>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="5">
                                                        <dx:ASPxButton ID="btFiltrar" ClientInstanceName="btFiltrar" AutoPostBack="false" runat="server" Text="Filtrar" Theme="MetropolisBlue" Width="95px">
                                                            <ClientSideEvents Click="function(s, e) {
                                                                                         if (tbxCnpj.GetText() != '' && !cnpjEhValido(tbxCnpj.GetText()))
                                                                                             MostrarAvisoPopup('Para filtrar, digite um CNPJ válido!');
                                                                                         else
                                                                                             gridBoletinsConcluidos.Refresh();
                                                                                     }" />
                                                            <Image IconID="zoom_zoom_16x16">
                                                            </Image>
                                                        </dx:ASPxButton>
                                                    </td>
                                                </tr>
                                            </table>
                                            <br />
                                            <dx:ASPxGridView ID="gridBoletinsConcluidos" ClientInstanceName="gridBoletinsConcluidos" runat="server" Theme="MetropolisBlue" Width="100%" DataSourceID="odsGridBoletinsConcluidos" OnHtmlRowPrepared="gridBoletinsConcluidos_HtmlRowPrepared">
                                                <Columns>
                                                    <dx:GridViewDataTextColumn Caption="Razão Social" FieldName="RazaoSocial" ShowInCustomizationForm="True" VisibleIndex="9">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="CNPJ" FieldName="CpfCnpjFormatado" ShowInCustomizationForm="True" VisibleIndex="12" Width="115px">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataComboBoxColumn Caption="Estágio" ShowInCustomizationForm="True" VisibleIndex="16" FieldName="Status" Width="115">
                                                        <PropertiesComboBox>
                                                            <Items>
                                                                <dx:ListEditItem Text="Aguard. envio de documentos" Value="1" />
                                                                <dx:ListEditItem Text="Aguard. análise de docs." Value="2" />
                                                                <dx:ListEditItem Text="Aguard. retificação de documentos" Value="3" />
                                                                <dx:ListEditItem Text="Empreend. inscrito" Value="4" />
                                                                <dx:ListEditItem Text="Cancelado" Value="5" />
                                                                <dx:ListEditItem Text="Salvo como rascunho" Value="6" />
                                                                <dx:ListEditItem Text="Aguard. análise" Value="7" />
                                                                <dx:ListEditItem Text="Empreend. baixado" Value="8" />
                                                            </Items>
                                                        </PropertiesComboBox>
                                                    </dx:GridViewDataComboBoxColumn>
                                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="26">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="Consulta" FieldName="Consulta.NumeroConsulta" ShowInCustomizationForm="True" VisibleIndex="8" Width="65px">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="Serviço" ShowInCustomizationForm="True" VisibleIndex="25" Width="70px" FieldName="TipoServicoTexto">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="CMC" FieldName="Cmc" ShowInCustomizationForm="True" VisibleIndex="7" Width="45px">
                                                    </dx:GridViewDataTextColumn>
                                                </Columns>
                                                <SettingsBehavior ColumnResizeMode="NextColumn" />
                                                <Settings ShowTitlePanel="True" />
                                                <SettingsText Title="Boletins concluídos" />
                                            </dx:ASPxGridView>
                                            <div align="right">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <dx:ASPxPanel ID="ASPxPanel4" runat="server" Height="15px" Width="30px" BackColor="LightGreen">
                                                                <PanelCollection>
                                                                    <dx:PanelContent runat="server">
                                                                    </dx:PanelContent>
                                                                </PanelCollection>
                                                                <Border BorderColor="Black" BorderWidth="1px" />
                                                            </dx:ASPxPanel>
                                                        </td>
                                                        <td>
                                                            <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel5" runat="server" Text="Empreendimento inscrito">
                                                            </dx:ASPxLabel>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <asp:ObjectDataSource ID="odsGridBoletinsConcluidos" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcBoletimInformacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsGridBoletinsConcluidos_Selecting" SelectMethod="RetornaBoletinsConcluidosPorFiltros" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcBoletimInformacaoBLL" UpdateMethod="Update">
                                                <SelectParameters>
                                                    <asp:Parameter Name="cnpj" Type="String" />
                                                    <asp:Parameter Name="cmc" Type="Int32" />
                                                    <asp:Parameter Name="razaoSocial" Type="String" />
                                                    <asp:Parameter Name="numeroConsulta" Type="String" />
                                                </SelectParameters>
                                            </asp:ObjectDataSource>
                                        </dx:PanelContent>
                                    </PanelCollection>
                                </dx:ASPxRoundPanel>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxPanel>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
    </div>
    <dx:ASPxPopupControl ID="popupCancelarBicim" ClientInstanceName="popupCancelarBicim" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="true" runat="server" HeaderText="Cancelamento de BICIM" Theme="MetropolisBlue" Width="550px">
        <ClientSideEvents Closing="function(s, e) {
                                       lblCancelamentoBicim.SetText('Deseja realmente cancelar o BICIM para {0}?');
                                   }"
            PopUp="function(s, e) {
                       loadPanelCancelamentoBicim.Hide();
                       memoMotivoCancelamento.Focus();
                   }" />
        <ContentStyle>
            <Paddings PaddingTop="0px" />
        </ContentStyle>
        <HeaderStyle Font-Size="X-Large">
            <Paddings PaddingBottom="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table style="width: 100%">
                    <tr>
                        <td colspan="2">
                            <div align="center">
                                <%--Se for mudar o texto da label lblCancelamentoBICIM, mude o texto no evento js de closing da popupCancelarBicim--%>
                                <dx:ASPxLabel ID="lblCancelamentoBicim" ClientInstanceName="lblCancelamentoBicim" runat="server" Text="Deseja realmente cancelar o BICIM para {0}?" Font-Size="Large">
                                </dx:ASPxLabel>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Motivo" Theme="MetropolisBlue" Font-Size="Large"></dx:ASPxLabel>
                            <dx:ASPxMemo ID="memoMotivoCancelamento" ClientInstanceName="memoMotivoCancelamento" runat="server" Height="71px" Width="100%" Theme="MetropolisBlue"></dx:ASPxMemo>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="btConfirmarCancelamentoBicim" AutoPostBack="false" ClientInstanceName="btConfirmarCancelamentoBicim" runat="server" Text="Sim" Theme="MetropolisBlue" Font-Size="Large" Height="35px" Width="100px">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 loadPanelCancelamentoBicim.SetText('Cancelando BICIM, por favor aguarde...');
                                                                 loadPanelCancelamentoBicim.Show();
                                                                 callbackCancelarBicim.PerformCallback(hfCancelamentoBicim.Get('idBoletim'));
                                                             }" />
                                    <Image IconID="actions_apply_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="ASPxButton2" runat="server" Text="Não" Height="25px" AutoPostBack="false" Font-Size="Large" RenderMode="Link" Theme="MetropolisBlue" Width="100px">
                                    <ClientSideEvents Click="function(s, e) {popupCancelarBicim.Hide();}" />
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
                <dx:ASPxCallback ID="callbackCancelarBicim" ClientInstanceName="callbackCancelarBicim" OnCallback="callbackCancelarBicim_Callback" runat="server" Theme="MetropolisBlue">
                    <ClientSideEvents EndCallback="function(s, e) {
                                                       gvConsultas.Refresh();
                                                       popupCancelarBicim.Hide();
                                                       loadPanelCancelamentoBicim.Hide();
                                                   }" />
                </dx:ASPxCallback>
                <dx:ASPxLoadingPanel ID="loadPanelCancelamentoBicim" ClientInstanceName="loadPanelCancelamentoBicim" Modal="true" Text="Carregando..." runat="server" Theme="MetropolisBlue"></dx:ASPxLoadingPanel>
                <dx:ASPxHiddenField ID="hfCancelamentoBicim" ClientInstanceName="hfCancelamentoBicim" runat="server"></dx:ASPxHiddenField>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxLoadingPanel ID="loadVisualizarBicim" ClientInstanceName="loadVisualizarBicim" Text="Abrindo BICIM para visualização, por favor aguarde..." Modal="true" runat="server" Theme="MetropolisBlue"></dx:ASPxLoadingPanel>
    <dx:ASPxPopupControl ID="popupVisualizarBicim" runat="server" ClientInstanceName="popupVisualizarBicim" Modal="True" Theme="MetropolisBlue" Width="930px" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" AllowDragging="True" HeaderText="Visualizar BICIM">
        <ClientSideEvents PopUp="function(s, e) {
                                     s.SetHeight(window.innerHeight - 50);
                                     popupVisualizarBicim.UpdatePosition();
                                     loadVisualizarBicim.Hide();
                                 }" />
        <ContentStyle>
            <Paddings PaddingTop="0px" />
        </ContentStyle>
        <HeaderStyle Font-Bold="True" Font-Size="X-Large">
            <Paddings PaddingBottom="0px" PaddingTop="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server"></dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupVisualizarMotivCanc" Width="650px" Height="100px" Theme="MetropolisBlue" ClientInstanceName="popupVisualizarMotivCanc" Modal="true" PopupVerticalAlign="WindowCenter" PopupHorizontalAlign="WindowCenter" runat="server" HeaderText="Sobre o cancelamento">
        <ContentStyle>
            <Paddings PaddingTop="0px" />
        </ContentStyle>
        <HeaderStyle>
            <Paddings PaddingBottom="0px" PaddingTop="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl>
                <dx:ASPxCallbackPanel ID="callbackVisualizarMotivoCancBicim" Theme="MetropolisBlue" ClientInstanceName="callbackVisualizarMotivoCancBicim" LoadingPanelText="Carregando..." runat="server" Width="100%" OnCallback="callbackVisualizarMotivoCancBicim_Callback">
                    <ClientSideEvents EndCallback="function(s, e) { popupVisualizarMotivCanc.UpdatePosition(); }" />
                    <PanelCollection>
                        <dx:PanelContent>
                            <div align="left">
                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 155px">
                                            <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Usuário de cancelamento" Font-Bold="true"></dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel ID="lblUsuarioCancelamento" runat="server" Text=""></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Data do cancelamento" Font-Bold="true"></dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel ID="lblDataCancelamento" runat="server" Text=""></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Motivo do cancelamento" Font-Bold="true"></dx:ASPxLabel>
                                            <br />
                                            <dx:ASPxLabel ID="lblMotivoCancelamento" runat="server" Text=""></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <br />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <div align="center">
                                                <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="E-mail: pracadoempreendedor@blumenau.sc.gov.br"></dx:ASPxLabel>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <div align="center">
                                                <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Telefone: (47) 3381-7981"></dx:ASPxLabel>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupBoletinsDeRascunho" ClientInstanceName="popupBoletinsDeRascunho" Modal="true" PopupVerticalAlign="WindowCenter" PopupHorizontalAlign="WindowCenter" HeaderText="Aviso importante" runat="server" Theme="MetropolisBlue" Width="900px">
        <ClientSideEvents PopUp="function(s, e) {gridBOletinsSalvosCmRascunho.Refresh();}" />
        <ContentStyle>
            <Paddings PaddingTop="0px" />
        </ContentStyle>
        <HeaderStyle>
            <Paddings PaddingBottom="0px" PaddingTop="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl>
                <table style="width: 100%">
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="lblQntBicinsSalvosCmRascunho" ClientInstanceName="lblQntBicinsSalvosCmRascunho" Theme="MetropolisBlue" runat="server" Text="" Font-Size="13pt" Font-Bold="True"></dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxGridView ID="gridBOletinsSalvosCmRascunho" ClientInstanceName="gridBOletinsSalvosCmRascunho" runat="server" Theme="MetropolisBlue" Width="100%" DataSourceID="odsBoletinsSalvosComoRascunho">
                                <ClientSideEvents CustomButtonClick="function(s, e) {
                                                                         if (e.buttonID == 'utilizar_rascunho') {
                                                                             loadPanelAbrirRascunho.Show();
                                                                             s.GetRowValues(e.visibleIndex, 'Id', AbrirRascunho);
                                                                         } else if (e.buttonID == 'excluir_rascunho') {
                                                                             loadPanelPopupConfirmaExcRasc.SetText('Carregando...');
                                                                             loadPanelPopupConfirmaExcRasc.Show();
                                                                             s.GetRowValues(e.visibleIndex, 'Id;CpfCnpjFormatado', SalvarIdRascunho);
                                                                             popupConfirmaExcluirRascunho.Show();
                                                                         }
                                                                     }" />
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Razão Social" FieldName="RazaoSocial" ShowInCustomizationForm="True" VisibleIndex="8">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="CNPJ" FieldName="CpfCnpjFormatado" ShowInCustomizationForm="True" VisibleIndex="11" Width="110px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataComboBoxColumn Caption="Estágio" Visible="false" ShowInCustomizationForm="True" VisibleIndex="15" FieldName="Status" Width="115px">
                                        <PropertiesComboBox>
                                            <Items>
                                                <dx:ListEditItem Text="Salvo como rascunho" Value="6" />
                                            </Items>
                                        </PropertiesComboBox>
                                    </dx:GridViewDataComboBoxColumn>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="25">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Consulta" FieldName="Consulta.NumeroConsulta" ShowInCustomizationForm="True" VisibleIndex="7" Width="60px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="6" Width="50px">
                                        <CustomButtons>
                                            <dx:GridViewCommandColumnCustomButton ID="utilizar_rascunho" Text="Utilizar">
                                            </dx:GridViewCommandColumnCustomButton>
                                        </CustomButtons>
                                        <HeaderStyle Font-Size="Medium" />
                                        <CellStyle Font-Size="Medium">
                                        </CellStyle>
                                        <FooterCellStyle Font-Size="Medium">
                                        </FooterCellStyle>
                                    </dx:GridViewCommandColumn>
                                    <dx:GridViewDataTextColumn Caption="Serviço" ShowInCustomizationForm="True" VisibleIndex="24" Width="90px" FieldName="TipoServicoTexto">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewCommandColumn Caption="#" ShowInCustomizationForm="True" VisibleIndex="26" Width="45px">
                                        <CustomButtons>
                                            <dx:GridViewCommandColumnCustomButton ID="excluir_rascunho" Text="Excluir">
                                            </dx:GridViewCommandColumnCustomButton>
                                        </CustomButtons>
                                    </dx:GridViewCommandColumn>
                                </Columns>
                                <SettingsBehavior ColumnResizeMode="NextColumn" />
                                <Settings ShowTitlePanel="True" />
                                <SettingsText Title="Boletins salvos como rascunho" />
                                <SettingsLoadingPanel Mode="ShowAsPopup" Text="Carregando..." />
                            </dx:ASPxGridView>
                            <asp:ObjectDataSource ID="odsBoletinsSalvosComoRascunho" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcBoletimInformacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaBoletinsSalvosComoRascunhoPorIdPessoaCadastro" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcBoletimInformacaoBLL" UpdateMethod="Update" OnSelecting="odsBoletinsSalvosComoRascunho_Selecting">
                                <SelectParameters>
                                    <asp:Parameter Name="idPessoa" Type="Int32"></asp:Parameter>
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div align="right">
                                <dx:ASPxButton ID="ASPxButton1" runat="server" Text="Preencher novo BICIM" Height="30px" AutoPostBack="false" Theme="MetropolisBlue" Width="230px">
                                    <ClientSideEvents Click="function(s, e) { location.href = 'PracaEmpreendedor.aspx'; }" />
                                    <Image IconID="actions_insert_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
                <table>
                    <tr>
                        <td>
                            <dx:ASPxImage ID="ASPxImage1" runat="server" ShowLoadingImage="true" ToolTip="Dúvidas? Entre em contato com a praça do empreendedor">
                                <EmptyImage IconID="support_index_16x16">
                                </EmptyImage>
                            </dx:ASPxImage>
                        </td>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Dúvidas? Entre em contato com a praça do empreendedor" ForeColor="#3366FF"></dx:ASPxLabel>
                        </td>
                    </tr>
                </table>
                <dx:ASPxLoadingPanel ID="loadPanelAbrirRascunho" ClientInstanceName="loadPanelAbrirRascunho" Text="Abrindo rascunho, por favor aguarde..." Modal="true" runat="server" Theme="MetropolisBlue"></dx:ASPxLoadingPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupConfirmaExcluirRascunho" ClientInstanceName="popupConfirmaExcluirRascunho" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="true" runat="server" HeaderText="Exclusão de rascunho" Theme="MetropolisBlue" Width="550px">
        <ContentStyle>
            <Paddings PaddingTop="0px" />
        </ContentStyle>
        <HeaderStyle>
            <Paddings PaddingBottom="0px" PaddingTop="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl>
                <table style="width: 100%">
                    <tr>
                        <td colspan="2">
                            <div align="center">
                                <dx:ASPxLabel ID="lblDesejaExcluirRascunho" Theme="MetropolisBlue" ClientInstanceName="lblDesejaExcluirRascunho" runat="server" Text="Deseja realmente excluir o rascunho de boletim para {0}?" Font-Bold="True" Font-Size="Medium"></dx:ASPxLabel>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="btConfirmaExcRascunho" Theme="MetropolisBlue" ClientInstanceName="btConfirmaExcRascunho" AutoPostBack="false" runat="server" Text="Confirmar" Height="30px" Width="100px">
                                    <ClientSideEvents Click="function(s, e) {
                                                             loadPanelPopupConfirmaExcRasc.SetText('Excluindo rascunho, por favor aguarde...');
                                                             loadPanelPopupConfirmaExcRasc.Show();
                                                             callbackExcluirRascunho.PerformCallback(hfRascunho.Get('id'));
                                                         }" />
                                    <Image IconID="actions_apply_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="ASPxButton4" runat="server" Theme="MetropolisBlue" Text="Cancelar" AutoPostBack="false" Height="30px" Width="100px">
                                    <ClientSideEvents Click="function(s, e) {popupConfirmaExcluirRascunho.Hide();}" />
                                    <Image IconID="actions_cancel_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
                <dx:ASPxCallback ID="callbackExcluirRascunho" ClientInstanceName="callbackExcluirRascunho" runat="server" OnCallback="callbackExcluirRascunho_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
                                                            var results = e.result.split(';');
                                                            if (results[0] != 'erro_BICIM')
                                                                lblQntBicinsSalvosCmRascunho.SetText(results[0]);
                                                            gridBOletinsSalvosCmRascunho.Refresh();
                                                            popupConfirmaExcluirRascunho.Hide();
                                                            loadPanelPopupConfirmaExcRasc.Hide();
                                                            MostrarAvisoPopup(results[1]);
                                                        }" />
                </dx:ASPxCallback>
                <dx:ASPxHiddenField ID="hfRascunho" ClientInstanceName="hfRascunho" runat="server"></dx:ASPxHiddenField>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxLoadingPanel ID="loadPanelPopupConfirmaExcRasc" Theme="MetropolisBlue" ClientInstanceName="loadPanelPopupConfirmaExcRasc" Modal="true" Text="Carregando..." runat="server"></dx:ASPxLoadingPanel>
    <dx:ASPxPopupControl ID="pupAviso" ClientInstanceName="pupAviso" Modal="True" runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        Theme="MetropolisBlue" HeaderText="" OnInit="pupAviso_Init">
        <ClientSideEvents Init="OnInitPopupVisualizar" PopUp="function(s, e) { pupAviso.UpdatePosition(); }" />
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl6" runat="server">
                <dx:ASPxBinaryImage ID="bimConteudo" ClientInstanceName="bimConteudo" runat="server" ShowLoadingImage="True" Height="600px" Width="1200px"></dx:ASPxBinaryImage>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupDeletarBicim" ClientInstanceName="popupDeletarBicim" Theme="MetropolisBlue" HeaderText="Deletar BICIM" Modal="true" Width="350px" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server">
        <ClientSideEvents PopUp="function(s, e) { EsconderFLoadingPanel(); }" />
        <HeaderStyle>
            <Paddings PaddingBottom="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl>
                <table style="width: 100%">
                    <tr>
                        <td colspan="2">
                            <div align="center">
                                <dx:ASPxLabel ID="ASPxLabel16" Theme="MetropolisBlue" Font-Size="Medium" Font-Bold="true" runat="server" Text="Deseja realmente deletar este BICIM?"></dx:ASPxLabel>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="ASPxButton3" Theme="MetropolisBlue" runat="server" Text="Sim" AutoPostBack="false" Width="100px" ImageSpacing="5px">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 MostrarFLoadingPanel();
                                                                 callbackDeletarBicim.PerformCallback(hfIdDeletarBicim.Get('idBoletim'));
                                                             }" />
                                    <Image IconID="actions_apply_16x16office2013">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="ASPxButton5" Theme="MetropolisBlue" runat="server" Text="Não" AutoPostBack="false" Width="100px" ImageSpacing="5px">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 popupDeletarBicim.Hide();
                                                             }" />
                                    <Image IconID="actions_cancel_16x16office2013">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
                <dx:ASPxCallback ID="callbackDeletarBicim" ClientInstanceName="callbackDeletarBicim" runat="server" OnCallback="callbackDeletarBicim_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
                                                            gvConsultas.Refresh();
                                                            popupDeletarBicim.Hide();
                                                            EsconderFLoadingPanel();
                                                            var params = e.result.split(';');
                                                            ApresentarMensagemPopup(params[1], 'Sucesso', 400, params[0]);
                                                        }" />
                </dx:ASPxCallback>
                <dx:ASPxHiddenField ID="hfIdDeletarBicim" ClientInstanceName="hfIdDeletarBicim" runat="server"></dx:ASPxHiddenField>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
</asp:Content>
