<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="LiberacaoConsultaBicim.aspx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.LiberacaoConsultaBicim" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Src="~/Pages/PracaEmpreendedor/UserControls/LiberarNovaConsulta.ascx" TagPrefix="uc1" TagName="UCLiberarNovaConsulta" %>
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

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Consultas para BICIM" Theme="MetropolisBlue" Width="800px">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxButton ID="btLiberarNovaConsulta" runat="server" Text="Liberar uma nova consulta" AutoPostBack="False" Height="30px" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {popupLiberarConsulta.Show();}" />
                    <Image IconID="actions_add_16x16">
                    </Image>
                </dx:ASPxButton>
                <br />
                <br />
                <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" ShowCollapseButton="false" Width="100%" HeaderText="Filtro" Theme="MetropolisBlue">
                    <PanelCollection>
                        <dx:PanelContent>
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Número da consulta" Theme="MetropolisBlue"></dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="tbxNumConsulta" runat="server" Width="100px" Theme="MetropolisBlue"></dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Data de liberação de" Theme="MetropolisBlue"></dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxDateEdit ID="dateEditMinima" ClientInstanceName="dateEditMinima" runat="server" UseMaskBehavior="true" Theme="MetropolisBlue" Width="100px">
                                            <ClientSideEvents Init="function(s, e) {
                                                                        if (!s.GetDate()) {
                                                                            s.SetDate(new Date());
                                                                        }
                                                                    }" DateChanged="function(s, e) {
                                                                               if (s.GetDate().valueOf() > dateEditMaxima.GetDate().valueOf()) {
                                                                                   dateEditMaxima.SetDate(s.GetDate());
                                                                               }

                                                                               dateEditMaxima.SetMinDate(s.GetDate());
                                                                           }" />
                                        </dx:ASPxDateEdit>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="até"></dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxDateEdit ID="dateEditMaxima" ClientInstanceName="dateEditMaxima" runat="server" UseMaskBehavior="true" Theme="MetropolisBlue" Width="100px">
                                            <ClientSideEvents Init="function(s, e) {
                                                                        if (!s.GetDate()) {
                                                                            var someDate = new Date();
                                                                            var numberOfDaysToAdd = 5;
                                                                            someDate.setDate(someDate.getDate() + numberOfDaysToAdd)
                                                                            s.SetDate(someDate);
                                                                            s.SetMinDate(new Date());
                                                                        }
                                                                    }" />
                                        </dx:ASPxDateEdit>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxButton ID="btFiltrar" runat="server" Text="Filtrar" AutoPostBack="false" Theme="MetropolisBlue">
                                            <ClientSideEvents Click="function (s, e) {
                                                                         gridConsultas.Refresh();
                                                                     }" />
                                            <Image IconID="find_find_16x16gray">
                                            </Image>
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
                <br />
                <dx:ASPxGridView ID="gridConsultas" ClientInstanceName="gridConsultas" runat="server" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" DataSourceID="odsConsultasLiberadas" OnCustomUnboundColumnData="gridConsultas_CustomUnboundColumnData">
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Motivo" ShowInCustomizationForm="True" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data da liberação" FieldName="DataLiberacao" ShowInCustomizationForm="True" VisibleIndex="2" Width="105px">
                            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn FieldName="IdArquivo" ShowInCustomizationForm="True" Visible="False" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Núm. da consulta" FieldName="Consulta.NumeroConsulta" ShowInCustomizationForm="True" VisibleIndex="0" Width="110px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Usúario de liberação" FieldName="USUARIO_LIBERACAO" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="3" Width="180px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="IdPessoaCadastro" ShowInCustomizationForm="True" Visible="False" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsBehavior ColumnResizeMode="NextColumn" />
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Consultas liberadas para BICIM" />
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsConsultasLiberadas" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcConsultaLiberadaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaConsultasLiberadasPorDataEmissaoNumeroConsulta" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcConsultaLiberadaBLL" UpdateMethod="Update" OnSelecting="odsConsultasLiberadas_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="dataMinima" Type="DateTime" />
                        <asp:Parameter Name="dataMaxima" Type="DateTime"></asp:Parameter>
                        <asp:Parameter Name="numeroConsulta" Type="String"></asp:Parameter>
                    </SelectParameters>
                </asp:ObjectDataSource>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <uc1:UCLiberarNovaConsulta runat="server" ID="UCLiberarNovaConsulta" />
    <dx:ASPxPopupControl ID="pupAviso" ClientInstanceName="pupAviso" Modal="True" runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        Theme="MetropolisBlue" OnInit="pupAviso_Init" HeaderText="">
        <ClientSideEvents Init="OnInitPopupVisualizar" PopUp="function(s, e) { pupAviso.UpdatePosition(); }" />
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl6" runat="server">
                <dx:ASPxBinaryImage ID="bimConteudo" ClientInstanceName="bimConteudo" runat="server" ShowLoadingImage="True" Height="600px" Width="1200px"></dx:ASPxBinaryImage>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
</asp:Content>
