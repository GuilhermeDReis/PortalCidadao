<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="EmissaoAlvara.aspx.cs"
    Inherits="FEESC.Web.App.Pages.Siatu.Mobiliario.EmissaoAlvara" Title="Emissão ISS/TLL" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <div class="divConteudo">
        <dx:ASPxCallbackPanel ID="callbackPanelGeral" ClientInstanceName="callbackPanelGeral" runat="server" OnCallback="callbackPanelGeral_Callback">
            <ClientSideEvents EndCallback="function(s, e) { EsconderFLoadingPanel(); }" />
            <PanelCollection>
                <dx:PanelContent>
                    <dx:ASPxGridView ID="gvLancamentos" runat="server" OnPageIndexChanged="gvLancamentos_PageIndexChanged" Width="100%" EnableRowsCache="true"
                        KeyFieldName="Exercicio" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" AutoGenerateColumns="False">
                        <ClientSideEvents SelectionChanged="function(s, e) { MostrarFLoadingPanel('Carregando...'); callbackPanelGeral.PerformCallback(); }" />
                        <SettingsBehavior AllowSelectSingleRowOnly="True" />
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                            <Header ImageSpacing="5px" SortingImageSpacing="5px">
                            </Header>
                            <LoadingPanel ImageSpacing="5px">
                            </LoadingPanel>
                        </Styles>
                        <SettingsPager Visible="True">
                        </SettingsPager>
                        <Columns>
                            <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Caption="Selecione">
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Exercício" FieldName="Exercicio" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" VisibleIndex="4">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Valor" FieldName="Valor" VisibleIndex="5" PropertiesTextEdit-DisplayFormatString="{0:c}">
                                <PropertiesTextEdit DisplayFormatString="{0:c}"></PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Saldo" FieldName="Saldo" VisibleIndex="6" PropertiesTextEdit-DisplayFormatString="{0:c}">
                                <PropertiesTextEdit DisplayFormatString="{0:c}"></PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Tributo" FieldName="Tributo" VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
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
                        <SettingsText EmptyDataRow="Não foram encontrados registros" />
                    </dx:ASPxGridView>
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Selecione a parcela que deseja emitir o documento de arrecadação e clique no botão IMPRIMIR :">
                    </dx:ASPxLabel>
                    <dx:ASPxGridView ID="gvParcelas" runat="server" AutoGenerateColumns="False" KeyFieldName="Id"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                        <SettingsBehavior AllowSelectSingleRowOnly="True" />
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                            <Header ImageSpacing="5px" SortingImageSpacing="5px">
                            </Header>
                            <LoadingPanel ImageSpacing="5px">
                            </LoadingPanel>
                        </Styles>
                        <SettingsPager Visible="False">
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
                            <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Caption="Selecione">
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Numero" FieldName="NroParcela" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataDateColumn Caption="Vencimento" FieldName="DataVencimento" VisibleIndex="4">
                                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" />
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataTextColumn Caption="Valor" FieldName="ValorParcela" VisibleIndex="5" PropertiesTextEdit-DisplayFormatString="{0:c}">
                                <PropertiesTextEdit DisplayFormatString="{0:c}"></PropertiesTextEdit>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="IdParcela" Visible="False" VisibleIndex="1">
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
                        <SettingsText EmptyDataRow="Não foram encontrados registros" />
                    </dx:ASPxGridView>
                    <br />
                    <asp:Label ID="Label1" runat="server" Style="font-size: medium; color: #FF0000" Text="Favor aguardar 30 minutos após a emissão para que o sistema possa registrar o boleto"></asp:Label>
                    <br />
                    <br />
                    <div>
                        <dx:ASPxButton class="btnImprimir" ClientInstanceName="btnImprimirBoleto" Style="float: left; margin-right: 20px" ID="btnImprimirBoleto" runat="server"
                            Text="Imprimir" Width="100px" OnClick="btnImprimirBoleto_Click" Theme="Office2010Blue" Visible="true">
                            <ClientSideEvents Click="function(s, e) 
                                { 
                                    setTimeout(function () 
                                    { 
                                        btnImprimirBoleto.SetEnabled(false); 
                                    }, 1);
                                    e.processOnServer = true; 
                                }" />
                        </dx:ASPxButton>
                        <dx:ASPxButton Style="float: left;" ID="btImprimirAlvara" runat="server" Text="Alvará" Theme="Office2010Blue" Visible="true"
                            Width="103px" OnClick="ASPxButton1_Click">
                        </dx:ASPxButton>
                    </div>
                    <!-- <br />
                    <br />
                    <div>
                        <b>
                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="OBSERVAÇÃO : " Theme="Default">
                            </dx:ASPxLabel>
                        </b>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="PARA EMISSÃO DO BOLETO PARA PAGAMENTO DO ALVARÁ 2017, SELECIONE, NO MENU AO LADO, A OPÇÃO Emissão de Carnês/Guias " Theme="Default">
                        </dx:ASPxLabel>
                    </div>-->                 
                </dx:PanelContent>                
            </PanelCollection>
        </dx:ASPxCallbackPanel>
           <center>
                        <div class="alinhamentocentralizado" style="padding-top:50px">
                            <br />
                            <asp:label id="lbltext2" runat="server" text="A legalidade do alvará de localização e funcionamento depende da 
                                exatidão das informações prestadas no momento da sua emissão. A área utilizada, as atividades exercidas
                                 e o tipo de estabelecimento são pontos que merecem atenção. Caso identifique divergências nestas informações,
                                 procure o órgão competente e regularize-se"
                                font-size="12px" font-bold="False" Width="610px"></asp:label>                          
                            <br />                    
                        </div>
          </center>
    </div>
</asp:Content>
