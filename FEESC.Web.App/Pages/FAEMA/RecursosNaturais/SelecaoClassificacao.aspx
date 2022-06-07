<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" AutoEventWireup="true" CodeBehind="SelecaoClassificacao.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.RecursosNaturais.SelecaoClassificacao" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" %>







<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" Theme="Office2010Silver" HeaderText="Seleção da classificação/certidão">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <div>
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Selecione a classficação/certidão:" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                </div>
                <div>

                    <dx:ASPxGridView ID="gdvClassificacao" runat="server" AutoGenerateColumns="False" ClientInstanceName="gdvClassificacao" DataSourceID="odsClassificacoes" EnableTheming="True" KeyFieldName="Id" Theme="Office2010Silver" Width="60%" OnDataBound="gdvClassificacao_DataBound">
                        <ClientSideEvents SelectionChanged="function(s, e) {
	if (e.isSelected){
		cbpArea.PerformCallback(s.GetRowKey(e.visibleIndex));
	}
}" />
                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="7" Width="95%">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="8">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="6" Width="5%">
                            </dx:GridViewCommandColumn>
                        </Columns>
                        <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
                        <Settings ShowColumnHeaders="False" />
                    </dx:ASPxGridView>
                    <asp:ObjectDataSource ID="odsClassificacoes" runat="server" DataObjectTypeName="FEESC.Model.CDL.Faema.GnClassificacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="listaClassificacaoesZonaTipoProcesso" TypeName="FEESC.Model.BLL.Faema.GnClassificacaoBLL" UpdateMethod="Update" OnSelecting="odsClassificacoes_Selecting">
                        <SelectParameters>
                            <asp:Parameter Name="zona" Type="Int32" />
                            <asp:Parameter Name="idTipoProcesso" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <br />
                    <hr />
                    <div>
                        <dx:ASPxButton ID="btnVoltar" runat="server" ClientInstanceName="btnVoltar" Text="Voltar" Theme="Office2010Silver" OnClick="btnVoltar_Click">
                            <ClientSideEvents Click="function(s, e) {
	lpPadrao.Show();
}" />
                        </dx:ASPxButton>
                        &emsp;&emsp;
                        <dx:ASPxButton ID="btnProximo" runat="server" ClientInstanceName="btnProximo" Text="Próximo" Theme="Office2010Silver" OnClick="btnProximo_Click">
                            <ClientSideEvents Click="function(s, e) {
	if (gdvClassificacao.GetSelectedRowCount() == 0){
		e.processOnServer = false;
		MostrarAvisoPopup('Selecione uma classificação!');
	} else {
        e.processOnServer = true;
		lpPadrao.Show();
	}
}" />
                        </dx:ASPxButton>
                    </div>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
</asp:Content>
