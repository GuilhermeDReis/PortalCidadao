<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadGrupoUsuarios.aspx.cs" Inherits="FEESC.Web.App.Pages.Administrativo.CadGrupoUsuarios" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <dx:ASPxGridView ID="gridGrupoUsuarios" ClientInstanceName="gridGrupoUsuarios" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="80%" Theme="MetropolisBlue" DataSourceID="odsGridGrupoUsuarios" EnableTheming="True">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Grupos" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn FieldName="Id" Caption="Id" VisibleIndex="1" Width="50px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="false" />
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Nome" Caption="Nome" VisibleIndex="2">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
        </Columns>
    </dx:ASPxGridView>

    <%--### Outros Componentes--%>

    <asp:ObjectDataSource ID="odsGridGrupoUsuarios" runat="server" DataObjectTypeName="FEESC.Framework.CDL.SisGrupoUsuarioCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Framework.BLL.SisGrupoUsuarioBLL" UpdateMethod="Update"></asp:ObjectDataSource>

</asp:Content>
