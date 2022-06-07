<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadUsuariosVisa.aspx.cs" Inherits="FEESC.Web.App.Pages.Administrativo.CadUsuariosVisa" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <%--gridUsuarios--%>
    <dx:ASPxGridView ID="gridUsuarios" ClientInstanceName="gridUsuarios" KeyFieldName="Id" runat="server"
        AutoGenerateColumns="False" Width="80%" Theme="MetropolisBlue" EnableRowsCache="False" DataSourceID="odsGridUsuarios"
        OnRowUpdating="gridUsuarios_RowUpdating" OnRowDeleting="gridUsuarios_RowDeleting" OnRowInserting="gridUsuarios_RowInserting" OnInitNewRow="gridUsuarios_InitNewRow" OnStartRowEditing="gridUsuarios_StartRowEditing">
        <ClientSideEvents CustomButtonClick="function(s, e) {
                                                if (e.buttonID == 'alterarSenha') {
	                                                hfIdUsuario.Set('index', e.visibleIndex);
	                                                popupAlterarSenha.Show();
                                                    e.processOnServer = false;
                                                } else {
                                                    e.processOnServer = true;
                                                }	
                                    }" /> 
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsSearchPanel Visible="True" />
        <SettingsText Title="Cadastro de Usuários" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" ShowEditButton="True">
            </dx:GridViewCommandColumn>

            <dx:GridViewDataComboBoxColumn Caption="Usuário Siatu" FieldName="IdUsuarioSiatu" VisibleIndex="9" Width="250px" Visible="true">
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

            <dx:GridViewDataTextColumn FieldName="Senha" VisibleIndex="2" Caption="Senha" Visible="false">
               <%-- <EditFormSettings Visible="true" />--%>
                <PropertiesTextEdit Password="true" ClientInstanceName="Senha">
                    <ClientSideEvents GotFocus="function (s, e) { SenhaAntiga.SetText(''); NovaSenha.visible = false }" />
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Login" VisibleIndex="4">
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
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

            <dx:GridViewDataTextColumn FieldName="Email" VisibleIndex="8">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataDateColumn Caption="Data Último Login" FieldName="DataUltimoLogin" VisibleIndex="10">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="False" />
                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy"></PropertiesDateEdit>
                <CellStyle HorizontalAlign="Right">
                </CellStyle>
            </dx:GridViewDataDateColumn>

            <dx:GridViewDataDateColumn Caption="Hora Último Login" UnboundType="String" FieldName="DataUltimoLogin" VisibleIndex="11">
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


             <%--<dx:GridViewCommandColumn Caption="#" VisibleIndex="1" Width="100px">
                <CustomButtons>
                    <dx:GridViewCommandColumnCustomButton ID="alterarSenha" Text="Alterar Senha">
                        <Styles>
                            <Style>
                                <Paddings PaddingRight="5px" />
                            </Style>
                        </Styles>
                    </dx:GridViewCommandColumnCustomButton>
                </CustomButtons>
            </dx:GridViewCommandColumn>--%>

        </Columns>

    </dx:ASPxGridView>


   <%-- <%--PopUPAlterarSenha--%>
<%--      <dx:ASPxPopupControl ID="popupAlterarSenha" runat="server" ClientInstanceName="popupAlterarSenha" HeaderText="Alterar Senha" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="295px">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Nova Senha">                                  
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbxSenha" ClientInstanceName="tbxSenha" runat="server" Width="170px" Password="True">
                                <ClientSideEvents GotFocus="function (s, e) { tbxSenha.SetText(''); }" />
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Confirmar Senha">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbxConfirmarSenha" ClientInstanceName="tbxConfirmarSenha" runat="server" Width="170px" Password="True">
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <div align="right">
                                <dx:ASPxButton ID="btAtualizar" runat="server" Text="Atualizar" RenderMode="Link" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	                                                            callbackAlterarSenha.PerformCallback();
                                                            }" />
                                </dx:ASPxButton>
                                &nbsp
                                <dx:ASPxButton ID="btCancelar" runat="server" Text="Cancelar" RenderMode="Link" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	                                                            hfIdUsuario.Clear();
	                                                            popupAlterarSenha.Hide();
                                                            }" />
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
                <dx:ASPxHiddenField ID="ASPxHiddenField1" runat="server" ClientInstanceName="hfIdUsuario"></dx:ASPxHiddenField>                
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>--%>

    <%--#### Outros componentes--%>

    <asp:ObjectDataSource ID="odsGridUsuarios" runat="server" SelectMethod="RetornaUsuarios" TypeName="FEESC.Model.BLL.Siatu.UsuarioBLL"
        OldValuesParameterFormatString="original_{0}"></asp:ObjectDataSource>

    <dx:ASPxHiddenField ID="hfIdUsuario" runat="server" ClientInstanceName="hfIdUsuario"></dx:ASPxHiddenField>

     <%--<dx:ASPxCallback ID="callbackAlterarSenha" runat="server" ClientInstanceName="callbackAlterarSenha" OnCallback="callbackAlterarSenha_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	                                                        if(e.result == 'atualizado') {
		                                                        hfIdUsuario.Clear();
		                                                        popupAlterarSenha.Hide();
	                                                        } else {
		                                                        MostrarAvisoPopup(e.result);
	                                                        }
                                                            tbxSenha.SetText('');
                                                            tbxConfirmarSenha.SetText('');
                                                        }" />
                </dx:ASPxCallback>--%>

    <asp:ObjectDataSource ID="odsUsuarioSiatu" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.UsuarioCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.UsuarioBLL" UpdateMethod="Update">
        <SelectParameters>
            <asp:Parameter DefaultValue="Nome" Name="ASort" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

</asp:Content>