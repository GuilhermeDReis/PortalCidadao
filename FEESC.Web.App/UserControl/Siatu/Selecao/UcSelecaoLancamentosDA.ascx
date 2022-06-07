<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoLancamentosDA.ascx.cs"
    Inherits="FEESC.View.Siatu.Selecao.UcSelecaoLancamentosDA" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="Small" Text="Lançamentos:"></asp:Label>
<dx:ASPxGridView ID="gvSelecao" ClientInstanceName="gvSelecaoLanc" runat="server"
    AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
    CssPostfix="Office2010Blue" KeyFieldName="Id"
    Width="100%" OnPageIndexChanged="gvSelecao_PageIndexChanged" EnableCallBacks="False"
    OnHtmlRowCreated="gvSelecao_HtmlRowCreated">
    <SettingsBehavior AllowDragDrop="false" />
    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
        <Header ImageSpacing="5px" SortingImageSpacing="5px">
        </Header>
        <LoadingPanel ImageSpacing="5px">
        </LoadingPanel>
    </Styles>
    <SettingsPager PageSize="10">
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
    <Columns>
        <dx:GridViewCommandColumn VisibleIndex="0" ShowSelectCheckbox="True" >
            <HeaderTemplate>
                <dx:ASPxCheckBox ID="SelectAllCheckBox" runat="server" Visible="true" ToolTip="Marcar/Desmarcar Todos da Página"                    
                    ClientSideEvents-CheckedChanged="function(s, e) { gvSelecaoLanc.SelectAllRowsOnPage(s.GetChecked()); }" 
                    CheckState="Unchecked" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" >
                    <ClientSideEvents CheckedChanged="function(s, e) { gvSelecaoLanc.SelectAllRowsOnPage(s.GetChecked()); }" />
                </dx:ASPxCheckBox>
            </HeaderTemplate>
            <HeaderStyle HorizontalAlign="Center" />
        </dx:GridViewCommandColumn>
        <dx:GridViewDataTextColumn FieldName="Id" Visible="false" VisibleIndex="1">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Informações" FieldName="Exercicio" VisibleIndex="4">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Principal Atualizado" FieldName="ValorPrincipalAtualizado"
            VisibleIndex="5">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Correção" FieldName="Correcao" VisibleIndex="6"
            Visible="False">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Juros Fiscais" FieldName="JurosFiscais" VisibleIndex="7"
            Visible="False">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Juros" FieldName="Juros" VisibleIndex="8">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Multa" FieldName="Multa" VisibleIndex="9">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Multa Infração" FieldName="MultaInfracao" VisibleIndex="10"
            Visible="False">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Subtotal" FieldName="Subtotal" VisibleIndex="12">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Desconto" FieldName="Desconto" VisibleIndex="13">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Total" FieldName="Total" VisibleIndex="15">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Valor Pago" FieldName="ValorPago" Visible="False"
            VisibleIndex="11">
            <PropertiesTextEdit DisplayFormatString="c">
            </PropertiesTextEdit>
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Motivo" VisibleIndex="3">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="IdLancamentoSituacaoMotivo" Visible="False"
            VisibleIndex="14">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataCheckColumn Caption="Honorários" FieldName="H" ToolTip="Recolher os honorários advocatícios de 2%"
            UnboundType="Boolean" VisibleIndex="2" Width="20px">
            <DataItemTemplate>
                <dx:ASPxCheckBox ID="cbxAjuizado" runat="server" CheckState="Unchecked" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                </dx:ASPxCheckBox>
            </DataItemTemplate>
        </dx:GridViewDataCheckColumn>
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
</dx:ASPxGridView>
