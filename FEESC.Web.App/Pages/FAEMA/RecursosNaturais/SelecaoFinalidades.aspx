<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" AutoEventWireup="true" CodeBehind="SelecaoFinalidades.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.RecursosNaturais.SelecaoFinalidades" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>





<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        var arrayFinalidades = new Array();

        function finalidadesSelecionadas(valores) {
            if (valores.length == 0) {
                return;
            }
            for (var i = 0; i < valores.length; i++) {
                if (i > arrayFinalidades.length - 1) {
                    var parou = false;
                    for (var j = 0; j < arrayFinalidades.length; j++) {
                        if (arrayFinalidades[j][0] == valores[i][0]) {
                            parou = true;
                            break;
                        }
                    }
                    if (!parou) {
                        arrayFinalidades.push(valores[i]);
                    }
                } else {
                    var parou = false;
                    for (var j = 0; j < arrayFinalidades.length; j++) {
                        if (arrayFinalidades[j][0] == valores[i][0]) {
                            parou = true;
                            break;
                        }
                    }
                    if (!parou) {
                        arrayFinalidades.push(valores[i]);
                    }
                }
            }

            if (arrayFinalidades.length > 0) {
                lstFinalidades.ClearItems();
                for (var i = 0; i < arrayFinalidades.length; i++) {
                    lstFinalidades.AddItem(arrayFinalidades[i][1], arrayFinalidades[i][0]);
                }
                updateHfIds();
            }
        }

        function updateLstFinalidades() {
            if (arrayFinalidades.length > 0) {
                lstFinalidades.ClearItems();
                for (var i = 0; i < arrayFinalidades.length; i++) {
                    lstFinalidades.AddItem(arrayFinalidades[i][1], arrayFinalidades[i][0]);
                }
            }
        }

        function addFinalidades() {
            gdvFinalidades.GetSelectedFieldValues('Id;Descricao', finalidadesSelecionadas);
        }

        function removeFinalidades() {
            var items = lstFinalidades.GetSelectedItems();
            for (i = items.length - 1; i >= 0; i = i - 1) {
                for (var j = 0; j < arrayFinalidades.length; j++) {
                    if (arrayFinalidades[j][0] == items[i].value) {
                        lstFinalidades.RemoveItem(items[i].index);
                        arrayFinalidades.splice(j, 1);
                        break;
                    }
                }
            }
            updateHfIds();
        }

        function updateHfIds() {
            var ids = new Array(arrayFinalidades.length);
            for (var i = 0; i < arrayFinalidades.length; i++) {
                ids[i] = arrayFinalidades[i][0];
            }
            hfIds.Set('idsFinalidades', ids.join(','));
        }

        function CarregaFinalidades() {
            if (arrayFinalidades.length == 0 && lstFinalidades.GetItemCount() > 0) {
                var count = lstFinalidades.GetItemCount();
                for (var i = 0; i < count; i++) {
                    var item = lstFinalidades.GetItem(i);
                    arrayFinalidades.push([item.value, item.text]);
                }
                updateHfIds();
            }
        }
    </script>


    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Seleção das finalidades do processo" Theme="Office2010Silver" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Selecione as finalidades:" Theme="Office2010Silver">
                </dx:ASPxLabel>
                <div style="width: 65%">
                    <dx:ASPxGridView ID="gdvFinalidades" runat="server" AutoGenerateColumns="False" ClientInstanceName="gdvFinalidades" DataSourceID="odsFinalidades" KeyFieldName="Id" Theme="Office2010Silver" Width="100%">
                        <Columns>
                            <dx:GridViewCommandColumn ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="0" Width="5%">
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1" Width="95%">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                        </Columns>
                        <SettingsBehavior AllowSelectByRowClick="True" />
                        <Settings ShowColumnHeaders="False" />
                    </dx:ASPxGridView>
                    <asp:ObjectDataSource ID="odsFinalidades" runat="server" DataObjectTypeName="FEESC.Model.CDL.Faema.GnFinalidadeCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="listaFinalidades" TypeName="FEESC.Model.BLL.Faema.GnFinalidadeBLL" UpdateMethod="Update" OnSelecting="odsFinalidades_Selecting">
                        <SelectParameters>
                            <asp:Parameter Name="IdTipoProcesso" Type="Int32" />
                            <asp:Parameter Name="idClass" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <br />
                    <div style="text-align: center;">
                        <dx:ASPxButton ID="btnAddFinalidades" runat="server" AutoPostBack="False" ClientInstanceName="btnAddFinalidades" Text="Adicionar finalidades selecionadas" Theme="Office2010Silver" UseSubmitBehavior="False">
                            <ClientSideEvents Click="function(s, e){
                                    if (gdvFinalidades.GetSelectedRowCount() == 0){
                                        MostrarAvisoPopup('Selecione ao menos uma finalidade!');
                                    } else {
                                        addFinalidades();
                                    }
                                }" />
                        </dx:ASPxButton>
                    </div>
                </div>
                <br />
                <br />
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Finalidades adicionadas:" Theme="Office2010Silver">
                </dx:ASPxLabel>
                <div style="width: 65%;">
                    <dx:ASPxListBox ID="lstFinalidades" runat="server" ClientInstanceName="lstFinalidades" EnableTheming="True" SelectionMode="CheckColumn" Theme="Office2010Silver" ValueField="Id" ValueType="System.Int32" Width="100%">
                        <ClientSideEvents Init="function(s, e){
                                        CarregaFinalidades();
                                    }" />
                    </dx:ASPxListBox>
                    <br />
                    <div style="text-align: center;">
                        <dx:ASPxButton ID="btnRemoveFinalidades" runat="server" AutoPostBack="False" ClientInstanceName="btnRemoveFinalidades" Text="Remover finalidades selecionadas" Theme="Office2010Silver" UseSubmitBehavior="False">
                            <ClientSideEvents Click="function(s, e){
                                            removeFinalidades();
                                        }" />
                        </dx:ASPxButton>
                    </div>
                    <dx:ASPxHiddenField ID="hfIdsFinalidades" runat="server" SyncWithServer="true" ClientInstanceName="hfIds">
                    </dx:ASPxHiddenField>
                </div>
                <br />
                <hr />
                <div>
                    <dx:ASPxButton ID="btnVoltar" runat="server" ClientInstanceName="btnVoltar" EnableTheming="True" Text="Voltar" Theme="Office2010Silver" OnClick="btnVoltar_Click">
                        <ClientSideEvents Click="function(s, e) {
	lpPadrao.Show();
}" />
                    </dx:ASPxButton>
                    &emsp;&emsp;
                    <dx:ASPxButton ID="btnProximo" runat="server" ClientInstanceName="btnProximo" EnableTheming="True" Text="Próximo" Theme="Office2010Silver" OnClick="btnProximo_Click">
                        <ClientSideEvents Click="function(s, e) {
                            if (lstFinalidades.GetItemCount() == 0){
                                e.processOnServer = false;
                                MostrarAvisoPopup('Selecione ao menos uma finalidade!');
                            } else {
                                updateLstFinalidades();
                                e.processOnServer = true;
	                            lpPadrao.Show();
                            }
}" />
                    </dx:ASPxButton>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>

</asp:Content>

