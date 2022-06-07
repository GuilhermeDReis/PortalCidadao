<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CadastroTipoSolicitacaoProcesso.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.CadastrosTipo.CadastroTipoSolicitacaoProcesso" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div style="float:left">
            
            <dx:ASPxLabel ID="labelTipoSolicitacao" runat="server" 
                Text="Cadastro de tipo de solicitação" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue"/>
            
            <br /><br />
            <dx:ASPxTextBox ID="txtTipoSolicitacao" runat="server" Width="170px" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" 
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            </dx:ASPxTextBox>
            
            <br />
            <dx:ASPxButton ID="btTipoSolicitacao" runat="server" 
                Text="Cadastrar tipo de solicitação" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" 
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
                Width="130px" onclick="btTipoSolicitacao_Click">
            </dx:ASPxButton>            
        </div>
        
        <div style="float:left; padding-left: 70px;">
        
            <dx:ASPxGridView ID="gvTipoSolicitacao" runat="server" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" AutoGenerateColumns="False" KeyFieldName="Id" 
                onrowupdating="gvTipoSolicitacao_RowUpdating">
                <SettingsBehavior AllowSelectSingleRowOnly="True" />
                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
                <SettingsEditing Mode="PopupEditForm" />
                <SettingsText CommandCancel="Cancelar" CommandDelete="Apagar" 
                    CommandEdit="Editar" CommandNew="Novo" CommandUpdate="Confirmar" 
                    ConfirmDelete="Apagar" />
                <Columns>
                    <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="3px" ShowEditButton="True" ShowNewButton="True" ShowClearFilterButton="True"/>
                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Ativo" FieldName="Ativo" VisibleIndex="3">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </ImagesFilterControl>
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanelOnStatusBar>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                    </LoadingPanel>
                </Images>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846">
                    </PageNumber>
                    <Summary ForeColor="#1E395B">
                    </Summary>
                </StylesPager>
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px">
                    </ProgressBar>
                </StylesEditors>
            </dx:ASPxGridView>
            
            <br />
            <dx:ASPxButton ID="btAlterarEstado" runat="server" Text="Alterar estado" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" 
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
                Width="120px" onclick="btAlterarEstado_Click">
            </dx:ASPxButton>
        </div>
    </div>
    </form>
</body>
</html>
