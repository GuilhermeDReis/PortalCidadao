<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="VisualizarSocios.ascx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim.VisualizarSocios" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="850px" Font-Size="X-Large" Theme="MetropolisBlue" HeaderText="Sócios">
    <ContentPaddings Padding="5px" />
    <HeaderStyle>
        <Paddings PaddingBottom="0px" PaddingLeft="5px" PaddingRight="5px" PaddingTop="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gridSocios" runat="server" AutoGenerateColumns="False" EnableTheming="True" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%">
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfFormatado" ReadOnly="True" ShowInCustomizationForm="True" VisibleIndex="2" Width="120px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Part." FieldName="Participacao" ShowInCustomizationForm="True" VisibleIndex="18" Width="45px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn Caption="Sócio adm." FieldName="SocioAdministrador" ShowInCustomizationForm="True" VisibleIndex="19" Width="90px">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="Email" ShowInCustomizationForm="True" VisibleIndex="17">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn Caption="Apenas adm." FieldName="ApenasAdministrador" ShowInCustomizationForm="True" VisibleIndex="21" Width="100px">
                    </dx:GridViewDataCheckColumn>
                </Columns>
                <SettingsBehavior ColumnResizeMode="NextColumn" />
                <Settings ShowTitlePanel="True" />
                <SettingsText Title="Sócios" />
            </dx:ASPxGridView>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
