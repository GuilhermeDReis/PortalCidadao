<%@ Page Language="C#" MasterPageFile="~/Page.Master" Title="Portal Cidadão - Impressão de documentos de arrecadação"
    AutoEventWireup="true" CodeBehind="ImpressaoTaxasFaema.aspx.cs" Inherits="FEESC.Web.App.Pages.Faema.Taxas.ImpressaoTaxas"
    EnableEventValidation="true" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="margin-left: 5px; overflow: auto; max-width: 79%; float: left">
        <dx:ASPxGridView ID="gdvLancamentos" runat="server" AutoGenerateColumns="False" EnableTheming="True" KeyFieldName="Id" Theme="Office2010Silver" Width="100%" DataSourceID="odsLancamentosFAEMA" OnCustomButtonCallback="gdvLancamentos_CustomButtonCallback">
            <SettingsPager NumericButtonCount="15">
                <PageSizeItemSettings Caption="Items por página:" Visible="True">
                </PageSizeItemSettings>
            </SettingsPager>
            <Settings ShowTitlePanel="True" />
            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
            <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
            <SettingsText EmptyDataRow="Nenhuma taxa encontrada" Title="Taxas FAEMA" />
            <Columns>
                <dx:GridViewDataTextColumn Caption="Exercício" FieldName="Exercicio" VisibleIndex="1" Width="60px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Valor" FieldName="ValorLancamento" VisibleIndex="2" Width="120px">
                    <PropertiesTextEdit DisplayFormatString="C">
                    </PropertiesTextEdit>
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Vlr. Atualizado" FieldName="ValorAtualizado" VisibleIndex="3" Width="100px">
                    <PropertiesTextEdit DisplayFormatString="C">
                    </PropertiesTextEdit>
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Tributo" VisibleIndex="5" FieldName="Tributo" Width="150px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Situação/Motivo" FieldName="LancSituacao" VisibleIndex="6" Width="150px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo" VisibleIndex="7" Width="100px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataDateColumn Caption="Data de emissão" FieldName="DataEmissao" VisibleIndex="4" Width="120px">
                </dx:GridViewDataDateColumn>
                <dx:GridViewCommandColumn Caption="Emitir" VisibleIndex="0" Width="80px">
                    <CustomButtons>
                        <dx:GridViewCommandColumnCustomButton ID="emitirDoc" Text="Emitir taxa">
                        </dx:GridViewCommandColumnCustomButton>
                    </CustomButtons>
                </dx:GridViewCommandColumn>
            </Columns>
            <ClientSideEvents EndCallback="function(s, e){
                    if (s.cpImprimirBoleto){
                        window.open('../Siatu/Dividas/DividasBoleto.aspx', '_blank');
                        delete s.cpImprimirBoleto;
                    }
                }" />
        </dx:ASPxGridView>
        <asp:ObjectDataSource ID="odsLancamentosFAEMA" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.LancamentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsLancamentosFAEMA_Selecting" SelectMethod="RetornaLancProcessoFAEMA" TypeName="FEESC.Model.BLL.Siatu.LancamentoBLL" UpdateMethod="Update">
            <SelectParameters>
                <asp:Parameter Name="idPessoa" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
    </div>
</asp:Content>
