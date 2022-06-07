<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCPracaEmpCNAEs.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControls.UCPracaEmpCNAEs" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register TagPrefix="cc1" Namespace="FEESC.Componentes" Assembly="FEESC.Componentes" %>


<dx:ASPxRoundPanel ID="ASPxRoundPanel1" ClientInstanceName="rpCnaes" ClientVisible="false" runat="server" Width="98%" HeaderText="Atividades Econômicas (CNAEs)" Theme="MetropolisBlue">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvCnaes" DataSourceID="fdsCnaeBCIM" ClientInstanceName="gvCnaes" runat="server" AutoGenerateColumns="False" EnableTheming="True" Theme="MetropolisBlue" Width="100%" OnCustomCallback="gvCnaes_CustomCallback">
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="ID" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="CODIGO" Caption="Código" ShowInCustomizationForm="True" VisibleIndex="1" Width="70px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="DESCRICAO" Caption="Descrição" ShowInCustomizationForm="True" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn FieldName="PRINCIPAL" Caption="Principal" ShowInCustomizationForm="True" VisibleIndex="3" Width="55px">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" UseDisplayImages="False" ValueType="System.Int32">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataCheckColumn FieldName="CNAE_SOMENTE_ESCRITORIO" Caption="Somente escritório" Width="110px"
                        ShowInCustomizationForm="True" VisibleIndex="4">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" DisplayTextGrayed="Não informado" UseDisplayImages="False" ValueType="System.Int32">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataCheckColumn FieldName="EXECUTA_ATIVIDADE_LOCAL" Caption="Realiza no cliente" Width="100px"
                        ShowInCustomizationForm="True" VisibleIndex="5">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" DisplayTextGrayed="Não informado" UseDisplayImages="False" ValueType="System.Int32">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="ATIVIDADE_AUXILIAR" Caption="Atividade auxiliar"
                        ShowInCustomizationForm="True" VisibleIndex="5" Width="100px">
                        <PropertiesTextEdit NullDisplayText="Não informado"/>
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsBehavior ColumnResizeMode="NextColumn" AllowSort="False" />
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <Settings ShowTitlePanel="True" />
                <SettingsText Title="Atividades Econômicas" />
            </dx:ASPxGridView>
            <cc1:FSqlDataSource ID="fdsCnaeBCIM" runat="server" />
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>