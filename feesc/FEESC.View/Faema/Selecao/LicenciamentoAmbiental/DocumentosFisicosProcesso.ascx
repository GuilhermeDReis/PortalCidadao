<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DocumentosFisicosProcesso.ascx.cs" Inherits="FEESC.View.Faema.Selecao.LicenciamentoAmbiental.DocumentosFisicosProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>





<dx:ASPxGridView ID="gdvDocsFisicos" runat="server" AutoGenerateColumns="False" ClientInstanceName="gdvDocsFisicos" DataSourceID="odsDocumentosFisicosProcesso" EnableTheming="True" KeyFieldName="Id" Theme="Office2010Blue" Width="100%" OnCustomUnboundColumnData="gdvDocsFisicos_CustomUnboundColumnData" OnCustomCallback="gdvDocsFisicos_CustomCallback">
    <Columns>
        <dx:GridViewDataTextColumn FieldName="DescricaoDocumento" VisibleIndex="1" Width="65%" Caption="Documento">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataDateColumn FieldName="DataRecebimento" VisibleIndex="2" Width="25%" Caption="Data de recebimento">
            <PropertiesDateEdit NullDisplayText="Aguardando recebimento" DisplayFormatString="" EditFormat="DateTime">
            </PropertiesDateEdit>
        </dx:GridViewDataDateColumn>
        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Deferido" FieldName="DocDeferido" UnboundType="String" VisibleIndex="3" Width="5%">
            <PropertiesTextEdit NullDisplayText="n/a">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Requerido" VisibleIndex="4" Width="5%">
            <PropertiesTextEdit>
                <Style HorizontalAlign="Center" VerticalAlign="Middle">
                </Style>
            </PropertiesTextEdit>
            <DataItemTemplate>
                <dx:ASPxButton ID="btnNaoRequerido" runat="server" AutoPostBack="false" OnInit="btnNaoRequerido_Init" Text="N/R" Theme="Office2010Blue" UseSubmitBehavior="false">
                </dx:ASPxButton>
            </DataItemTemplate>
        </dx:GridViewDataTextColumn>
    </Columns>
    <SettingsPager Visible="False">
    </SettingsPager>
    <SettingsText EmptyDataRow="Não há necessidade de entrega de documentação física" />
</dx:ASPxGridView>
<asp:ObjectDataSource ID="odsDocumentosFisicosProcesso" runat="server" DataObjectTypeName="FEESC.Model.CDL.Faema.GnDocProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsDocumentosFisicosProcesso_Selecting" SelectMethod="GetDocumentoFisicoByProcesso" TypeName="FEESC.Model.BLL.Faema.GnDocProcessoBLL" UpdateMethod="Update">
    <SelectParameters>
        <asp:Parameter Name="idGnProcesso" Type="Int32" />
    </SelectParameters>
</asp:ObjectDataSource>
<dx:ASPxHiddenField ID="hfIdGnProcesso" runat="server" SyncWithServer="true" ClientInstanceName="hfIdGnProcesso">
</dx:ASPxHiddenField>


