<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcPesquisaPessoa.ascx.cs"
    Inherits="FEESC.View.Siatu.Pesquisa.UcPesquisaPessoa" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx1" %>
<div style="width: 100%; max-width: 400px">
    <dx:ASPxLoadingPanel ID="lp" ClientInstanceName="lp" Modal="True" runat="server"
        CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
        ImageSpacing="5px">
        <Image Url="~/App_Themes/Office2010Silver/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
    <asp:MultiView ID="mvPessoa" runat="server" ActiveViewIndex="0">
        <asp:View ID="vLogin" runat="server">
            <div>
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Informe o CPF/CNPJ:">
                </dx:ASPxLabel>
                <dx:ASPxTextBox ID="txtCPFCNPJPessoa" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Width="100%" ToolTip="Digite um CPF ou CNPJ" AutoPostBack="True">
                    <MaskSettings IncludeLiterals="None" />
                </dx:ASPxTextBox>
            </div>
            <div id="divBotaoPesquisar">
                <center>
                    <dx:ASPxButton ID="btnPesquisarPessoa" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                        CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                        Text="Pesquisar" OnClick="btnPesquisarPessoa_Click">
                        <ClientSideEvents Click="function(s, e) {
                                                lp.Show();}" />
                    </dx:ASPxButton>
                </center>
            </div>
        </asp:View>
        <asp:View ID="vLogado" runat="server">
            <div>
                <dx:ASPxLabel ID="lblPessoaSelecionada" runat="server" Text="Consulta para: ">
                </dx:ASPxLabel>
                <dx:ASPxLabel ID="lbPessoaLogada" runat="server" Text="" Font-Bold="true">
                </dx:ASPxLabel>
            </div>
            <br />
            <div style="float: right">
                <asp:LinkButton ID="lkAlterar" runat="server" OnClick="lkAlterar_Click">Sair</asp:LinkButton>
            </div>
        </asp:View>
    </asp:MultiView>
    <dx:ASPxPopupControl ID="popPessoa" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
        CssPostfix="Office2010Silver" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
        HeaderText="Foram identificados mais de um registro com este CPF/CNPJ. Favor selecionar um deles"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" 
        Modal="True">
        <LoadingPanelImage Url="~/App_Themes/Office2010Silver/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <b>Selecione e aguarde a tela fechar automaticamente:</b>
                <dx:ASPxGridView ID="gvPessoaSelecionada" runat="server" KeyFieldName="Id" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                    CssPostfix="Office2010Silver" EnableCallBacks="false" OnSelectionChanged="gvPessoaSelecionada_SelectionChanged"
                    OnPageIndexChanged="gvPessoaSelecionada_PageIndexChanged">
                    <Columns>
                        <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" Width="3px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Nome" Caption="Nome" Visible="true" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Cmc" Caption="CMC" Visible="true" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Situacao" Caption="Situação" Visible="true"
                            VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Images SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
                        </LoadingPanelOnStatusBar>
                        <LoadingPanel Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
                        </LoadingPanel>
                    </Images>
                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Silver/GridView/Loading.gif">
                        </LoadingPanel>
                    </ImagesFilterControl>
                    <Styles CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" 
                        CssPostfix="Office2010Silver">
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                    <SettingsBehavior AllowSelectSingleRowOnly="true" ProcessSelectionChangedOnServer="true" />
                    <SettingsPager PageSize="5">
                    </SettingsPager>
                </dx:ASPxGridView>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
</div>
