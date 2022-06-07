<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ImovelProcessos.ascx.cs"
    Inherits="FEESC.View.Faema.ImovelProcessos" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<dx:ASPxGridView ID="gdvProcessosImovel" runat="server" AutoGenerateColumns="False"
    ClientInstanceName="gdvProcImo" Width="100%" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" KeyFieldName="CHAVE_UNICA">
    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
        <Header ImageSpacing="5px" SortingImageSpacing="5px">
        </Header>
        <LoadingPanel ImageSpacing="5px">
        </LoadingPanel>
    </Styles>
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
    <Columns>
        <dx:GridViewDataTextColumn Caption="Grupo" FieldName="GRUPO" VisibleIndex="1" Width="150px">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Assunto" FieldName="NOME_ASSUNTO" VisibleIndex="2"
            Width="150px" Visible="False">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Processo" FieldName="NUM_EXERCICIO" VisibleIndex="0"
            Width="80px" Visible="False">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Síntese" FieldName="SINTESE" VisibleIndex="3"
            Width="100px">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="chave_unica" FieldName="CHAVE_UNICA" Visible="False"
            VisibleIndex="10">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Depto origem" FieldName="DPTO_ORIGEM" VisibleIndex="4"
            Width="150px">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Depto destino" FieldName="DPTO_DESTINO" VisibleIndex="5"
            Width="150px">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Setor de despacho" FieldName="DESPACHO_SETOR"
            Visible="False" VisibleIndex="6" Width="100px">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataDateColumn Caption="Data percurso" FieldName="DATA_PERCURSO" VisibleIndex="7"
            Width="80px">
            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" Spacing="0">
            </PropertiesDateEdit>
        </dx:GridViewDataDateColumn>
        <dx:GridViewDataDateColumn Caption="Data encerramento" FieldName="DATA_ENCERRAMENTO"
            VisibleIndex="8" Width="80px">
            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" Spacing="0">
            </PropertiesDateEdit>
        </dx:GridViewDataDateColumn>
        <dx:GridViewDataTextColumn Caption="Observação" FieldName="OBSERVACAO" VisibleIndex="9"
            Width="150px" Visible="False">
        </dx:GridViewDataTextColumn>
    </Columns>
    <Templates>
        <DetailRow>
            <dx:ASPxRoundPanel ID="rpDespacho" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
                GroupBoxCaptionOffsetY="-19px" HeaderText="Setor de despacho" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Width="100%">
                <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
                <HeaderStyle>
                    <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
                </HeaderStyle>
                <PanelCollection>
                    <dx:PanelContent ID="PanelContent1" runat="server">
                    <%# Eval("DESPACHO_SETOR") %>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
        </DetailRow>
    </Templates>
    <StylesPager>
        <PageNumber ForeColor="#3E4846">
        </PageNumber>
        <Summary ForeColor="#1E395B">
        </Summary>
    </StylesPager>
    <Settings ShowTitlePanel="True" />
    <StylesEditors ButtonEditCellSpacing="0">
        <ProgressBar Height="21px">
        </ProgressBar>
    </StylesEditors>
    <SettingsDetail ShowDetailRow="True" />
</dx:ASPxGridView>
