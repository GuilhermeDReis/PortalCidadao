<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCAtividadesEconomicas.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls.UCAtividadesEconomicas" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="800px" HeaderText="CNAE's" Theme="MetropolisBlue">
    <HeaderStyle Font-Size="X-Large" />
    <PanelCollection>
        <dx:PanelContent>
            <dx:ASPxGridView ID="gvCnaes" ClientInstanceName="gvCnaes" runat="server" AutoGenerateColumns="False" EnableTheming="True" Theme="MetropolisBlue" Width="100%">
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="1">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="0" Width="80px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn FieldName="Ativo" VisibleIndex="2" Visible="false">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="3" Visible="false">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsBehavior ColumnResizeMode="NextColumn" AllowSort="False" />
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <Settings ShowTitlePanel="True" />
                <SettingsText Title="Atividades Econômicas" />
            </dx:ASPxGridView>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
