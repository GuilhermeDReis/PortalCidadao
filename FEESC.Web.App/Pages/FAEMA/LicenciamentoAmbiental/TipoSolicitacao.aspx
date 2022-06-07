<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master"
    AutoEventWireup="true" CodeBehind="TipoSolicitacao.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.TipoSolicitacao" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../../UserControl/Faema/Selecao/LicenciamentoAmbiental/UcTipoSolicitacaoProcesso.ascx"
    TagName="UcTipoSolicitacaoProcesso" TagPrefix="uc1" %>









<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <div style="float: left; width: 100%;">
    <p>Tipo de solicitação
    </p>
    <br />
        <dx:ASPxRoundPanel ID="rpTipoSolicitacao" runat="server" Width="100%"
            HeaderText="Selecione o tipo de Solicitação" Height="100%">
            <PanelCollection>
                <dx:PanelContent ID="PanelContent1" runat="server">
                    <uc1:UcTipoSolicitacaoProcesso ID="UcTipoSolicitacaoProcesso" runat="server" />
                    <br />
                    <br />                   
                    <dx:ASPxButton ID="btProximo" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
                        CssPostfix="Office2010Silver" OnClick="btProximo_Click" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
                        Text="Próximo">
                    </dx:ASPxButton>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
    </div>
</asp:Content>
