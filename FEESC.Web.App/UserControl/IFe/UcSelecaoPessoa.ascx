<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoPessoa.ascx.cs" Inherits="FEESC.View.Siatu.Selecao.UcSelecaoPessoa" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<dx:ASPxGridView ID="gvSelecaoPessoa" runat="server" AutoGenerateColumns="False" 
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
    CssPostfix="Office2010Blue" EnableCallBacks="False" KeyFieldName="Id" 
    onselectionchanged="gvSelecao_SelectionChanged" Width="100%">
    <SettingsBehavior ProcessSelectionChangedOnServer="True" />
    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue">
        <Header ImageSpacing="5px" SortingImageSpacing="5px">
        </Header>
        <LoadingPanel ImageSpacing="5px">
        </LoadingPanel>
    </Styles>
    <SettingsPager PageSize="5">
    </SettingsPager>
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
    <SettingsText CommandCancel="Cancelar" CommandClearFilter="Limpar" 
        CommandDelete="Excluir" CommandEdit="Editar" CommandNew="Novo" 
        CommandSelect="Selecionar" CommandUpdate="Atualizar" 
        ConfirmDelete="Deseja Excluir?" EmptyDataRow="Nenhum registro encontrado" />
    <Columns>
        <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="20px"/>
        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" 
            VisibleIndex="1" Caption="ID">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome" 
            VisibleIndex="3">
        </dx:GridViewDataTextColumn>        
        <dx:GridViewDataTextColumn Caption="CMC" FieldName="Cmc" VisibleIndex="4" 
            ReadOnly="True" Visible="False">
            <CellStyle BackColor="#CCCCCC" ForeColor="#CCCCCC">
            </CellStyle>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="CNPJ" FieldName="CpfCnpj" 
            VisibleIndex="2" Width="150px">
            <PropertiesTextEdit MaxLength="14">
                <MaskSettings Mask="00,000,000,0000-00" />
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Tipo" FieldName="Tipo" VisibleIndex="6" 
            UnboundType="Integer" Visible="False">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Tipo Pessoa" FieldName="PessoaTipo" 
            Visible="False" VisibleIndex="5">
        </dx:GridViewDataTextColumn>
    </Columns>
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
    <SettingsCommandButton>
        <NewButton Text="Novo">
            <Image AlternateText="Novo">
            </Image>
        </NewButton>
        <CancelButton Text="Cancelar">
            <Image AlternateText="Cancelar">
            </Image>
        </CancelButton>
    </SettingsCommandButton>
</dx:ASPxGridView>

