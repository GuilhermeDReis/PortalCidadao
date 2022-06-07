<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadUsuarioGrupoUsuario.aspx.cs" Inherits="FEESC.Web.App.Pages.Administrativo.CadUsuarioGrupoUsuario" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <script type="text/javascript">
        function SalvarId(id) {
            hfId.Set('idUsuario', id);
            cbPanelPermissoesUsuario.PerformCallback(id);
        }

        function AdicionarGrupo(id) {
            hfId.Set('idGrupo', id);
            cbPanelPermissoesUsuario.PerformCallback('Adicionar;' + id);
        }
        function RemoverGrupo(id) {
            hfId.Set('IdUsuarioGrupo', id);
            cbPanelPermissoesUsuario.PerformCallback('Remover;' + id);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">

    <div>


        <dx:ASPxGridView ID="ASPxGridView1" runat="server" DataSourceID="odsGridUsuarios" AutoGenerateColumns="False" KeyFieldName="Id">
            <ClientSideEvents SelectionChanged="function(s, e) {  s.GetRowValues(e.visibleIndex, 'Id', SalvarId); } " />
            <Settings ShowFilterRow="True" />
            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
            <SettingsCommandButton>
                <SelectButton ButtonType="Button" Text="Selecionar">
                </SelectButton>
            </SettingsCommandButton>
            <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
            <Columns>
                <dx:GridViewCommandColumn SelectAllCheckboxMode="Page" ShowSelectCheckbox="True" VisibleIndex="0">
                </dx:GridViewCommandColumn>
                <dx:GridViewDataComboBoxColumn Caption="Usuário Siatu" FieldName="IdUsuarioSiatu" VisibleIndex="9" Width="250px" Visible="False">
                    <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                    <CellStyle ForeColor="#555555">
                    </CellStyle>
                    <EditFormSettings Visible="true" />
                    <PropertiesComboBox DataSourceID="odsUsuarioSiatu" TextField="Nome" ValueField="Id" ValueType="System.Int32">
                        <ValidationSettings Display="Dynamic">
                            <RequiredField IsRequired="True" />
                        </ValidationSettings>
                    </PropertiesComboBox>
                </dx:GridViewDataComboBoxColumn>

                <dx:GridViewDataTextColumn FieldName="Senha" VisibleIndex="2" Caption="Senha" Visible="false"></dx:GridViewDataTextColumn>

                <dx:GridViewDataTextColumn FieldName="Login" VisibleIndex="4" Visible="False">
                    <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                    <CellStyle ForeColor="#555555">
                    </CellStyle>
                </dx:GridViewDataTextColumn>

                <dx:GridViewDataTextColumn FieldName="Nome" VisibleIndex="6">
                    <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                    <CellStyle ForeColor="#555555">
                    </CellStyle>
                    <PropertiesTextEdit>
                        <ValidationSettings Display="Dynamic">
                        </ValidationSettings>
                    </PropertiesTextEdit>
                    <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                    <CellStyle ForeColor="#555555">
                    </CellStyle>
                </dx:GridViewDataTextColumn>

                <dx:GridViewDataTextColumn FieldName="Email" VisibleIndex="8" Visible="False">
                    <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                    <PropertiesTextEdit>
                        <ValidationSettings Display="Dynamic">
                            <RequiredField IsRequired="True" />
                        </ValidationSettings>
                    </PropertiesTextEdit>
                </dx:GridViewDataTextColumn>

                <dx:GridViewDataDateColumn Caption="Data Último Login" FieldName="DataUltimoLogin" VisibleIndex="10" Visible="False">
                    <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                    <CellStyle ForeColor="#555555">
                    </CellStyle>
                    <EditFormSettings Visible="False" />
                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy"></PropertiesDateEdit>
                    <CellStyle HorizontalAlign="Right">
                    </CellStyle>
                </dx:GridViewDataDateColumn>

                <dx:GridViewDataDateColumn Caption="Hora Último Login" UnboundType="String" FieldName="DataUltimoLogin" VisibleIndex="11" Visible="False">
                    <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                    <CellStyle ForeColor="#555555">
                    </CellStyle>
                    <EditFormSettings Visible="False" />
                    <PropertiesDateEdit DisplayFormatString="0:HH:mm"></PropertiesDateEdit>
                    <CellStyle HorizontalAlign="Right">
                    </CellStyle>
                </dx:GridViewDataDateColumn>

                <dx:GridViewDataComboBoxColumn Caption="Ativo" FieldName="Ativo" VisibleIndex="12">
                    <PropertiesComboBox ValueType="System.Boolean">
                        <Items>
                            <dx:ListEditItem Selected="True" Text="Sim" Value="True" />
                            <dx:ListEditItem Text="Não" Value="False" />
                        </Items>
                        <ValidationSettings>
                            <RequiredField IsRequired="True" />
                        </ValidationSettings>
                    </PropertiesComboBox>
                    <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                    <CellStyle ForeColor="#555555">
                    </CellStyle>

                </dx:GridViewDataComboBoxColumn>

                <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="3">
                </dx:GridViewDataTextColumn>




            </Columns>


        </dx:ASPxGridView>
        <asp:ObjectDataSource ID="odsGridUsuarios" runat="server" SelectMethod="RetornaUsuarios" TypeName="FEESC.Model.BLL.Siatu.UsuarioBLL" OldValuesParameterFormatString="original_{0}" DataObjectTypeName="FEESC.Model.CDL.Siatu.UsuarioCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    </div>

    <br />
    <hr>


    <div>

        <dx:ASPxCallbackPanel ID="cbPanelPermissoesUsuario" ClientInstanceName="cbPanelPermissoesUsuario" runat="server" OnCallback="cbPanelPermissoesUsuario_Callback">
            <PanelCollection>
                <dx:PanelContent>
                    <dx:ASPxLabel ID="labelUsuarioAtual" runat="server" Text="Nome do Usuario" ClientVisible="false" Font-Bold="True" Font-Size="11pt"></dx:ASPxLabel>
                    <dx:ASPxHiddenField ID="hfId" ClientInstanceName="hfId" runat="server"></dx:ASPxHiddenField>



                    <table>
                        <tr>
                            <td align="left">

                                <dx:ASPxGridView Settings-ShowTitlePanel="true" SettingsText-Title="Todas as permissoes" ID="gridGruposUsuario" ClientVisible="false" runat="server" AutoGenerateColumns="False" Width="200px" OnPageIndexChanged="gridGruposUsuario_PageIndexChanged" KeyFieldName="Id">
                                    <ClientSideEvents SelectionChanged="function(s, e) {  s.GetRowValues(e.visibleIndex, 'Id', AdicionarGrupo); } 
" />
                                    <SettingsPager PageSize="10">
                                    </SettingsPager>

                                    <Settings ShowTitlePanel="True"></Settings>

                                    <SettingsCommandButton>
                                        <SelectButton ButtonType="Button" Text="Adicionar">
                                        </SelectButton>
                                    </SettingsCommandButton>
                                    <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />

                                    <SettingsText Title="Todas as permissoes"></SettingsText>
                                    <Columns>
                                        <dx:GridViewDataTextColumn FieldName="Id" Name="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="2">
                                        </dx:GridViewDataTextColumn>

                                        <dx:GridViewCommandColumn ShowInCustomizationForm="True" ShowSelectButton="True" VisibleIndex="3">
                                        </dx:GridViewCommandColumn>

                                    </Columns>
                                </dx:ASPxGridView>
                            </td>
                            <td align="right">

                                <dx:ASPxGridView Settings-ShowTitlePanel="true" SettingsText-Title="Permissoes atuais do usuario" ID="gridGruposDoUsuario" ClientVisible="false" runat="server" AutoGenerateColumns="False" Width="200px" OnPageSizeChanged="gridGruposDoUsuario_PageSizeChanged" KeyFieldName="IdUsuarioGrupo">
                                    <ClientSideEvents SelectionChanged="function(s, e) {  s.GetRowValues(e.visibleIndex, 'IdUsuarioGrupo', RemoverGrupo); } 
" />
                                    <SettingsPager PageSize="10">
                                    </SettingsPager>

                                    <Settings ShowTitlePanel="True"></Settings>

                                    <SettingsCommandButton>
                                        <SelectButton ButtonType="Button" Text="Remover">
                                        </SelectButton>
                                    </SettingsCommandButton>
                                    <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />

                                    <SettingsText Title="Permissoes atuais do usuario"></SettingsText>
                                    <Columns>
                                        <dx:GridViewDataTextColumn FieldName="IdUsuarioGrupo" Name="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="2">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewCommandColumn ShowInCustomizationForm="True" ShowSelectButton="True" VisibleIndex="3">
                                        </dx:GridViewCommandColumn>
                                    </Columns>
                                </dx:ASPxGridView>
                            </td>
                        </tr>
                    </table>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxCallbackPanel>
    </div>

</asp:Content>
