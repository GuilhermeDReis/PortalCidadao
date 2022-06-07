<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="OcorrenciasProcesso.ascx.cs" Inherits="FEESC.View.Faema.OcorrenciasProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<dx:ASPxGridView ID="__gdvOcorrencias" runat="server" AutoGenerateColumns="False" DataSourceID="__odsOcorrenciasProcesso" EnableTheming="True" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%" OnCustomUnboundColumnData="__gdvOcorrencias_CustomUnboundColumnData" ClientInstanceName="__gdvOcorrencias">
    <SettingsPager>
        <Summary AllPagesText="Págs: {0} - {1} ({2} itens)" Text="Pág. {0} de {1} ({2} itens)" />
        <PageSizeItemSettings AllItemText="Tudo" Caption="Quantidade de itens:" Visible="True">
        </PageSizeItemSettings>
    </SettingsPager>
    <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
    <StylesPager>
        <PageSizeItem Width="30px">
        </PageSizeItem>
    </StylesPager>
    <Columns>
        <dx:GridViewDataTextColumn Caption="Status fiscalização" FieldName="FiscStatusFicalizacao.Descricao"
            VisibleIndex="1">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Requerente/Analista" FieldName="USUARIO" UnboundType="String" VisibleIndex="2" Width="25%">
            <PropertiesTextEdit NullDisplayText="Sistema">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Data/hora" FieldName="DataHoraInicio"
            VisibleIndex="3" Width="17%">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Detalhes" FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="4" Width="10%">
            <DataItemTemplate>
                <dx:ASPxHyperLink ID="lnkVerDetalhes" runat="server" Text="Ver detalhes" Theme="MetropolisBlue" Cursor="pointer" OnInit="lnkVerDetalhes_Init">
                </dx:ASPxHyperLink>
            </DataItemTemplate>
            <CellStyle HorizontalAlign="Center">
            </CellStyle>
        </dx:GridViewDataTextColumn>
    </Columns>
    <Styles>
        <Header Font-Bold="True">
        </Header>
        <AlternatingRow BackColor="#F3F3F3">
        </AlternatingRow>
    </Styles>
</dx:ASPxGridView>
<asp:ObjectDataSource ID="__odsOcorrenciasProcesso" runat="server" OnSelecting="__odsOcorrenciasProcesso_Selecting" DataObjectTypeName="FEESC.Model.CDL.Faema.GnOcorrenciaProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="listaOcorrenciasProcesso" TypeName="FEESC.Model.BLL.Faema.GnOcorrenciaProcessoBLL" UpdateMethod="Update">
    <SelectParameters>
        <asp:Parameter Name="processo" Type="Object" />
    </SelectParameters>
</asp:ObjectDataSource>
<dx:ASPxPopupControl ID="__ppcDetalhesOcorrencia" ClientInstanceName="__ppcDetalhesOcorrencia" runat="server" AllowDragging="True" AllowResize="True" HeaderText="Detalhes" MaxHeight="400px" OnWindowCallback="__ppcDetalhesOcorrencia_WindowCallback" ScrollBars="Auto" Theme="MetropolisBlue" Width="300px" PopupHorizontalAlign="OutsideLeft" PopupHorizontalOffset="-8" PopupVerticalOffset="-5">
</dx:ASPxPopupControl>


