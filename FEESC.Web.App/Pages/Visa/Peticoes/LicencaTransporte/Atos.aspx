<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Visa/Peticoes/LicencaTransporte/LicencaTransporte.master" AutoEventWireup="true" CodeBehind="Atos.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte.Atos" %>

<%@ MasterType VirtualPath="~/Pages/Visa/Peticoes/LicencaTransporte/LicencaTransporte.master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>





<%@ Register Src="../../../../UserControl/Generico/Display/UcAlerta.ascx" TagName="UcAlerta"
    TagPrefix="uc2" %>



<%@ Register Src="../../../../UserControl/Visa/Selecao/UcSelecaoAtos.ascx" TagName="UcSelecaoAtos"
    TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <style type="text/css">
        #lista-atos
        {
            /*padding-left: 15px;*/
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:aspxlabel ID="ASPxLabel3" runat="server" Text="Atos" Font-Size="Large" ForeColor="#0066FF">
    </dx:aspxlabel>
    <br />
    <br />
    <div id="info-text" class="grid-texto">
        Selecione na lista abaixo os atos correspondentes as atividades desenvolvidas. Para
        atos de numeração equivalente, somente é permitida a seleção de somente um deles.
        <br />
        <br />
        Em caso de problemas com a licença, entre em contato com a Vigilância Sanitária através
        do telefone (47) 3381-6230.
    </div>
    <br />
    <div>
        <ul id="form">
            <li>
                <div id="lista-atos">
                    <dx:aspxpanel ID="ASPxPanel2" runat="server" Width="100%">
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <uc2:UcAlerta ID="UcAlerta1" runat="server" />
                                <br />
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:aspxpanel>
                    <dx:aspxpanel ID="ASPxPanelAtosAnt" runat="server" Width="100%">
                        <PanelCollection>
                            <dx:PanelContent ID="PanelContent1" runat="server">
                                <uc1:UcSelecaoAtos ID="UcSelecaoAtosAnteriores" runat="server" Titulo="Atos da Licença" />
                                <br />
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:aspxpanel>
                    <uc1:ucselecaoatos ID="UcSelecaoAtos1" runat="server" Titulo="Outros Atos" />
                </div>
            </li>
        </ul>
    </div>
    <table>
        <tr>
            <td>
                <dx:aspxbutton ID="btAnterior" runat="server" Text="Anterior" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    OnClick="btAnterior_Click">
                    <ClientSideEvents Click="function(s, e) {
	loading.Show();
}" />
                </dx:aspxbutton>
            </td>
            <td>
                &nbsp;&nbsp;&nbsp;
            </td>
            <td>
                <dx:aspxbutton ID="btProximo" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    OnClick="btProximo_Click">
                    <ClientSideEvents Click="function(s, e) { loading.Show(); }" />
                </dx:aspxbutton>
            </td>
        </tr>
    </table>
    <dx:aspxpopupcontrol ID="ASPxPopupControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" Modal="True" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="WindowCenter" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="600px" HeaderText="Atos repetidos">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Os atos descritos abaixo não podem ser selecionados ao mesmo tempo."
                    Font-Bold="True">
                </dx:ASPxLabel>
                <br />
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:aspxpopupcontrol>
    <dx:aspxpopupcontrol ID="popupControlQtd" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="600px" HeaderText="Atos para informar quantidade" Modal="True" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl2" runat="server">
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Bold="True" Text="Informe a quantidade de cada ato">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxGridView ID="gvQuestoes" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Width="100%" KeyFieldName="Id" ClientInstanceName="gvQuestoes"
                                OnHtmlRowPrepared="gvQuestoes_HtmlRowPrepared">
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Questão" FieldName="Questao" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Quantidade" FieldName="Quantidade" VisibleIndex="2"
                                        Width="70px">
                                        <EditFormSettings Visible="True" />
                                        <DataItemTemplate>
                                            <dx:ASPxSpinEdit ID="ASPxSpinEdit1" runat="server" Height="21px" MinValue="1" MaxValue="9999"
                                                Number="1" NumberType="Integer" Width="70px" AllowNull="False" 
                                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                                                CssPostfix="Office2010Blue" Spacing="0" 
                                                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                                <SpinButtons HorizontalSpacing="0">
                                                </SpinButtons>
                                            </dx:ASPxSpinEdit>
                                        </DataItemTemplate>
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" VisibleIndex="2" Visible="false">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <SettingsPager Mode="ShowAllRecords">
                                </SettingsPager>
                                <Settings ShowColumnHeaders="False" />
                                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                    </LoadingPanelOnStatusBar>
                                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                    </LoadingPanel>
                                </Images>
                                <ImagesFilterControl>
                                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                    </LoadingPanel>
                                </ImagesFilterControl>
                                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                                    </Header>
                                    <AlternatingRow BackColor="#FAFAFA">
                                    </AlternatingRow>
                                    <LoadingPanel ImageSpacing="5px">
                                    </LoadingPanel>
                                </Styles>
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
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
                <br />
                <dx:ASPxButton ID="btGravar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Gravar" OnClick="btGravar_Click">
                    <ClientSideEvents Click="function(s,e) { loading.Show(); }" />
                </dx:ASPxButton>
                <dx:ASPxHiddenField ID="hiddenQuantidade" runat="server" ClientInstanceName="valorQuestao">
                </dx:ASPxHiddenField>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:aspxpopupcontrol>
    <dx:aspxpopupcontrol ID="popupAtosExclusivos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Atos Exclusivos"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
        Width="650px" Modal="True" PopupHorizontalAlign="WindowCenter" 
        PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Font-Bold="True" Text="Os seguintes atos são exclusivos e devem possuir um alvará sanitário específico para cada um deles.">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxLabel ID="ASPxLabel5" runat="server" Font-Bold="True" Text="Para continuar o processo desmarque os atos exclusivos.">
                </dx:ASPxLabel>
                <br /><br />
                <dx:ASPxGridView ID="gvAtosExclusivos" runat="server" 
                    AutoGenerateColumns="False" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" Width="100%">
                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue">
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="0" 
                            Width="50px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Ato" FieldName="Descricao" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsPager Mode="ShowAllRecords">
                    </SettingsPager>
                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanelOnStatusBar>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </Images>
                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </ImagesFilterControl>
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
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:aspxpopupcontrol>
    <dx:aspxloadingpanel ID="ASPxLoadingPanel1" runat="server" ClientInstanceName="loading"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        ImageSpacing="5px" Modal="True" VerticalAlign="Middle" Text="Carregando&amp;hellip;">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:aspxloadingpanel>
</asp:Content>
