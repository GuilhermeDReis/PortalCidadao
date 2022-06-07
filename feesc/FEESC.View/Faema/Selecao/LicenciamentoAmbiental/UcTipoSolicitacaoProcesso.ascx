<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcTipoSolicitacaoProcesso.ascx.cs"
    Inherits="FEESC.View.Faema.Selecao.LicenciamentoAmbiental.UcTipoSolicitacaoProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<div style="float: left; width: 100%;">
    <dx:ASPxLabel ID="labelCabecalhoTipo" runat="server" Text="Tipo de solicitação" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" Font-Size="Large">
    </dx:ASPxLabel>
    <br />
    <br />
    <dx:ASPxLabel ID="labelTipoSolicitacao" runat="server" Text="Selecione o tipo de solicitação."
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
    </dx:ASPxLabel>
    <br />
    <br />
    <table>
        <tr>
            <td>
                <dx:ASPxGridView ID="gvTipoSolicitacao" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                    CssPostfix="Office2010Silver" KeyFieldName="Id" OnSelectionChanged="gvTipoSolicitacao_SelectionChanged"
                    AutoGenerateColumns="False">
                    <SettingsBehavior AllowSelectSingleRowOnly="True" />
                    <Styles CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" 
                        CssPostfix="Office2010Silver">
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <Columns>
                        <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" Width="3px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
                        </LoadingPanel>
                    </ImagesFilterControl>
                    <Images SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
                        </LoadingPanelOnStatusBar>
                        <LoadingPanel Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
                        </LoadingPanel>
                    </Images>
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                </dx:ASPxGridView>
            </td>
            <td style="vertical-align: bottom;">
                <p style="font-style: italic; height: 20px;">
                    (Somente licenças do tipo Operação(LO).)
                </p>
            </td>
        </tr>
    </table>
    <br />
</div>
