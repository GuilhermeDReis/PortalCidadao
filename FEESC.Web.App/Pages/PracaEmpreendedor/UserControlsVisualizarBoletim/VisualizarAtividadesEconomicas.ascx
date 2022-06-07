<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="VisualizarAtividadesEconomicas.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim.VisualizarAtividadesEconomicas" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register TagPrefix="cc1" Namespace="FEESC.Componentes" Assembly="FEESC.Componentes" %>

<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="850px" Theme="MetropolisBlue" HeaderText="Atividades econômicas (CNAE's)">
    <ContentPaddings Padding="5px" />
    <HeaderStyle>
        <Paddings PaddingBottom="0px" PaddingLeft="5px" PaddingRight="5px" PaddingTop="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gridAtividadesEconomicas" DataSourceID="fdsCnaeBCIM" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" KeyFieldName="Id">
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="ID" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="CODIGO" Caption="Código" ShowInCustomizationForm="True" VisibleIndex="1" Width="70px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="DESCRICAO" Caption="Descrição" ShowInCustomizationForm="True" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn FieldName="PRINCIPAL" Caption="Principal" ShowInCustomizationForm="True" VisibleIndex="3" Width="70px">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" UseDisplayImages="False" ValueType="System.Int32">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataCheckColumn FieldName="CNAE_SOMENTE_ESCRITORIO" Caption="Somente escritório"
                        ShowInCustomizationForm="True" VisibleIndex="4" Width="110px">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" DisplayTextGrayed="Não informado" UseDisplayImages="False" ValueType="System.Int32">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataCheckColumn FieldName="EXECUTA_ATIVIDADE_LOCAL" Caption="Realiza no cliente"
                        ShowInCustomizationForm="True" VisibleIndex="5" Width="100px">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" DisplayTextGrayed="Não informado" UseDisplayImages="False" ValueType="System.Int32">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="ATIVIDADE_AUXILIAR" Caption="Atividade auxiliar" ShowInCustomizationForm="True" VisibleIndex="5" Width="100px">
                        <PropertiesTextEdit NullDisplayText="Não informado"/>
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsBehavior ColumnResizeMode="NextColumn" />
                <Settings ShowTitlePanel="True" />
                <SettingsText Title="CNAE's" />
            </dx:ASPxGridView>
            <cc1:FSqlDataSource ID="fdsCnaeBCIM" runat="server" />
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
